
import { Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { slider } from "./Cell003.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-for_jupyter_users", "cell-4");

emitOutputSafe(() => {
    let a;
    return (a = Slider__get_Value(slider), AVal.map(a, (n) => toText(printf("slider value = %d"))(n)));
});

export function __nostoc_ready() {
}

