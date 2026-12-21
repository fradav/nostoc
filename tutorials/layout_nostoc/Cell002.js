
import { UI_number_231EA878, UI_text_250E0578, Layout_vstack_1CEB4B61, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-2");

emitOutputSafe(() => Layout_vstack_1CEB4B61(ofArray([UI_text_250E0578("world"), UI_number_231EA878(1, 10, undefined, "number")])));

export function __nostoc_ready() {
}

