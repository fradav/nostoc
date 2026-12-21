
import { Plot_bars_Z6E58F048, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-plots", "cell-5");

emitOutputSafe(() => Plot_bars_Z6E58F048(ofArray(["a", "b", "c", "d"]), ofArray([3, 7, 4, 5]), undefined, undefined, "bars"));

export function __nostoc_ready() {
}

