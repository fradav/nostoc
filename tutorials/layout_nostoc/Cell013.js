
import { emitOutputSafe, UI_dropdown_16FFC71A, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-13");

export const calloutKind = UI_dropdown_16FFC71A(ofArray(["neutral", "warn", "success", "info", "danger"]), "info", "kind");

emitOutputSafe(() => calloutKind);

export function __nostoc_ready() {
}

