
import { emitOutputSafe, UI_text_250E0578, enterCell } from "./Prelude.js";
import { sayHello } from "./Cell001.js";

enterCell("nostoc-fileformat", "cell-2");

export const text = UI_text_250E0578("Greeting", sayHello("World"));

emitOutputSafe(() => text);

export function __nostoc_ready() {
}

