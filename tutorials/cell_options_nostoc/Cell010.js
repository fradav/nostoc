
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-cell_options", "cell-10");

emitOutputSafe(() => "Later cells still render.");

export function __nostoc_ready() {
}

