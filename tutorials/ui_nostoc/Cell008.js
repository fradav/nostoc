
import { md, Button__get_Value, FloatSlider__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { runButton, amount } from "./Cell007.js";
import { AVal } from "@aardworx/wombat.adaptive";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-ui", "cell-8");

emitOutputSafe(() => {
    let value_1;
    return (value_1 = FloatSlider__get_Value(amount), AVal.bind(value_1, (_arg) => {
        const value = Button__get_Value(runButton);
        return AVal.bind(value, (_arg_1) => {
            const count = _arg_1 | 0;
            const v = md((count === 0) ? "Click the run button!" : toText(printf("Run button was clicked %d time(s)! amount = %.1f"))(count)(_arg));
            return AVal.constant(v);
        });
    }));
});

export function __nostoc_ready() {
}

