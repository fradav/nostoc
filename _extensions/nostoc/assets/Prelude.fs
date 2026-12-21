/// Nostoc prelude and browser runtime.
///
/// Everything in this module is authored in F# and compiled by Fable. The
/// public surface (`UI`, `Layout`, `Plot`, `html`, `md`, `display`) is what
/// cells use; the rest is the in-page runtime: adaptive output subscriptions,
/// widget DOM, island rendering, layout, and SVG plotting.
module Nostoc

open System
open System.Collections.Generic
open System.Text
open System.Text.RegularExpressions
open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom
open Browser.Types
open FSharp.Data.Adaptive

// ---------------------------------------------------------------------------
// Small JS interop helpers
// ---------------------------------------------------------------------------

[<Emit("$0 === null || $0 === undefined")>]
let private isNullish (value: obj) : bool = failwith "JS only"

/// True when the value is an adaptive value (`aval`/`cval` from
/// `@aardworx/wombat.adaptive`, i.e. FSharp.Data.Adaptive on Fable).
[<Emit("$0 != null && typeof $0.getValue === 'function' && typeof $0.addCallback === 'function'")>]
let private isAdaptiveValue (value: obj) : bool = failwith "JS only"

[<Emit("if (window.MathJax && window.MathJax.typesetPromise) { window.MathJax.typesetPromise([$0]).catch(function () {}); }")>]
let private typesetNow (element: HTMLElement) : unit = failwith "JS only"

[<Emit("typeof window.MathJax !== 'undefined' && window.MathJax != null && typeof window.MathJax.typesetPromise === 'function'")>]
let private mathJaxReady () : bool = failwith "JS only"

[<Emit("document.querySelector('script[src*=\"mathjax\"], script[src*=\"MathJax\"], script[id=\"MathJax-script\"]') !== null")>]
let private pageHasMathJax () : bool = failwith "JS only"

[<Emit("setTimeout($0, $1)")>]
let private schedule (callback: unit -> unit) (delayMs: int) : unit = failwith "JS only"

let mutable private pendingMath = ResizeArray<HTMLElement>()
let mutable private mathPollActive = false

let rec private flushPendingMath (remaining: int) : unit =
    if mathJaxReady () then
        mathPollActive <- false
        let pending = pendingMath
        pendingMath <- ResizeArray<HTMLElement>()
        for element in pending do
            typesetNow element
    elif remaining > 0 then
        schedule (fun () -> flushPendingMath (remaining - 1)) 100
    else
        mathPollActive <- false
        pendingMath.Clear()

let private typesetMath (element: HTMLElement) : unit =
    if mathJaxReady () then
        typesetNow element
    elif pageHasMathJax () then
        pendingMath.Add element
        if not mathPollActive then
            mathPollActive <- true
            schedule (fun () -> flushPendingMath 30) 100

// ---------------------------------------------------------------------------
// Embedded-value markers
// ---------------------------------------------------------------------------

let private markerOpen = "\uE000"
let private markerClose = "\uE001"
let private embedRegistry = Dictionary<int, obj>()
let mutable private embedCounter = 0

let private registerEmbed (value: obj) : string =
    embedCounter <- embedCounter + 1
    embedRegistry.[embedCounter] <- value
    markerOpen + string embedCounter + markerClose

// ---------------------------------------------------------------------------
// Public value types
// ---------------------------------------------------------------------------

/// A rendered HTML or Markdown fragment.
type Html internal (content: string, format: string) as this =
    let mutable marker = ""
    member _.Content = content
    member _.Format = format
    member internal _.Marker =
        if marker = "" then marker <- registerEmbed (box this)
        marker
    /// Centers the fragment horizontally.
    member _.Center() : Html = Html("<div class=\"nostoc-center\">" + this.Marker + "</div>", "html")
    /// Right-aligns the fragment horizontally.
    member _.Right() : Html = Html("<div class=\"nostoc-right\">" + this.Marker + "</div>", "html")
    /// Left-aligns the fragment horizontally.
    member _.Left() : Html = Html("<div class=\"nostoc-left\">" + this.Marker + "</div>", "html")
    /// Wraps the fragment in a callout (`neutral`, `info`, `warn`, `success`, `danger`).
    member _.Callout(?kind: string) : Html =
        let k = defaultArg kind "neutral"
        Html("<div class=\"nostoc-callout nostoc-callout-" + k + "\">" + this.Marker + "</div>", "html")
    override _.ToString() = this.Marker

/// Marker base class for reactive UI widgets. The runtime owns the widget DOM
/// and state; F# widgets are handles exposing adaptive values.
[<AbstractClass>]
type Widget internal (id: string, kind: string, element: HTMLElement) as this =
    let mutable marker = ""
    member _.WidgetId = id
    member _.WidgetKind = kind
    member _.Element = element
    member internal _.Marker =
        if marker = "" then marker <- registerEmbed (box this)
        marker
    override _.ToString() = this.Marker

/// Returns raw HTML rendered as-is by the browser runtime.
let html (content: string) : Html = Html(content, "html")

/// Returns Markdown rendered by the browser runtime.
let md (content: string) : Html = Html(content, "markdown")

// ---------------------------------------------------------------------------
// Runtime state
// ---------------------------------------------------------------------------

type private OutputRecord(key: string) =
    let mutable value : obj = null
    member _.Key = key
    member _.Value
        with get() = value
        and set v = value <- v

/// An error produced while evaluating a cell output.
type OutputError internal (message: string) =
    member _.Message = message

let private outputs = Dictionary<string, ResizeArray<OutputRecord>>()
let private islands = Dictionary<string, ResizeArray<HTMLElement>>()
let private widgetCounters = Dictionary<string, int>()
let mutable private currentAppId = ""
let mutable private currentCellId = ""
let mutable private layoutCounter = 0

let private nextLayoutId () : int =
    layoutCounter <- layoutCounter + 1
    layoutCounter

let private keyOf (appId: string) (cellId: string) = appId + "|" + cellId

let private nextWidgetId (kind: string) : string =
    let key = keyOf currentAppId currentCellId
    let count =
        match widgetCounters.TryGetValue key with
        | true, value -> value + 1
        | _ -> 1
    widgetCounters.[key] <- count
    sprintf "%s|%s|%s|%d" currentAppId currentCellId kind count

let private addOutputRecord (key: string) (record: OutputRecord) : unit =
    match outputs.TryGetValue key with
    | true, list -> list.Add record
    | _ ->
        let list = ResizeArray<OutputRecord>()
        list.Add record
        outputs.[key] <- list

let private errorText (error: obj) : string =
    try
        match error with
        | :? exn as ex -> ex.Message
        | _ -> string error
    with _ -> "error"

// ---------------------------------------------------------------------------
// Markdown / value formatting
// ---------------------------------------------------------------------------

let private escapeHtml (value: string) : string =
    value
        .Replace("&", "&amp;")
        .Replace("<", "&lt;")
        .Replace(">", "&gt;")
        .Replace("\"", "&quot;")

let private inlineMarkdown (source: string) : string =
    let mutable text = escapeHtml source
    text <- Regex.Replace(text, @"`([^`]+)`", "<code>$1</code>")
    text <- Regex.Replace(text, @"!\[([^\]]*)\]\(([^)\s]+)\)", "<img src=\"$2\" alt=\"$1\" />")
    text <- Regex.Replace(text, @"\[([^\]]+)\]\(([^)\s]+)\)", "<a href=\"$2\" target=\"_blank\" rel=\"noopener\">$1</a>")
    text <- Regex.Replace(text, @"\*\*([^*]+)\*\*", "<strong>$1</strong>")
    text <- Regex.Replace(text, @"__([^_]+)__", "<strong>$1</strong>")
    text <- Regex.Replace(text, @"~~([^~]+)~~", "<del>$1</del>")
    text <- Regex.Replace(text, @"(^|[^*])\*([^*]+)\*", "$1<em>$2</em>")
    text <- Regex.Replace(text, @"(^|[^_])_([^_]+)_", "$1<em>$2</em>")
    text <- Regex.Replace(text, @"\$\$([\s\S]+?)\$\$", "\\[$1\\]")
    text <- Regex.Replace(text, @"\$([^\$\n]+?)\$", "\\($1\\)")
    text

let private widgetSlot (markerId: int) : string =
    sprintf "<span class=\"nostoc-widget-slot\" data-nostoc-widget-slot=\"%d\"></span>" markerId

let private markerRegex = Regex(markerOpen + "([0-9]+)" + markerClose)

let private isOnlyMarkers (text: string) : bool =
    let mutable rest = text.Trim()
    let mutable ok = true
    while ok && rest.Length > 0 do
        if rest.StartsWith(markerOpen) then
            let closeIndex = rest.IndexOf(markerClose)
            if closeIndex > 0 then
                rest <- rest.Substring(closeIndex + 1).TrimStart()
            else
                ok <- false
        else
            ok <- false
    ok

let rec private replaceMarkers (text: string) : string =
    if text.IndexOf(markerOpen) < 0 then text
    else
        markerRegex.Replace(text, fun (m: Match) ->
            let id =
                try int m.Groups.[1].Value
                with _ -> -1
            match embedRegistry.TryGetValue id with
            | true, (:? Html as fragment) -> renderHtmlFragment fragment
            | true, (:? Widget) -> widgetSlot id
            | _ -> "")

and private renderHtmlFragment (fragment: Html) : string =
    if fragment.Format = "markdown" then renderMarkdown fragment.Content
    else replaceMarkers fragment.Content

and private renderMarkdown (source: string) : string =
    let text = source.Replace("\r\n", "\n").Replace("\r", "\n")
    let lines = text.Split('\n')
    let blocks = ResizeArray<string>()
    let paragraph = ResizeArray<string>()
    let listItems = ResizeArray<string>()
    let codeLines = ResizeArray<string>()
    let mutable listOrdered = false
    let mutable inCode = false
    let mutable fenceChar = '`'
    let mutable fenceLength = 3
    let mutable codeLanguage = ""

    let flushParagraph () =
        if paragraph.Count > 0 then
            let joined = String.concat "\n" paragraph
            if isOnlyMarkers joined then
                blocks.Add(replaceMarkers joined)
            else
                let rendered = (inlineMarkdown joined).Replace("\n", "<br>")
                blocks.Add("<p>" + replaceMarkers rendered + "</p>")
            paragraph.Clear()

    let flushList () =
        if listItems.Count > 0 then
            let items =
                listItems
                |> Seq.map (fun item -> "<li>" + replaceMarkers (inlineMarkdown item) + "</li>")
                |> String.concat ""
            let tag = if listOrdered then "ol" else "ul"
            blocks.Add("<" + tag + ">" + items + "</" + tag + ">")
            listItems.Clear()

    let splitCells (line: string) : string list =
        let trimmed = line.Trim()
        let body =
            let start = if trimmed.StartsWith("|") then 1 else 0
            let stop = if trimmed.EndsWith("|") then trimmed.Length - 1 else trimmed.Length
            if stop > start then trimmed.Substring(start, stop - start) else ""
        body.Split('|')
        |> Array.map (fun cell -> cell.Trim())
        |> Array.toList

    let isSeparatorLine (line: string) : bool =
        let trimmed = line.Trim()
        trimmed.Contains("|") &&
        trimmed.Contains("-") &&
        trimmed |> Seq.forall (fun c -> c = '|' || c = '-' || c = ':' || c = ' ')

    let isTableStart (index: int) : bool =
        index + 1 < lines.Length &&
        lines.[index].Contains("|") &&
        isSeparatorLine lines.[index + 1]

    let parseOrderedItem (line: string) : string option =
        let trimmed = line.Trim()
        let mutable digits = 0
        while digits < trimmed.Length && trimmed.[digits] >= '0' && trimmed.[digits] <= '9' do
            digits <- digits + 1
        if digits > 0 && digits + 1 < trimmed.Length && trimmed.[digits] = '.' && trimmed.[digits + 1] = ' ' then
            Some(trimmed.Substring(digits + 2))
        else
            None

    let isUnorderedItem (trimmed: string) : string option =
        if trimmed.Length > 2 && (trimmed.StartsWith("- ") || trimmed.StartsWith("* ") || trimmed.StartsWith("+ ")) then
            Some(trimmed.Substring(2))
        else
            None

    let mutable index = 0
    while index < lines.Length do
        let line = lines.[index]
        let trimmed = line.Trim()
        if inCode then
            let isClosing =
                trimmed.Length >= fenceLength &&
                trimmed |> Seq.forall (fun c -> c = fenceChar)
            if isClosing then
                let classAttr =
                    if codeLanguage = "" then ""
                    else " class=\"language-" + escapeHtml codeLanguage + "\""
                blocks.Add("<pre><code" + classAttr + ">" + escapeHtml (String.concat "\n" codeLines) + "</code></pre>")
                codeLines.Clear()
                inCode <- false
            else
                codeLines.Add line
            index <- index + 1
        elif trimmed.StartsWith("```") || trimmed.StartsWith("~~~") then
            flushParagraph ()
            flushList ()
            fenceChar <- trimmed.[0]
            let mutable run = 0
            while run < trimmed.Length && trimmed.[run] = fenceChar do
                run <- run + 1
            fenceLength <- run
            codeLanguage <- trimmed.Substring(run).Trim().Split(' ').[0]
            inCode <- true
            index <- index + 1
        elif trimmed.StartsWith("#") then
            let mutable level = 0
            while level < trimmed.Length && trimmed.[level] = '#' do
                level <- level + 1
            if level > 0 && level <= 6 && level < trimmed.Length && trimmed.[level] = ' ' then
                flushParagraph ()
                flushList ()
                let content = trimmed.Substring(level + 1).Trim()
                blocks.Add(
                    sprintf "<h%d>%s</h%d>" level (replaceMarkers (inlineMarkdown content)) level
                )
            else
                paragraph.Add line
            index <- index + 1
        elif trimmed.StartsWith(">") then
            flushParagraph ()
            flushList ()
            let quoted = ResizeArray<string>()
            let mutable continueQuote = true
            while continueQuote && index < lines.Length do
                let q = lines.[index].TrimStart()
                if q.StartsWith(">") then
                    let rest = q.Substring(1)
                    quoted.Add(if rest.StartsWith(" ") then rest.Substring(1) else rest)
                    index <- index + 1
                else
                    continueQuote <- false
            blocks.Add("<blockquote>" + renderMarkdown (String.concat "\n" quoted) + "</blockquote>")
        elif trimmed = "---" || trimmed = "***" || trimmed = "___" then
            flushParagraph ()
            flushList ()
            blocks.Add("<hr>")
            index <- index + 1
        elif isTableStart index then
            flushParagraph ()
            flushList ()
            let header = splitCells lines.[index]
            index <- index + 2
            let rows = ResizeArray<string list>()
            let mutable moreRows = true
            while moreRows && index < lines.Length do
                let rowLine = lines.[index]
                if rowLine.Trim() <> "" && rowLine.Contains("|") then
                    rows.Add(splitCells rowLine)
                    index <- index + 1
                else
                    moreRows <- false
            let headCells =
                header
                |> List.map (fun cell -> "<th>" + replaceMarkers (inlineMarkdown cell) + "</th>")
                |> String.concat ""
            let bodyRows =
                rows
                |> Seq.map (fun cells ->
                    let tds =
                        cells
                        |> List.map (fun cell -> "<td>" + replaceMarkers (inlineMarkdown cell) + "</td>")
                        |> String.concat ""
                    "<tr>" + tds + "</tr>")
                |> String.concat ""
            blocks.Add("<table><thead><tr>" + headCells + "</tr></thead><tbody>" + bodyRows + "</tbody></table>")
        elif parseOrderedItem line |> Option.isSome then
            flushParagraph ()
            if listItems.Count > 0 && not listOrdered then flushList ()
            listOrdered <- true
            listItems.Add((parseOrderedItem line).Value)
            index <- index + 1
        elif isUnorderedItem trimmed |> Option.isSome then
            flushParagraph ()
            if listItems.Count > 0 && listOrdered then flushList ()
            listOrdered <- false
            listItems.Add((isUnorderedItem trimmed).Value)
            index <- index + 1
        elif trimmed = "" then
            flushParagraph ()
            flushList ()
            index <- index + 1
        else
            paragraph.Add line
            index <- index + 1

    if inCode then
        blocks.Add("<pre><code>" + escapeHtml (String.concat "\n" codeLines) + "</code></pre>")
    flushParagraph ()
    flushList ()
    String.concat "\n" blocks

let private formatValue (value: obj) : string =
    try sprintf "%A" value
    with _ -> string value

let rec private renderObjectToHtml (value: obj) : string =
    if isNullish value then ""
    else
        match value with
        | :? Html as fragment -> renderHtmlFragment fragment
        | :? Widget as widget -> widget.Marker
        | :? string as text -> "<span class=\"nostoc-text\">" + escapeHtml text + "</span>"
        | _ ->
            if isAdaptiveValue value then
                try renderObjectToHtml (AVal.force (unbox<aval<obj>> value))
                with _ -> "<pre class=\"nostoc-value\">" + escapeHtml (formatValue value) + "</pre>"
            else
                "<pre class=\"nostoc-value\">" + escapeHtml (formatValue value) + "</pre>"

// ---------------------------------------------------------------------------
// Layout
// ---------------------------------------------------------------------------

let private cssJustify (value: string) : string =
    match value with
    | "start" -> "flex-start"
    | "end" -> "flex-end"
    | "center" -> "center"
    | "space-between" -> "space-between"
    | "space-around" -> "space-around"
    | other -> other

let private cssAlign (value: string) : string =
    match value with
    | "start" -> "flex-start"
    | "end" -> "flex-end"
    | "center" -> "center"
    | "stretch" -> "stretch"
    | other -> other

/// Layout helpers: stacks, accordions, tabs, callouts, and trees.
type Layout =
    /// Arranges items in a row.
    static member hstack(items: obj list, ?justify: string, ?align: string, ?gap: float, ?wrap: bool) : Html =
        let style =
            sprintf
                "justify-content:%s;align-items:%s;gap:%.2frem;flex-wrap:%s"
                (cssJustify (defaultArg justify "start"))
                (cssAlign (defaultArg align "center"))
                (defaultArg gap 0.5)
                (if defaultArg wrap false then "wrap" else "nowrap")
        let inner = items |> List.map renderObjectToHtml |> String.concat ""
        Html("<div class=\"nostoc-hstack\" style=\"" + style + "\">" + inner + "</div>", "html")

    /// Arranges items in a column.
    static member vstack(items: obj list, ?justify: string, ?align: string, ?gap: float) : Html =
        let style =
            sprintf
                "justify-content:%s;align-items:%s;gap:%.2frem"
                (cssJustify (defaultArg justify "start"))
                (cssAlign (defaultArg align "stretch"))
                (defaultArg gap 0.5)
        let inner = items |> List.map renderObjectToHtml |> String.concat ""
        Html("<div class=\"nostoc-vstack\" style=\"" + style + "\">" + inner + "</div>", "html")

    /// Creates collapsible items. Only one item is open at a time unless
    /// `multiple` is true.
    static member accordion(items: (string * obj) list, ?multiple: bool) : Html =
        let multiple = defaultArg multiple false
        let name =
            if multiple then ""
            else sprintf " name=\"nostoc-accordion-%d\"" (nextLayoutId ())
        let parts =
            items
            |> List.map (fun (title, content) ->
                sprintf
                    "<details class=\"nostoc-accordion-item\"%s><summary>%s</summary><div class=\"nostoc-accordion-body\">%s</div></details>"
                    name
                    (inlineMarkdown title)
                    (renderObjectToHtml content))
            |> String.concat ""
        Html("<div class=\"nostoc-accordion\">" + parts + "</div>", "html")

    /// Displays items in tabs.
    static member tabs(items: (string * obj) list) : Html =
        let groupId = nextLayoutId ()
        let radios =
            items
            |> List.mapi (fun index _ ->
                let id = sprintf "nostoc-tab-%d-%d" groupId index
                let checkedAttr = if index = 0 then " checked" else ""
                sprintf "<input type=\"radio\" class=\"nostoc-tab-radio\" name=\"nostoc-tab-group-%d\" id=\"%s\"%s />" groupId id checkedAttr)
            |> String.concat ""
        let labels =
            items
            |> List.mapi (fun index (title, _) ->
                let id = sprintf "nostoc-tab-%d-%d" groupId index
                sprintf "<label for=\"%s\">%s</label>" id (inlineMarkdown title))
            |> String.concat ""
        let panels =
            items
            |> List.map (fun (_, content) ->
                sprintf "<div class=\"nostoc-tab-panel\">%s</div>" (renderObjectToHtml content))
            |> String.concat ""
        Html(
            "<div class=\"nostoc-tabs\">" + radios +
            "<div class=\"nostoc-tab-labels\">" + labels + "</div>" +
            "<div class=\"nostoc-tab-panels\">" + panels + "</div></div>",
            "html")

    /// Wraps content in a callout box.
    static member callout(content: obj, ?kind: string) : Html =
        let k = defaultArg kind "neutral"
        Html("<div class=\"nostoc-callout nostoc-callout-" + k + "\">" + renderObjectToHtml content + "</div>", "html")

    /// Displays a nested value as a formatted tree.
    static member tree(value: obj) : Html =
        Html("<pre class=\"nostoc-tree\">" + escapeHtml (formatValue value) + "</pre>", "html")

/// Arranges items in a row.
let hstack (items: obj list) : Html = Layout.hstack items

/// Arranges items in a column.
let vstack (items: obj list) : Html = Layout.vstack items

/// Creates collapsible items.
let accordion (items: (string * obj) list) : Html = Layout.accordion items

/// Displays items in tabs.
let tabs (items: (string * obj) list) : Html = Layout.tabs items

/// Wraps content in a callout box.
let callout (kind: string) (content: obj) : Html = Layout.callout(content, kind)

// ---------------------------------------------------------------------------
// Plotting (SVG)
// ---------------------------------------------------------------------------

let private svgNumber (value: float) : string =
    if Double.IsNaN value || Double.IsInfinity value then "0"
    else
        let rounded = Math.Round(value * 1000.0) / 1000.0
        let text = string rounded
        if text = "-0" then "0" else text

type private PlotBounds = { MinX: float; MaxX: float; MinY: float; MaxY: float }

let private plotBounds (points: (float * float) list) : PlotBounds =
    match points with
    | [] -> { MinX = 0.0; MaxX = 1.0; MinY = 0.0; MaxY = 1.0 }
    | _ ->
        let xs = points |> List.map fst
        let ys = points |> List.map snd
        let minX = List.min xs
        let maxX = List.max xs
        let minY = List.min ys
        let maxY = List.max ys
        let padX = if maxX - minX = 0.0 then 1.0 else 0.0
        let padY = if maxY - minY = 0.0 then 1.0 else 0.0
        { MinX = minX - padX; MaxX = maxX + padX; MinY = minY - padY; MaxY = maxY + padY }

let private plotFrame
    (width: int)
    (height: int)
    (title: string)
    (minX: float)
    (maxX: float)
    (minY: float)
    (maxY: float)
    (draw: (float -> float) -> (float -> float) -> string)
    : string =
    let left = 48.0
    let right = float width - 16.0
    let top = if title = "" then 16.0 else 34.0
    let bottom = float height - 32.0
    let plotWidth = max 1.0 (right - left)
    let plotHeight = max 1.0 (bottom - top)
    let spanX = if maxX - minX = 0.0 then 1.0 else maxX - minX
    let spanY = if maxY - minY = 0.0 then 1.0 else maxY - minY
    let sx (x: float) = left + (x - minX) / spanX * plotWidth
    let sy (y: float) = bottom - (y - minY) / spanY * plotHeight
    let sb = StringBuilder()
    sb.Append(sprintf "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 %d %d\" class=\"nostoc-plot\" role=\"img\">" width height) |> ignore
    if title <> "" then
        sb.Append(sprintf "<text x=\"%s\" y=\"20\" class=\"nostoc-plot-title\" text-anchor=\"middle\">%s</text>" (svgNumber (float width / 2.0)) (escapeHtml title)) |> ignore
    for i in 0 .. 4 do
        let t = float i / 4.0
        let value = minY + t * spanY
        let y = sy value
        sb.Append(sprintf "<line x1=\"%s\" y1=\"%s\" x2=\"%s\" y2=\"%s\" class=\"nostoc-plot-grid\" />" (svgNumber left) (svgNumber y) (svgNumber right) (svgNumber y)) |> ignore
        sb.Append(sprintf "<text x=\"%s\" y=\"%s\" class=\"nostoc-plot-tick\" text-anchor=\"end\">%s</text>" (svgNumber (left - 6.0)) (svgNumber (y + 3.0)) (escapeHtml (svgNumber value))) |> ignore
    for i in 0 .. 4 do
        let t = float i / 4.0
        let value = minX + t * spanX
        let x = sx value
        sb.Append(sprintf "<text x=\"%s\" y=\"%s\" class=\"nostoc-plot-tick\" text-anchor=\"middle\">%s</text>" (svgNumber x) (svgNumber (bottom + 16.0)) (escapeHtml (svgNumber value))) |> ignore
    sb.Append(sprintf "<line x1=\"%s\" y1=\"%s\" x2=\"%s\" y2=\"%s\" class=\"nostoc-plot-axis\" />" (svgNumber left) (svgNumber bottom) (svgNumber right) (svgNumber bottom)) |> ignore
    sb.Append(sprintf "<line x1=\"%s\" y1=\"%s\" x2=\"%s\" y2=\"%s\" class=\"nostoc-plot-axis\" />" (svgNumber left) (svgNumber top) (svgNumber left) (svgNumber bottom)) |> ignore
    sb.Append(draw sx sy) |> ignore
    sb.Append("</svg>") |> ignore
    sb.ToString()

let private renderLinePlot (points: (float * float) list) (width: int) (height: int) (title: string) : string =
    let b = plotBounds points
    plotFrame width height title b.MinX b.MaxX b.MinY b.MaxY (fun sx sy ->
        if points.IsEmpty then ""
        else
            let path =
                points
                |> List.map (fun (x, y) -> sprintf "%s,%s" (svgNumber (sx x)) (svgNumber (sy y)))
                |> String.concat " "
            sprintf "<polyline fill=\"none\" stroke=\"#2563eb\" stroke-width=\"2\" points=\"%s\" />" path)

let private renderScatterPlot (points: (float * float) list) (width: int) (height: int) (title: string) : string =
    let b = plotBounds points
    plotFrame width height title b.MinX b.MaxX b.MinY b.MaxY (fun sx sy ->
        points
        |> List.map (fun (x, y) ->
            sprintf "<circle cx=\"%s\" cy=\"%s\" r=\"3\" fill=\"#2563eb\" />" (svgNumber (sx x)) (svgNumber (sy y)))
        |> String.concat "")

let private renderBarPlot (labels: string list) (values: float list) (width: int) (height: int) (title: string) : string =
    let count = min labels.Length values.Length
    if count = 0 then
        plotFrame width height title 0.0 1.0 0.0 1.0 (fun _ _ -> "")
    else
        let minValue = min 0.0 (values |> List.truncate count |> List.min)
        let maxValue = max 0.0 (values |> List.truncate count |> List.max)
        let topValue = if maxValue = minValue then minValue + 1.0 else maxValue
        plotFrame width height title 0.0 (float count) minValue topValue (fun sx sy ->
            let zeroY = sy 0.0
            let bottomY = sy minValue
            let sb = StringBuilder()
            for i in 0 .. count - 1 do
                let value = List.item i values
                let x0 = sx (float i)
                let x1 = sx (float (i + 1))
                let slot = x1 - x0
                let barWidth = max 2.0 (slot * 0.7)
                let x = x0 + (slot - barWidth) / 2.0
                let y = sy value
                let barTop = min y zeroY
                let barHeight = max 1.0 (abs (zeroY - y))
                sb.Append(sprintf "<rect x=\"%s\" y=\"%s\" width=\"%s\" height=\"%s\" fill=\"#60a5fa\" />" (svgNumber x) (svgNumber barTop) (svgNumber barWidth) (svgNumber barHeight)) |> ignore
                let label = List.item i labels
                sb.Append(sprintf "<text x=\"%s\" y=\"%s\" class=\"nostoc-plot-tick\" text-anchor=\"middle\">%s</text>" (svgNumber (x0 + slot / 2.0)) (svgNumber (bottomY + 16.0)) (escapeHtml label)) |> ignore
            sb.ToString())

/// SVG plotting helpers. Plots are plain `Html` fragments and work inside
/// `md` interpolation, layouts, and adaptive outputs.
type Plot =
    /// A line chart over (x, y) points.
    static member line(points: (float * float) list, ?width: int, ?height: int, ?title: string) : Html =
        Html(renderLinePlot points (defaultArg width 640) (defaultArg height 360) (defaultArg title ""), "html")

    /// A scatter chart over (x, y) points.
    static member scatter(points: (float * float) list, ?width: int, ?height: int, ?title: string) : Html =
        Html(renderScatterPlot points (defaultArg width 640) (defaultArg height 360) (defaultArg title ""), "html")

    /// A bar chart over labelled values.
    static member bars(labels: string list, values: float list, ?width: int, ?height: int, ?title: string) : Html =
        Html(renderBarPlot labels values (defaultArg width 640) (defaultArg height 360) (defaultArg title ""), "html")

// ---------------------------------------------------------------------------
// Widgets
// ---------------------------------------------------------------------------

let private createDiv (className: string) : HTMLElement =
    let element = document.createElement("div")
    element.className <- className
    element

let private createSpan (className: string) (text: string) : HTMLElement =
    let element = document.createElement("span")
    element.className <- className
    element.textContent <- text
    element

let private createInput (kind: string) : HTMLInputElement =
    let input = document.createElement("input") :?> HTMLInputElement
    input.setAttribute("type", kind)
    input

let private createSliderElement (label: string) (min: int) (max: int) (step: int) (initial: int) (cv: cval<int>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-slider"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let input = createInput "range"
    input.min <- string min
    input.max <- string max
    input.step <- string step
    input.value <- string initial
    let valueEl = createSpan "nostoc-widget-value" (string initial)
    input.addEventListener("input", fun _ ->
        let value = int input.value
        valueEl.textContent <- string value
        transact (fun () -> cv.Value <- value))
    wrapper.appendChild(input) |> ignore
    wrapper.appendChild(valueEl) |> ignore
    wrapper

let private createFloatSliderElement (label: string) (min: float) (max: float) (step: float) (initial: float) (cv: cval<float>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-slider"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let input = createInput "range"
    input.min <- string min
    input.max <- string max
    input.step <- string step
    input.value <- string initial
    let valueEl = createSpan "nostoc-widget-value" (string initial)
    input.addEventListener("input", fun _ ->
        let value = float input.value
        valueEl.textContent <- string value
        transact (fun () -> cv.Value <- value))
    wrapper.appendChild(input) |> ignore
    wrapper.appendChild(valueEl) |> ignore
    wrapper

let private createNumberElement (label: string) (min: float) (max: float) (step: float) (initial: float) (cv: cval<float>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-number"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let input = createInput "number"
    input.min <- string min
    input.max <- string max
    input.step <- string step
    input.value <- string initial
    input.addEventListener("input", fun _ ->
        try
            let value = float input.value
            if not (Double.IsNaN value) then
                transact (fun () -> cv.Value <- value)
        with _ -> ())
    wrapper.appendChild(input) |> ignore
    wrapper

let private createTextElement (label: string) (initial: string) (placeholder: string) (cv: cval<string>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-text"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let input = createInput "text"
    input.value <- initial
    if placeholder <> "" then input.placeholder <- placeholder
    input.addEventListener("input", fun _ ->
        transact (fun () -> cv.Value <- input.value))
    wrapper.appendChild(input) |> ignore
    wrapper

let private createTextAreaElement (label: string) (initial: string) (placeholder: string) (cv: cval<string>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-textarea"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let input = document.createElement("textarea") :?> HTMLTextAreaElement
    input.value <- initial
    if placeholder <> "" then input.placeholder <- placeholder
    input.addEventListener("input", fun _ ->
        transact (fun () -> cv.Value <- input.value))
    wrapper.appendChild(input) |> ignore
    wrapper

let private createCheckboxElement (label: string) (initial: bool) (className: string) (cv: cval<bool>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget " + className
    let input = createInput "checkbox"
    input.checked <- initial
    input.addEventListener("change", fun _ ->
        transact (fun () -> cv.Value <- input.checked))
    wrapper.appendChild(input) |> ignore
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    wrapper

let private createDropdownElement (label: string) (options: string list) (initial: string) (cv: cval<string>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-dropdown"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let select = document.createElement("select") :?> HTMLSelectElement
    for item in options do
        let option = document.createElement("option") :?> HTMLOptionElement
        option.value <- item
        option.textContent <- item
        select.appendChild(option) |> ignore
    select.value <- initial
    select.addEventListener("change", fun _ ->
        transact (fun () -> cv.Value <- select.value))
    wrapper.appendChild(select) |> ignore
    wrapper

let private createRadioElement (label: string) (options: string list) (initial: string) (cv: cval<string>) : HTMLElement =
    let wrapper = document.createElement("div")
    wrapper.className <- "nostoc-widget nostoc-widget-radio"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let group = createDiv "nostoc-widget-options"
    let name = sprintf "nostoc-radio-%d" (nextLayoutId ())
    for item in options do
        let optionLabel = document.createElement("label")
        optionLabel.className <- "nostoc-widget-option"
        let input = createInput "radio"
        input.setAttribute("name", name)
        input.setAttribute("value", item)
        input.checked <- (item = initial)
        input.addEventListener("change", fun _ ->
            if input.checked then
                transact (fun () -> cv.Value <- item))
        optionLabel.appendChild(input) |> ignore
        optionLabel.appendChild(createSpan "nostoc-widget-option-label" item) |> ignore
        group.appendChild(optionLabel) |> ignore
    wrapper.appendChild(group) |> ignore
    wrapper

let private createDateElement (label: string) (initial: string) (cv: cval<string>) : HTMLElement =
    let wrapper = document.createElement("label")
    wrapper.className <- "nostoc-widget nostoc-widget-date"
    if label <> "" then
        wrapper.appendChild(createSpan "nostoc-widget-label" label) |> ignore
    let input = createInput "date"
    input.value <- initial
    input.addEventListener("input", fun _ ->
        transact (fun () -> cv.Value <- input.value))
    input.addEventListener("change", fun _ ->
        transact (fun () -> cv.Value <- input.value))
    wrapper.appendChild(input) |> ignore
    wrapper

let private createButtonElement (label: string) (cv: cval<int>) : HTMLElement =
    let button = document.createElement("button") :?> HTMLButtonElement
    button.setAttribute("type", "button")
    button.textContent <- label
    button.addEventListener("click", fun _ ->
        transact (fun () -> cv.Value <- cv.Value + 1))
    button

/// A range slider whose value is an adaptive integer.
type Slider internal (id: string, element: HTMLElement, value: cval<int>) =
    inherit Widget(id, "slider", element)
    /// Current slider value.
    member _.Value : aval<int> = value :> aval<int>

/// A range slider whose value is an adaptive float.
type FloatSlider internal (id: string, element: HTMLElement, value: cval<float>) =
    inherit Widget(id, "float-slider", element)
    /// Current slider value.
    member _.Value : aval<float> = value :> aval<float>

/// A numeric input whose value is an adaptive float.
type Number internal (id: string, element: HTMLElement, value: cval<float>) =
    inherit Widget(id, "number", element)
    /// Current numeric value.
    member _.Value : aval<float> = value :> aval<float>

/// A single-line text input.
type TextInput internal (id: string, element: HTMLElement, value: cval<string>) =
    inherit Widget(id, "text", element)
    /// Current text value.
    member _.Value : aval<string> = value :> aval<string>

/// A multi-line text input.
type TextArea internal (id: string, element: HTMLElement, value: cval<string>) =
    inherit Widget(id, "textarea", element)
    /// Current text value.
    member _.Value : aval<string> = value :> aval<string>

/// A checkbox.
type Checkbox internal (id: string, element: HTMLElement, value: cval<bool>) =
    inherit Widget(id, "checkbox", element)
    /// Current checked state.
    member _.Value : aval<bool> = value :> aval<bool>

/// A toggle switch.
type Switch internal (id: string, element: HTMLElement, value: cval<bool>) =
    inherit Widget(id, "switch", element)
    /// Current switch state.
    member _.Value : aval<bool> = value :> aval<bool>

/// A dropdown selecting one string option.
type Dropdown internal (id: string, element: HTMLElement, value: cval<string>) =
    inherit Widget(id, "dropdown", element)
    /// Current selected option.
    member _.Value : aval<string> = value :> aval<string>

/// A radio group selecting one string option.
type Radio internal (id: string, element: HTMLElement, value: cval<string>) =
    inherit Widget(id, "radio", element)
    /// Current selected option.
    member _.Value : aval<string> = value :> aval<string>

/// A date input whose value is an ISO date string.
type DateInput internal (id: string, element: HTMLElement, value: cval<string>) =
    inherit Widget(id, "date", element)
    /// Current date (`yyyy-mm-dd`).
    member _.Value : aval<string> = value :> aval<string>

/// A button; its value counts clicks.
type Button internal (id: string, element: HTMLElement, value: cval<int>) =
    inherit Widget(id, "button", element)
    /// Number of times the button was clicked.
    member _.Value : aval<int> = value :> aval<int>

/// Constructors for reactive UI widgets.
type UI =
    /// Creates a slider; interacting with it updates its adaptive value.
    static member slider(?min: int, ?max: int, ?step: int, ?label: string, ?value: int) : Slider =
        let lo = defaultArg min 0
        let hi = defaultArg max 100
        let initial = defaultArg value lo
        let cv = cval initial
        let element =
            createSliderElement
                (defaultArg label "")
                lo
                hi
                (defaultArg step 1)
                initial
                cv
        Slider(nextWidgetId "slider", element, cv)

    /// Creates a slider over floats.
    static member floatSlider(?min: float, ?max: float, ?step: float, ?label: string, ?value: float) : FloatSlider =
        let lo = defaultArg min 0.0
        let hi = defaultArg max 1.0
        let initial = defaultArg value lo
        let cv = cval initial
        let element =
            createFloatSliderElement
                (defaultArg label "")
                lo
                hi
                (defaultArg step 0.1)
                initial
                cv
        FloatSlider(nextWidgetId "float-slider", element, cv)

    /// Creates a numeric input.
    static member number(?min: float, ?max: float, ?step: float, ?label: string, ?value: float) : Number =
        let initial = defaultArg value 0.0
        let cv = cval initial
        let element =
            createNumberElement
                (defaultArg label "")
                (defaultArg min 0.0)
                (defaultArg max 100.0)
                (defaultArg step 1.0)
                initial
                cv
        Number(nextWidgetId "number", element, cv)

    /// Creates a text input.
    static member text(?label: string, ?value: string, ?placeholder: string) : TextInput =
        let initial = defaultArg value ""
        let cv = cval initial
        let element =
            createTextElement
                (defaultArg label "")
                initial
                (defaultArg placeholder "")
                cv
        TextInput(nextWidgetId "text", element, cv)

    /// Creates a multi-line text input.
    static member textArea(?label: string, ?value: string, ?placeholder: string) : TextArea =
        let initial = defaultArg value ""
        let cv = cval initial
        let element =
            createTextAreaElement
                (defaultArg label "")
                initial
                (defaultArg placeholder "")
                cv
        TextArea(nextWidgetId "textarea", element, cv)

    /// Creates a checkbox.
    static member checkbox(?label: string, ?value: bool) : Checkbox =
        let initial = defaultArg value false
        let cv = cval initial
        let element = createCheckboxElement (defaultArg label "") initial "nostoc-widget-checkbox" cv
        Checkbox(nextWidgetId "checkbox", element, cv)

    /// Creates a toggle switch.
    static member switch(?label: string, ?value: bool) : Switch =
        let initial = defaultArg value false
        let cv = cval initial
        let element = createCheckboxElement (defaultArg label "") initial "nostoc-widget-switch" cv
        Switch(nextWidgetId "switch", element, cv)

    /// Creates a dropdown over the given string options.
    static member dropdown(?options: string list, ?value: string, ?label: string) : Dropdown =
        let items = defaultArg options []
        let initial =
            defaultArg value (if items.IsEmpty then "" else List.head items)
        let cv = cval initial
        let element =
            createDropdownElement (defaultArg label "") items initial cv
        Dropdown(nextWidgetId "dropdown", element, cv)

    /// Creates a radio group over the given string options.
    static member radio(?options: string list, ?value: string, ?label: string) : Radio =
        let items = defaultArg options []
        let initial =
            defaultArg value (if items.IsEmpty then "" else List.head items)
        let cv = cval initial
        let element = createRadioElement (defaultArg label "") items initial cv
        Radio(nextWidgetId "radio", element, cv)

    /// Creates a date input (ISO `yyyy-mm-dd` value).
    static member date(?label: string, ?value: string) : DateInput =
        let initial = defaultArg value ""
        let cv = cval initial
        let element = createDateElement (defaultArg label "") initial cv
        DateInput(nextWidgetId "date", element, cv)

    /// Creates a button; clicking it increments its adaptive value.
    static member button(?label: string, ?value: int) : Button =
        let cv = cval (defaultArg value 0)
        let element = createButtonElement (defaultArg label "Run") cv
        Button(nextWidgetId "button", element, cv)

// ---------------------------------------------------------------------------
// Output rendering
// ---------------------------------------------------------------------------

let private mountWidgetSlots (container: HTMLElement) : unit =
    let slots = container.querySelectorAll("[data-nostoc-widget-slot]")
    for index in 0 .. int slots.length - 1 do
        let slot = slots.[index] :?> HTMLElement
        let id =
            try int (slot.getAttribute("data-nostoc-widget-slot"))
            with _ -> -1
        match embedRegistry.TryGetValue id with
        | true, (:? Widget as widget) ->
            slot.appendChild(widget.Element) |> ignore
        | _ -> ()

let private renderValue (container: HTMLElement) (value: obj) : unit =
    if not (isNullish value) then
        match value with
        | :? Html as fragment ->
            let div =
                if fragment.Format = "markdown" then createDiv "nostoc-markdown"
                else createDiv "nostoc-html"
            div.innerHTML <- renderHtmlFragment fragment
            container.appendChild(div) |> ignore
        | :? Widget as widget ->
            container.appendChild(widget.Element) |> ignore
        | :? OutputError as error ->
            let pre = document.createElement("pre") :?> HTMLElement
            pre.className <- "nostoc-error"
            pre.textContent <- error.Message
            container.appendChild(pre) |> ignore
        | :? string as text ->
            if text.TrimStart().StartsWith("<") || text.IndexOf(markerOpen) >= 0 then
                let div = createDiv "nostoc-html"
                div.innerHTML <- replaceMarkers text
                container.appendChild(div) |> ignore
            else
                let div = createDiv "nostoc-text"
                div.textContent <- text
                container.appendChild(div) |> ignore
        | _ ->
            let pre = document.createElement("pre") :?> HTMLElement
            pre.className <- "nostoc-value"
            pre.textContent <- formatValue value
            container.appendChild(pre) |> ignore

let private renderCellKey (key: string) : unit =
    match islands.TryGetValue key with
    | true, elements ->
        let records =
            match outputs.TryGetValue key with
            | true, list -> list
            | _ -> ResizeArray<OutputRecord>()
        for island in elements do
            island.innerHTML <- ""
            if records.Count > 0 then
                let container = createDiv "nostoc-output"
                for record in records do
                    try
                        renderValue container record.Value
                    with error ->
                        let pre = document.createElement("pre") :?> HTMLElement
                        pre.className <- "nostoc-error"
                        pre.textContent <- errorText (box error)
                        container.appendChild(pre) |> ignore
                mountWidgetSlots container
                island.appendChild(container) |> ignore
                typesetMath island
    | _ -> ()

// ---------------------------------------------------------------------------
// Cell lifecycle
// ---------------------------------------------------------------------------

/// Marks the beginning of a cell module's evaluation. Generated cell modules
/// call this before their bindings so widgets and outputs are attributed to
/// the right cell.
let enterCell (appId: string) (cellId: string) : unit =
    currentAppId <- appId
    currentCellId <- cellId
    let key = keyOf appId cellId
    outputs.[key] <- ResizeArray<OutputRecord>()
    widgetCounters.[key] <- 0

/// Sends a value to the current cell's output area. Adaptive values
/// (`AVal`/`cval`, i.e. `adaptive { ... }` results) are subscribed with
/// `AVal.addCallback` and re-render the cell whenever they change.
let emitOutput (value: obj) : unit =
    if not (isNullish value) then
        let key = keyOf currentAppId currentCellId
        let record = OutputRecord(key)
        addOutputRecord key record
        if isAdaptiveValue value then
            let adaptive = unbox<aval<obj>> value
            try
                record.Value <- AVal.force adaptive
            with error ->
                record.Value <- box (OutputError("Nostoc adaptive error: " + errorText (box error)))
            try
                AVal.addCallback
                    (fun (v: obj) ->
                        record.Value <- v
                        renderCellKey key)
                    adaptive
                |> ignore
            with error ->
                record.Value <- box (OutputError("Nostoc adaptive error: " + errorText (box error)))
        else
            record.Value <- value

/// Evaluates an output expression and reports any exception in the cell's
/// output area instead of breaking the whole page.
let emitOutputSafe (thunk: unit -> obj) : unit =
    try
        emitOutput (thunk ())
    with error ->
        let key = keyOf currentAppId currentCellId
        let record = OutputRecord(key)
        addOutputRecord key record
        record.Value <- box (OutputError(errorText (box error)))

/// Appends an error to the current cell's output area.
let emitError (error: obj) : unit =
    let key = keyOf currentAppId currentCellId
    let record = OutputRecord(key)
    addOutputRecord key record
    record.Value <- box (OutputError(errorText error))

/// Appends a value to the current cell's output. Equivalent to `emitOutput`.
let display (value: obj) : unit = emitOutput value

/// Hydrates every `<nostoc-island>` of the page belonging to `appId`.
let start (appId: string) : unit =
    let nodes = document.querySelectorAll("nostoc-island")
    for index in 0 .. int nodes.length - 1 do
        let element = nodes.[index] :?> HTMLElement
        let app = element.getAttribute("data-nostoc-app")
        let cellId = element.getAttribute("data-nostoc-cell")
        if app = appId && not (isNull cellId) then
            let key = keyOf app cellId
            let list =
                match islands.TryGetValue key with
                | true, list -> list
                | _ ->
                    let list = ResizeArray<HTMLElement>()
                    islands.[key] <- list
                    list
            if not (list.Contains element) then
                list.Add element
            renderCellKey key
