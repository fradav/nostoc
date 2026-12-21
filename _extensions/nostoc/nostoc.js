// src/nostoc.ts
var quarto;
var kEngineName = "nostoc";
var kCellLanguage = "nostoc";
var kCompileTimeoutMs = 3e5;
function extDir() {
  return new URL("assets/", import.meta.url);
}
function analyzerDir() {
  return new URL("analyzer/", import.meta.url);
}
function assetPath(name) {
  const override = Deno.env.get("QUARTO_NOSTOC_ASSET_DIR");
  const url = new URL(name, override ? override.endsWith("/") ? override : override + "/" : extDir());
  return decodeURIComponent(url.pathname);
}
function pad(n) {
  return String(n).padStart(3, "0");
}
var kNugetLine = /^[ \t]*#r[ \t]+"nuget:/;
var kNugetRef = /^#r\s+"nuget:\s*([^",\s]+)\s*(?:,\s*([^"]+?))?\s*"\s*$/;
function collectNuGetRefs(code, into) {
  for (const raw of code.split("\n")) {
    const m = kNugetRef.exec(raw.trimStart());
    if (m) into.set(m[1], (m[2] ?? "*").trim());
  }
}
function stripNugetLines(code) {
  return code.split("\n").filter((line) => !kNugetLine.test(line)).join("\n");
}
var kImportSpec = /(?:from|import)\s*\(?\s*["']([^"']+)["']/g;
function barePackageName(spec) {
  if (spec.startsWith(".") || spec.startsWith("/") || /^[a-z]+:/i.test(spec)) {
    return void 0;
  }
  const parts = spec.split("/");
  return spec.startsWith("@") ? parts.slice(0, 2).join("/") : parts[0];
}
async function scanBareImports(dir) {
  const found = /* @__PURE__ */ new Set();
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
function esmUrl(spec) {
  if (spec === "plotly.js/dist/plotly") {
    return "https://esm.sh/plotly.js@2.35.2/dist/plotly?exports=newPlot,react,purge,register,downloadImage,toImage,Plots";
  }
  if (spec === "@aardworx/wombat.adaptive") {
    return "https://esm.sh/@aardworx/wombat.adaptive@0.2.5";
  }
  if (spec.startsWith("@aardworx/wombat.adaptive/")) {
    return "https://esm.sh/@aardworx/wombat.adaptive@0.2.5/" + spec.slice("@aardworx/wombat.adaptive/".length);
  }
  return "https://esm.sh/" + spec;
}
function importMapScript(specifiers) {
  if (specifiers.size === 0) return "";
  const imports = {};
  const packages = /* @__PURE__ */ new Set();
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
  return `<script type="importmap">${JSON.stringify({
    imports
  })}<\/script>
`;
}
function fsprojXml(cellFiles, template, packages) {
  const includes = [
    "Prelude.fs",
    ...cellFiles
  ].map((f) => `    <Compile Include="${f}" />`).join("\n");
  const pkgs = [
    ...packages.entries()
  ].map(([name, version]) => `    <PackageReference Include="${name}" Version="${version}" />`).join("\n");
  return template.replace("{COMPILE_ITEMS}", includes).replace("{PACKAGES}", pkgs);
}
function lineStarts(md) {
  const starts = [
    0
  ];
  for (let i = 0; i < md.length; i++) {
    if (md[i] === "\n") starts.push(i + 1);
  }
  return starts;
}
function cellSpan(md, starts, cellStartLine, verbatim) {
  const start = starts[cellStartLine - 1] ?? 0;
  const vi = md.indexOf(verbatim, start);
  if (vi >= 0) return [
    vi,
    vi + verbatim.length
  ];
  const n = verbatim.split("\n").length;
  return [
    start,
    starts[cellStartLine - 1 + n] ?? md.length
  ];
}
function splice(md, repls) {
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
async function run(cmd, cwd, label) {
  const proc = new Deno.Command(cmd[0], {
    args: cmd.slice(1),
    cwd,
    stdout: "piped",
    stderr: "piped",
    timeout: kCompileTimeoutMs
  });
  const { success, stdout, stderr } = await proc.output();
  if (!success) {
    const detail = new TextDecoder().decode(stderr) || new TextDecoder().decode(stdout);
    throw new Error(`${label} failed:
${cmd.join(" ")}
${detail}`);
  }
}
async function ensureAnalyzer() {
  const dir = decodeURIComponent(analyzerDir().pathname);
  const dll = dir + "bin/Debug/net10.0/NostocAnalyzer.dll";
  let needsBuild = true;
  try {
    const dllInfo = Deno.statSync(dll);
    const sourceInfo = Deno.statSync(dir + "Program.fs");
    const projectInfo = Deno.statSync(dir + "NostocAnalyzer.fsproj");
    needsBuild = sourceInfo.mtime > dllInfo.mtime || projectInfo.mtime > dllInfo.mtime;
  } catch {
    needsBuild = true;
  }
  if (needsBuild) {
    const proc = await new Deno.Command("dotnet", {
      args: [
        "build",
        dir,
        "-v",
        "q",
        "--nologo"
      ],
      stdout: "piped",
      stderr: "piped",
      timeout: kCompileTimeoutMs
    }).output();
    if (!proc.success) {
      const detail = new TextDecoder().decode(proc.stderr) || new TextDecoder().decode(proc.stdout);
      throw new Error(`Nostoc analyzer build failed:
${detail}`);
    }
  }
  return dll;
}
async function analyzeCells(cells) {
  const dll = await ensureAnalyzer();
  const child = new Deno.Command("dotnet", {
    args: [
      dll
    ],
    stdin: "piped",
    stdout: "piped",
    stderr: "piped"
  }).spawn();
  const outputPromise = child.output();
  const writer = child.stdin.getWriter();
  await writer.write(new TextEncoder().encode(JSON.stringify({
    cells
  })));
  await writer.close();
  const output = await outputPromise;
  const stdout = new TextDecoder().decode(output.stdout);
  const stderr = new TextDecoder().decode(output.stderr);
  if (!output.success && !stdout.trim()) {
    throw new Error(`Nostoc analyzer failed:
${stderr || stdout}`);
  }
  try {
    return JSON.parse(stdout);
  } catch {
    throw new Error(`Nostoc analyzer returned invalid JSON:
${stderr || stdout}`);
  }
}
function optionBool(options, key, fallback) {
  if (!options || !(key in options)) return fallback;
  const value = options[key];
  if (typeof value === "boolean") return value;
  if (typeof value === "string") return value.toLowerCase() !== "false";
  return Boolean(value);
}
function optionString(options, key) {
  if (!options || !(key in options)) return void 0;
  const value = options[key];
  if (value === null || value === void 0) return void 0;
  const text = String(value);
  return text === "" ? void 0 : text;
}
function optionInt(options, key) {
  if (!options || !(key in options)) return void 0;
  const value = Number(options[key]);
  return Number.isFinite(value) ? Math.trunc(value) : void 0;
}
function fencedCode(value, language = "") {
  const longestRun = Math.max(0, ...Array.from(value.matchAll(/`+/g), (match) => match[0].length));
  const fence = "`".repeat(Math.max(3, longestRun + 1));
  return `${fence}${language}
${value}
${fence}

`;
}
function escapeHtmlAttribute(value) {
  return value.replace(/&/g, "&amp;").replace(/"/g, "&quot;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
}
function appFsharpSource(appId, modules) {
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
var kBrowserStyle = `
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
async function browserHeader(tempDir, bareImports, modDirName) {
  const scriptSrc = escapeHtmlAttribute(modDirName + "/App.js");
  const header = [
    importMapScript(bareImports),
    kBrowserStyle,
    `<script type="module" data-nostoc-islands src="${scriptSrc}"><\/script>`
  ].join("\n");
  const path = await Deno.makeTempFile({
    dir: tempDir,
    prefix: "nostoc-header-",
    suffix: ".html"
  });
  await Deno.writeTextFile(path, header);
  return path;
}
var nostocEngineDiscovery = {
  init: (quartoAPI) => {
    quarto = quartoAPI;
  },
  name: kEngineName,
  defaultExt: ".qmd",
  defaultYaml: () => [
    "format: html",
    "engine: nostoc"
  ],
  defaultContent: () => [
    "```{" + kCellLanguage + "}",
    'let slider = UI.slider(min = 1, max = 10, label = "Items")',
    "slider",
    "```"
  ],
  validExtensions: () => [
    ".qmd",
    ".md"
  ],
  claimsFile: (_file, _extension) => false,
  claimsLanguage: (language) => {
    return language.toLowerCase() === kCellLanguage;
  },
  canFreeze: false,
  generatesFigures: false,
  launch: (context) => {
    return {
      name: kEngineName,
      canFreeze: false,
      markdownForFile(file) {
        return Promise.resolve(quarto.mappedString.fromFile(file));
      },
      target: (file, _quiet, markdown) => {
        const md = markdown ?? quarto.mappedString.fromFile(file);
        const target = {
          source: file,
          input: file,
          markdown: md,
          metadata: quarto.markdownRegex.extractYaml(md.value)
        };
        return Promise.resolve(target);
      },
      partitionedMarkdown: (file) => {
        return Promise.resolve(quarto.markdownRegex.partition(Deno.readTextFileSync(file)));
      },
      execute: async (options) => {
        const chunks = await quarto.markdownRegex.breakQuartoMd(options.target.markdown);
        const input = options.target.input ?? "";
        const base = (typeof context?.getOutputDirectory === "function" ? context.getOutputDirectory() : void 0) ?? input.slice(0, Math.max(0, input.lastIndexOf("/")));
        const normalizedInput = input.replace(/\\/g, "/");
        const normalizedProject = String(context?.dir ?? "").replace(/\\/g, "/");
        let relativeInput = "";
        if (normalizedProject && normalizedInput.startsWith(normalizedProject + "/")) {
          relativeInput = normalizedInput.slice(normalizedProject.length + 1);
        } else if (!normalizedInput.startsWith("/")) {
          relativeInput = normalizedInput;
        }
        const relativeSlash = relativeInput.lastIndexOf("/");
        const relativeDir = relativeSlash >= 0 ? relativeInput.slice(0, relativeSlash) : "";
        const pageBase = relativeDir ? base + "/" + relativeDir : base;
        const docName = input.slice(input.lastIndexOf("/") + 1).replace(/\.[^.]*$/, "") || "quarto";
        const modDirName = docName + "_nostoc";
        const outDir = pageBase + "/" + modDirName;
        const appId = "nostoc-" + docName.replace(/[^A-Za-z0-9_-]/g, "_");
        const metadata = options.target.metadata ?? {};
        const interactive = quarto.format.isHtmlCompatible(options.format);
        const globalEval = optionBool(metadata, "eval", true);
        const headerSource = typeof metadata.header === "string" ? metadata.header : "";
        const defaultEcho = !interactive || optionBool(metadata, "echo", false) || optionBool(metadata, "editor", false);
        const defaultOutput = optionBool(metadata, "output", true);
        const defaultInclude = optionBool(metadata, "include", true);
        const defaultHideCode = optionBool(metadata, "hide-code", false);
        const defaultHideOutput = optionBool(metadata, "hide-output", false);
        const cells = [];
        const cellPackages = /* @__PURE__ */ new Map();
        let n = 0;
        for (const cell of chunks.cells) {
          const isOurs = typeof cell.cell_type === "object" && cell.cell_type.language?.toLowerCase() === kCellLanguage;
          if (!isOurs) continue;
          const source = cell.source.value;
          collectNuGetRefs(source, cellPackages);
          n++;
          const opts = cell.options ?? {};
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
            column: optionInt(opts, "column")
          });
        }
        const original = options.target.markdown.value;
        const starts = lineStarts(original);
        const replacements = [];
        if (cells.length === 0) {
          return {
            engine: kEngineName,
            markdown: original,
            supporting: [],
            filters: [],
            includes: {}
          };
        }
        const setupCells = [];
        if (globalEval && headerSource.trim() !== "") {
          collectNuGetRefs(headerSource, cellPackages);
          setupCells.push({
            module: "Setup",
            cellId: "setup",
            source: headerSource
          });
        }
        const compilable = globalEval && interactive ? cells.filter((cell) => !cell.unparsable) : [];
        const needsRuntime = compilable.length > 0 && cells.some((cell) => cell.showOutput);
        let includeFile;
        if (needsRuntime) {
          const analyzed = await analyzeCells([
            ...setupCells.map((cell) => ({
              index: -1,
              appId,
              cellId: cell.cellId,
              module: cell.module,
              source: stripNugetLines(cell.source),
              enabled: true
            })),
            ...compilable.map((cell) => ({
              index: cell.index,
              appId,
              cellId: cell.cellId,
              module: cell.module,
              source: stripNugetLines(cell.source),
              enabled: cell.enabled
            }))
          ]);
          if (!analyzed.ok) {
            throw new Error("Nostoc: " + analyzed.error);
          }
          const generatedByModule = new Map(analyzed.cells.map((cell) => [
            cell.module,
            cell.code
          ]));
          const moduleNames = [
            ...setupCells.map((cell) => cell.module),
            ...compilable.map((cell) => cell.module)
          ];
          const scratch = options.tempDir + "/nostoc";
          const projDir = scratch + "/proj";
          await Deno.mkdir(projDir, {
            recursive: true
          });
          await Deno.mkdir(scratch + "/.config", {
            recursive: true
          });
          await Deno.copyFile(assetPath("dotnet-tools.json"), scratch + "/.config/dotnet-tools.json");
          await Deno.copyFile(assetPath("Prelude.fs"), projDir + "/Prelude.fs");
          for (const moduleName of moduleNames) {
            await Deno.writeTextFile(projDir + "/" + moduleName + ".fs", generatedByModule.get(moduleName) ?? "");
          }
          await Deno.writeTextFile(projDir + "/App.fs", appFsharpSource(appId, moduleNames));
          const template = await Deno.readTextFile(assetPath("QuartoCells.fsproj"));
          await Deno.writeTextFile(projDir + "/QuartoCells.fsproj", fsprojXml([
            ...moduleNames.map((name) => name + ".fs"),
            "App.fs"
          ], template, cellPackages));
          await Deno.remove(outDir, {
            recursive: true
          }).catch(() => {
          });
          await run([
            "dotnet",
            "tool",
            "restore"
          ], scratch, "dotnet tool restore");
          await run([
            "dotnet",
            "fable",
            "proj",
            "-o",
            outDir
          ], scratch, "dotnet fable");
          const bareImports = await scanBareImports(outDir);
          includeFile = await browserHeader(options.tempDir, bareImports, modDirName);
        }
        for (const cell of cells) {
          let block = "";
          if (cell.showCode) {
            block += "\n" + fencedCode(cell.source.trimEnd(), "{.fsharp}");
          }
          if (cell.showOutput && includeFile) {
            const attrs = [
              `data-nostoc-app="${appId}"`,
              `data-nostoc-cell="${cell.cellId}"`
            ];
            if (cell.name) {
              attrs.push(`data-nostoc-name="${escapeHtmlAttribute(cell.name)}"`);
            }
            if (cell.column !== void 0) {
              attrs.push(`data-nostoc-column="${cell.column}"`);
            }
            const island = `<nostoc-island ${attrs.join(" ")}><noscript>This Nostoc cell needs JavaScript.</noscript></nostoc-island>`;
            block += fencedCode(island, "{=html}");
          }
          const [start, end] = cellSpan(original, starts, cell.cell.cellStartLine, cell.cell.sourceVerbatim.value);
          replacements.push({
            start,
            end,
            text: block
          });
        }
        const includes = {};
        if (includeFile) includes["include-in-header"] = [
          includeFile
        ];
        return {
          engine: kEngineName,
          markdown: splice(original, replacements),
          supporting: [],
          filters: [],
          includes
        };
      },
      dependencies: (_options) => {
        return Promise.resolve({
          includes: {}
        });
      },
      postprocess: async (_options) => {
        await Promise.resolve();
      }
    };
  }
};
var nostoc_default = nostocEngineDiscovery;
export {
  nostoc_default as default
};
