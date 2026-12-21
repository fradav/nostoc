
import { md, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-intro", "cell-1");

emitOutputSafe(() => md("# Welcome to Nostoc! 🌊🍃"));

export function __nostoc_ready() {
}

