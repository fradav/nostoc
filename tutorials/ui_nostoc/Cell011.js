
import { md, Layout_hstack_Z2A65D638, Layout_vstack_1CEB4B61, emitOutputSafe, UI_dropdown_16FFC71A, UI_checkbox_42763B31, UI_text_250E0578, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-ui", "cell-11");

export const name = UI_text_250E0578("Name", "Ada");

export const excited = UI_checkbox_42763B31("Excited");

export const mood = UI_dropdown_16FFC71A(ofArray(["calm", "curious", "sleepy"]), undefined, "Mood");

emitOutputSafe(() => Layout_vstack_1CEB4B61(ofArray([Layout_hstack_Z2A65D638(ofArray([name, excited, mood])), md("Change any control; the message below updates.")])));

export function __nostoc_ready() {
}

