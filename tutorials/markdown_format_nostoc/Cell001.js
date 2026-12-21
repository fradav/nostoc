
import { emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-markdown_format", "cell-1");

export const slider = UI_slider_Z7EF9E1A8(1, 10, undefined, "Items");

emitOutputSafe(() => slider);

export function __nostoc_ready() {
}

