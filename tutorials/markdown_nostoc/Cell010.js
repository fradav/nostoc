
import { md, Plot_line_Z4FCACAB, FloatSlider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { period, amplitude } from "./Cell009.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";
import { toStringOrEmpty } from "./fable_modules/fable-library-js.5.28.0/Types.js";

enterCell("nostoc-markdown", "cell-10");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = FloatSlider__get_Value(amplitude), AVal.bind(value_1, (_arg) => {
        const a = _arg;
        const value = FloatSlider__get_Value(period);
        return AVal.bind(value, (_arg_1) => {
            const p = _arg_1;
            const graph = Plot_line_Z4FCACAB(toList(delay(() => map((i) => {
                const x = ((2 * 3.141592653589793) * i) / 255;
                return [x, a * Math.sin(((2 * 3.141592653589793) / p) * x)];
            }, rangeDouble(0, 1, 255)))), undefined, 280, "sine");
            const v = md(((("### A sin curve\n\n" + toText(printf("$$f(x) = %.1f\\sin\\left(\\frac{2\\pi}{%.1f}x\\right)$$"))(a)(p)) + "\n\n") + toStringOrEmpty(graph)) + "\n\nwith $x$ ranging from $0$ to $2\\pi$.");
            return AVal.constant(v);
        });
    }));
});

export function __nostoc_ready() {
}

