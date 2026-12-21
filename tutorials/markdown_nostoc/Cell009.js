
import { Layout_hstack_Z2A65D638, emitOutputSafe, UI_floatSlider_231EA878, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-markdown", "cell-9");

export const amplitude = UI_floatSlider_231EA878(0.5, 2, 0.1, "amplitude", 1);

export const period = UI_floatSlider_231EA878(1, 12, 0.5, "period", 6);

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([amplitude, period])));

export function __nostoc_ready() {
}

