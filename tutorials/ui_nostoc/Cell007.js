
import { Layout_hstack_Z2A65D638, emitOutputSafe, UI_button_5CABCA47, UI_floatSlider_231EA878, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-ui", "cell-7");

export const amount = UI_floatSlider_231EA878(0, 2, 0.1, "amount", 1);

export const runButton = UI_button_5CABCA47("click me");

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([amount, runButton])));

export function __nostoc_ready() {
}

