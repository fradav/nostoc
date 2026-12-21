
import { md, Html__Right, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-layout", "cell-9");

emitOutputSafe(() => Html__Right(md("This markdown is right-justified.")));

export function __nostoc_ready() {
}

