# Nostoc

**Nostoc** is the F#/Fable twin of [marimo](https://marimo.io/) /
[quarto-marimo](https://github.com/marimo-team/quarto-marimo): reactive F#
cells inside Quarto documents, compiled to browser ES modules and hydrated as
`<nostoc-island>` custom elements.

- **F# cells**: write ordinary F# in `{nostoc}` fenced blocks. An F#
  analyzer (FSharp.Compiler.Service) splits each cell into an F# module and
  `dotnet fable` compiles the page to browser ESM.
- **Reactive**: widgets expose `Value : aval<'T>` from
  FSharp.Data.Adaptive. Use `adaptive { ... }`, `AVal.map`, `AVal.bind`; the
  runtime re-renders affected islands when a value changes.
- **No handwritten browser JS**: all runtime code (widgets, markdown, layout,
  plots, islands) lives in `_extensions/nostoc/assets/Prelude.fs` and is
  compiled by Fable. The only TypeScript is the Quarto engine adapter
  (`src/nostoc.ts`).

## Quick start

Requirements: Quarto ≥ 1.11 and a .NET SDK (`dotnet`).

```bash
# install the extension into another Quarto project
quarto add fradav/nostoc-quarto

# render the demo page
quarto render example.qmd

# render the tutorial website (docs/_site)
cd docs && quarto render
```

The docs project uses the symlink `docs/_extensions -> ../_extensions` so
Quarto discovers the extension inside the docs project.

The F# analyzer is built automatically on first render (or when its sources
are newer than the dll). The first render also restores the pinned `fable`
CLI and NuGet packages.

## Layout

```text
src/nostoc.ts                  Quarto engine (bundled to _extensions/nostoc/nostoc.js)
_extensions/nostoc/
  _extension.yml               extension metadata
  nostoc.js                    bundled engine (built via quarto call build-ts-extension)
  analyzer/Program.fs          F# cell analyzer (FSharp.Compiler.Service)
  assets/Prelude.fs            Nostoc prelude + browser runtime (Fable)
  assets/QuartoCells.fsproj    Fable project template
  assets/dotnet-tools.json     pinned fable CLI
example.qmd                    demo page
docs/                          tutorial website (Quarto website project)
```

## Writing cells

````markdown
```{nostoc}
let slider = UI.slider(min = 1, max = 10, label = "Items")
slider
```

```{nostoc}
adaptive {
    let! n = slider.Value
    let bangs = String.replicate n "!"
    return md $"## Hello{bangs}"
}
```
````

The trailing expression of a cell is its output. Use `display value` for
additional outputs. Definitions from earlier cells are visible in later
cells; top-level names must be unique across the page (`_`-prefixed names are
cell-private).

### Cell options

Written as `#|` lines at the top of a cell:

| Option | Effect |
|---|---|
| `echo: true` | show the cell source |
| `hide-code: true` | hide the source even when `echo` is true |
| `editor: true` | synonym for showing the source |
| `output: false` / `hide-output: true` | hide the island output |
| `include: false` | hide source and output |
| `eval: false` / `disabled: true` | skip output; declarations stay available |
| `unparsable: true` | show source as-is; exclude from compilation |
| `name: ...` | `data-nostoc-name` attribute on the island |
| `column: N` | `data-nostoc-column` attribute on the island |

Document front matter supports `eval: false`, defaults (`echo`, `output`,
`include`, `hide-code`, `hide-output`), and `header: |` for a hidden setup
cell.

### Prelude API

- **Widgets** (`UI.*`): `slider`, `floatSlider`, `number`, `text`, `textArea`,
  `checkbox`, `switch`, `dropdown`, `radio`, `date`, `button`. Each exposes
  `Value : aval<'T>`.
- **Layout** (`Layout.*` / top-level): `hstack`, `vstack`, `accordion`,
  `tabs`, `callout`, `tree`; `Html` fragments have `.Center()`, `.Right()`,
  `.Left()`, `.Callout(kind = ...)`.
- **Plots** (`Plot.*`): `line`, `scatter`, `bars` — SVG `Html` fragments with
  optional `width`, `height`, `title`.
- **Markdown / output**: `md`, `html`, `display`, `Nostoc.emitOutput`.
  Interpolating `Html` or widgets into `md` strings embeds them. Inline
  `$...$` and display `$$...$$` math are converted for MathJax.
- **Dependencies**: `#r "nuget: Package, Version"` in a cell adds a
  `<PackageReference>` to the generated Fable project. Bare npm imports in
  compiled JS are mapped through esm.sh in the page's import map.

### Errors

An exception in a cell's output expression is shown inside that cell's
island (`Nostoc.emitOutputSafe`); other cells keep working. An exception in a
top-level binding initializer still breaks the app module, so keep risky
work in output expressions or in functions.

## Limitations

- F# only (no SQL cells or Markdown cells).
- Cells compile in source order (no topological reordering).
- Cells run in the browser; non-HTML formats echo the cell source instead of
  evaluating it.
- Python-specific marimo features (anywidget, `batch`/`form`, file upload)
  are out of scope.

## Development

```bash
# rebuild the engine bundle after editing src/nostoc.ts
quarto call build-ts-extension src/nostoc.ts

# rebuild the analyzer
dotnet build _extensions/nostoc/analyzer/NostocAnalyzer.fsproj

# render demo / docs
quarto render example.qmd
cd docs && quarto render
```
