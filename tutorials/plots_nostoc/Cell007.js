
import { Plot_scatter_Z4FCACAB, Plot_line_Z4FCACAB, Layout_hstack_Z2A65D638, emitOutputSafe, enterCell } from "./Prelude.js";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-plots", "cell-7");

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([Plot_line_Z4FCACAB(toList(delay(() => map((i) => {
    const x = i / 5;
    return [x, Math.sin(x)];
}, rangeDouble(0, 1, 30)))), 360, 220, "sin"), Plot_scatter_Z4FCACAB(toList(delay(() => map((i_1) => {
    const x_1 = i_1 / 3;
    return [x_1, Math.cos(x_1)];
}, rangeDouble(0, 1, 20)))), 360, 220, "cos")])));

export function __nostoc_ready() {
}

