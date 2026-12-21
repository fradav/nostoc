
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-intro", "cell-4");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Tip: cells compile to F# modules", md("Every `{nostoc}` cell becomes an F# module compiled by Fable to browser ESM. Declarations from earlier cells are in scope in later cells.")], ["Tip: adaptive values", md("A widget\'s `Value` is an `aval<\'T>`. An `adaptive { ... }` computation subscribes to it, and the island re-renders when the value changes.")]])));

export function __nostoc_ready() {
}

