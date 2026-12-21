
import { Layout_hstack_Z2A65D638, Layout_vstack_1CEB4B61, emitOutputSafe, UI_date_40457300, UI_radio_16FFC71A, UI_dropdown_16FFC71A, UI_switch_42763B31, UI_checkbox_42763B31, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-ui", "cell-5");

export const checkbox = UI_checkbox_42763B31("checkbox");

export const switch$ = UI_switch_42763B31("switch");

export const dropdown = UI_dropdown_16FFC71A(ofArray(["a", "b", "c"]), undefined, "dropdown");

export const radio = UI_radio_16FFC71A(ofArray(["x", "y", "z"]), undefined, "radio");

export const date = UI_date_40457300("date", "2026-01-01");

emitOutputSafe(() => Layout_vstack_1CEB4B61(ofArray([Layout_hstack_Z2A65D638(ofArray([checkbox, switch$])), Layout_hstack_Z2A65D638(ofArray([dropdown, radio, date]))])));

export function __nostoc_ready() {
}

