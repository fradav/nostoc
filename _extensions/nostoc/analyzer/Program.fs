// Nostoc cell analyzer.
//
// Reads a JSON document describing the F# cells of one Quarto page, parses
// each cell with FSharp.Compiler.Service, and emits one F# module per cell.
// The module keeps the authored declarations in source order, opens `Nostoc`
// and the previous cell modules, marks its cell identity with
// `Nostoc.enterCell`, and emits its trailing expression with
// `Nostoc.emitOutput`. Reactivity is provided by FSharp.Data.Adaptive in the
// prelude/runtime, so no cell re-execution machinery is generated.
module NostocAnalyzer

open System
open System.Text
open System.Text.Json
open System.Text.Json.Nodes
open FSharp.Compiler.CodeAnalysis
open FSharp.Compiler.Diagnostics
open FSharp.Compiler.Text
open FSharp.Compiler.Syntax

type CellInput = {
    Index: int
    AppId: string
    CellId: string
    Module: string
    Source: string
    Enabled: bool
}

type CellOutput = {
    Index: int
    Module: string
    Code: string
    Defs: string list
}

let private lineStarts (source: string) : int[] =
    let starts = ResizeArray<int>()
    starts.Add(0)
    for i in 0 .. source.Length - 1 do
        if source.[i] = '\n' then starts.Add(i + 1)
    starts.ToArray()

let private sliceRange (source: string) (starts: int[]) (r: range) : string =
    if r.StartLine <= 0 || r.EndLine <= 0 then
        ""
    else
        let startLineIndex = r.StartLine - 1
        let endLineIndex = r.EndLine - 1
        if startLineIndex >= starts.Length then
            ""
        else
            let start = starts.[startLineIndex] + r.StartColumn
            let stopLineStart =
                if endLineIndex < starts.Length then starts.[endLineIndex]
                else source.Length
            let stop = min source.Length (stopLineStart + r.EndColumn)
            if start < 0 || stop <= start || start > source.Length then ""
            else source.Substring(start, stop - start).TrimEnd()

let private rangeLabel (r: range) : string =
    sprintf "%d:%d" r.StartLine (r.StartColumn + 1)

let private collectNames (pat: SynPat) : string list =
    let rec go (p: SynPat) : string list =
        match p with
        | SynPat.Named(SynIdent(id, _), _, _, _) -> [ id.idText ]
        | SynPat.Typed(inner, _, _) -> go inner
        | SynPat.Paren(inner, _) -> go inner
        | SynPat.Tuple(_, pats, _, _) -> pats |> List.collect go
        | SynPat.Ands(pats, _) -> pats |> List.collect go
        | SynPat.As(lhs, rhs, _) -> go lhs @ go rhs
        | SynPat.Wild _ -> []
        | _ -> []
    go pat

let private diagnosticText (source: string) (starts: int[]) (d: FSharpDiagnostic) : string =
    let text = sliceRange source starts d.Range
    let excerpt =
        if text.Length > 120 then text.Substring(0, 117) + "..."
        else text
    sprintf "%s: %s (%s)" (rangeLabel d.Range) d.Message excerpt

let private fsharpString (value: string) : string =
    let sb = StringBuilder()
    sb.Append('"') |> ignore
    for c in value do
        match c with
        | '\\' -> sb.Append("\\\\") |> ignore
        | '"' -> sb.Append("\\\"") |> ignore
        | '\n' -> sb.Append("\\n") |> ignore
        | '\r' -> sb.Append("\\r") |> ignore
        | '\t' -> sb.Append("\\t") |> ignore
        | _ -> sb.Append(c) |> ignore
    sb.Append('"') |> ignore
    sb.ToString()

type private CellBuilder(moduleName: string, priorModules: string list, appId: string, cellId: string, source: string, starts: int[], enabled: bool) =
    let opens = ResizeArray<string>()
    let body = ResizeArray<string>()
    let defs = ResizeArray<string>()
    let mutable error: string option = None

    let processDecl (isLast: bool) (decl: SynModuleDecl) =
        match decl with
        | SynModuleDecl.Open(_, _) ->
            opens.Add(sliceRange source starts decl.Range)
        | SynModuleDecl.Let(_, bindings, _, _) ->
            for b in bindings do
                let (SynBinding(_, _, _, _, _, _, _, headPat, _, _, _, _, _)) = b
                defs.AddRange(collectNames headPat)
            body.Add(sliceRange source starts decl.Range)
        | SynModuleDecl.Expr(expr, _) ->
            if isLast then
                if enabled then
                    let exprText = sliceRange source starts expr.Range
                    body.Add(sprintf "do Nostoc.emitOutputSafe (fun () -> box (%s))" exprText)
            elif enabled then
                body.Add(sliceRange source starts decl.Range)
        | SynModuleDecl.Types(_, _)
        | SynModuleDecl.NestedModule(_, _, _, _, _, _)
        | SynModuleDecl.Exception(_, _)
        | SynModuleDecl.Attributes(_, _)
        | SynModuleDecl.ModuleAbbrev(_, _, _) ->
            body.Add(sliceRange source starts decl.Range)
        | SynModuleDecl.HashDirective(_, r) ->
            error <- Some(sprintf "line %s: compiler directives are not supported in Nostoc cells" (rangeLabel r))
        | SynModuleDecl.NamespaceFragment(_) ->
            error <- Some "namespace declarations are not supported in Nostoc cells"

    member _.Process(decls: SynModuleDecl list) =
        let arr = List.toArray decls
        for i in 0 .. arr.Length - 1 do
            if error.IsNone then
                processDecl (i = arr.Length - 1) arr.[i]
        if error.IsSome then Error error.Value
        else
            let sb = StringBuilder()
            sb.AppendLine("// <auto-generated> Generated by the Nostoc Quarto engine. </auto-generated>") |> ignore
            sb.AppendLine(sprintf "module %s" moduleName) |> ignore
            sb.AppendLine() |> ignore
            sb.AppendLine("open Nostoc") |> ignore
            sb.AppendLine("open FSharp.Data.Adaptive") |> ignore
            for prior in priorModules do
                sb.AppendLine(sprintf "open %s" prior) |> ignore
            for openLine in opens do
                sb.AppendLine(openLine) |> ignore
            sb.AppendLine() |> ignore
            sb.AppendLine(sprintf "do Nostoc.enterCell %s %s" (fsharpString appId) (fsharpString cellId)) |> ignore
            sb.AppendLine() |> ignore
            for line in body do
                sb.AppendLine(line) |> ignore
            sb.AppendLine() |> ignore
            sb.AppendLine("let __nostoc_ready () = ()") |> ignore
            Ok {
                Index = 0
                Module = moduleName
                Code = sb.ToString()
                Defs = List.ofSeq defs
            }

let private parseCell (cell: CellInput) (priorModules: string list) : Result<CellOutput, string> =
    let checker = FSharpChecker.Create()
    let fileName = cell.Module + ".fsx"
    let opts = { FSharpParsingOptions.Default with SourceFiles = [| fileName |] }
    let parseResults =
        checker.ParseFile(fileName, SourceText.ofString cell.Source, opts)
        |> Async.RunSynchronously
    let starts = lineStarts cell.Source
    let errors =
        parseResults.Diagnostics
        |> Array.filter (fun d -> d.Severity = FSharpDiagnosticSeverity.Error)
    if errors.Length > 0 then
        let messages = errors |> Array.map (diagnosticText cell.Source starts) |> String.concat "\n"
        Error(sprintf "cell %d (%s):\n%s" (cell.Index + 1) cell.Module messages)
    else
        match parseResults.ParseTree with
        | ParsedInput.ImplFile file ->
            let decls =
                file.Contents
                |> List.collect (fun m ->
                    let (SynModuleOrNamespace(_, _, _, decls, _, _, _, _, _)) = m
                    decls)
            let builder = CellBuilder(cell.Module, priorModules, cell.AppId, cell.CellId, cell.Source, starts, cell.Enabled)
            match builder.Process(decls) with
            | Error e -> Error(sprintf "cell %d (%s): %s" (cell.Index + 1) cell.Module e)
            | Ok output -> Ok { output with Index = cell.Index }
        | ParsedInput.SigFile _ ->
            Error(sprintf "cell %d (%s): signature files are not supported" (cell.Index + 1) cell.Module)

let private readCells (root: JsonElement) : Result<CellInput list, string> =
    let mutable cellsProp = Unchecked.defaultof<JsonElement>
    if not (root.TryGetProperty("cells", &cellsProp)) || cellsProp.ValueKind <> JsonValueKind.Array then
        Error "analyzer input must contain a 'cells' array"
    else
        let cells = ResizeArray<CellInput>()
        let mutable error = None
        for cell in cellsProp.EnumerateArray() do
            if error.IsNone then
                let mutable indexProp = Unchecked.defaultof<JsonElement>
                let mutable appIdProp = Unchecked.defaultof<JsonElement>
                let mutable cellIdProp = Unchecked.defaultof<JsonElement>
                let mutable moduleProp = Unchecked.defaultof<JsonElement>
                let mutable sourceProp = Unchecked.defaultof<JsonElement>
                if
                    not (cell.TryGetProperty("index", &indexProp))
                    || not (cell.TryGetProperty("appId", &appIdProp))
                    || not (cell.TryGetProperty("cellId", &cellIdProp))
                    || not (cell.TryGetProperty("module", &moduleProp))
                    || not (cell.TryGetProperty("source", &sourceProp))
                then
                    error <- Some "each cell needs 'index', 'appId', 'cellId', 'module', and 'source'"
                else
                    let mutable enabledProp = Unchecked.defaultof<JsonElement>
                    let enabled =
                        if cell.TryGetProperty("enabled", &enabledProp) && enabledProp.ValueKind = JsonValueKind.False then false
                        else true
                    cells.Add {
                        Index = indexProp.GetInt32()
                        AppId = appIdProp.GetString()
                        CellId = cellIdProp.GetString()
                        Module = moduleProp.GetString()
                        Source = sourceProp.GetString()
                        Enabled = enabled
                    }
        match error with
        | Some e -> Error e
        | None -> Ok(List.ofSeq cells)

let private run () : int =
    let input = Console.In.ReadToEnd()
    let result =
        try
            use doc = JsonDocument.Parse(input)
            match readCells doc.RootElement with
            | Error e -> Error e
            | Ok cells ->
                let outputs = ResizeArray<CellOutput>()
                let seen = System.Collections.Generic.Dictionary<string, int>()
                let mutable error = None
                let mutable priorModules = []
                for cell in cells do
                    if error.IsNone then
                        match parseCell cell priorModules with
                        | Error e -> error <- Some e
                        | Ok output ->
                            for name in output.Defs do
                                if not (name.StartsWith("_")) then
                                    match seen.TryGetValue(name) with
                                    | true, other ->
                                        if error.IsNone then
                                            error <-
                                                Some(
                                                    sprintf
                                                        "the variable '%s' is defined by cell %d and cell %d"
                                                        name
                                                        (other + 1)
                                                        (cell.Index + 1)
                                                )
                                    | false, _ -> seen.[name] <- cell.Index
                            outputs.Add(output)
                            priorModules <- priorModules @ [ cell.Module ]
                match error with
                | Some e -> Error e
                | None -> Ok(List.ofSeq outputs)
        with ex ->
            Error(sprintf "analyzer failure: %s" ex.Message)

    let out = JsonObject()
    match result with
    | Error e ->
        out.["ok"] <- JsonValue.Create(false)
        out.["error"] <- JsonValue.Create(e)
    | Ok cells ->
        out.["ok"] <- JsonValue.Create(true)
        let arr = JsonArray()
        for cell in cells do
            let obj = JsonObject()
            obj.["index"] <- JsonValue.Create(cell.Index)
            obj.["module"] <- JsonValue.Create(cell.Module)
            obj.["code"] <- JsonValue.Create(cell.Code)
            let defs = JsonArray()
            for d in cell.Defs do
                defs.Add(JsonValue.Create(d))
            obj.["defs"] <- defs
            arr.Add(obj)
        out.["cells"] <- arr
    Console.Out.Write(out.ToJsonString())
    Console.Out.Flush()
    if result.IsOk then 0 else 1

[<EntryPoint>]
let main _ = run ()
