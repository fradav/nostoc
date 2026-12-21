
import { md, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-markdown", "cell-3");

emitOutputSafe(() => md("$f : \\mathbf{R} \\to \\mathbf{R}$"));

export function __nostoc_ready() {
}

