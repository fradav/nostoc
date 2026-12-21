
import { emitOutputSafe, enterCell } from "./Prelude.js";
import { SimpleJson_toString } from "./fable_modules/Fable.SimpleJson.3.24.0/SimpleJson.fs.js";
import { Json } from "./fable_modules/Fable.SimpleJson.3.24.0/Json.fs.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-external_dependencies", "cell-2");

export const encoded = SimpleJson_toString(new Json(/* JArray */ 4, [ofArray([new Json(/* JString */ 1, ["a"]), new Json(/* JNumber */ 0, [2]), new Json(/* JBool */ 2, [true])])]));

emitOutputSafe(() => encoded);

export function __nostoc_ready() {
}

