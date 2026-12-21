
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-cell_options", "cell-3");

emitOutputSafe(() => "This cell echoes its code but hides its output.");

export function __nostoc_ready() {
}

