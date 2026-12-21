
import { Plot_line_Z4FCACAB, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { exponent } from "./Cell002.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-plots", "cell-3");

emitOutputSafe(() => {
    let value;
    return (value = Slider__get_Value(exponent), AVal.bind(value, (_arg) => {
        const e = _arg | 0;
        const v = Plot_line_Z4FCACAB(toList(delay(() => map((i) => {
            const x = -4 + ((8 * i) / 100);
            return [x, Math.pow(x, e)];
        }, rangeDouble(0, 1, 100)))), undefined, undefined, toText(printf("y = x^%d"))(e));
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

