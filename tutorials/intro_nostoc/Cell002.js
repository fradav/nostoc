
import { emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-intro", "cell-2");

export const slider = UI_slider_Z7EF9E1A8(1, 22, undefined, "leaves");

emitOutputSafe(() => slider);

export function __nostoc_ready() {
}

