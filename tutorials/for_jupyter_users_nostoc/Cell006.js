
import { md, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { z } from "./Cell005.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-for_jupyter_users", "cell-6");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = Slider__get_Value(z), AVal.bind(value_1, (_arg) => {
        const value = _arg | 0;
        const v = md(`z squared is **${Math.imul(value, value)}**`);
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

