
import { html, Layout_hstack_Z2A65D638, Slider__get_Value, Checkbox__get_Value, Number__get_Value, Dropdown__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { wrap, gap, align, justify } from "./Cell004.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { size } from "./Cell005.js";
import { map, delay, toList } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";
import { rangeDouble } from "./fable_modules/fable-library-js.5.28.0/Range.js";

enterCell("nostoc-layout", "cell-6");

emitOutputSafe(() => {
    let value_4;
    return (value_4 = Dropdown__get_Value(justify), AVal.bind(value_4, (_arg) => {
        const value_3 = Dropdown__get_Value(align);
        return AVal.bind(value_3, (_arg_1) => {
            const value_2 = Number__get_Value(gap);
            return AVal.bind(value_2, (_arg_2) => {
                const value_1 = Checkbox__get_Value(wrap);
                return AVal.bind(value_1, (_arg_3) => {
                    const value = Slider__get_Value(size);
                    return AVal.bind(value, (_arg_4) => {
                        const s = _arg_4 | 0;
                        const v = Layout_hstack_Z2A65D638(toList(delay(() => map((i) => {
                            let arg, arg_1;
                            return html((arg = ((s + Math.imul(i, 10)) | 0), (arg_1 = ((s + Math.imul(i, 10)) | 0), toText(printf("<div style=\'min-width:%dpx;min-height:%dpx;background:#f59e0b;color:#111;display:flex;align-items:center;justify-content:center;border-radius:4px\'>%d</div>"))(arg)(arg_1)(i))));
                        }, rangeDouble(1, 1, 4)))), _arg, _arg_1, _arg_2, _arg_3);
                        return AVal.constant(v);
                    });
                });
            });
        });
    }));
});

export function __nostoc_ready() {
}

