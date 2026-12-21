
import { md, Html__Callout_6DFDD678, Dropdown__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { calloutKind } from "./Cell013.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-layout", "cell-14");

emitOutputSafe(() => {
    let value;
    return (value = Dropdown__get_Value(calloutKind), AVal.bind(value, (_arg) => {
        const k = _arg;
        const v = Html__Callout_6DFDD678(md("**This is a callout!**\n\nYou can turn any Markdown or HTML into an emphasized callout. This one is: " + k), k);
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

