
import { emitOutputSafe, Slider__get_Value, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-dataflow", "cell-4");

export const baseValue = UI_slider_Z7EF9E1A8(0, 20, undefined, "base");

export const doubled = (() => {
    const a = Slider__get_Value(baseValue);
    return AVal.map(a, (n) => Math.imul(n, 2));
})();

emitOutputSafe(() => baseValue);

export function __nostoc_ready() {
}

