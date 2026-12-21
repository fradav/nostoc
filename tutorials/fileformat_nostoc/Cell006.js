
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-fileformat", "cell-6");

export function _helper(x) {
    return Math.imul(x, 2);
}

emitOutputSafe(() => _helper(21));

export function __nostoc_ready() {
}

