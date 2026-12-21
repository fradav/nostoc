
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-intro", "cell-12");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Saving and rendering", md("Save the `.qmd` file and run `quarto render`. The analyzer and Fable rebuild only when the document changes.")], ["Inspecting outputs", md("Return a widget, an `Html` fragment, a string, an `aval`, or any F# value; the runtime renders each appropriately.")], ["Errors", md("An exception in a cell\'s output expression is shown inside that cell\'s island; other cells keep working.")], ["Private names", md("Prefix helper names with `_` when several cells need their own copy.")]])));

export function __nostoc_ready() {
}

