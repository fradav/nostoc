
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-markdown", "cell-5");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Tip: triple-quoted strings", md("Use `\"\"\"...\"\"\"` strings to avoid escaping backslashes when writing LaTeX.")], ["Note: MathJax", md("The runtime asks MathJax to typeset islands after each render. Quarto loads MathJax when the page contains math.")]])));

export function __nostoc_ready() {
}

