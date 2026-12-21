
import { emitOutputSafe, enterCell } from "./Prelude.js";
import { Exception } from "./fable_modules/fable-library-js.5.28.0/Util.js";

enterCell("nostoc-cell_options", "cell-9");

emitOutputSafe(() => (() => {
    throw new Exception("This cell throws at runtime; the error is shown in its island.");
})());

export function __nostoc_ready() {
}

