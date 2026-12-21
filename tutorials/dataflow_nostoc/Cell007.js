
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-dataflow", "cell-7");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Tip: inspecting values", md("Return an `aval` directly from a cell (like `doubled` above) to display its current value reactively.")], ["Tip: combining values", md("Use `adaptive { let! a = ...; let! b = ...; return ... }` to combine several adaptive values in one output.")], ["Tip: adaptive inside functions", md("Write helper functions that take `aval`s and return an `aval`; the graph is created when the function runs.")]])));

export function __nostoc_ready() {
}

