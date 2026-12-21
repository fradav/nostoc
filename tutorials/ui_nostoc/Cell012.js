
import { md, Dropdown__get_Value, Checkbox__get_Value, TextInput__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { mood, excited, name } from "./Cell011.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-ui", "cell-12");

emitOutputSafe(() => {
    let value_2;
    return (value_2 = TextInput__get_Value(name), AVal.bind(value_2, (_arg) => {
        const value_1 = Checkbox__get_Value(excited);
        return AVal.bind(value_1, (_arg_1) => {
            const value = Dropdown__get_Value(mood);
            return AVal.bind(value, (_arg_2) => {
                const v = md(`**${_arg}** feels *${_arg_2}*${_arg_1 ? "!!!" : "."}`);
                return AVal.constant(v);
            });
        });
    }));
});

export function __nostoc_ready() {
}

