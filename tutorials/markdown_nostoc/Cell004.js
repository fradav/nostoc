
import { md, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-markdown", "cell-4");

emitOutputSafe(() => md("\n\\[\nf : \\mathbf{R} \\to \\mathbf{R}\n\\]\n"));

export function __nostoc_ready() {
}

