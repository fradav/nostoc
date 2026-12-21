
import { emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-plots", "cell-2");

export const exponent = UI_slider_Z7EF9E1A8(1, 5, undefined, "exponent", 2);

emitOutputSafe(() => exponent);

export function __nostoc_ready() {
}

