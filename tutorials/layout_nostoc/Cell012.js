
import { Layout_tabs_Z43B1FB33, emitOutputSafe, UI_number_231EA878, UI_text_250E0578, md, Layout_vstack_1CEB4B61, enterCell } from "./Prelude.js";
import { ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";

enterCell("nostoc-layout", "cell-12");

export const settings = Layout_vstack_1CEB4B61(ofArray([md("**Edit User**"), UI_text_250E0578("First Name"), UI_text_250E0578("Last Name")]));

export const organization = Layout_vstack_1CEB4B61(ofArray([md("**Edit Organization**"), UI_text_250E0578("Organization Name"), UI_number_231EA878(0, 1000, undefined, "Number of employees")]));

emitOutputSafe(() => Layout_tabs_Z43B1FB33(ofArray([["🧙‍♀ User", settings], ["🏢 Organization", organization]])));

export function __nostoc_ready() {
}

