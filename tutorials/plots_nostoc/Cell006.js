
import { md, emitOutputSafe, Plot_line_Z4FCACAB, enterCell } from "./Prelude.js";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";

enterCell("nostoc-plots", "cell-6");

export const wave = Plot_line_Z4FCACAB(toList(delay(() => map((i) => {
    const x = i / 10;
    return [x, Math.sin(x)];
}, rangeDouble(0, 1, 80)))), undefined, 240, "sin(x)");

emitOutputSafe(() => md(`
### A sine wave

${wave}

The plot is an \`Html\` fragment interpolated into Markdown.
`));

export function __nostoc_ready() {
}

