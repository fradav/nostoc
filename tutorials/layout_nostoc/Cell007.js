
import { html, Layout_vstack_1CEB4B61, Slider__get_Value, Number__get_Value, Dropdown__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { gap, align } from "./Cell004.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { size } from "./Cell005.js";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";

enterCell("nostoc-layout", "cell-7");

emitOutputSafe(() => {
    let value_2;
    return (value_2 = Dropdown__get_Value(align), AVal.bind(value_2, (_arg) => {
        const value_1 = Number__get_Value(gap);
        return AVal.bind(value_1, (_arg_1) => {
            const value = Slider__get_Value(size);
            return AVal.bind(value, (_arg_2) => {
                const s = _arg_2 | 0;
                const v = Layout_vstack_1CEB4B61(toList(delay(() => map((i) => {
                    let arg, arg_1;
                    return html((arg = ((s + Math.imul(i, 10)) | 0), (arg_1 = ((s + Math.imul(i, 10)) | 0), toText(printf("<div style=\'min-width:%dpx;min-height:%dpx;background:#60a5fa;border-radius:4px\'></div>"))(arg)(arg_1))));
                }, rangeDouble(1, 1, 4)))), undefined, _arg, _arg_1);
                return AVal.constant(v);
            });
        });
    }));
});

export function __nostoc_ready() {
}

