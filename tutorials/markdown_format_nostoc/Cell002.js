
import { md, Slider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { slider } from "./Cell001.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-markdown_format", "cell-2");

emitOutputSafe(() => {
    let value;
    return (value = Slider__get_Value(slider), AVal.bind(value, (_arg) => {
        const v = md(`The slider is set to **${_arg}**.`);
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

