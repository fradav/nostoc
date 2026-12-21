
import { md, TextInput__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { text } from "./Cell002.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-fileformat", "cell-3");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = TextInput__get_Value(text), AVal.bind(value_1, (_arg) => {
        const v = md(("You typed: `" + _arg) + "`");
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

