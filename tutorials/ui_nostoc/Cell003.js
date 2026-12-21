
import { Layout_vstack_1CEB4B61, emitOutputSafe, UI_textArea_250E0578, UI_text_250E0578, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-ui", "cell-3");

export const text = UI_text_250E0578("text", undefined, "type some text ...");

export const textArea = UI_textArea_250E0578("text area", undefined, "type some text ...");

emitOutputSafe(() => Layout_vstack_1CEB4B61(ofArray([text, textArea])));

export function __nostoc_ready() {
}

