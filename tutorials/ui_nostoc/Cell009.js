
import { md, emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-ui", "cell-9");

export const leaves = UI_slider_Z7EF9E1A8(1, 16, undefined, "🍃: ");

emitOutputSafe(() => md(`Interpolated slider: ${leaves}`));

export function __nostoc_ready() {
}

