
import { enterCell } from "./Prelude.js";
import { printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";

enterCell("nostoc-fileformat", "cell-1");

export function sayHello(name) {
    return toText(printf("Hello, %s!"))(name);
}

export function __nostoc_ready() {
}

