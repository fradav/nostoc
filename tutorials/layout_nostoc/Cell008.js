
import { md, Html__Center, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-layout", "cell-8");

emitOutputSafe(() => Html__Center(md("This markdown is centered.")));

export function __nostoc_ready() {
}

