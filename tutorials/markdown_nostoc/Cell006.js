
import { md, emitOutputSafe, UI_slider_Z7EF9E1A8, enterCell } from "./Prelude.js";

enterCell("nostoc-markdown", "cell-6");

export const leaves = UI_slider_Z7EF9E1A8(1, 32, undefined, "🍃: ");

emitOutputSafe(() => md(`
### UI elements

A \`UI\` widget embedded in Markdown:

${leaves}
`));

export function __nostoc_ready() {
}

