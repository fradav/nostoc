
import { md, Layout_accordion_29C00024, emitOutputSafe, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-ui", "cell-13");

emitOutputSafe(() => Layout_accordion_29C00024(ofArray([["Tip: assign widgets to bindings", md("Bind a widget with `let` when several cells need its `Value`.")], ["Tip: accessing an element\'s value", md("Every widget exposes `Value : aval<\'T>`; use it inside `adaptive { ... }` or with `AVal.map`.")], ["Tip: embedding widgets in markdown", md("Interpolate a widget or an `Html` fragment into an `md` string to place it inline.")]])));

export function __nostoc_ready() {
}

