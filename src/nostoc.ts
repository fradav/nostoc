/*
 * nostoc.ts
 *
 * Quarto execution engine for Nostoc: reactive F# cells compiled to browser
 * ESM with Fable and mounted as marimo-style islands.
 *
 * At render time the document's `{nostoc}` cells are parsed by a small F#
 * analyzer (FSharp.Compiler.Service) that rewrites each cell into a
 * re-runnable F# module. The modules are compiled with `dotnet fable` to
 * unbundled browser ESM. Each cell becomes a `<nostoc-island>` custom element
 * carrying its cell id; the browser runtime loads one shared app module per
 * document, renders cell outputs, and re-runs dependent cells when a UI
 * widget changes.
 */

// Type imports from Quarto via import map
import type {
  DependenciesOptions,
  EngineProjectContext,
  ExecuteOptions,
  ExecuteResult,
  ExecutionEngineDiscovery,
  ExecutionEngineInstance,
  ExecutionTarget,
  MappedString,
  PostProcessOptions,
  QuartoAPI,
} from "@quarto/types";

let quarto: QuartoAPI;

const kEngineName = "nostoc";
const kCellLanguage = "nostoc";
const kCompileTimeoutMs = 300_000;
const kAnalyzerTimeoutMs = 60_000;

interface AnalyzerCell {
  index: number;
  appId: string;
  cellId: string;
  module: string;
  source: string;
}

interface AnalyzerResultCell {
  index: number;
  module: string;
  code: string;
  defs: string[];
}

type AnalyzerResult =
  | { ok: true; cells: AnalyzerResultCell[] }
  | { ok: false; error: string };

function extDir(): URL {
  return new URL("assets/", import.meta.url);
}

function analyzerDir(): URL {
  return new URL("analyzer/", import.meta.url);
}

function assetPath(name: string): string {
  const override = Deno.env.get("QUARTO_NOSTOC_ASSET_DIR");
  const url = new URL(
    name,
    override ? (override.endsWith("/") ? override : override + "/") : extDir(),
  );
  return decodeURIComponent(url.pathname);
}

function pad(n: number): string {
  return String(n).padStart(3, "0");
}

const kNugetLine = /^[ \t]*#r[ \t]+"nuget:/;

/** Scan cell code for `#r "nuget: Pkg[, Version]"` lines. */
const kNugetRef = /^#r\s+"nuget:\s*([^",\s]+)\s*(?:,\s*([^"]+?))?\s*"\s*$/;

function collectNuGetRefs(code: string, into: Map<string, string>): void {
  for (const raw of code.split("\n")) {
    const m = kNugetRef.exec(raw.trimStart());
    if (m) into.set(m[1], (m[2] ?? "*").trim());
  }
}

function stripNugetLines(code: string): string {
  return code.split("\n").filter((line) => !kNugetLine.test(line)).join("\n");
}

/** Scan compiled JS for bare ESM specifiers (npm packages). */
const kImportSpec = /(?:from|import)\s*\(?\s*["']([^"']+)["']/g;

function barePackageName(spec: string): string | undefined {
  if (spec.startsWith(".") || spec.startsWith("/") || /^[a-z]+:/i.test(spec)) {
    return undefined;
  }
  const parts = spec.split("/");
  return spec.startsWith("@") ? parts.slice(0, 2).join("/") : parts[0];
}

async function scanBareImports(dir: string): Promise<Set<string>> {
  const found = new Set<string>();
  for await (const entry of Deno.readDir(dir)) {
    const path = dir + "/" + entry.name;
    if (entry.isDirectory) {
      for (const s of await scanBareImports(path)) found.add(s);
    } else if (/\.(m?js)$/.test(entry.name)) {
      const src = await Deno.readTextFile(path);
      for (const m of src.matchAll(kImportSpec)) {
        const spec = m[1];
        if (barePackageName(spec)) found.add(spec);
      }
    }
  }
  return found;
}

function esmUrl(spec: string): string {
  if (spec === "plotly.js/dist/plotly") {
    return (
      "https://esm.sh/plotly.js@2.35.2/dist/plotly" +
      "?exports=newPlot,react,purge,register,downloadImage,toImage,Plots"
    );
  }
  // FSharp.Data.Adaptive on Fable runs on @aardworx/wombat.adaptive; pin the
  // version matching Aardvark.Portable.Adaptive 0.1.0-prerelease0010.
  if (spec === "@aardworx/wombat.adaptive") {
    return "https://esm.sh/@aardworx/wombat.adaptive@0.2.5";
  }
  if (spec.startsWith("@aardworx/wombat.adaptive/")) {
    return "https://esm.sh/@aardworx/wombat.adaptive@0.2.5/" +
      spec.slice("@aardworx/wombat.adaptive/".length);
  }
  return "https://esm.sh/" + spec;
}

function importMapScript(specifiers: Set<string>): string {
  if (specifiers.size === 0) return "";
  const imports: Record<string, string> = {};
  const packages = new Set<string>();
  for (const spec of specifiers) {
    imports[spec] = esmUrl(spec);
    const pkg = barePackageName(spec);
    if (pkg) packages.add(pkg);
  }
  for (const pkg of packages) {
    if (!imports[pkg]) imports[pkg] = esmUrl(pkg);
    if (!imports[pkg + "/*"]) {
      imports[pkg + "/*"] = "https://esm.sh/" + pkg + "/*";
    }
  }
  return `<script type="importmap">${JSON.stringify({ imports })}</script>\n`;
}

function fsprojXml(
  cellFiles: string[],
  template: string,
  packages: Map<string, string>,
): string {
  const includes = ["Prelude.fs", ...cellFiles]
    .map((f) => `    <Compile Include="${f}" />`)
    .join("\n");
  const pkgs = [...packages.entries()]
    .map(([name, version]) =>
      `    <PackageReference Include="${name}" Version="${version}" />`
    )
    .join("\n");
  return template
    .replace("{COMPILE_ITEMS}", includes)
    .replace("{PACKAGES}", pkgs);
}

/** Offsets of each line start in `md` (index 0 = line 1). */
function lineStarts(md: string): number[] {
  const starts = [0];
  for (let i = 0; i < md.length; i++) {
    if (md[i] === "\n") starts.push(i + 1);
  }
  return starts;
}

/** Character span of a cell (including its fences) within the markdown. */
function cellSpan(
  md: string,
  starts: number[],
  cellStartLine: number,
  verbatim: string,
): [number, number] {
  const start = starts[cellStartLine - 1] ?? 0;
  const vi = md.indexOf(verbatim, start);
  if (vi >= 0) return [vi, vi + verbatim.length];
  const n = verbatim.split("\n").length;
  return [start, starts[cellStartLine - 1 + n] ?? md.length];
}

/** Replace non-overlapping [start,end) spans of `md` with new text. */
function splice(
  md: string,
  repls: { start: number; end: number; text: string }[],
): string {
  repls.sort((a, b) => a.start - b.start);
  let out = "";
  let cursor = 0;
  for (const r of repls) {
    if (r.start < cursor) continue;
    out += md.slice(cursor, r.start) + r.text;
    cursor = r.end;
  }
  return out + md.slice(cursor);
}

async function run(cmd: string[], cwd: string, label: string): Promise<void> {
  const proc = new Deno.Command(cmd[0], {
    args: cmd.slice(1),
    cwd,
    stdout: "piped",
    stderr: "piped",
    timeout: kCompileTimeoutMs,
  });
  const { success, stdout, stderr } = await proc.output();
  if (!success) {
    const detail = new TextDecoder().decode(stderr) ||
      new TextDecoder().decode(stdout);
    throw new Error(`${label} failed:\n${cmd.join(" ")}\n${detail}`);
  }
}

/** Locate or build the F# cell analyzer and return the dll path. */
async function ensureAnalyzer(): Promise<string> {
  const dir = decodeURIComponent(analyzerDir().pathname);
  const dll = dir + "bin/Debug/net10.0/NostocAnalyzer.dll";
  let needsBuild = true;
  try {
    const dllInfo = Deno.statSync(dll);
    const sourceInfo = Deno.statSync(dir + "Program.fs");
    const projectInfo = Deno.statSync(dir + "NostocAnalyzer.fsproj");
    needsBuild = sourceInfo.mtime > dllInfo.mtime ||
      projectInfo.mtime > dllInfo.mtime;
  } catch {
    needsBuild = true;
  }
  if (needsBuild) {
    const proc = await new Deno.Command("dotnet", {
      args: ["build", dir, "-v", "q", "--nologo"],
      stdout: "piped",
      stderr: "piped",
      timeout: kCompileTimeoutMs,
    }).output();
    if (!proc.success) {
      const detail = new TextDecoder().decode(proc.stderr) ||
        new TextDecoder().decode(proc.stdout);
      throw new Error(`Nostoc analyzer build failed:\n${detail}`);
    }
  }
  return dll;
}

async function analyzeCells(cells: AnalyzerCell[]): Promise<AnalyzerResult> {
  const dll = await ensureAnalyzer();
  const child = new Deno.Command("dotnet", {
    args: [dll],
    stdin: "piped",
    stdout: "piped",
    stderr: "piped",
  }).spawn();
  const outputPromise = child.output();
  const writer = child.stdin.getWriter();
  await writer.write(new TextEncoder().encode(JSON.stringify({ cells })));
  await writer.close();
  const output = await outputPromise;
  const stdout = new TextDecoder().decode(output.stdout);
  const stderr = new TextDecoder().decode(output.stderr);
  if (!output.success && !stdout.trim()) {
    throw new Error(`Nostoc analyzer failed:\n${stderr || stdout}`);
  }
  try {
    return JSON.parse(stdout) as AnalyzerResult;
  } catch {
    throw new Error(
      `Nostoc analyzer returned invalid JSON:\n${stderr || stdout}`,
    );
  }
}

function optionBool(
  options: Record<string, unknown> | undefined,
  key: string,
  fallback: boolean,
): boolean {
  if (!options || !(key in options)) return fallback;
  const value = options[key];
  if (typeof value === "boolean") return value;
  if (typeof value === "string") return value.toLowerCase() !== "false";
  return Boolean(value);
}

function optionString(
  options: Record<string, unknown> | undefined,
  key: string,
): string | undefined {
  if (!options || !(key in options)) return undefined;
  const value = options[key];
  if (value === null || value === undefined) return undefined;
  const text = String(value);
  return text === "" ? undefined : text;
}

function optionInt(
  options: Record<string, unknown> | undefined,
  key: string,
): number | undefined {
  if (!options || !(key in options)) return undefined;
  const value = Number(options[key]);
  return Number.isFinite(value) ? Math.trunc(value) : undefined;
}

interface CellPlan {
  index: number;
  module: string;
  cellId: string;
  source: string;
  options: Record<string, unknown>;
  cell: any;
  enabled: boolean;
  unparsable: boolean;
  showCode: boolean;
  showOutput: boolean;
  name?: string;
  column?: number;
}

function fencedCode(value: string, language = ""): string {
  const longestRun = Math.max(
    0,
    ...Array.from(value.matchAll(/`+/g), (match) => match[0].length),
  );
  const fence = "`".repeat(Math.max(3, longestRun + 1));
  return `${fence}${language}\n${value}\n${fence}\n\n`;
}

function escapeHtmlAttribute(value: string): string {
  return value
    .replace(/&/g, "&amp;")
    .replace(/"/g, "&quot;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;");
}

function appFsharpSource(appId: string, modules: string[]): string {
  const calls = modules.map((m) => `    ${m}.__nostoc_ready ()`).join("\n");
  return `// <auto-generated> Generated by the Nostoc Quarto engine. </auto-generated>
module App

open Nostoc

let private run () =
${calls}
    Nostoc.start "${appId}"

do run ()
`;
}

const kBrowserStyle = `
<style data-nostoc-islands>
nostoc-island { display: block; margin: 0.75rem 0; }
nostoc-island:empty { display: none; }
nostoc-island .nostoc-output > * { margin-top: 0; margin-bottom: 0.5rem; }
.nostoc-widget { display: inline-flex; align-items: center; gap: 0.5rem; font: inherit; }
.nostoc-widget-label { font-weight: 600; }
.nostoc-widget-value { font-variant-numeric: tabular-nums; min-width: 2.5ch; }
.nostoc-widget input[type="range"] { min-width: 8rem; }
.nostoc-widget textarea { min-width: 16rem; min-height: 4rem; font: inherit; }
.nostoc-widget-radio { align-items: flex-start; }
.nostoc-widget-options { display: flex; flex-direction: column; gap: 0.25rem; }
.nostoc-widget-option { display: inline-flex; align-items: center; gap: 0.35rem; }
.nostoc-widget-slot { display: inline-block; }
.nostoc-value { white-space: pre-wrap; margin: 0; }
.nostoc-text { white-space: pre-wrap; }
.nostoc-error { color: #b00020; white-space: pre-wrap; }
.nostoc-markdown > :first-child { margin-top: 0; }
.nostoc-markdown > :last-child { margin-bottom: 0; }
.nostoc-markdown table { border-collapse: collapse; }
.nostoc-markdown th, .nostoc-markdown td { border: 1px solid #d1d5db; padding: 0.25rem 0.5rem; }
.nostoc-markdown blockquote { border-left: 4px solid #d1d5db; margin-left: 0; padding-left: 0.75rem; color: #4b5563; }
.nostoc-hstack { display: flex; gap: 0.5rem; flex-wrap: wrap; }
.nostoc-vstack { display: flex; flex-direction: column; gap: 0.5rem; }
.nostoc-center { display: flex; justify-content: center; }
.nostoc-right { display: flex; justify-content: flex-end; }
.nostoc-left { display: flex; justify-content: flex-start; }
.nostoc-callout { border-left: 4px solid #94a3b8; background: #f8fafc; padding: 0.75rem 1rem; border-radius: 4px; margin: 0.5rem 0; }
.nostoc-callout-info { border-color: #3b82f6; background: #eff6ff; }
.nostoc-callout-warn { border-color: #f59e0b; background: #fffbeb; }
.nostoc-callout-success { border-color: #10b981; background: #ecfdf5; }
.nostoc-callout-danger { border-color: #ef4444; background: #fef2f2; }
.nostoc-accordion { display: flex; flex-direction: column; gap: 0.25rem; margin: 0.5rem 0; }
.nostoc-accordion-item { border: 1px solid #e5e7eb; border-radius: 4px; padding: 0.25rem 0.5rem; }
.nostoc-accordion-item > summary { cursor: pointer; font-weight: 600; }
.nostoc-accordion-body { padding: 0.5rem 0; }
.nostoc-tabs > .nostoc-tab-radio { display: none; }
.nostoc-tab-labels { display: flex; flex-wrap: wrap; gap: 0.25rem; border-bottom: 1px solid #e5e7eb; }
.nostoc-tab-labels label { padding: 0.25rem 0.75rem; cursor: pointer; border-radius: 4px 4px 0 0; }
.nostoc-tab-panel { display: none; padding: 0.5rem 0; }
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(1):checked ~ .nostoc-tab-labels label:nth-child(1),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(2):checked ~ .nostoc-tab-labels label:nth-child(2),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(3):checked ~ .nostoc-tab-labels label:nth-child(3),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(4):checked ~ .nostoc-tab-labels label:nth-child(4),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(5):checked ~ .nostoc-tab-labels label:nth-child(5),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(6):checked ~ .nostoc-tab-labels label:nth-child(6),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(7):checked ~ .nostoc-tab-labels label:nth-child(7),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(8):checked ~ .nostoc-tab-labels label:nth-child(8) { background: #e5e7eb; }
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(1):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(1),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(2):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(2),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(3):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(3),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(4):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(4),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(5):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(5),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(6):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(6),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(7):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(7),
.nostoc-tabs > .nostoc-tab-radio:nth-of-type(8):checked ~ .nostoc-tab-panels .nostoc-tab-panel:nth-child(8) { display: block; }
.nostoc-plot { max-width: 100%; height: auto; display: block; margin: 0.25rem 0; font-family: sans-serif; }
.nostoc-plot-axis { stroke: #6b7280; stroke-width: 1; }
.nostoc-plot-grid { stroke: #e5e7eb; stroke-width: 1; }
.nostoc-plot-tick { font-size: 10px; fill: #6b7280; }
.nostoc-plot-title { font-size: 13px; font-weight: 600; fill: #374151; }
</style>
`;

async function browserHeader(
  tempDir: string,
  bareImports: Set<string>,
  modDirName: string,
): Promise<string> {
  const scriptSrc = escapeHtmlAttribute(modDirName + "/App.js");
  const header = [
    importMapScript(bareImports),
    kBrowserStyle,
    `<script type="module" data-nostoc-islands src="${scriptSrc}"></script>`,
  ].join("\n");
  const path = await Deno.makeTempFile({
    dir: tempDir,
    prefix: "nostoc-header-",
    suffix: ".html",
  });
  await Deno.writeTextFile(path, header);
  return path;
}

const nostocEngineDiscovery: ExecutionEngineDiscovery = {
  init: (quartoAPI: QuartoAPI) => {
    quarto = quartoAPI;
  },

  name: kEngineName,
  defaultExt: ".qmd",
  defaultYaml: () => ["format: html", "engine: nostoc"],
  defaultContent: () => [
    "```{" + kCellLanguage + "}",
    "let slider = UI.slider(min = 1, max = 10, label = \"Items\")",
    "slider",
    "```",
  ],
  validExtensions: () => [".qmd", ".md"],

  claimsFile: (_file: string, _extension: string) => false,

  claimsLanguage: (language: string): boolean => {
    return language.toLowerCase() === kCellLanguage;
  },

  canFreeze: false,
  generatesFigures: false,

  launch: (context: EngineProjectContext): ExecutionEngineInstance => {
    return {
      name: kEngineName,
      canFreeze: false,

      markdownForFile(file: string): Promise<MappedString> {
        return Promise.resolve(quarto.mappedString.fromFile(file));
      },

      target: (file: string, _quiet?: boolean, markdown?: MappedString) => {
        const md = markdown ?? quarto.mappedString.fromFile(file);
        const target: ExecutionTarget = {
          source: file,
          input: file,
          markdown: md,
          metadata: quarto.markdownRegex.extractYaml(md.value),
        };
        return Promise.resolve(target);
      },

      partitionedMarkdown: (file: string) => {
        return Promise.resolve(
          quarto.markdownRegex.partition(Deno.readTextFileSync(file)),
        );
      },

      execute: async (options: ExecuteOptions): Promise<ExecuteResult> => {
        const chunks = await quarto.markdownRegex.breakQuartoMd(
          options.target.markdown,
        );

        const input = options.target.input ?? "";
        const base = (typeof context?.getOutputDirectory === "function"
          ? context.getOutputDirectory()
          : undefined) ??
          input.slice(0, Math.max(0, input.lastIndexOf("/")));
        const normalizedInput = input.replace(/\\/g, "/");
        const normalizedProject = String((context as any)?.dir ?? "").replace(
          /\\/g,
          "/",
        );
        let relativeInput = "";
        if (
          normalizedProject &&
          normalizedInput.startsWith(normalizedProject + "/")
        ) {
          relativeInput = normalizedInput.slice(normalizedProject.length + 1);
        } else if (!normalizedInput.startsWith("/")) {
          relativeInput = normalizedInput;
        }
        const relativeSlash = relativeInput.lastIndexOf("/");
        const relativeDir = relativeSlash >= 0
          ? relativeInput.slice(0, relativeSlash)
          : "";
        const pageBase = relativeDir ? base + "/" + relativeDir : base;
        const docName = input.slice(input.lastIndexOf("/") + 1).replace(
          /\.[^.]*$/,
          "",
        ) || "quarto";
        const modDirName = docName + "_nostoc";
        const outDir = pageBase + "/" + modDirName;
        const appId = "nostoc-" + docName.replace(/[^A-Za-z0-9_-]/g, "_");

        const metadata = (options.target.metadata ?? {}) as Record<
          string,
          unknown
        >;
        const interactive = quarto.format.isHtmlCompatible(options.format);
        const globalEval = optionBool(metadata, "eval", true);
        const headerSource = typeof metadata.header === "string"
          ? metadata.header
          : "";
        const defaultEcho = !interactive ||
          optionBool(metadata, "echo", false) ||
          optionBool(metadata, "editor", false);
        const defaultOutput = optionBool(metadata, "output", true);
        const defaultInclude = optionBool(metadata, "include", true);
        const defaultHideCode = optionBool(metadata, "hide-code", false);
        const defaultHideOutput = optionBool(metadata, "hide-output", false);

        const cells: CellPlan[] = [];
        const cellPackages = new Map<string, string>();
        let n = 0;

        for (const cell of chunks.cells) {
          const isOurs = typeof cell.cell_type === "object" &&
            cell.cell_type.language?.toLowerCase() === kCellLanguage;
          if (!isOurs) continue;
          const source = cell.source.value;
          collectNuGetRefs(source, cellPackages);
          n++;
          const opts = (cell.options ?? {}) as Record<string, unknown>;
          const include = optionBool(opts, "include", defaultInclude);
          const hideCode = optionBool(opts, "hide-code", defaultHideCode);
          const editor = optionBool(opts, "editor", false);
          const echo = optionBool(opts, "echo", defaultEcho);
          const hideOutput = optionBool(opts, "hide-output", defaultHideOutput);
          const output = optionBool(opts, "output", defaultOutput);
          const unparsable = optionBool(opts, "unparsable", false);
          const disabled = optionBool(opts, "disabled", false);
          const cellEval = optionBool(opts, "eval", true);
          const enabled = globalEval && cellEval && !disabled && !unparsable;
          cells.push({
            index: n - 1,
            module: "Cell" + pad(n),
            cellId: "cell-" + n,
            source,
            options: opts,
            cell,
            enabled,
            unparsable,
            showCode: include && !hideCode && (echo || editor || unparsable),
            showOutput: interactive && include && output && !hideOutput && enabled,
            name: optionString(opts, "name"),
            column: optionInt(opts, "column"),
          });
        }

        const original = options.target.markdown.value;
        const starts = lineStarts(original);
        const replacements: { start: number; end: number; text: string }[] = [];

        if (cells.length === 0) {
          return {
            engine: kEngineName,
            markdown: original,
            supporting: [],
            filters: [],
            includes: {},
          };
        }

        const setupCells: { module: string; cellId: string; source: string }[] =
          [];
        if (globalEval && headerSource.trim() !== "") {
          collectNuGetRefs(headerSource, cellPackages);
          setupCells.push({
            module: "Setup",
            cellId: "setup",
            source: headerSource,
          });
        }

        const compilable = globalEval && interactive
          ? cells.filter((cell) => !cell.unparsable)
          : [];
        const needsRuntime = compilable.length > 0 &&
          cells.some((cell) => cell.showOutput);

        let includeFile: string | undefined;

        if (needsRuntime) {
          // Parse and rewrite every compiled cell into an F# module.
          const analyzed = await analyzeCells([
            ...setupCells.map((cell) => ({
              index: -1,
              appId,
              cellId: cell.cellId,
              module: cell.module,
              source: stripNugetLines(cell.source),
              enabled: true,
            })),
            ...compilable.map((cell) => ({
              index: cell.index,
              appId,
              cellId: cell.cellId,
              module: cell.module,
              source: stripNugetLines(cell.source),
              enabled: cell.enabled,
            })),
          ]);
          if (!analyzed.ok) {
            throw new Error("Nostoc: " + analyzed.error);
          }
          const generatedByModule = new Map(
            analyzed.cells.map((cell) => [cell.module, cell.code]),
          );
          const moduleNames = [
            ...setupCells.map((cell) => cell.module),
            ...compilable.map((cell) => cell.module),
          ];

          const scratch = options.tempDir + "/nostoc";
          const projDir = scratch + "/proj";
          await Deno.mkdir(projDir, { recursive: true });
          await Deno.mkdir(scratch + "/.config", { recursive: true });
          await Deno.copyFile(
            assetPath("dotnet-tools.json"),
            scratch + "/.config/dotnet-tools.json",
          );
          await Deno.copyFile(assetPath("Prelude.fs"), projDir + "/Prelude.fs");
          for (const moduleName of moduleNames) {
            await Deno.writeTextFile(
              projDir + "/" + moduleName + ".fs",
              generatedByModule.get(moduleName) ?? "",
            );
          }
          await Deno.writeTextFile(
            projDir + "/App.fs",
            appFsharpSource(appId, moduleNames),
          );
          const template = await Deno.readTextFile(
            assetPath("QuartoCells.fsproj"),
          );
          await Deno.writeTextFile(
            projDir + "/QuartoCells.fsproj",
            fsprojXml(
              [...moduleNames.map((name) => name + ".fs"), "App.fs"],
              template,
              cellPackages,
            ),
          );

          await Deno.remove(outDir, { recursive: true }).catch(() => {});
          await run(
            ["dotnet", "tool", "restore"],
            scratch,
            "dotnet tool restore",
          );
          await run(
            ["dotnet", "fable", "proj", "-o", outDir],
            scratch,
            "dotnet fable",
          );

          const bareImports = await scanBareImports(outDir);
          includeFile = await browserHeader(
            options.tempDir,
            bareImports,
            modDirName,
          );
        }

        for (const cell of cells) {
          let block = "";
          if (cell.showCode) {
            block += "\n" + fencedCode(cell.source.trimEnd(), "{.fsharp}");
          }
          if (cell.showOutput && includeFile) {
            const attrs = [
              `data-nostoc-app="${appId}"`,
              `data-nostoc-cell="${cell.cellId}"`,
            ];
            if (cell.name) {
              attrs.push(`data-nostoc-name="${escapeHtmlAttribute(cell.name)}"`);
            }
            if (cell.column !== undefined) {
              attrs.push(`data-nostoc-column="${cell.column}"`);
            }
            const island =
              `<nostoc-island ${attrs.join(" ")}>` +
              `<noscript>This Nostoc cell needs JavaScript.</noscript>` +
              `</nostoc-island>`;
            block += fencedCode(island, "{=html}");
          }
          const [start, end] = cellSpan(
            original,
            starts,
            cell.cell.cellStartLine,
            cell.cell.sourceVerbatim.value,
          );
          replacements.push({ start, end, text: block });
        }

        const includes: Record<string, string[]> = {};
        if (includeFile) includes["include-in-header"] = [includeFile];

        return {
          engine: kEngineName,
          markdown: splice(original, replacements),
          supporting: [],
          filters: [],
          includes,
        };
      },

      dependencies: (_options: DependenciesOptions) => {
        return Promise.resolve({ includes: {} });
      },

      postprocess: async (_options: PostProcessOptions) => {
        await Promise.resolve();
      },
    };
  },
};

export default nostocEngineDiscovery;
