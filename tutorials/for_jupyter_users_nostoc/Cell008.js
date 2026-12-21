
import { emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-for_jupyter_users", "cell-8");

export const _helper = 10;

emitOutputSafe(() => ((_helper + 1) | 0));

export function __nostoc_ready() {
}

