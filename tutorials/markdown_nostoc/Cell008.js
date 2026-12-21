
import { md, emitOutputSafe, Plot_line_Z4FCACAB, enterCell } from "./Prelude.js";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";

enterCell("nostoc-markdown", "cell-8");

export const curve = Plot_line_Z4FCACAB(toList(delay(() => map((i) => {
    const x = i / 5;
    return [x, Math.sin(x)];
}, rangeDouble(0, 1, 40)))), undefined, 240, "sin(x)");

emitOutputSafe(() => md(`
### Plots

A plot embedded in Markdown:

${curve}
`));

export function __nostoc_ready() {
}

