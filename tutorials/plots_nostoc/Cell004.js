
import { Plot_scatter_Z4FCACAB, emitOutputSafe, enterCell } from "./Prelude.js";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";

enterCell("nostoc-plots", "cell-4");

emitOutputSafe(() => Plot_scatter_Z4FCACAB(toList(delay(() => map((i) => {
    const x = i / 3;
    return [x, Math.sin(x)];
}, rangeDouble(0, 1, 30)))), undefined, undefined, "scatter"));

export function __nostoc_ready() {
}

