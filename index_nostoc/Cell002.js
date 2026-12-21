
import { md, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { slider } from "./Cell001.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { replicate, concat } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-index", "cell-2");

emitOutputSafe(() => {
    let value;
    return (value = Slider__get_Value(slider), AVal.bind(value, (_arg) => {
        const v = md(concat("## Hello from Nostoc", replicate(_arg, "!")));
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

