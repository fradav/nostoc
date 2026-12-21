
import { md, Number__get_Value, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { number, slider } from "./Cell001.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { float64ToString } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-ui", "cell-2");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = Slider__get_Value(slider), AVal.bind(value_1, (_arg) => {
        const value = Number__get_Value(number);
        return AVal.bind(value, (_arg_1) => {
            const v = md(`slider = **${_arg}**, number = **${float64ToString(_arg_1)}**`);
            return AVal.constant(v);
        });
    }));
});

export function __nostoc_ready() {
}

