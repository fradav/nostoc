
import { emitOutputSafe, UI_dropdown_16FFC71A, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-intro", "cell-9");

export const icon = UI_dropdown_16FFC71A(ofArray(["🍃", "🌊", "✨"]), "🍃");

emitOutputSafe(() => icon);

export function __nostoc_ready() {
}

