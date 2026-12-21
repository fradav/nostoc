
import { md, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { leaves } from "./Cell009.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { replicate } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-ui", "cell-10");

emitOutputSafe(() => {
    let value;
    return (value = Slider__get_Value(leaves), AVal.bind(value, (_arg) => {
        const v = md("Your leaves: " + replicate(_arg, "🍃"));
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

