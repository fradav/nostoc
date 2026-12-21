
import { md, DateInput__get_Value, Radio__get_Value, Dropdown__get_Value, Switch__get_Value, Checkbox__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { date, radio, dropdown, switch$, checkbox } from "./Cell005.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-ui", "cell-6");

emitOutputSafe(() => {
    let value_4;
    return (value_4 = Checkbox__get_Value(checkbox), AVal.bind(value_4, (_arg) => {
        const value_3 = Switch__get_Value(switch$);
        return AVal.bind(value_3, (_arg_1) => {
            const value_2 = Dropdown__get_Value(dropdown);
            return AVal.bind(value_2, (_arg_2) => {
                const value_1 = Radio__get_Value(radio);
                return AVal.bind(value_1, (_arg_3) => {
                    const value = DateInput__get_Value(date);
                    return AVal.bind(value, (_arg_4) => {
                        const v = md(`checkbox = **${_arg}**, switch = **${_arg_1}**, dropdown = **${_arg_2}**, radio = **${_arg_3}**, date = **${_arg_4}**`);
                        return AVal.constant(v);
                    });
                });
            });
        });
    }));
});

export function __nostoc_ready() {
}

