
import { md, TextArea__get_Value, TextInput__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { textArea, text } from "./Cell003.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-ui", "cell-4");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = TextInput__get_Value(text), AVal.bind(value_1, (_arg) => {
        const value = TextArea__get_Value(textArea);
        return AVal.bind(value, (_arg_1) => {
            const v = md(`text = \`${_arg}\`, text area = \`${_arg_1}\``);
            return AVal.constant(v);
        });
    }));
});

export function __nostoc_ready() {
}

