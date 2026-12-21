
import { Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { x } from "./Cell001.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-for_jupyter_users", "cell-2");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = Slider__get_Value(x), AVal.bind(value_1, (_arg) => {
        let v;
        const arg = (_arg + 1) | 0;
        v = toText(printf("y = x + 1 = %d"))(arg);
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

