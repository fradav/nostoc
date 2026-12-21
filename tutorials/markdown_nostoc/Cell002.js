
import { md, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-markdown", "cell-2");

emitOutputSafe(() => md("\n- lists\n- with several items\n\n1. ordered\n2. items\n\n| Language | Reactive engine |\n|----------|-----------------|\n| F#       | FSharp.Data.Adaptive |\n| Python   | marimo |\n\n> Blockquotes work too.\n"));

export function __nostoc_ready() {
}

