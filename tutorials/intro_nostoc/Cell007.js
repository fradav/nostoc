
import { md, Checkbox__get_Value, emitOutputSafe, enterCell } from "./Prelude.js";
import { changed } from "./Cell006.js";
import { AVal } from "@aardworx/wombat.adaptive";

enterCell("nostoc-intro", "cell-7");

emitOutputSafe(() => {
    let value;
    return (value = Checkbox__get_Value(changed), AVal.bind(value, (_arg) => {
        const v = md(_arg ? "**✨ Nice!** `changed` is now `true`. This cell reacted to the checkbox." : "**🌊 See it in action.** Check `changed` above; this cell updates automatically.");
        return AVal.constant(v);
    }));
});

export function __nostoc_ready() {
}

