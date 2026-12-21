// ─────────────────────────────────────────────────────────────────────────
// FSharp.Data.Traceable — Fable shim for the Adaptify-generated model
// collections (ChangeableModelMap / List / ListGeneric / …), which puresg's
// Connector emits for collections of sub-models.
//
// These are NOT ports of FDA's History/Myers-based AdaptifyHelpers. They use
// the same wombat-native pattern proven by puresg's own ChangeableModelSet:
// per-element connectors + a native changeable store (cmap/clist) whose
// `UpdateTo` computes the incremental delta engine-side. Connector reuse is
// position-/key-aligned (no Myers diff — re-thought for JS); the engine still
// emits a minimal delta from the rebuilt content.
//
// On .NET the file is empty; the real FSharp.Data.Traceable (NuGet) provides
// these. Same `open FSharp.Data.Traceable` resolves to the real package on
// desktop and this shim on web.
// ─────────────────────────────────────────────────────────────────────────

#if FABLE_COMPILER
namespace FSharp.Data.Traceable

open FSharp.Data.Adaptive

/// Hash-keyed map of sub-models. Each key owns a connector (`init`/`update`);
/// the exposed `amap<'K,'A>` is a native cmap of `view`s kept in sync.
type ChangeableModelMap<'K, 'V, 'C, 'A>(initial: HashMap<'K, 'V>, init: 'V -> 'C, update: 'C -> 'V -> 'C, view: 'C -> 'A) =
    let mutable connectors : HashMap<'K, 'C> =
        initial |> Seq.map (fun (k, v) -> k, init v) |> HashMap.ofSeq
    let current = cval initial
    let store : cmap<'K, 'A> =
        connectors |> Seq.map (fun (k, c) -> k, view c) |> cmap

    member _.Current = current :> aval<HashMap<'K, 'V>>

    member _.Update(value: HashMap<'K, 'V>) =
        transact (fun () ->
            let mutable next = HashMap.empty<'K, 'C> ()
            for (k, v) in value do
                let c =
                    match HashMap.tryFind k connectors with
                    | Some old -> update old v
                    | None -> init v
                next <- HashMap.add k c next
            connectors <- next
            current.Value <- value
            let views = next |> Seq.map (fun (k, c) -> k, view c) |> HashMap.ofSeq
            store.UpdateTo(views) |> ignore)

    interface amap<'K, 'A> with
        member _.IsConstant = (store :> amap<'K, 'A>).IsConstant
        member _.Content    = (store :> amap<'K, 'A>).Content
        member _.GetReader() = (store :> amap<'K, 'A>).GetReader()
        member _.History    = (store :> amap<'K, 'A>).History

/// Connector reconciliation. Produces, for each element of `next`, the index
/// of the matched element in `prev` (or -1 = insert), via the longest common
/// subsequence under `cmp` — the move-stable matching Myers' diff yields
/// (Myers is the O(ND) optimisation of this; model lists are small, so the
/// O(n·m) LCS DP is clearer and fine). Kept elements reuse + `update` their
/// connector; unmatched `next` elements `init` fresh ones; unmatched `prev`
/// connectors are dropped — so a connector follows its element across
/// inserts/deletes rather than being re-init'd by position.
[<AutoOpen>]
module private ListReconcile =
    let lcsMatch (cmp: 'T -> 'T -> bool) (prev: 'T[]) (next: 'T[]) : int[] =
        let n = prev.Length
        let m = next.Length
        // dp flattened: dp[i*(m+1)+j] = LCS length of prev[i..] vs next[j..]
        // (Array2D isn't Fable-supported, so index a 1-D array by hand).
        let w = m + 1
        let dp = Array.zeroCreate ((n + 1) * w)
        for i in n - 1 .. -1 .. 0 do
            for j in m - 1 .. -1 .. 0 do
                dp.[i * w + j] <-
                    if cmp prev.[i] next.[j] then dp.[(i + 1) * w + (j + 1)] + 1
                    else max dp.[(i + 1) * w + j] dp.[i * w + (j + 1)]
        let matchOf = Array.create m -1
        let mutable i = 0
        let mutable j = 0
        while i < n && j < m do
            if cmp prev.[i] next.[j] then
                matchOf.[j] <- i
                i <- i + 1
                j <- j + 1
            elif dp.[(i + 1) * w + j] >= dp.[i * w + (j + 1)] then i <- i + 1
            else j <- j + 1
        matchOf

/// Ordered list of sub-models. Connectors follow their element via an
/// LCS diff (structural element equality); the exposed `alist<'A>` is a
/// native clist of `view`s synced via `UpdateTo`.
type ChangeableModelList<'T, 'C, 'A>(initial: IndexList<'T>, init: 'T -> 'C, update: 'C -> 'T -> 'C, view: 'C -> 'A) =
    let mutable elems : 'T[] = IndexList.toArray initial
    let mutable connectors : 'C[] = elems |> Array.map init
    let current = cval initial
    let store : clist<'A> = connectors |> Array.map view |> clist

    let reconcile (cmp: 'T -> 'T -> bool) (arr: 'T[]) =
        let matchOf = lcsMatch cmp elems arr
        let next =
            Array.init arr.Length (fun j ->
                if matchOf.[j] >= 0 then update connectors.[matchOf.[j]] arr.[j]
                else init arr.[j])
        connectors <- next
        elems <- arr
        next |> Array.map view |> IndexList.ofArray

    member _.Current = current :> aval<IndexList<'T>>

    member _.Update(value: IndexList<'T>) =
        transact (fun () ->
            let views = reconcile Unchecked.equals (IndexList.toArray value)
            current.Value <- value
            store.UpdateTo(views) |> ignore)

    interface alist<'A> with
        member _.IsConstant = (store :> alist<'A>).IsConstant
        member _.Content    = (store :> alist<'A>).Content
        member _.GetReader() = (store :> alist<'A>).GetReader()
        member _.History    = (store :> alist<'A>).History

/// Generic ordered source (`'S` via `toArray`), reconciled by the supplied
/// `cmp` through the same LCS diff — move-stable connector reuse.
type ChangeableModelListGeneric<'S, 'T, 'C, 'A>(initial: 'S, toArray: 'S -> 'T[], cmp: 'T -> 'T -> bool, init: 'T -> 'C, update: 'C -> 'T -> 'C, view: 'C -> 'A) =
    let mutable elems : 'T[] = toArray initial
    let mutable connectors : 'C[] = elems |> Array.map init
    let current = cval initial
    let store : clist<'A> = connectors |> Array.map view |> clist

    member _.Current = current :> aval<'S>

    member _.Update(value: 'S) =
        transact (fun () ->
            let arr = toArray value
            let matchOf = lcsMatch cmp elems arr
            let next =
                Array.init arr.Length (fun j ->
                    if matchOf.[j] >= 0 then update connectors.[matchOf.[j]] arr.[j]
                    else init arr.[j])
            connectors <- next
            elems <- arr
            current.Value <- value
            store.UpdateTo(next |> Array.map view |> IndexList.ofArray) |> ignore)

    interface alist<'A> with
        member _.IsConstant = (store :> alist<'A>).IsConstant
        member _.Content    = (store :> alist<'A>).Content
        member _.GetReader() = (store :> alist<'A>).GetReader()
        member _.History    = (store :> alist<'A>).History

type ChangeableModelListList<'T, 'C, 'A>(initial: list<'T>, cmp: 'T -> 'T -> bool, init: 'T -> 'C, update: 'C -> 'T -> 'C, view: 'C -> 'A) =
    inherit ChangeableModelListGeneric<list<'T>, 'T, 'C, 'A>(initial, List.toArray, cmp, init, update, view)

type ChangeableModelListArray<'T, 'C, 'A>(initial: 'T[], cmp: 'T -> 'T -> bool, init: 'T -> 'C, update: 'C -> 'T -> 'C, view: 'C -> 'A) =
    inherit ChangeableModelListGeneric<'T[], 'T, 'C, 'A>(initial, id, cmp, init, update, view)

type ChangeableModelListSeq<'T, 'C, 'A>(initial: seq<'T>, cmp: 'T -> 'T -> bool, init: 'T -> 'C, update: 'C -> 'T -> 'C, view: 'C -> 'A) =
    inherit ChangeableModelListGeneric<seq<'T>, 'T, 'C, 'A>(initial, Seq.toArray, cmp, init, update, view)

#else
module internal FSharp.Data.Traceable.NetShim
#endif
