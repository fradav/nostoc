
import { Layout_hstack_Z2A65D638, emitOutputSafe, UI_floatSlider_231EA878, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-dataflow", "cell-1");

export const period = UI_floatSlider_231EA878(0.5, 4, 0.1, "period", 2);

export const amplitude = UI_floatSlider_231EA878(0, 2, 0.1, "amplitude", 1);

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([period, amplitude])));

export function __nostoc_ready() {
}

