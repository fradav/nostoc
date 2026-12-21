
import { FloatSlider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { amplitude } from "./Cell001.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-dataflow", "cell-2");

emitOutputSafe(() => {
    let a_1;
    return (a_1 = FloatSlider__get_Value(amplitude), AVal.map(a_1, (a) => toText(printf("amplitude = %.1f"))(a)));
});

export function __nostoc_ready() {
}

