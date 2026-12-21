
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-10");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Multiple items", md("By default, only one item can be open at a time.")], ["Allow multiple items to be open", md("Pass `multiple = true` to allow several items open at once.")]])));

export function __nostoc_ready() {
}

