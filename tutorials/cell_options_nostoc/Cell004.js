
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-cell_options", "cell-4");

emitOutputSafe(() => "Output hidden with hide-output.");

export function __nostoc_ready() {
}

