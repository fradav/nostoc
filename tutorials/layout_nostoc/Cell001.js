
import { UI_slider_Z7EF9E1A8, UI_text_250E0578, Layout_hstack_Z2A65D638, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-1");

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([UI_text_250E0578("hello"), UI_slider_Z7EF9E1A8(1, 10, undefined, "slider")]), "start"));

export function __nostoc_ready() {
}

