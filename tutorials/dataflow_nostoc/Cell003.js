
import { Plot_line_Z4FCACAB, FloatSlider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { period, amplitude } from "./Cell001.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";

enterCell("nostoc-dataflow", "cell-3");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = FloatSlider__get_Value(amplitude), AVal.bind(value_1, (_arg) => {
        const value = FloatSlider__get_Value(period);
        return AVal.bind(value, (_arg_1) => {
            const v = Plot_line_Z4FCACAB(toList(delay(() => map((i) => {
                const x = ((2 * 3.141592653589793) * i) / 255;
                return [x, _arg * Math.sin(((2 * 3.141592653589793) / _arg_1) * x)];
            }, rangeDouble(0, 1, 255)))), undefined, undefined, "sine");
            return AVal.constant(v);
        });
    }));
});

export function __nostoc_ready() {
}

