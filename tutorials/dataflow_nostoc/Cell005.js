
import { emitOutputSafe, enterCell } from "./Prelude.js";
import { doubled } from "./Cell004.js";

enterCell("nostoc-dataflow", "cell-5");

emitOutputSafe(() => doubled);

export function __nostoc_ready() {
}

