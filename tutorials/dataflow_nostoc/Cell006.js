
import { md, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { baseValue } from "./Cell004.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-dataflow", "cell-6");

emitOutputSafe(() => {
    let value;
    return (value = Slider__get_Value(baseValue), AVal.bind(value, (_arg) => {
        const n = _arg | 0;
        const v = md(`The base value is **${n}** and its double is **${Math.imul(n, 2)}**.`);
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

