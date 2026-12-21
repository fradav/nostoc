
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-cell_options", "cell-1");

export const hidden = 42;

emitOutputSafe(() => hidden);

export function __nostoc_ready() {
}

