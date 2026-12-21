
import { emitOutputSafe, enterCell } from "./Prelude.js";
import { SimpleJson_parse } from "./fable_modules/Fable.SimpleJson.3.24.0/SimpleJson.fs.js";
import { empty, map } from "./fable_modules/fable-library-js.5.28.0/List.js";
import { toList } from "./fable_modules/fable-library-js.5.28.0/Map.js";

enterCell("nostoc-external_dependencies", "cell-1");

export const json = SimpleJson_parse("{\"a\": 1, \"b\": 2}");

export const pairs = (json.tag === 5) ? map((tupledArg) => {
    const key = tupledArg[0];
    const value = tupledArg[1];
    if (value.tag === 0) {
        return [key, ~~value.fields[0]];
    }
    else {
        return [key, 0];
    }
}, toList(json.fields[0])) : empty();

emitOutputSafe(() => pairs);

export function __nostoc_ready() {
}

