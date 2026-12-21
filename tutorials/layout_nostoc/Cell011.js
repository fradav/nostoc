
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-11");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["First", md("First panel.")], ["Second", md("Second panel.")]]), true));

export function __nostoc_ready() {
}

