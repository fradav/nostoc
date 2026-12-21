
import { emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-layout", "cell-5");

export const size = UI_slider_Z7EF9E1A8(60, 200, undefined, "box size", 80);

emitOutputSafe(() => size);

export function __nostoc_ready() {
}

