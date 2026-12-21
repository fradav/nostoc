
import { structuralHash, equals, comparePrimitives, round, isException, defaultOf, int32ToString, clear, disposeSafe, getEnumerator } from "./fable_modules/fable-library-js.5.28.0/Util.js";
import { toString, Record, toStringOrEmpty, FSharpRef } from "./fable_modules/fable-library-js.5.28.0/Types.js";
import { record_type, float64_type, class_type } from "./fable_modules/fable-library-js.5.28.0/Reflection.js";
import { value as value_11, defaultArg } from "./fable_modules/fable-library-js.5.28.0/Option.js";
import { tryGetValue } from "./fable_modules/fable-library-js.5.28.0/MapUtil.js";
import { float64ToString, getCharAtIndex, join, substring, trimStart, replace, printf, toText } from "./fable_modules/fable-library-js.5.28.0/String.js";
import { groups, groupValue, create, replace as replace_1 } from "./fable_modules/fable-library-js.5.28.0/RegExp.js";
import { fromString } from "./fable_modules/fable-library-js.5.28.0/Int32.js";
import { forAll, map } from "./fable_modules/fable-library-js.5.28.0/Seq.js";
import { head, empty, item as item_2, truncate, length, max as max_1, min as min_1, isEmpty, mapIndexed, map as map_2, ofArray } from "./fable_modules/fable-library-js.5.28.0/List.js";
import { contains, item as item_1, map as map_1 } from "./fable_modules/fable-library-js.5.28.0/Array.js";
import { cval, transact, AVal } from "@aardworx/wombat.adaptive";
import { parseIgnoringUnderscores, min as min_2, max as max_2, isInfinity } from "./fable_modules/fable-library-js.5.28.0/Double.js";
import { StringBuilder__Append_Z721C83C5, StringBuilder_$ctor } from "./fable_modules/fable-library-js.5.28.0/System.Text.js";

let pendingMath = [];

let mathPollActive = false;

function flushPendingMath(remaining) {
    if (typeof window.MathJax !== 'undefined' && window.MathJax != null && typeof window.MathJax.typesetPromise === 'function') {
        mathPollActive = false;
        const pending = pendingMath;
        pendingMath = [];
        let enumerator = getEnumerator(pending);
        try {
            while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
                const element = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
                if (window.MathJax && window.MathJax.typesetPromise) { window.MathJax.typesetPromise([element]).catch(function () {}); };
            }
        }
        finally {
            disposeSafe(enumerator);
        }
    }
    else if (remaining > 0) {
        setTimeout((() => {
            flushPendingMath((remaining - 1) | 0);
        }), 100);
    }
    else {
        mathPollActive = false;
        clear(pendingMath);
    }
}

function typesetMath(element) {
    if (typeof window.MathJax !== 'undefined' && window.MathJax != null && typeof window.MathJax.typesetPromise === 'function') {
        if (window.MathJax && window.MathJax.typesetPromise) { window.MathJax.typesetPromise([element]).catch(function () {}); };
    }
    else if (document.querySelector('script[src*="mathjax"], script[src*="MathJax"], script[id="MathJax-script"]') !== null) {
        void (pendingMath.push(element));
        if (!mathPollActive) {
            mathPollActive = true;
            setTimeout((() => {
                flushPendingMath(30);
            }), 100);
        }
    }
}

const markerOpen = "";

const markerClose = "";

const embedRegistry = new Map([]);

let embedCounter = 0;

function registerEmbed(value) {
    embedCounter = ((embedCounter + 1) | 0);
    embedRegistry.set(embedCounter, value);
    return (markerOpen + int32ToString(embedCounter)) + markerClose;
}

/**
 * A rendered HTML or Markdown fragment.
 */
export class Html {
    constructor(content, format) {
        this.this = (new FSharpRef(defaultOf()));
        this.this;
        this.content = content;
        this.format = format;
        this.this.contents = this;
        this.marker = "";
        this["init@87"] = 1;
    }
    toString() {
        const _ = this;
        return Html__get_Marker(_.this.contents);
    }
}

export function Html_$reflection() {
    return class_type("Nostoc.Html", undefined, Html);
}

export function Html_$ctor_Z384F8060(content, format) {
    return new Html(content, format);
}

export function Html__get_Content(_) {
    return _.content;
}

export function Html__get_Format(_) {
    return _.format;
}

export function Html__get_Marker(_) {
    if (_.marker === "") {
        _.marker = registerEmbed(_.this.contents);
    }
    return _.marker;
}

/**
 * Centers the fragment horizontally.
 */
export function Html__Center(_) {
    return Html_$ctor_Z384F8060(("<div class=\"nostoc-center\">" + Html__get_Marker(_.this.contents)) + "</div>", "html");
}

/**
 * Right-aligns the fragment horizontally.
 */
export function Html__Right(_) {
    return Html_$ctor_Z384F8060(("<div class=\"nostoc-right\">" + Html__get_Marker(_.this.contents)) + "</div>", "html");
}

/**
 * Left-aligns the fragment horizontally.
 */
export function Html__Left(_) {
    return Html_$ctor_Z384F8060(("<div class=\"nostoc-left\">" + Html__get_Marker(_.this.contents)) + "</div>", "html");
}

/**
 * Wraps the fragment in a callout (`neutral`, `info`, `warn`, `success`, `danger`).
 */
export function Html__Callout_6DFDD678(_, kind) {
    return Html_$ctor_Z384F8060(((("<div class=\"nostoc-callout nostoc-callout-" + defaultArg(kind, "neutral")) + "\">") + Html__get_Marker(_.this.contents)) + "</div>", "html");
}

/**
 * Marker base class for reactive UI widgets. The runtime owns the widget DOM
 * and state; F# widgets are handles exposing adaptive values.
 */
export class Widget {
    constructor(id, kind, element) {
        this.this = (new FSharpRef(defaultOf()));
        this.this;
        this.id = id;
        this.kind = kind;
        this.element = element;
        this.this.contents = this;
        this.marker = "";
        this["init@109-1"] = 1;
    }
    toString() {
        const _ = this;
        return Widget__get_Marker(_.this.contents);
    }
}

export function Widget_$reflection() {
    return class_type("Nostoc.Widget", undefined, Widget);
}

export function Widget__get_WidgetId(_) {
    return _.id;
}

export function Widget__get_WidgetKind(_) {
    return _.kind;
}

export function Widget__get_Element(_) {
    return _.element;
}

export function Widget__get_Marker(_) {
    if (_.marker === "") {
        _.marker = registerEmbed(_.this.contents);
    }
    return _.marker;
}

/**
 * Returns raw HTML rendered as-is by the browser runtime.
 */
export function html(content) {
    return Html_$ctor_Z384F8060(content, "html");
}

/**
 * Returns Markdown rendered by the browser runtime.
 */
export function md(content) {
    return Html_$ctor_Z384F8060(content, "markdown");
}

class OutputRecord {
    constructor(key) {
        this.key = key;
        this.value = defaultOf();
    }
}

function OutputRecord_$reflection() {
    return class_type("Nostoc.OutputRecord", undefined, OutputRecord);
}

function OutputRecord_$ctor_Z721C83C5(key) {
    return new OutputRecord(key);
}

function OutputRecord__get_Key(_) {
    return _.key;
}

function OutputRecord__get_Value(_) {
    return _.value;
}

function OutputRecord__set_Value_4E60E31B(_, v) {
    _.value = v;
}

/**
 * An error produced while evaluating a cell output.
 */
export class OutputError {
    constructor(message) {
        this.message = message;
    }
}

export function OutputError_$reflection() {
    return class_type("Nostoc.OutputError", undefined, OutputError);
}

export function OutputError_$ctor_Z721C83C5(message) {
    return new OutputError(message);
}

export function OutputError__get_Message(_) {
    return _.message;
}

const outputs = new Map([]);

const islands = new Map([]);

const widgetCounters = new Map([]);

let currentAppId = "";

let currentCellId = "";

let layoutCounter = 0;

function nextLayoutId() {
    layoutCounter = ((layoutCounter + 1) | 0);
    return layoutCounter | 0;
}

function keyOf(appId, cellId) {
    return (appId + "|") + cellId;
}

function nextWidgetId(kind) {
    const key = keyOf(currentAppId, currentCellId);
    let count;
    let matchValue;
    const cell = new FSharpRef(0);
    matchValue = [tryGetValue(widgetCounters, key, cell), cell.contents];
    count = (matchValue[0] ? ((matchValue[1] + 1) | 0) : 1);
    widgetCounters.set(key, count);
    const arg = currentAppId;
    const arg_1 = currentCellId;
    return toText(printf("%s|%s|%s|%d"))(arg)(arg_1)(kind)(count);
}

function addOutputRecord(key, record) {
    let matchValue;
    const cell = new FSharpRef(defaultOf());
    matchValue = [tryGetValue(outputs, key, cell), cell.contents];
    if (matchValue[0]) {
        void (matchValue[1].push(record));
    }
    else {
        const list_1 = [];
        void (list_1.push(record));
        outputs.set(key, list_1);
    }
}

function errorText(error) {
    let ex;
    try {
        return isException(error) ? ((ex = error, ex.message)) : toStringOrEmpty(error);
    }
    catch (matchValue) {
        return "error";
    }
}

function escapeHtml(value) {
    return replace(replace(replace(replace(value, "&", "&amp;"), "<", "&lt;"), ">", "&gt;"), "\"", "&quot;");
}

function inlineMarkdown(source) {
    let text = escapeHtml(source);
    text = replace_1(text, "`([^`]+)`", "<code>$1</code>");
    text = replace_1(text, "!\\[([^\\]]*)\\]\\(([^)\\s]+)\\)", "<img src=\"$2\" alt=\"$1\" />");
    text = replace_1(text, "\\[([^\\]]+)\\]\\(([^)\\s]+)\\)", "<a href=\"$2\" target=\"_blank\" rel=\"noopener\">$1</a>");
    text = replace_1(text, "\\*\\*([^*]+)\\*\\*", "<strong>$1</strong>");
    text = replace_1(text, "__([^_]+)__", "<strong>$1</strong>");
    text = replace_1(text, "~~([^~]+)~~", "<del>$1</del>");
    text = replace_1(text, "(^|[^*])\\*([^*]+)\\*", "$1<em>$2</em>");
    text = replace_1(text, "(^|[^_])_([^_]+)_", "$1<em>$2</em>");
    text = replace_1(text, "\\$\\$([\\s\\S]+?)\\$\\$", "\\[$1\\]");
    text = replace_1(text, "\\$([^\\$\\n]+?)\\$", "\\($1\\)");
    return text;
}

function widgetSlot(markerId) {
    return toText(printf("<span class=\"nostoc-widget-slot\" data-nostoc-widget-slot=\"%d\"></span>"))(markerId);
}

const markerRegex = create((markerOpen + "([0-9]+)") + markerClose);

function isOnlyMarkers(text) {
    let rest = text.trim();
    let ok = true;
    while (ok && (rest.length > 0)) {
        if (rest.startsWith(markerOpen)) {
            const closeIndex = rest.indexOf(markerClose) | 0;
            if (closeIndex > 0) {
                rest = trimStart(substring(rest, (closeIndex + 1) | 0));
            }
            else {
                ok = false;
            }
        }
        else {
            ok = false;
        }
    }
    return ok;
}

function replaceMarkers(text) {
    if (text.indexOf(markerOpen) < 0) {
        return text;
    }
    else {
        return replace_1(markerRegex, text, (m) => {
            let id;
            try {
                id = fromString(groupValue(groups(m)[1]), false, 32);
            }
            catch (matchValue) {
                id = -1;
            }
            let matchValue_1;
            const cell = new FSharpRef(defaultOf());
            matchValue_1 = [tryGetValue(embedRegistry, id, cell), cell.contents];
            let matchResult;
            if (matchValue_1[0]) {
                if (matchValue_1[1] instanceof Html) {
                    matchResult = 0;
                }
                else if (matchValue_1[1] instanceof Widget) {
                    matchResult = 1;
                }
                else {
                    matchResult = 2;
                }
            }
            else {
                matchResult = 2;
            }
            switch (matchResult) {
                case 0:
                    return renderHtmlFragment(matchValue_1[1]);
                case 1:
                    return widgetSlot(id);
                default:
                    return "";
            }
        });
    }
}

function renderHtmlFragment(fragment) {
    if (Html__get_Format(fragment) === "markdown") {
        return renderMarkdown(Html__get_Content(fragment));
    }
    else {
        return replaceMarkers(Html__get_Content(fragment));
    }
}

function renderMarkdown(source) {
    const text = replace(replace(source, "\r\n", "\n"), "\r", "\n");
    const lines = text.split("\n");
    const blocks = [];
    const paragraph = [];
    const listItems = [];
    const codeLines = [];
    let listOrdered = false;
    let inCode = false;
    let fenceChar = "`";
    let fenceLength = 3;
    let codeLanguage = "";
    const flushParagraph = () => {
        if (paragraph.length > 0) {
            const joined = join("\n", paragraph);
            if (isOnlyMarkers(joined)) {
                void (blocks.push(replaceMarkers(joined)));
            }
            else {
                const rendered = replace(inlineMarkdown(joined), "\n", "<br>");
                void (blocks.push(("<p>" + replaceMarkers(rendered)) + "</p>"));
            }
            clear(paragraph);
        }
    };
    const flushList = () => {
        if (listItems.length > 0) {
            const items = join("", map((item) => (("<li>" + replaceMarkers(inlineMarkdown(item))) + "</li>"), listItems));
            const tag = listOrdered ? "ol" : "ul";
            void (blocks.push(((((("<" + tag) + ">") + items) + "</") + tag) + ">"));
            clear(listItems);
        }
    };
    const splitCells = (line) => {
        const trimmed = line.trim();
        let body;
        const start_1 = (trimmed.startsWith("|") ? 1 : 0) | 0;
        const stop = (trimmed.endsWith("|") ? ((trimmed.length - 1) | 0) : trimmed.length) | 0;
        body = ((stop > start_1) ? substring(trimmed, start_1, (stop - start_1) | 0) : "");
        return ofArray(map_1((cell) => cell.trim(), body.split("|")));
    };
    const parseOrderedItem = (line_2) => {
        const trimmed_2 = line_2.trim();
        let digits = 0;
        while (((digits < trimmed_2.length) && ((trimmed_2[digits] ?? getCharAtIndex(trimmed_2, digits)) >= "0")) && ((trimmed_2[digits] ?? getCharAtIndex(trimmed_2, digits)) <= "9")) {
            digits = ((digits + 1) | 0);
        }
        if ((((digits > 0) && (((digits + 1) | 0) < trimmed_2.length)) && ((trimmed_2[digits] ?? getCharAtIndex(trimmed_2, digits)) === ".")) && (getCharAtIndex(trimmed_2, (digits + 1) | 0) === " ")) {
            return substring(trimmed_2, (digits + 2) | 0);
        }
        else {
            return undefined;
        }
    };
    const isUnorderedItem = (trimmed_3) => {
        if ((trimmed_3.length > 2) && ((trimmed_3.startsWith("- ") ? true : trimmed_3.startsWith("* ")) ? true : trimmed_3.startsWith("+ "))) {
            return substring(trimmed_3, 2);
        }
        else {
            return undefined;
        }
    };
    let index_1 = 0;
    while (index_1 < lines.length) {
        let arg, arg_1, arg_2, index, line_1, trimmed_1;
        const line_3 = lines[index_1] ?? item_1(index_1, lines);
        const trimmed_4 = line_3.trim();
        if (inCode) {
            if ((trimmed_4.length >= fenceLength) && forAll((c_1) => (c_1 === fenceChar), trimmed_4.split(""))) {
                const classAttr = (codeLanguage === "") ? "" : ((" class=\"language-" + escapeHtml(codeLanguage)) + "\"");
                void (blocks.push(((("<pre><code" + classAttr) + ">") + escapeHtml(join("\n", codeLines))) + "</code></pre>"));
                clear(codeLines);
                inCode = false;
            }
            else {
                void (codeLines.push(line_3));
            }
            index_1 = ((index_1 + 1) | 0);
        }
        else if (trimmed_4.startsWith("```") ? true : trimmed_4.startsWith("~~~")) {
            flushParagraph();
            flushList();
            fenceChar = (trimmed_4[0] ?? getCharAtIndex(trimmed_4, 0));
            let run = 0;
            while ((run < trimmed_4.length) && ((trimmed_4[run] ?? getCharAtIndex(trimmed_4, run)) === fenceChar)) {
                run = ((run + 1) | 0);
            }
            fenceLength = (run | 0);
            codeLanguage = item_1(0, substring(trimmed_4, run).trim().split(" "));
            inCode = true;
            index_1 = ((index_1 + 1) | 0);
        }
        else if (trimmed_4.startsWith("#")) {
            let level = 0;
            while ((level < trimmed_4.length) && ((trimmed_4[level] ?? getCharAtIndex(trimmed_4, level)) === "#")) {
                level = ((level + 1) | 0);
            }
            if ((((level > 0) && (level <= 6)) && (level < trimmed_4.length)) && ((trimmed_4[level] ?? getCharAtIndex(trimmed_4, level)) === " ")) {
                flushParagraph();
                flushList();
                const content = substring(trimmed_4, (level + 1) | 0).trim();
                void (blocks.push((arg = (level | 0), (arg_1 = replaceMarkers(inlineMarkdown(content)), (arg_2 = (level | 0), toText(printf("<h%d>%s</h%d>"))(arg)(arg_1)(arg_2))))));
            }
            else {
                void (paragraph.push(line_3));
            }
            index_1 = ((index_1 + 1) | 0);
        }
        else if (trimmed_4.startsWith(">")) {
            flushParagraph();
            flushList();
            const quoted = [];
            let continueQuote = true;
            while (continueQuote && (index_1 < lines.length)) {
                const q = trimStart(lines[index_1] ?? item_1(index_1, lines));
                if (q.startsWith(">")) {
                    const rest = substring(q, 1);
                    void (quoted.push(rest.startsWith(" ") ? substring(rest, 1) : rest));
                    index_1 = ((index_1 + 1) | 0);
                }
                else {
                    continueQuote = false;
                }
            }
            void (blocks.push(("<blockquote>" + renderMarkdown(join("\n", quoted))) + "</blockquote>"));
        }
        else if (((trimmed_4 === "---") ? true : (trimmed_4 === "***")) ? true : (trimmed_4 === "___")) {
            flushParagraph();
            flushList();
            void (blocks.push("<hr>"));
            index_1 = ((index_1 + 1) | 0);
        }
        else if ((index = (index_1 | 0), ((((index + 1) | 0) < lines.length) && ((lines[index] ?? item_1(index, lines)).indexOf("|") >= 0)) && ((line_1 = item_1((index + 1) | 0, lines), (trimmed_1 = line_1.trim(), ((trimmed_1.indexOf("|") >= 0) && (trimmed_1.indexOf("-") >= 0)) && forAll((c) => {
            if (((c === "|") ? true : (c === "-")) ? true : (c === ":")) {
                return true;
            }
            else {
                return c === " ";
            }
        }, trimmed_1.split(""))))))) {
            flushParagraph();
            flushList();
            const header = splitCells(lines[index_1] ?? item_1(index_1, lines));
            index_1 = ((index_1 + 2) | 0);
            const rows = [];
            let moreRows = true;
            while (moreRows && (index_1 < lines.length)) {
                const rowLine = lines[index_1] ?? item_1(index_1, lines);
                if ((rowLine.trim() !== "") && (rowLine.indexOf("|") >= 0)) {
                    void (rows.push(splitCells(rowLine)));
                    index_1 = ((index_1 + 1) | 0);
                }
                else {
                    moreRows = false;
                }
            }
            const headCells = join("", map_2((cell_1) => (("<th>" + replaceMarkers(inlineMarkdown(cell_1))) + "</th>"), header));
            const bodyRows = join("", map((cells) => (("<tr>" + join("", map_2((cell_2) => (("<td>" + replaceMarkers(inlineMarkdown(cell_2))) + "</td>"), cells))) + "</tr>"), rows));
            void (blocks.push(((("<table><thead><tr>" + headCells) + "</tr></thead><tbody>") + bodyRows) + "</tbody></table>"));
        }
        else if (parseOrderedItem(line_3) != null) {
            flushParagraph();
            if ((listItems.length > 0) && !listOrdered) {
                flushList();
            }
            listOrdered = true;
            void (listItems.push(value_11(parseOrderedItem(line_3))));
            index_1 = ((index_1 + 1) | 0);
        }
        else if (isUnorderedItem(trimmed_4) != null) {
            flushParagraph();
            if ((listItems.length > 0) && listOrdered) {
                flushList();
            }
            listOrdered = false;
            void (listItems.push(value_11(isUnorderedItem(trimmed_4))));
            index_1 = ((index_1 + 1) | 0);
        }
        else if (trimmed_4 === "") {
            flushParagraph();
            flushList();
            index_1 = ((index_1 + 1) | 0);
        }
        else {
            void (paragraph.push(line_3));
            index_1 = ((index_1 + 1) | 0);
        }
    }
    if (inCode) {
        void (blocks.push(("<pre><code>" + escapeHtml(join("\n", codeLines))) + "</code></pre>"));
    }
    flushParagraph();
    flushList();
    return join("\n", blocks);
}

function formatValue(value) {
    try {
        return toText(printf("%A"))(value);
    }
    catch (matchValue) {
        return toStringOrEmpty(value);
    }
}

function renderObjectToHtml(value) {
    if (value === null || value === undefined) {
        return "";
    }
    else if (value instanceof Html) {
        return renderHtmlFragment(value);
    }
    else if (value instanceof Widget) {
        return Widget__get_Marker(value);
    }
    else if (typeof value === "string") {
        return ("<span class=\"nostoc-text\">" + escapeHtml(value)) + "</span>";
    }
    else if (value != null && typeof value.getValue === 'function' && typeof value.addCallback === 'function') {
        try {
            return renderObjectToHtml(AVal.force(value));
        }
        catch (matchValue) {
            return ("<pre class=\"nostoc-value\">" + escapeHtml(formatValue(value))) + "</pre>";
        }
    }
    else {
        return ("<pre class=\"nostoc-value\">" + escapeHtml(formatValue(value))) + "</pre>";
    }
}

function cssJustify(value) {
    switch (value) {
        case "start":
            return "flex-start";
        case "end":
            return "flex-end";
        case "center":
            return "center";
        case "space-between":
            return "space-between";
        case "space-around":
            return "space-around";
        default:
            return value;
    }
}

function cssAlign(value) {
    switch (value) {
        case "start":
            return "flex-start";
        case "end":
            return "flex-end";
        case "center":
            return "center";
        case "stretch":
            return "stretch";
        default:
            return value;
    }
}

/**
 * Layout helpers: stacks, accordions, tabs, callouts, and trees.
 */
export class Layout {
    constructor() {
    }
}

export function Layout_$reflection() {
    return class_type("Nostoc.Layout", undefined, Layout);
}

/**
 * Arranges items in a row.
 */
export function Layout_hstack_Z2A65D638(items, justify, align, gap, wrap) {
    let arg, arg_1, arg_2, arg_3;
    return Html_$ctor_Z384F8060(((("<div class=\"nostoc-hstack\" style=\"" + ((arg = cssJustify(defaultArg(justify, "start")), (arg_1 = cssAlign(defaultArg(align, "center")), (arg_2 = defaultArg(gap, 0.5), (arg_3 = (defaultArg(wrap, false) ? "wrap" : "nowrap"), toText(printf("justify-content:%s;align-items:%s;gap:%.2frem;flex-wrap:%s"))(arg)(arg_1)(arg_2)(arg_3))))))) + "\">") + join("", map_2(renderObjectToHtml, items))) + "</div>", "html");
}

/**
 * Arranges items in a column.
 */
export function Layout_vstack_1CEB4B61(items, justify, align, gap) {
    let arg, arg_1, arg_2;
    return Html_$ctor_Z384F8060(((("<div class=\"nostoc-vstack\" style=\"" + ((arg = cssJustify(defaultArg(justify, "start")), (arg_1 = cssAlign(defaultArg(align, "stretch")), (arg_2 = defaultArg(gap, 0.5), toText(printf("justify-content:%s;align-items:%s;gap:%.2frem"))(arg)(arg_1)(arg_2)))))) + "\">") + join("", map_2(renderObjectToHtml, items))) + "</div>", "html");
}

/**
 * Creates collapsible items. Only one item is open at a time unless
 * `multiple` is true.
 */
export function Layout_accordion_29C00024(items, multiple) {
    let name;
    if (defaultArg(multiple, false)) {
        name = "";
    }
    else {
        const arg = nextLayoutId() | 0;
        name = toText(printf(" name=\"nostoc-accordion-%d\""))(arg);
    }
    return Html_$ctor_Z384F8060(("<div class=\"nostoc-accordion\">" + join("", map_2((tupledArg) => {
        const arg_2 = inlineMarkdown(tupledArg[0]);
        const arg_3 = renderObjectToHtml(tupledArg[1]);
        return toText(printf("<details class=\"nostoc-accordion-item\"%s><summary>%s</summary><div class=\"nostoc-accordion-body\">%s</div></details>"))(name)(arg_2)(arg_3);
    }, items))) + "</div>", "html");
}

/**
 * Displays items in tabs.
 */
export function Layout_tabs_Z43B1FB33(items) {
    const groupId = nextLayoutId() | 0;
    return Html_$ctor_Z384F8060((((((("<div class=\"nostoc-tabs\">" + join("", mapIndexed((index, _arg) => {
        const id = toText(printf("nostoc-tab-%d-%d"))(groupId)(index);
        const checkedAttr = (index === 0) ? " checked" : "";
        return toText(printf("<input type=\"radio\" class=\"nostoc-tab-radio\" name=\"nostoc-tab-group-%d\" id=\"%s\"%s />"))(groupId)(id)(checkedAttr);
    }, items))) + "<div class=\"nostoc-tab-labels\">") + join("", mapIndexed((index_1, tupledArg) => {
        const id_1 = toText(printf("nostoc-tab-%d-%d"))(groupId)(index_1);
        const arg_8 = inlineMarkdown(tupledArg[0]);
        return toText(printf("<label for=\"%s\">%s</label>"))(id_1)(arg_8);
    }, items))) + "</div>") + "<div class=\"nostoc-tab-panels\">") + join("", map_2((tupledArg_1) => {
        const arg_9 = renderObjectToHtml(tupledArg_1[1]);
        return toText(printf("<div class=\"nostoc-tab-panel\">%s</div>"))(arg_9);
    }, items))) + "</div></div>", "html");
}

/**
 * Wraps content in a callout box.
 */
export function Layout_callout_77809003(content, kind) {
    return Html_$ctor_Z384F8060(((("<div class=\"nostoc-callout nostoc-callout-" + defaultArg(kind, "neutral")) + "\">") + renderObjectToHtml(content)) + "</div>", "html");
}

/**
 * Displays a nested value as a formatted tree.
 */
export function Layout_tree_4E60E31B(value) {
    return Html_$ctor_Z384F8060(("<pre class=\"nostoc-tree\">" + escapeHtml(formatValue(value))) + "</pre>", "html");
}

/**
 * Arranges items in a row.
 */
export function hstack(items) {
    return Layout_hstack_Z2A65D638(items);
}

/**
 * Arranges items in a column.
 */
export function vstack(items) {
    return Layout_vstack_1CEB4B61(items);
}

/**
 * Creates collapsible items.
 */
export function accordion(items) {
    return Layout_accordion_29C00024(items);
}

/**
 * Displays items in tabs.
 */
export function tabs(items) {
    return Layout_tabs_Z43B1FB33(items);
}

/**
 * Wraps content in a callout box.
 */
export function callout(kind, content) {
    return Layout_callout_77809003(content, kind);
}

function svgNumber(value) {
    if (Number.isNaN(value) ? true : isInfinity(value)) {
        return "0";
    }
    else {
        const text = float64ToString(round(value * 1000) / 1000);
        if (text === "-0") {
            return "0";
        }
        else {
            return text;
        }
    }
}

class PlotBounds extends Record {
    constructor(MinX, MaxX, MinY, MaxY) {
        super();
        this.MinX = MinX;
        this.MaxX = MaxX;
        this.MinY = MinY;
        this.MaxY = MaxY;
    }
}

function PlotBounds_$reflection() {
    return record_type("Nostoc.PlotBounds", [], PlotBounds, () => [["MinX", float64_type], ["MaxX", float64_type], ["MinY", float64_type], ["MaxY", float64_type]]);
}

function plotBounds(points) {
    if (isEmpty(points)) {
        return new PlotBounds(0, 1, 0, 1);
    }
    else {
        const xs = map_2((tuple) => tuple[0], points);
        const ys = map_2((tuple_1) => tuple_1[1], points);
        const minX = min_1(xs, {
            Compare: (x, y) => (comparePrimitives(x, y) | 0),
        });
        const maxX = max_1(xs, {
            Compare: (x_1, y_1) => (comparePrimitives(x_1, y_1) | 0),
        });
        const minY = min_1(ys, {
            Compare: (x_2, y_2) => (comparePrimitives(x_2, y_2) | 0),
        });
        const maxY = max_1(ys, {
            Compare: (x_3, y_3) => (comparePrimitives(x_3, y_3) | 0),
        });
        const padX = ((maxX - minX) === 0) ? 1 : 0;
        const padY = ((maxY - minY) === 0) ? 1 : 0;
        return new PlotBounds(minX - padX, maxX + padX, minY - padY, maxY + padY);
    }
}

function plotFrame(width, height, title, minX, maxX, minY, maxY, draw) {
    let arg_2, arg_3, arg_14, arg_15, arg_16, arg_17, arg_18, arg_19, arg_20, arg_21;
    const right = width - 16;
    const top = (title === "") ? 16 : 34;
    const bottom = height - 32;
    const plotWidth = max_2(1, right - 48);
    const plotHeight = max_2(1, bottom - top);
    const spanX = ((maxX - minX) === 0) ? 1 : (maxX - minX);
    const spanY = ((maxY - minY) === 0) ? 1 : (maxY - minY);
    const sx = (x) => (48 + (((x - minX) / spanX) * plotWidth));
    const sy = (y) => (bottom - (((y - minY) / spanY) * plotHeight));
    const sb = StringBuilder_$ctor();
    StringBuilder__Append_Z721C83C5(sb, toText(printf("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 %d %d\" class=\"nostoc-plot\" role=\"img\">"))(width)(height));
    if (title !== "") {
        StringBuilder__Append_Z721C83C5(sb, (arg_2 = svgNumber(width / 2), (arg_3 = escapeHtml(title), toText(printf("<text x=\"%s\" y=\"20\" class=\"nostoc-plot-title\" text-anchor=\"middle\">%s</text>"))(arg_2)(arg_3))));
    }
    for (let i = 0; i <= 4; i++) {
        let arg_4, arg_5, arg_6, arg_7, arg_8, arg_9, arg_10;
        const value_2 = minY + ((i / 4) * spanY);
        const y_1 = sy(value_2);
        StringBuilder__Append_Z721C83C5(sb, (arg_4 = svgNumber(48), (arg_5 = svgNumber(y_1), (arg_6 = svgNumber(right), (arg_7 = svgNumber(y_1), toText(printf("<line x1=\"%s\" y1=\"%s\" x2=\"%s\" y2=\"%s\" class=\"nostoc-plot-grid\" />"))(arg_4)(arg_5)(arg_6)(arg_7))))));
        StringBuilder__Append_Z721C83C5(sb, (arg_8 = svgNumber(48 - 6), (arg_9 = svgNumber(y_1 + 3), (arg_10 = escapeHtml(svgNumber(value_2)), toText(printf("<text x=\"%s\" y=\"%s\" class=\"nostoc-plot-tick\" text-anchor=\"end\">%s</text>"))(arg_8)(arg_9)(arg_10)))));
    }
    for (let i_1 = 0; i_1 <= 4; i_1++) {
        let arg_11, arg_12, arg_13;
        const value_5 = minX + ((i_1 / 4) * spanX);
        StringBuilder__Append_Z721C83C5(sb, (arg_11 = svgNumber(sx(value_5)), (arg_12 = svgNumber(bottom + 16), (arg_13 = escapeHtml(svgNumber(value_5)), toText(printf("<text x=\"%s\" y=\"%s\" class=\"nostoc-plot-tick\" text-anchor=\"middle\">%s</text>"))(arg_11)(arg_12)(arg_13)))));
    }
    StringBuilder__Append_Z721C83C5(sb, (arg_14 = svgNumber(48), (arg_15 = svgNumber(bottom), (arg_16 = svgNumber(right), (arg_17 = svgNumber(bottom), toText(printf("<line x1=\"%s\" y1=\"%s\" x2=\"%s\" y2=\"%s\" class=\"nostoc-plot-axis\" />"))(arg_14)(arg_15)(arg_16)(arg_17))))));
    StringBuilder__Append_Z721C83C5(sb, (arg_18 = svgNumber(48), (arg_19 = svgNumber(top), (arg_20 = svgNumber(48), (arg_21 = svgNumber(bottom), toText(printf("<line x1=\"%s\" y1=\"%s\" x2=\"%s\" y2=\"%s\" class=\"nostoc-plot-axis\" />"))(arg_18)(arg_19)(arg_20)(arg_21))))));
    StringBuilder__Append_Z721C83C5(sb, draw(sx, sy));
    StringBuilder__Append_Z721C83C5(sb, "</svg>");
    return toString(sb);
}

function renderLinePlot(points, width, height, title) {
    const b = plotBounds(points);
    return plotFrame(width, height, title, b.MinX, b.MaxX, b.MinY, b.MaxY, (sx, sy) => {
        if (isEmpty(points)) {
            return "";
        }
        else {
            const path = join(" ", map_2((tupledArg) => {
                const arg = svgNumber(sx(tupledArg[0]));
                const arg_1 = svgNumber(sy(tupledArg[1]));
                return toText(printf("%s,%s"))(arg)(arg_1);
            }, points));
            return toText(printf("<polyline fill=\"none\" stroke=\"#2563eb\" stroke-width=\"2\" points=\"%s\" />"))(path);
        }
    });
}

function renderScatterPlot(points, width, height, title) {
    const b = plotBounds(points);
    return plotFrame(width, height, title, b.MinX, b.MaxX, b.MinY, b.MaxY, (sx, sy) => join("", map_2((tupledArg) => {
        const arg = svgNumber(sx(tupledArg[0]));
        const arg_1 = svgNumber(sy(tupledArg[1]));
        return toText(printf("<circle cx=\"%s\" cy=\"%s\" r=\"3\" fill=\"#2563eb\" />"))(arg)(arg_1);
    }, points)));
}

function renderBarPlot(labels, values, width, height, title) {
    const count = min_2(length(labels), length(values)) | 0;
    if (count === 0) {
        return plotFrame(width, height, title, 0, 1, 0, 1, (_arg, _arg_1) => "");
    }
    else {
        const minValue = min_2(0, min_1(truncate(count, values), {
            Compare: (x, y) => (comparePrimitives(x, y) | 0),
        }));
        const maxValue = max_2(0, max_1(truncate(count, values), {
            Compare: (x_1, y_1) => (comparePrimitives(x_1, y_1) | 0),
        }));
        return plotFrame(width, height, title, 0, count, minValue, (maxValue === minValue) ? (minValue + 1) : maxValue, (sx, sy) => {
            const zeroY = sy(0);
            const bottomY = sy(minValue);
            const sb = StringBuilder_$ctor();
            for (let i = 0; i <= ((count - 1) | 0); i++) {
                let arg, arg_1, arg_2, arg_3, arg_4, arg_5, arg_6;
                const value = item_2(i, values);
                const x0 = sx(i);
                const slot = sx((i + 1) | 0) - x0;
                const barWidth = max_2(2, slot * 0.7);
                const x_2 = x0 + ((slot - barWidth) / 2);
                const y_2 = sy(value);
                const barTop = min_2(y_2, zeroY);
                const barHeight = max_2(1, Math.abs(zeroY - y_2));
                StringBuilder__Append_Z721C83C5(sb, (arg = svgNumber(x_2), (arg_1 = svgNumber(barTop), (arg_2 = svgNumber(barWidth), (arg_3 = svgNumber(barHeight), toText(printf("<rect x=\"%s\" y=\"%s\" width=\"%s\" height=\"%s\" fill=\"#60a5fa\" />"))(arg)(arg_1)(arg_2)(arg_3))))));
                const label = item_2(i, labels);
                StringBuilder__Append_Z721C83C5(sb, (arg_4 = svgNumber(x0 + (slot / 2)), (arg_5 = svgNumber(bottomY + 16), (arg_6 = escapeHtml(label), toText(printf("<text x=\"%s\" y=\"%s\" class=\"nostoc-plot-tick\" text-anchor=\"middle\">%s</text>"))(arg_4)(arg_5)(arg_6)))));
            }
            return toString(sb);
        });
    }
}

/**
 * SVG plotting helpers. Plots are plain `Html` fragments and work inside
 * `md` interpolation, layouts, and adaptive outputs.
 */
export class Plot {
    constructor() {
    }
}

export function Plot_$reflection() {
    return class_type("Nostoc.Plot", undefined, Plot);
}

/**
 * A line chart over (x, y) points.
 */
export function Plot_line_Z4FCACAB(points, width, height, title) {
    return Html_$ctor_Z384F8060(renderLinePlot(points, defaultArg(width, 640), defaultArg(height, 360), defaultArg(title, "")), "html");
}

/**
 * A scatter chart over (x, y) points.
 */
export function Plot_scatter_Z4FCACAB(points, width, height, title) {
    return Html_$ctor_Z384F8060(renderScatterPlot(points, defaultArg(width, 640), defaultArg(height, 360), defaultArg(title, "")), "html");
}

/**
 * A bar chart over labelled values.
 */
export function Plot_bars_Z6E58F048(labels, values, width, height, title) {
    return Html_$ctor_Z384F8060(renderBarPlot(labels, values, defaultArg(width, 640), defaultArg(height, 360), defaultArg(title, "")), "html");
}

function createDiv(className) {
    const element = document.createElement("div");
    element.className = className;
    return element;
}

function createSpan(className, text) {
    const element = document.createElement("span");
    element.className = className;
    element.textContent = text;
    return element;
}

function createInput(kind) {
    const input = document.createElement("input");
    input.setAttribute("type", kind);
    return input;
}

function createSliderElement(label, min, max, step, initial, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-slider";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const input = createInput("range");
    input.min = int32ToString(min);
    input.max = int32ToString(max);
    input.step = int32ToString(step);
    input.value = int32ToString(initial);
    const valueEl = createSpan("nostoc-widget-value", int32ToString(initial));
    input.addEventListener("input", (_arg) => {
        const value_1 = fromString(input.value, false, 32) | 0;
        valueEl.textContent = int32ToString(value_1);
        transact(() => {
            cv.value = value_1;
        });
    });
    wrapper.appendChild(input);
    wrapper.appendChild(valueEl);
    return wrapper;
}

function createFloatSliderElement(label, min, max, step, initial, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-slider";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const input = createInput("range");
    input.min = float64ToString(min);
    input.max = float64ToString(max);
    input.step = float64ToString(step);
    input.value = float64ToString(initial);
    const valueEl = createSpan("nostoc-widget-value", float64ToString(initial));
    input.addEventListener("input", (_arg) => {
        const value_1 = parseIgnoringUnderscores(input.value);
        valueEl.textContent = float64ToString(value_1);
        transact(() => {
            cv.value = value_1;
        });
    });
    wrapper.appendChild(input);
    wrapper.appendChild(valueEl);
    return wrapper;
}

function createNumberElement(label, min, max, step, initial, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-number";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const input = createInput("number");
    input.min = float64ToString(min);
    input.max = float64ToString(max);
    input.step = float64ToString(step);
    input.value = float64ToString(initial);
    input.addEventListener("input", (_arg) => {
        try {
            const value_1 = parseIgnoringUnderscores(input.value);
            if (!Number.isNaN(value_1)) {
                transact(() => {
                    cv.value = value_1;
                });
            }
        }
        catch (matchValue) {
        }
    });
    wrapper.appendChild(input);
    return wrapper;
}

function createTextElement(label, initial, placeholder, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-text";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const input = createInput("text");
    input.value = initial;
    if (placeholder !== "") {
        input.placeholder = placeholder;
    }
    input.addEventListener("input", (_arg) => {
        transact(() => {
            cv.value = input.value;
        });
    });
    wrapper.appendChild(input);
    return wrapper;
}

function createTextAreaElement(label, initial, placeholder, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-textarea";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const input = document.createElement("textarea");
    input.value = initial;
    if (placeholder !== "") {
        input.placeholder = placeholder;
    }
    input.addEventListener("input", (_arg) => {
        transact(() => {
            cv.value = input.value;
        });
    });
    wrapper.appendChild(input);
    return wrapper;
}

function createCheckboxElement(label, initial, className, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = ("nostoc-widget " + className);
    const input = createInput("checkbox");
    input.checked = initial;
    input.addEventListener("change", (_arg) => {
        transact(() => {
            cv.value = input.checked;
        });
    });
    wrapper.appendChild(input);
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    return wrapper;
}

function createDropdownElement(label, options, initial, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-dropdown";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const select = document.createElement("select");
    const enumerator = getEnumerator(options);
    try {
        while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
            const item = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
            const option = document.createElement("option");
            option.value = item;
            option.textContent = item;
            select.appendChild(option);
        }
    }
    finally {
        disposeSafe(enumerator);
    }
    select.value = initial;
    select.addEventListener("change", (_arg) => {
        transact(() => {
            cv.value = select.value;
        });
    });
    wrapper.appendChild(select);
    return wrapper;
}

function createRadioElement(label, options, initial, cv) {
    const wrapper = document.createElement("div");
    wrapper.className = "nostoc-widget nostoc-widget-radio";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const group = createDiv("nostoc-widget-options");
    let name;
    const arg = nextLayoutId() | 0;
    name = toText(printf("nostoc-radio-%d"))(arg);
    const enumerator = getEnumerator(options);
    try {
        while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
            const item = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
            const optionLabel = document.createElement("label");
            optionLabel.className = "nostoc-widget-option";
            const input = createInput("radio");
            input.setAttribute("name", name);
            input.setAttribute("value", item);
            input.checked = (item === initial);
            input.addEventListener("change", (_arg) => {
                if (input.checked) {
                    transact(() => {
                        cv.value = item;
                    });
                }
            });
            optionLabel.appendChild(input);
            optionLabel.appendChild(createSpan("nostoc-widget-option-label", item));
            group.appendChild(optionLabel);
        }
    }
    finally {
        disposeSafe(enumerator);
    }
    wrapper.appendChild(group);
    return wrapper;
}

function createDateElement(label, initial, cv) {
    const wrapper = document.createElement("label");
    wrapper.className = "nostoc-widget nostoc-widget-date";
    if (label !== "") {
        wrapper.appendChild(createSpan("nostoc-widget-label", label));
    }
    const input = createInput("date");
    input.value = initial;
    input.addEventListener("input", (_arg) => {
        transact(() => {
            cv.value = input.value;
        });
    });
    input.addEventListener("change", (_arg_1) => {
        transact(() => {
            cv.value = input.value;
        });
    });
    wrapper.appendChild(input);
    return wrapper;
}

function createButtonElement(label, cv) {
    const button = document.createElement("button");
    button.setAttribute("type", "button");
    button.textContent = label;
    button.addEventListener("click", (_arg) => {
        transact(() => {
            cv.value = (((cv.value) + 1) | 0);
        });
    });
    return button;
}

/**
 * A range slider whose value is an adaptive integer.
 */
export class Slider extends Widget {
    constructor(id, element, value) {
        super(id, "slider", element);
        this.value = value;
        this["init@863-2"] = 1;
    }
}

export function Slider_$reflection() {
    return class_type("Nostoc.Slider", undefined, Slider, Widget_$reflection());
}

export function Slider_$ctor_1AEC51B2(id, element, value) {
    return new Slider(id, element, value);
}

/**
 * Current slider value.
 */
export function Slider__get_Value(_) {
    return _.value;
}

/**
 * A range slider whose value is an adaptive float.
 */
export class FloatSlider extends Widget {
    constructor(id, element, value) {
        super(id, "float-slider", element);
        this.value = value;
        this["init@869-3"] = 1;
    }
}

export function FloatSlider_$reflection() {
    return class_type("Nostoc.FloatSlider", undefined, FloatSlider, Widget_$reflection());
}

export function FloatSlider_$ctor_Z2BFAE16B(id, element, value) {
    return new FloatSlider(id, element, value);
}

/**
 * Current slider value.
 */
export function FloatSlider__get_Value(_) {
    return _.value;
}

/**
 * A numeric input whose value is an adaptive float.
 */
export class Number$ extends Widget {
    constructor(id, element, value) {
        super(id, "number", element);
        this.value = value;
        this["init@875-4"] = 1;
    }
}

export function Number$_$reflection() {
    return class_type("Nostoc.Number", undefined, Number$, Widget_$reflection());
}

export function Number_$ctor_Z2BFAE16B(id, element, value) {
    return new Number$(id, element, value);
}

/**
 * Current numeric value.
 */
export function Number__get_Value(_) {
    return _.value;
}

/**
 * A single-line text input.
 */
export class TextInput extends Widget {
    constructor(id, element, value) {
        super(id, "text", element);
        this.value = value;
        this["init@881-5"] = 1;
    }
}

export function TextInput_$reflection() {
    return class_type("Nostoc.TextInput", undefined, TextInput, Widget_$reflection());
}

export function TextInput_$ctor_Z62DFE0EB(id, element, value) {
    return new TextInput(id, element, value);
}

/**
 * Current text value.
 */
export function TextInput__get_Value(_) {
    return _.value;
}

/**
 * A multi-line text input.
 */
export class TextArea extends Widget {
    constructor(id, element, value) {
        super(id, "textarea", element);
        this.value = value;
        this["init@887-6"] = 1;
    }
}

export function TextArea_$reflection() {
    return class_type("Nostoc.TextArea", undefined, TextArea, Widget_$reflection());
}

export function TextArea_$ctor_Z62DFE0EB(id, element, value) {
    return new TextArea(id, element, value);
}

/**
 * Current text value.
 */
export function TextArea__get_Value(_) {
    return _.value;
}

/**
 * A checkbox.
 */
export class Checkbox extends Widget {
    constructor(id, element, value) {
        super(id, "checkbox", element);
        this.value = value;
        this["init@893-7"] = 1;
    }
}

export function Checkbox_$reflection() {
    return class_type("Nostoc.Checkbox", undefined, Checkbox, Widget_$reflection());
}

export function Checkbox_$ctor_2B6D91C4(id, element, value) {
    return new Checkbox(id, element, value);
}

/**
 * Current checked state.
 */
export function Checkbox__get_Value(_) {
    return _.value;
}

/**
 * A toggle switch.
 */
export class Switch extends Widget {
    constructor(id, element, value) {
        super(id, "switch", element);
        this.value = value;
        this["init@899-8"] = 1;
    }
}

export function Switch_$reflection() {
    return class_type("Nostoc.Switch", undefined, Switch, Widget_$reflection());
}

export function Switch_$ctor_2B6D91C4(id, element, value) {
    return new Switch(id, element, value);
}

/**
 * Current switch state.
 */
export function Switch__get_Value(_) {
    return _.value;
}

/**
 * A dropdown selecting one string option.
 */
export class Dropdown extends Widget {
    constructor(id, element, value) {
        super(id, "dropdown", element);
        this.value = value;
        this["init@905-9"] = 1;
    }
}

export function Dropdown_$reflection() {
    return class_type("Nostoc.Dropdown", undefined, Dropdown, Widget_$reflection());
}

export function Dropdown_$ctor_Z62DFE0EB(id, element, value) {
    return new Dropdown(id, element, value);
}

/**
 * Current selected option.
 */
export function Dropdown__get_Value(_) {
    return _.value;
}

/**
 * A radio group selecting one string option.
 */
export class Radio extends Widget {
    constructor(id, element, value) {
        super(id, "radio", element);
        this.value = value;
        this["init@911-10"] = 1;
    }
}

export function Radio_$reflection() {
    return class_type("Nostoc.Radio", undefined, Radio, Widget_$reflection());
}

export function Radio_$ctor_Z62DFE0EB(id, element, value) {
    return new Radio(id, element, value);
}

/**
 * Current selected option.
 */
export function Radio__get_Value(_) {
    return _.value;
}

/**
 * A date input whose value is an ISO date string.
 */
export class DateInput extends Widget {
    constructor(id, element, value) {
        super(id, "date", element);
        this.value = value;
        this["init@917-11"] = 1;
    }
}

export function DateInput_$reflection() {
    return class_type("Nostoc.DateInput", undefined, DateInput, Widget_$reflection());
}

export function DateInput_$ctor_Z62DFE0EB(id, element, value) {
    return new DateInput(id, element, value);
}

/**
 * Current date (`yyyy-mm-dd`).
 */
export function DateInput__get_Value(_) {
    return _.value;
}

/**
 * A button; its value counts clicks.
 */
export class Button extends Widget {
    constructor(id, element, value) {
        super(id, "button", element);
        this.value = value;
        this["init@923-12"] = 1;
    }
}

export function Button_$reflection() {
    return class_type("Nostoc.Button", undefined, Button, Widget_$reflection());
}

export function Button_$ctor_1AEC51B2(id, element, value) {
    return new Button(id, element, value);
}

/**
 * Number of times the button was clicked.
 */
export function Button__get_Value(_) {
    return _.value;
}

/**
 * Constructors for reactive UI widgets.
 */
export class UI {
    constructor() {
    }
}

export function UI_$reflection() {
    return class_type("Nostoc.UI", undefined, UI);
}

/**
 * Creates a slider; interacting with it updates its adaptive value.
 */
export function UI_slider_Z7EF9E1A8(min, max, step, label, value) {
    const lo = defaultArg(min, 0) | 0;
    const hi = defaultArg(max, 100) | 0;
    const initial = defaultArg(value, lo) | 0;
    const cv = cval(initial);
    const element = createSliderElement(defaultArg(label, ""), lo, hi, defaultArg(step, 1), initial, cv);
    return Slider_$ctor_1AEC51B2(nextWidgetId("slider"), element, cv);
}

/**
 * Creates a slider over floats.
 */
export function UI_floatSlider_231EA878(min, max, step, label, value) {
    const lo = defaultArg(min, 0);
    const hi = defaultArg(max, 1);
    const initial = defaultArg(value, lo);
    const cv = cval(initial);
    const element = createFloatSliderElement(defaultArg(label, ""), lo, hi, defaultArg(step, 0.1), initial, cv);
    return FloatSlider_$ctor_Z2BFAE16B(nextWidgetId("float-slider"), element, cv);
}

/**
 * Creates a numeric input.
 */
export function UI_number_231EA878(min, max, step, label, value) {
    const initial = defaultArg(value, 0);
    const cv = cval(initial);
    const element = createNumberElement(defaultArg(label, ""), defaultArg(min, 0), defaultArg(max, 100), defaultArg(step, 1), initial, cv);
    return Number_$ctor_Z2BFAE16B(nextWidgetId("number"), element, cv);
}

/**
 * Creates a text input.
 */
export function UI_text_250E0578(label, value, placeholder) {
    const initial = defaultArg(value, "");
    const cv = cval(initial);
    const element = createTextElement(defaultArg(label, ""), initial, defaultArg(placeholder, ""), cv);
    return TextInput_$ctor_Z62DFE0EB(nextWidgetId("text"), element, cv);
}

/**
 * Creates a multi-line text input.
 */
export function UI_textArea_250E0578(label, value, placeholder) {
    const initial = defaultArg(value, "");
    const cv = cval(initial);
    const element = createTextAreaElement(defaultArg(label, ""), initial, defaultArg(placeholder, ""), cv);
    return TextArea_$ctor_Z62DFE0EB(nextWidgetId("textarea"), element, cv);
}

/**
 * Creates a checkbox.
 */
export function UI_checkbox_42763B31(label, value) {
    const initial = defaultArg(value, false);
    const cv = cval(initial);
    const element = createCheckboxElement(defaultArg(label, ""), initial, "nostoc-widget-checkbox", cv);
    return Checkbox_$ctor_2B6D91C4(nextWidgetId("checkbox"), element, cv);
}

/**
 * Creates a toggle switch.
 */
export function UI_switch_42763B31(label, value) {
    const initial = defaultArg(value, false);
    const cv = cval(initial);
    const element = createCheckboxElement(defaultArg(label, ""), initial, "nostoc-widget-switch", cv);
    return Switch_$ctor_2B6D91C4(nextWidgetId("switch"), element, cv);
}

/**
 * Creates a dropdown over the given string options.
 */
export function UI_dropdown_16FFC71A(options, value, label) {
    const items = defaultArg(options, empty());
    const initial = defaultArg(value, isEmpty(items) ? "" : head(items));
    const cv = cval(initial);
    const element = createDropdownElement(defaultArg(label, ""), items, initial, cv);
    return Dropdown_$ctor_Z62DFE0EB(nextWidgetId("dropdown"), element, cv);
}

/**
 * Creates a radio group over the given string options.
 */
export function UI_radio_16FFC71A(options, value, label) {
    const items = defaultArg(options, empty());
    const initial = defaultArg(value, isEmpty(items) ? "" : head(items));
    const cv = cval(initial);
    const element = createRadioElement(defaultArg(label, ""), items, initial, cv);
    return Radio_$ctor_Z62DFE0EB(nextWidgetId("radio"), element, cv);
}

/**
 * Creates a date input (ISO `yyyy-mm-dd` value).
 */
export function UI_date_40457300(label, value) {
    const initial = defaultArg(value, "");
    const cv = cval(initial);
    const element = createDateElement(defaultArg(label, ""), initial, cv);
    return DateInput_$ctor_Z62DFE0EB(nextWidgetId("date"), element, cv);
}

/**
 * Creates a button; clicking it increments its adaptive value.
 */
export function UI_button_5CABCA47(label, value) {
    const cv = cval(defaultArg(value, 0));
    const element = createButtonElement(defaultArg(label, "Run"), cv);
    return Button_$ctor_1AEC51B2(nextWidgetId("button"), element, cv);
}

function mountWidgetSlots(container) {
    const slots = container.querySelectorAll("[data-nostoc-widget-slot]");
    for (let index = 0, limit = ((slots.length - 1) | 0); index <= limit; index++) {
        const slot = slots[index];
        let id;
        try {
            id = fromString(slot.getAttribute("data-nostoc-widget-slot"), false, 32);
        }
        catch (matchValue) {
            id = -1;
        }
        let matchValue_1;
        const cell = new FSharpRef(defaultOf());
        matchValue_1 = [tryGetValue(embedRegistry, id, cell), cell.contents];
        let matchResult, widget;
        if (matchValue_1[0]) {
            if (matchValue_1[1] instanceof Widget) {
                matchResult = 0;
                widget = matchValue_1[1];
            }
            else {
                matchResult = 1;
            }
        }
        else {
            matchResult = 1;
        }
        switch (matchResult) {
            case 0: {
                slot.appendChild(Widget__get_Element(widget));
                break;
            }
        }
    }
}

function renderValue(container, value) {
    if (!(value === null || value === undefined)) {
        if (value instanceof Html) {
            const fragment = value;
            const div = (Html__get_Format(fragment) === "markdown") ? createDiv("nostoc-markdown") : createDiv("nostoc-html");
            div.innerHTML = renderHtmlFragment(fragment);
            container.appendChild(div);
        }
        else if (value instanceof Widget) {
            container.appendChild(Widget__get_Element(value));
        }
        else if (value instanceof OutputError) {
            const pre = document.createElement("pre");
            pre.className = "nostoc-error";
            pre.textContent = OutputError__get_Message(value);
            container.appendChild(pre);
        }
        else if (typeof value === "string") {
            const text = value;
            if (trimStart(text).startsWith("<") ? true : (text.indexOf(markerOpen) >= 0)) {
                const div_1 = createDiv("nostoc-html");
                div_1.innerHTML = replaceMarkers(text);
                container.appendChild(div_1);
            }
            else {
                const div_2 = createDiv("nostoc-text");
                div_2.textContent = text;
                container.appendChild(div_2);
            }
        }
        else {
            const pre_1 = document.createElement("pre");
            pre_1.className = "nostoc-value";
            pre_1.textContent = formatValue(value);
            container.appendChild(pre_1);
        }
    }
}

function renderCellKey(key) {
    let matchValue;
    const cell = new FSharpRef(defaultOf());
    matchValue = [tryGetValue(islands, key, cell), cell.contents];
    if (matchValue[0]) {
        let records;
        let matchValue_1;
        const cell_1 = new FSharpRef(defaultOf());
        matchValue_1 = [tryGetValue(outputs, key, cell_1), cell_1.contents];
        records = (matchValue_1[0] ? matchValue_1[1] : []);
        let enumerator = getEnumerator(matchValue[1]);
        try {
            while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
                const island = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
                island.innerHTML = "";
                if (records.length > 0) {
                    const container = createDiv("nostoc-output");
                    let enumerator_1 = getEnumerator(records);
                    try {
                        while (enumerator_1["System.Collections.IEnumerator.MoveNext"]()) {
                            const record = enumerator_1["System.Collections.Generic.IEnumerator`1.get_Current"]();
                            try {
                                renderValue(container, OutputRecord__get_Value(record));
                            }
                            catch (error) {
                                const pre = document.createElement("pre");
                                pre.className = "nostoc-error";
                                pre.textContent = errorText(error);
                                container.appendChild(pre);
                            }
                        }
                    }
                    finally {
                        disposeSafe(enumerator_1);
                    }
                    mountWidgetSlots(container);
                    island.appendChild(container);
                    typesetMath(island);
                }
            }
        }
        finally {
            disposeSafe(enumerator);
        }
    }
}

/**
 * Marks the beginning of a cell module's evaluation. Generated cell modules
 * call this before their bindings so widgets and outputs are attributed to
 * the right cell.
 */
export function enterCell(appId, cellId) {
    currentAppId = appId;
    currentCellId = cellId;
    const key = keyOf(appId, cellId);
    outputs.set(key, []);
    widgetCounters.set(key, 0);
}

/**
 * Sends a value to the current cell's output area. Adaptive values
 * (`AVal`/`cval`, i.e. `adaptive { ... }` results) are subscribed with
 * `AVal.addCallback` and re-render the cell whenever they change.
 */
export function emitOutput(value) {
    if (!(value === null || value === undefined)) {
        const key = keyOf(currentAppId, currentCellId);
        const record = OutputRecord_$ctor_Z721C83C5(key);
        addOutputRecord(key, record);
        if (value != null && typeof value.getValue === 'function' && typeof value.addCallback === 'function') {
            const adaptive = value;
            try {
                OutputRecord__set_Value_4E60E31B(record, AVal.force(adaptive));
            }
            catch (error) {
                OutputRecord__set_Value_4E60E31B(record, OutputError_$ctor_Z721C83C5("Nostoc adaptive error: " + errorText(error)));
            }
            try {
                AVal.addCallback(adaptive, (v) => {
                    OutputRecord__set_Value_4E60E31B(record, v);
                    renderCellKey(key);
                });
            }
            catch (error_1) {
                OutputRecord__set_Value_4E60E31B(record, OutputError_$ctor_Z721C83C5("Nostoc adaptive error: " + errorText(error_1)));
            }
        }
        else {
            OutputRecord__set_Value_4E60E31B(record, value);
        }
    }
}

/**
 * Evaluates an output expression and reports any exception in the cell's
 * output area instead of breaking the whole page.
 */
export function emitOutputSafe(thunk) {
    try {
        emitOutput(thunk());
    }
    catch (error) {
        const key = keyOf(currentAppId, currentCellId);
        const record = OutputRecord_$ctor_Z721C83C5(key);
        addOutputRecord(key, record);
        OutputRecord__set_Value_4E60E31B(record, OutputError_$ctor_Z721C83C5(errorText(error)));
    }
}

/**
 * Appends an error to the current cell's output area.
 */
export function emitError(error) {
    const key = keyOf(currentAppId, currentCellId);
    const record = OutputRecord_$ctor_Z721C83C5(key);
    addOutputRecord(key, record);
    OutputRecord__set_Value_4E60E31B(record, OutputError_$ctor_Z721C83C5(errorText(error)));
}

/**
 * Appends a value to the current cell's output. Equivalent to `emitOutput`.
 */
export function display(value) {
    emitOutput(value);
}

/**
 * Hydrates every `<nostoc-island>` of the page belonging to `appId`.
 */
export function start(appId) {
    const nodes = document.querySelectorAll("nostoc-island");
    for (let index = 0, limit = ((nodes.length - 1) | 0); index <= limit; index++) {
        const element = nodes[index];
        const app = element.getAttribute("data-nostoc-app");
        const cellId = element.getAttribute("data-nostoc-cell");
        if ((app === appId) && !(cellId == null)) {
            const key = keyOf(app, cellId);
            let list_2;
            let matchValue;
            const cell = new FSharpRef(defaultOf());
            matchValue = [tryGetValue(islands, key, cell), cell.contents];
            if (matchValue[0]) {
                list_2 = matchValue[1];
            }
            else {
                const list_1 = [];
                islands.set(key, list_1);
                list_2 = list_1;
            }
            if (!contains(element, list_2, {
                Equals: equals,
                GetHashCode: (x) => (structuralHash(x) | 0),
            })) {
                void (list_2.push(element));
            }
            renderCellKey(key);
        }
    }
}

