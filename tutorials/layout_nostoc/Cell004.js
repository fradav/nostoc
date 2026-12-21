
import { Layout_hstack_Z2A65D638, emitOutputSafe, UI_checkbox_42763B31, UI_number_231EA878, UI_dropdown_16FFC71A, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-4");

export const justify = UI_dropdown_16FFC71A(ofArray(["start", "center", "end", "space-between", "space-around"]), "space-between", "justify");

export const align = UI_dropdown_16FFC71A(ofArray(["start", "center", "end", "stretch"]), "center", "align");

export const gap = UI_number_231EA878(0, 2, 0.25, "gap", 0.5);

export const wrap = UI_checkbox_42763B31("wrap");

emitOutputSafe(() => Layout_hstack_Z2A65D638(ofArray([justify, align, gap, wrap])));

export function __nostoc_ready() {
}

