
import { emitOutputSafe, enterCell } from "./Prelude.js";
import { skipped } from "./Cell005.js";

enterCell("nostoc-cell_options", "cell-6");

emitOutputSafe(() => ((skipped + 1) | 0));

export function __nostoc_ready() {
}

