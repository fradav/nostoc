
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-fileformat", "cell-4");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Cells are F# modules", md("Each cell becomes a module named `Cell001`, `Cell002`, and so on. The module opens the earlier cell modules, so their top-level bindings are in scope.")], ["Cells are compiled in source order", md("A binding must be defined in an earlier cell before a later cell can reference it.")], ["Global names are unique", md("The analyzer rejects a page where two cells define the same top-level name. Names starting with `_` are private and may be reused.")], ["Declarations run at module load", md("Top-level `let` bindings and functions are compiled once when the app loads. Widgets are created at that time; adaptive outputs re-render when their `aval`s change.")], ["Text is preserved", md("Echoed code is the authored source, formatted as a fenced F# block.")], ["Setup cell", md("Front matter `header: |` adds a hidden `Setup` module before the authored cells; it is useful for shared imports and helpers.")]])));

export function __nostoc_ready() {
}

