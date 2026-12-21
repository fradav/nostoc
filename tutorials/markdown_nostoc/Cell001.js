
import { md, emitOutputSafe, enterCell } from "./Prelude.js";

enterCell("nostoc-markdown", "cell-1");

emitOutputSafe(() => md("\n# Hello, Markdown!\n\nUse `md` to embed rich text into a Nostoc cell. The runtime supports\nheadings, **bold**, *italic*, ~~strikethrough~~, `inline code`, lists,\ntables, blockquotes, links, images, and fenced code blocks.\n"));

export function __nostoc_ready() {
}

