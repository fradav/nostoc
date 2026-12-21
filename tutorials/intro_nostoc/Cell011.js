
import { md, Slider__get_Value, Dropdown__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { icon } from "./Cell009.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { repetitions } from "./Cell010.js";
import { replicate } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-intro", "cell-11");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = Dropdown__get_Value(icon), AVal.bind(value_1, (_arg) => {
        const value = Slider__get_Value(repetitions);
        return AVal.bind(value, (_arg_1) => {
            const v = md("# " + replicate(_arg_1, _arg));
            return AVal.constant(v);
        });
    }));
});

export function __nostoc_ready() {
}

