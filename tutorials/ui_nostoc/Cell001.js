
import { Layout_hstack_Z2A65D638, emitOutputSafe, UI_number_231EA878, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-ui", "cell-1");

export const slider = UI_slider_Z7EF9E1A8(1, 10, undefined, "slider");

export const number = UI_number_231EA878(1, 10, 0.5, "number", 5);

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([slider, number])));

export function __nostoc_ready() {
}

