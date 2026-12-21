
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-fileformat", "cell-5");

export function _helper(x) {
    return (x + 1) | 0;
}

emitOutputSafe(() => _helper(41));

export function __nostoc_ready() {
}

