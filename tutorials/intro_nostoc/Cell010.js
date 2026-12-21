
import { emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-intro", "cell-10");

export const repetitions = UI_slider_Z7EF9E1A8(1, 16, undefined, "repetitions");

emitOutputSafe(() => repetitions);

export function __nostoc_ready() {
}

