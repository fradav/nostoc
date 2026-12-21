
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-intro", "cell-8");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Tip: execution order", md("Nostoc compiles cells in source order: a binding must be defined in an earlier cell before a later cell can use it.")], ["Tip: unique names", md("Top-level names must be unique across cells. Names starting with `_` are treated as cell-private and may be reused.")], ["Tip: encapsulation", md("Put helpers in functions, records, or modules to keep the number of top-level names small.")]])));

export function __nostoc_ready() {
}

