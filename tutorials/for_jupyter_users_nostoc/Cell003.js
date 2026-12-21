
import { emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-for_jupyter_users", "cell-3");

export const slider = UI_slider_Z7EF9E1A8(1, 10, undefined, "$x$");

emitOutputSafe(() => slider);

export function __nostoc_ready() {
}

