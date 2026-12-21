// ─────────────────────────────────────────────────────────────────────────
// FSharp.Data.Adaptive — Fable shim, backed by @aardworx/wombat.adaptive.
//
// On Fable THIS file *is* `FSharp.Data.Adaptive`: the real package's
// (wombat-incompatible) Fable dist is excluded from the Fable crack via the
// dedicated `Fable` paket group, so generated and hand-written code can
// `open FSharp.Data.Adaptive` and bind to the wombat engine — producing
// wombat avals that the rendering layer consumes with zero bridging.
//
// On .NET the file is intentionally empty; the real FSharp.Data.Adaptive
// NuGet package (referenced as a Fable-excluded PackageReference) provides
// the surface. So the same `open FSharp.Data.Adaptive` resolves to the real
// package on desktop and to this shim on web.
//
// `AVal`/`ASet`/`AMap`/`AList` use F# argument order (function first,
// container last); the bodies translate to wombat's mixed conventions.
// ─────────────────────────────────────────────────────────────────────────

#if FABLE_COMPILER
namespace FSharp.Data.Adaptive

open Aardvark.Portable.Backend.Wombat

/// Adaptive value / collection types, abbreviated onto the wombat engine.
type aval<'T> = WombatAdaptive.aval<'T>
type cval<'T> = WombatAdaptive.cval<'T>
type aset<'T> = WombatAdaptive.aset<'T>
type cset<'T> = WombatAdaptive.cset<'T>
type amap<'K, 'V> = WombatAdaptive.amap<'K, 'V>
type cmap<'K, 'V> = WombatAdaptive.cmap<'K, 'V>
type alist<'T> = WombatAdaptive.alist<'T>
type clist<'T> = WombatAdaptive.clist<'T>
/// Marker type — opaque on Fable.
type IAdaptiveValue = obj

/// Minimal `ShallowEqualityComparer` — reference identity. Used by the
/// puresg Connector's redundant-update guard (`if not (ShallowEquals(cur,
/// next))`). Safe: distinct instances fall through to `computeDelta`,
/// which is an empty (no-op) delta when the contents actually match.
type ShallowEqualityComparer<'T> =
    static member ShallowEquals(a: 'T, b: 'T) : bool =
        System.Object.ReferenceEquals(box a, box b)

/// Adaptive evaluation token — opaque; threaded through `AbstractVal.Compute`.
type AdaptiveToken = WombatAdaptive.AdaptiveToken

/// Inheritable adaptive-value base (FSharp.Data.Adaptive.AbstractVal shape):
/// subclass + `override x.Compute(token)`, signal changes via
/// `x.MarkOutdated()`, read staleness via `x.OutOfDate`. IS an `aval<'T>`.
type AbstractVal<'T> = WombatAdaptive.AbstractVal<'T>

module AVal =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let inline constant (v: 'T) : aval<'T> = AVal.constant v
    let inline init (v: 'T) : cval<'T> = AVal.init v
    let inline force (a: aval<'T>) : 'T = AVal.force a
    let inline map (f: 'T -> 'R) (a: aval<'T>) : aval<'R> = AVal.map(a, f)
    let inline bind (f: 'T -> aval<'R>) (a: aval<'T>) : aval<'R> = AVal.bind(a, f)
    let inline mapN (f: 'A -> 'B -> 'R) (a: aval<'A>) (b: aval<'B>) : aval<'R> =
        bind (fun x -> map (fun y -> f x y) b) a
    let inline map2 (f: 'A -> 'B -> 'R) (a: aval<'A>) (b: aval<'B>) : aval<'R> = mapN f a b
    let inline map3 (f: 'A -> 'B -> 'C -> 'R) (a: aval<'A>) (b: aval<'B>) (c: aval<'C>) : aval<'R> =
        bind (fun x -> bind (fun y -> map (fun z -> f x y z) c) b) a
    let inline zip (a: aval<'A>) (b: aval<'B>) : aval<'A * 'B> = mapN (fun x y -> x, y) a b
    let inline custom (compute: unit -> 'T) : aval<'T> =
        AVal.custom (fun _tok -> compute())
    let inline addCallback (f: 'T -> unit) (a: aval<'T>) : obj = AVal.addCallback(a, f)

module ASet =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let empty<'T> () : aset<'T> = ASet.empty<'T>()
    let inline single (v: 'T) : aset<'T> = ASet.single v
    let inline ofSeq (xs: seq<'T>) : aset<'T> = ASet.ofSeq xs
    let inline ofList (xs: 'T list) : aset<'T> = ASet.ofArray (List.toArray xs)
    let inline ofArray (xs: 'T[]) : aset<'T> = ASet.ofArray xs
    let inline map (f: 'A -> 'B) (s: aset<'A>) : aset<'B> = ASet.map(f, asEngineSet s)
    let inline filter (p: 'T -> bool) (s: aset<'T>) : aset<'T> = ASet.filter(p, asEngineSet s)
    let inline choose (f: 'A -> 'B option) (s: aset<'A>) : aset<'B> = ASet.choose(f, asEngineSet s)
    let inline collect (f: 'A -> aset<'B>) (s: aset<'A>) : aset<'B> = ASet.collect(f, asEngineSet s)
    let inline union (a: aset<'T>) (b: aset<'T>) : aset<'T> = ASet.union(asEngineSet a, asEngineSet b)
    let inline count (s: aset<'T>) : aval<int> = ASet.count (asEngineSet s)
    let inline bind (f: 'A -> aset<'B>) (v: aval<'A>) : aset<'B> = ASet.bind(f, v)
    let inline contains (v: 'T) (s: aset<'T>) : aval<bool> = ASet.contains(v, asEngineSet s)
    let inline exists (p: 'T -> bool) (s: aset<'T>) : aval<bool> = ASet.exists(p, asEngineSet s)
    let inline forall (p: 'T -> bool) (s: aset<'T>) : aval<bool> = ASet.forall(p, asEngineSet s)
    let inline fold (add: 'S -> 'T -> 'S) (zero: 'S) (s: aset<'T>) : aval<'S> = ASet.fold(add, zero, asEngineSet s)
    let inline isEmpty (s: aset<'T>) : aval<bool> = ASet.isEmpty (asEngineSet s)
    let inline sum (s: aset<float>) : aval<float> = ASet.sum (asEngineSet s)
    let inline ofAVal (v: aval<seq<'T>>) : aset<'T> = ASet.ofAVal v
    let inline ofHashSet (h: HashSet<'T>) : aset<'T> = ASet.ofHashSet (box h)
    /// Snapshot the (unordered) set into an alist. Uses the engine's
    /// `toAVal`/`ofAVal` directly so it needn't forward-reference the
    /// shim's AList module.
    let inline toAList (s: aset<'T>) : alist<'T> = AList.ofAVal (ASet.toAVal (asEngineSet s))

module AMap =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let empty<'K, 'V> () : amap<'K, 'V> = AMap.empty<'K, 'V>()
    let inline single (k: 'K) (v: 'V) : amap<'K, 'V> = AMap.single(k, v)
    let inline ofSeq (xs: seq<'K * 'V>) : amap<'K, 'V> = AMap.ofSeq xs
    let inline tryFind (k: 'K) (m: amap<'K, 'V>) : aval<'V option> = AMap.tryFind(k, asEngineMap m)
    let inline count (m: amap<'K, 'V>) : aval<int> = AMap.count (asEngineMap m)
    /// `map` matches FSharp.Data.Adaptive — the mapping sees key + value.
    let inline map (f: 'K -> 'V1 -> 'V2) (m: amap<'K, 'V1>) : amap<'K, 'V2> = AMap.map(f, asEngineMap m)
    /// Value-only convenience (not in FDA; kept for callers that had it).
    let inline mapValue (f: 'V1 -> 'V2) (m: amap<'K, 'V1>) : amap<'K, 'V2> = AMap.mapValue(f, asEngineMap m)
    let inline filter (p: 'K -> 'V -> bool) (m: amap<'K, 'V>) : amap<'K, 'V> = AMap.filter(p, asEngineMap m)
    let inline bind (f: 'A -> amap<'K, 'V>) (v: aval<'A>) : amap<'K, 'V> = AMap.bind(f, v)
    let inline choose (f: 'K -> 'V1 -> 'V2 option) (m: amap<'K, 'V1>) : amap<'K, 'V2> = AMap.choose(f, asEngineMap m)
    let inline find (k: 'K) (m: amap<'K, 'V>) : aval<'V> = AMap.find(k, asEngineMap m)
    let inline exists (p: 'K -> 'V -> bool) (m: amap<'K, 'V>) : aval<bool> = AMap.exists(p, asEngineMap m)
    let inline forall (p: 'K -> 'V -> bool) (m: amap<'K, 'V>) : aval<bool> = AMap.forall(p, asEngineMap m)
    let inline fold (add: 'S -> 'K -> 'V -> 'S) (zero: 'S) (m: amap<'K, 'V>) : aval<'S> = AMap.fold(add, zero, asEngineMap m)
    let inline isEmpty (m: amap<'K, 'V>) : aval<bool> = AMap.isEmpty (asEngineMap m)
    let inline ofAVal (v: aval<seq<'K * 'V>>) : amap<'K, 'V> = AMap.ofAVal v
    let inline ofHashMap (h: HashMap<'K, 'V>) : amap<'K, 'V> = AMap.ofHashMap (box h)
    /// Keys / values as adaptive sets — `toASet` yields `KeyValuePair`s
    /// whose `.key`/`.value` we project via the kvp accessors.
    let inline keys (m: amap<'K, 'V>) : aset<'K> =
        ASet.map ((fun kvp -> (kvpKey kvp : 'K)), AMap.toASet (asEngineMap m))
    let inline values (m: amap<'K, 'V>) : aset<'V> =
        ASet.map ((fun kvp -> (kvpValue kvp : 'V)), AMap.toASet (asEngineMap m))

module AList =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let empty<'T> () : alist<'T> = AList.empty<'T>()
    let inline single (v: 'T) : alist<'T> = AList.single v
    let inline ofSeq (xs: seq<'T>) : alist<'T> = AList.ofSeq xs
    let inline ofList (xs: 'T list) : alist<'T> = AList.ofArray (List.toArray xs)
    let inline ofArray (xs: 'T[]) : alist<'T> = AList.ofArray xs
    let inline map (f: 'A -> 'B) (l: alist<'A>) : alist<'B> = AList.map(f, asEngineList l)
    let inline filter (p: 'T -> bool) (l: alist<'T>) : alist<'T> = AList.filter(p, asEngineList l)
    let inline choose (f: 'A -> 'B option) (l: alist<'A>) : alist<'B> = AList.choose(f, asEngineList l)
    let inline append (a: alist<'T>) (b: alist<'T>) : alist<'T> = AList.append(asEngineList a, asEngineList b)
    let inline count (l: alist<'T>) : aval<int> = AList.count (asEngineList l)
    let inline bind (f: 'A -> alist<'B>) (v: aval<'A>) : alist<'B> = AList.bind(f, v)
    let inline mapi (f: Index -> 'A -> 'B) (l: alist<'A>) : alist<'B> =
        AList.mapi((fun (i: obj) a -> f (unbox i) a), asEngineList l)
    let inline choosei (f: Index -> 'A -> 'B option) (l: alist<'A>) : alist<'B> =
        AList.choosei((fun (i: obj) a -> f (unbox i) a), asEngineList l)
    let inline filteri (p: Index -> 'A -> bool) (l: alist<'A>) : alist<'A> =
        AList.filteri((fun (i: obj) a -> p (unbox i) a), asEngineList l)
    let inline collect (f: 'A -> alist<'B>) (l: alist<'A>) : alist<'B> = AList.collect(f, asEngineList l)
    let inline isEmpty (l: alist<'T>) : aval<bool> = AList.isEmpty (asEngineList l)
    let inline sum (l: alist<float>) : aval<float> = AList.sum (asEngineList l)
    /// `init count initializer` — count first, matching FSharp.Data.Adaptive.
    let inline init (count: int) (initializer: int -> 'T) : alist<'T> =
        AList.init(AVal.constant count, initializer)
    let inline range (lo: int) (hi: int) : alist<int> =
        AList.range(AVal.constant lo, AVal.constant hi)
    let inline ofAVal (v: aval<seq<'T>>) : alist<'T> = AList.ofAVal v
    let inline ofIndexList (l: IndexList<'T>) : alist<'T> = AList.ofIndexList (box l)
    /// Snapshot into an (unordered) set, via the engine's `toAVal`/`ofAVal`.
    let inline toASet (l: alist<'T>) : aset<'T> = ASet.ofAVal (AList.toAVal (asEngineList l))

/// Changeable-cell constructors + `transact`, matching the FDA spelling:
/// `cval x`, `cset xs`, `clist xs`, `cmap xs` (init arg), `cell.Value <- x`.
[<AutoOpen>]
module ChangeableConstructors =
    open Aardvark.Portable.Backend.Wombat

    let inline transact (f: unit -> 'a) : 'a = WombatAdaptive.transact f

    let inline cval (v: 'T) : cval<'T> = WombatAdaptive.cvalNew v
    let inline cset (xs: seq<'T>) : cset<'T> = WombatAdaptive.csetOfSeq xs
    let inline clist (xs: seq<'T>) : clist<'T> = WombatAdaptive.clistOfSeq xs
    let cmap (xs: seq<'K * 'V>) : cmap<'K, 'V> =
        let m = WombatAdaptive.cmapNew<'K, 'V> ()
        transact (fun () -> for (k, v) in xs do m.SetItem(k, v))
        m

/// CE builders — `let!` desugars to the relevant `bind`; mirrors FDA's
/// `adaptive`/`aset`/`alist`/`amap` builders.
[<AutoOpen>]
module Builders =

    type AdaptiveBuilder() =
        member inline _.Bind(value: aval<'T>, f: 'T -> aval<'R>) : aval<'R> = AVal.bind f value
        member inline _.Return(v: 'T) : aval<'T> = AVal.constant v
        member inline _.ReturnFrom(v: aval<'T>) : aval<'T> = v

    type AsetBuilder() =
        member inline _.Bind(value: aval<'T>, f: 'T -> aset<'R>) : aset<'R> = ASet.bind f value
        member inline _.Yield(v: 'T) : aset<'T> = ASet.single v
        member inline _.YieldFrom(s: aset<'T>) : aset<'T> = s
        member inline _.Combine(a: aset<'T>, b: aset<'T>) : aset<'T> = ASet.union a b
        member inline _.Zero() : aset<'T> = ASet.empty()
        member inline _.Delay(f: unit -> aset<'T>) : aset<'T> = f()

    type AlistBuilder() =
        member inline _.Bind(value: aval<'T>, f: 'T -> alist<'R>) : alist<'R> = AList.bind f value
        member inline _.Yield(v: 'T) : alist<'T> = AList.single v
        member inline _.YieldFrom(l: alist<'T>) : alist<'T> = l
        member inline _.Combine(a: alist<'T>, b: alist<'T>) : alist<'T> = AList.append a b
        member inline _.Zero() : alist<'T> = AList.empty()
        member inline _.Delay(f: unit -> alist<'T>) : alist<'T> = f()

    type AmapBuilder() =
        member inline _.Bind(value: aval<'T>, f: 'T -> amap<'K, 'V>) : amap<'K, 'V> = AMap.bind f value
        member inline _.Yield(kv: 'K * 'V) : amap<'K, 'V> =
            let k, v = kv in AMap.single k v
        member inline _.YieldFrom(m: amap<'K, 'V>) : amap<'K, 'V> = m
        member inline _.Zero() : amap<'K, 'V> = AMap.empty()
        member inline _.Delay(f: unit -> amap<'K, 'V>) : amap<'K, 'V> = f()

    let adaptive = AdaptiveBuilder()
    let aset = AsetBuilder()
    let alist = AlistBuilder()
    let amap = AmapBuilder()

#else
// .NET: empty — the real FSharp.Data.Adaptive (NuGet) provides the surface.
module internal Aardvark.Portable.Adaptive.NetShim
#endif
