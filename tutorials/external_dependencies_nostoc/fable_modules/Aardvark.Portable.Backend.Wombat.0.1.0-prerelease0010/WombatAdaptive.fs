namespace Aardvark.Portable.Backend.Wombat

open Fable.Core

/// Bindings to @aardworx/wombat.adaptive.
///
/// Conventions (from the API doc):
///   - `AVal`/`ASet`/`AMap`/`AList` are plain JS namespace **objects** (not classes).
///     Bound via [<Emit>] static members on a corresponding F# class.
///   - Free factories `cval`, `cset`, `cmap`, `clist` are functions; bound via [<Import>].
///   - `transact(fn)` runs a block of mutations.
///   - Argument order on the TS side is mixed:
///       AVal.map(value, f)          — value first
///       ASet.map(f, set)            — function first
///       AMap.map(f, m), AList.map(f, list) — function first
///     The portable layer in `Aardvark.Portable.Adaptive` translates these to F#-first.
///
/// Type structure: `aval`/`aset`/`amap`/`alist` are F# **interfaces** with abstract
/// members carrying [<Emit>] attributes. The changeable concretes (`cval`/`cset`/
/// `cmap`/`clist`) are interfaces that **inherit** the corresponding adaptive
/// interface plus extra mutator members. `[<AllowNullLiteral>]` is used so we can
/// cast/import wombat-side JS values into these F# interface types without F#
/// requiring a non-null constructor. Interfaces erase to nothing in JS.
module WombatAdaptive =

    // ---------------- HashSet / HashMap / IndexList (persistent collections) ----------------

    [<AllowNullLiteral; Import("HashSet", from="@aardworx/wombat.adaptive")>]
    type HashSet<'T> =
        // wombat HashSet is JS-iterable, so it IS a seq — lets FDA-style
        // code flow it into `seq`-typed ctors (`HashSet.ofSeq … |> cset`).
        inherit seq<'T>
        [<Emit("$0.count")>] abstract Count: int
        [<Emit("$0.isEmpty")>] abstract IsEmpty: bool
        [<Emit("$0.contains($1)")>] abstract Contains: 'T -> bool
        [<Emit("$0.add($1)")>] abstract Add: 'T -> HashSet<'T>
        [<Emit("$0.remove($1)")>] abstract Remove: 'T -> HashSet<'T>
        [<Emit("$0.toArray()")>] abstract ToArray: unit -> 'T[]
        [<Emit("$0.toList()")>] abstract ToList: unit -> 'T[]
        [<Emit("$0.unionWith($1)")>] abstract UnionWith: HashSet<'T> -> HashSet<'T>
        [<Emit("$0.intersectWith($1)")>] abstract IntersectWith: HashSet<'T> -> HashSet<'T>
        [<Emit("$0.exceptWith($1)")>] abstract ExceptWith: HashSet<'T> -> HashSet<'T>
        [<Emit("$0.fold($1, $2)")>] abstract Fold: ('S -> 'T -> 'S) * 'S -> 'S
        [<Emit("$0.map($1)")>] abstract HsMap: ('T -> 'U) -> HashSet<'U>
        [<Emit("$0.choose($1)")>] abstract HsChoose: ('T -> 'U option) -> HashSet<'U>
        [<Emit("$0.filter($1)")>] abstract HsFilter: ('T -> bool) -> HashSet<'T>
        /// element → ±count delta vs `other` (a `HashMap<'T,int>`, typed `obj`
        /// here to avoid a forward ref; the shim feeds it to `HashSetDelta.ofHashMap`).
        [<Emit("$0.computeDeltaAsHashMapStd($1)")>] abstract ComputeDeltaStd: HashSet<'T> -> obj

    type IHashSetNs =
        abstract empty<'T>: unit -> HashSet<'T>
        abstract single<'T>: 'T -> HashSet<'T>
        abstract ofSeq<'T>: seq<'T> -> HashSet<'T>
        abstract ofArray<'T>: 'T[] -> HashSet<'T>

    [<Import("HashSet", from="@aardworx/wombat.adaptive")>]
    let HashSet: IHashSetNs = jsNative

    [<AllowNullLiteral; Import("HashMap", from="@aardworx/wombat.adaptive")>]
    type HashMap<'K, 'V> =
        // JS-iterable yielding `[k,v]` arrays = Fable `'K*'V` tuples.
        inherit seq<'K * 'V>
        [<Emit("$0.count")>] abstract Count: int
        [<Emit("$0.isEmpty")>] abstract IsEmpty: bool
        [<Emit("$0.containsKey($1)")>] abstract ContainsKey: 'K -> bool
        [<Emit("$0.tryFind($1)")>] abstract TryFind: 'K -> 'V option
        [<Emit("$0.add($1, $2)")>] abstract Add: 'K * 'V -> HashMap<'K, 'V>
        [<Emit("$0.remove($1)")>] abstract Remove: 'K -> HashMap<'K, 'V>
        [<Emit("$0.toArray()")>] abstract ToArray: unit -> obj[]
        [<Emit("$0.toList()")>] abstract ToList: unit -> obj[]
        [<Emit("$0.fold($1, $2)")>] abstract Fold: ('S -> 'K -> 'V -> 'S) * 'S -> 'S

    type IHashMapNs =
        abstract empty<'K, 'V>: unit -> HashMap<'K, 'V>
        abstract single<'K, 'V>: 'K * 'V -> HashMap<'K, 'V>
        abstract ofSeq<'K, 'V>: seq<'K * 'V> -> HashMap<'K, 'V>
        abstract ofArray<'K, 'V>: ('K * 'V)[] -> HashMap<'K, 'V>

    [<Import("HashMap", from="@aardworx/wombat.adaptive")>]
    let HashMap: IHashMapNs = jsNative

    [<AllowNullLiteral; Import("Index", from="@aardworx/wombat.adaptive")>]
    type Index =
        [<Emit("$0.after()")>] abstract After: unit -> Index
        [<Emit("$0.before()")>] abstract Before: unit -> Index
        [<Emit("$0.between($1)")>] abstract Between: Index -> Index
        [<Emit("$0.compareTo($1)")>] abstract CompareTo: Index -> int

    [<Import("indexZero", from="@aardworx/wombat.adaptive")>]
    let indexZero: Index = jsNative

    [<AllowNullLiteral; Import("IndexList", from="@aardworx/wombat.adaptive")>]
    type IndexList<'T> =
        inherit seq<'T>
        [<Emit("$0.count")>] abstract Count: int
        [<Emit("$0.isEmpty")>] abstract IsEmpty: bool
        [<Emit("$0.add($1)")>] abstract Add: 'T -> IndexList<'T>
        [<Emit("$0.prepend($1)")>] abstract Prepend: 'T -> IndexList<'T>
        [<Emit("$0.removeAt($1)")>] abstract RemoveAtPos: int -> IndexList<'T>
        [<Emit("$0.item($1)")>] abstract ItemAt: int -> 'T
        [<Emit("$0.toArray()")>] abstract ToArray: unit -> 'T[]
        [<Emit("$0.toList()")>] abstract ToList: unit -> 'T[]
        [<Emit("$0.map($1)")>] abstract IlMap: (Index -> 'T -> 'U) -> IndexList<'U>
        [<Emit("$0.filter($1)")>] abstract IlFilter: ('T -> bool) -> IndexList<'T>

    type IIndexListNs =
        abstract empty<'T>: unit -> IndexList<'T>
        abstract single<'T>: 'T -> IndexList<'T>
        abstract ofSeq<'T>: seq<'T> -> IndexList<'T>
        abstract ofArray<'T>: 'T[] -> IndexList<'T>

    [<Import("IndexList", from="@aardworx/wombat.adaptive")>]
    let IndexList: IIndexListNs = jsNative

    // ---------------- Deltas / SetOperation ----------------

    [<AllowNullLiteral; Import("HashSetDelta", from="@aardworx/wombat.adaptive")>]
    type HashSetDelta<'T> =
        [<Emit("$0.count")>] abstract Count: int
        [<Emit("$0.isEmpty")>] abstract IsEmpty: bool
        /// Iterate the delta as `SetOperation`s (typed `obj[]` to avoid a
        /// forward ref; the shim casts). Instance method — the namespace
        /// export has no `toSeq`/`toArray` in the published engine.
        [<Emit("$0.toArray()")>] abstract ToArray: unit -> obj[]

    /// Namespace ops actually present on the published `HashSetDelta` export.
    type IHashSetDeltaNs =
        abstract ofHashMap<'T>: HashMap<'T, int> -> HashSetDelta<'T>

    [<Import("HashSetDelta", from="@aardworx/wombat.adaptive")>]
    let HashSetDeltaNs: IHashSetDeltaNs = jsNative

    [<AllowNullLiteral; Import("HashMapDelta", from="@aardworx/wombat.adaptive")>]
    type HashMapDelta<'K, 'V> =
        [<Emit("$0.count")>] abstract Count: int
        [<Emit("$0.isEmpty")>] abstract IsEmpty: bool

    [<AllowNullLiteral; Import("IndexListDelta", from="@aardworx/wombat.adaptive")>]
    type IndexListDelta<'T> =
        [<Emit("$0.count")>] abstract Count: int
        [<Emit("$0.isEmpty")>] abstract IsEmpty: bool

    [<AllowNullLiteral; Import("SetOperation", from="@aardworx/wombat.adaptive")>]
    type SetOperation<'T> =
        [<Emit("$0.value")>] abstract Value: 'T
        [<Emit("$0.count")>] abstract Count: int

    /// `ElementOperation` is `{ tag: "Set"; value } | { tag: "Remove" }`.
    /// Opaque on the Fable side; pattern-match via the tag string at runtime.
    [<AllowNullLiteral>]
    type ElementOperation<'T> =
        [<Emit("$0.tag")>] abstract Tag: string

    // ---------------- aval / cval ----------------

    [<AllowNullLiteral>]
    type aval<'T> =
        [<Emit("$0.force()")>] abstract Force: unit -> 'T
        [<Emit("$0.map($1)")>] abstract Map: ('T -> 'R) -> aval<'R>
        [<Emit("$0.bind($1)")>] abstract Bind: ('T -> aval<'R>) -> aval<'R>
        [<Emit("$0.addCallback($1)")>] abstract AddCallback: ('T -> unit) -> obj

    [<AllowNullLiteral>]
    type cval<'T> =
        inherit aval<'T>
        /// Settable `.Value` — `c.Value` reads the cell, `c.Value <- x`
        /// writes it (matches FSharp.Data.Adaptive's `cval.Value`). The
        /// two accessors carry distinct Emit templates so the getter
        /// lowers to `$0.value` and the setter to `$0.value = $1`.
        [<Emit("$0.value")>] abstract Value: 'T with get
        [<Emit("$0.value = $1")>] abstract Value: 'T with set
        /// Legacy explicit setter — kept for any non-migrated caller.
        [<Emit("$0.value = $1")>] abstract SetValue: 'T -> unit
        [<Emit("$0.updateTo($1)")>] abstract UpdateTo: 'T -> bool

    /// Factory: `cval(initialValue)` from wombat.adaptive.
    [<Import("cval", from="@aardworx/wombat.adaptive")>]
    let cvalNew<'T> (_value: 'T): cval<'T> = jsNative

    /// `transact(() => …)` — wrap a block of mutations.
    [<Import("transact", from="@aardworx/wombat.adaptive")>]
    let transact<'T> (_action: unit -> 'T): 'T = jsNative

    /// Typed view of the JS `AVal` namespace object.
    type IAValNs =
        abstract force<'T>: aval<'T> -> 'T
        abstract constant<'T>: 'T -> aval<'T>
        abstract init<'T>: 'T -> cval<'T>
        abstract delay<'T>: (unit -> 'T) -> aval<'T>
        /// TS order: (value, f)
        abstract map<'T, 'R>: aval<'T> * ('T -> 'R) -> aval<'R>
        /// TS order: (value, f)
        abstract bind<'T, 'R>: aval<'T> * ('T -> aval<'R>) -> aval<'R>
        abstract custom<'T>: (obj -> 'T) -> aval<'T>
        abstract addCallback<'T>: aval<'T> * ('T -> unit) -> obj

    [<Import("AVal", from="@aardworx/wombat.adaptive")>]
    let AVal: IAValNs = jsNative

    /// `AdaptiveToken` — opaque on the Fable side (threaded through
    /// `compute`, never inspected by F# subclasses).
    type AdaptiveToken = obj

    /// Free `markOutdated(obj)` — marks an adaptive object dirty.
    [<Import("markOutdated", from="@aardworx/wombat.adaptive")>]
    let markOutdated (_x: obj) : unit = jsNative

    /// wombat's `AbstractVal<'T>` (extends AdaptiveObject, implements aval),
    /// imported as an inheritable base.
    [<AbstractClass; Import("AbstractVal", from="@aardworx/wombat.adaptive")>]
    type AbstractValBase<'T>() =
        class end

    /// Inheritable adaptive-value base for the shim. Subclasses override the
    /// F# `Compute`; the camelCase `compute` bridge below is what wombat's
    /// `getValue` actually calls (Emit governs reads, not an implementor's
    /// emitted member name — so the bridge must be a real `compute` method).
    /// `IsAVal` exposes the (always-present) aval coercion for F# typing.
    [<AbstractClass; AttachMembers>]
    type AbstractVal<'T>() =
        inherit AbstractValBase<'T>()
        abstract Compute: AdaptiveToken -> 'T
        member this.compute(t: AdaptiveToken) : 'T = this.Compute t
        [<Emit("$0.outOfDate")>]
        member _.OutOfDate : bool = jsNative
        member this.MarkOutdated() : unit = markOutdated this
        // Statically an aval<'T> (the JS base implements it). These impls
        // are never invoked — every aval call site goes through the aval
        // interface's own [<Emit>] onto the live JS object's methods.
        interface aval<'T> with
            member _.Force() = jsNative
            member _.Map(_f) = jsNative
            member _.Bind(_f) = jsNative
            member _.AddCallback(_f) = jsNative

    // ---------------- aset / cset ----------------

    /// FDA-shaped, *implementable* aset — exactly the four core members of
    /// `FSharp.Data.Adaptive.IAdaptiveHashSet`. Transforms (map/filter/…)
    /// live in the `ASet` namespace module, like real FDA. The `[<Emit>]`
    /// attributes mean (a) the interface is still implementable — Emit
    /// only governs *reads*, not the implementor's emitted member name —
    /// and (b) reads of native wombat objects hit the camelCase JS props.
    /// puresg's `ChangeableModel*` classes implement this (forwarding to
    /// an inner cset); the shim normalises those PascalCase facades to
    /// camelCase at the engine boundary (see `asEngineSet`).
    [<AllowNullLiteral>]
    type aset<'T> =
        [<Emit("$0.isConstant")>] abstract IsConstant: bool
        [<Emit("$0.content")>] abstract Content: aval<HashSet<'T>>
        [<Emit("$0.getReader()")>] abstract GetReader: unit -> obj
        [<Emit("$0.history")>] abstract History: obj

    [<AllowNullLiteral>]
    type cset<'T> =
        inherit aset<'T>
        [<Emit("$0.add($1)")>] abstract Add: 'T -> bool
        [<Emit("$0.remove($1)")>] abstract Remove: 'T -> bool
        [<Emit("$0.clear()")>] abstract Clear: unit -> unit
        [<Emit("$0.unionWith($1)")>] abstract UnionWith: seq<'T> -> unit
        [<Emit("$0.containsNow($1)")>] abstract ContainsNow: 'T -> bool
        [<Emit("$0.currentCount")>] abstract CurrentCount: int
        /// Incremental update to a new snapshot — returns whether anything changed.
        [<Emit("$0.updateTo($1)")>] abstract UpdateTo: HashSet<'T> -> bool

    [<Import("cset", from="@aardworx/wombat.adaptive")>]
    let csetNew<'T> (): cset<'T> = jsNative

    [<Import("cset", from="@aardworx/wombat.adaptive")>]
    let csetOfSeq<'T> (_initial: seq<'T>): cset<'T> = jsNative

    type IASetNs =
        /// TS arg order: (f, set)
        abstract map<'A, 'B>: ('A -> 'B) * aset<'A> -> aset<'B>
        abstract filter<'T>: ('T -> bool) * aset<'T> -> aset<'T>
        abstract choose<'A, 'B>: ('A -> 'B option) * aset<'A> -> aset<'B>
        abstract collect<'A, 'B>: ('A -> aset<'B>) * aset<'A> -> aset<'B>
        abstract union<'T>: aset<'T> * aset<'T> -> aset<'T>
        abstract empty<'T>: unit -> aset<'T>
        abstract single<'T>: 'T -> aset<'T>
        abstract ofSeq<'T>: seq<'T> -> aset<'T>
        abstract ofArray<'T>: 'T[] -> aset<'T>
        abstract count<'T>: aset<'T> -> aval<int>
        abstract force<'T>: aset<'T> -> obj
        abstract bind<'A, 'B>: ('A -> aset<'B>) * aval<'A> -> aset<'B>
        // §1 combinator gaps. Collection-typed params/returns use `obj`
        // (HashSet etc. are declared later in the file); the shim casts.
        abstract contains<'T>: 'T * aset<'T> -> aval<bool>
        abstract exists<'T>: ('T -> bool) * aset<'T> -> aval<bool>
        abstract forall<'T>: ('T -> bool) * aset<'T> -> aval<bool>
        abstract fold<'T, 'S>: ('S -> 'T -> 'S) * 'S * aset<'T> -> aval<'S>
        abstract isEmpty<'T>: aset<'T> -> aval<bool>
        abstract sum: aset<float> -> aval<float>
        abstract ofAVal<'T>: aval<seq<'T>> -> aset<'T>
        abstract ofHashSet<'T>: obj -> aset<'T>
        abstract toAVal<'T>: aset<'T> -> aval<seq<'T>>

    [<Import("ASet", from="@aardworx/wombat.adaptive")>]
    let ASet: IASetNs = jsNative

    /// Normalise a possibly-facade aset to a camelCase object the engine
    /// reads. Native wombat sets (which already have `getReader`) pass
    /// through; F#-implemented facades (puresg's ChangeableModel*, whose
    /// Fable-emitted members are PascalCase) get a cached camelCase
    /// wrapper delegating to their `IsConstant`/`Content`/`GetReader`/
    /// `History`. Applied by the shim's ASet namespace functions.
    [<Emit("(typeof $0.getReader==='function') ? $0 : ($0.__wbEngine || ($0.__wbEngine={get isConstant(){return $0.IsConstant},get content(){return $0.Content},getReader(){return $0.GetReader()},get history(){return $0.History}}))")>]
    let asEngineSet<'T> (_s: aset<'T>) : aset<'T> = jsNative

    // ---------------- amap / cmap ----------------

    /// FDA-shaped, implementable amap (4 core members). See `aset`.
    [<AllowNullLiteral>]
    type amap<'K, 'V> =
        [<Emit("$0.isConstant")>] abstract IsConstant: bool
        [<Emit("$0.content")>] abstract Content: aval<HashMap<'K, 'V>>
        [<Emit("$0.getReader()")>] abstract GetReader: unit -> obj
        [<Emit("$0.history")>] abstract History: obj

    [<AllowNullLiteral>]
    type cmap<'K, 'V> =
        inherit amap<'K, 'V>
        [<Emit("$0.add($1, $2)")>] abstract Add: 'K * 'V -> bool
        [<Emit("$0.remove($1)")>] abstract Remove: 'K -> bool
        [<Emit("$0.clear()")>] abstract Clear: unit -> unit
        [<Emit("$0.containsKey($1)")>] abstract ContainsKey: 'K -> bool
        [<Emit("$0.tryGetValue($1)")>] abstract TryGetValue: 'K -> 'V option
        [<Emit("$0.set($1, $2)")>] abstract SetItem: 'K * 'V -> unit
        [<Emit("$0.currentCount")>] abstract CurrentCount: int
        /// Incremental update to a new snapshot — returns whether anything changed.
        [<Emit("$0.updateTo($1)")>] abstract UpdateTo: HashMap<'K, 'V> -> bool

    [<Import("cmap", from="@aardworx/wombat.adaptive")>]
    let cmapNew<'K, 'V> (): cmap<'K, 'V> = jsNative

    type IAMapNs =
        abstract empty<'K, 'V>: unit -> amap<'K, 'V>
        abstract single<'K, 'V>: 'K * 'V -> amap<'K, 'V>
        abstract ofSeq<'K, 'V>: seq<'K * 'V> -> amap<'K, 'V>
        abstract tryFind<'K, 'V>: 'K * amap<'K, 'V> -> aval<'V option>
        abstract count<'K, 'V>: amap<'K, 'V> -> aval<int>
        abstract force<'K, 'V>: amap<'K, 'V> -> obj
        abstract map<'K, 'V1, 'V2>: ('K -> 'V1 -> 'V2) * amap<'K, 'V1> -> amap<'K, 'V2>
        abstract mapValue<'K, 'V1, 'V2>: ('V1 -> 'V2) * amap<'K, 'V1> -> amap<'K, 'V2>
        abstract filter<'K, 'V>: ('K -> 'V -> bool) * amap<'K, 'V> -> amap<'K, 'V>
        abstract bind<'A, 'K, 'V>: ('A -> amap<'K, 'V>) * aval<'A> -> amap<'K, 'V>
        // §1 combinator gaps. `toASet` yields `aset<KeyValuePair>` (obj here).
        abstract choose<'K, 'V1, 'V2>: ('K -> 'V1 -> 'V2 option) * amap<'K, 'V1> -> amap<'K, 'V2>
        abstract find<'K, 'V>: 'K * amap<'K, 'V> -> aval<'V>
        abstract exists<'K, 'V>: ('K -> 'V -> bool) * amap<'K, 'V> -> aval<bool>
        abstract forall<'K, 'V>: ('K -> 'V -> bool) * amap<'K, 'V> -> aval<bool>
        abstract fold<'K, 'V, 'S>: ('S -> 'K -> 'V -> 'S) * 'S * amap<'K, 'V> -> aval<'S>
        abstract isEmpty<'K, 'V>: amap<'K, 'V> -> aval<bool>
        abstract ofAVal<'K, 'V>: aval<seq<'K * 'V>> -> amap<'K, 'V>
        abstract ofHashMap<'K, 'V>: obj -> amap<'K, 'V>
        abstract toASet<'K, 'V>: amap<'K, 'V> -> aset<obj>

    [<Import("AMap", from="@aardworx/wombat.adaptive")>]
    let AMap: IAMapNs = jsNative

    /// camelCase normaliser for amap facades. See `asEngineSet`.
    [<Emit("(typeof $0.getReader==='function') ? $0 : ($0.__wbEngine || ($0.__wbEngine={get isConstant(){return $0.IsConstant},get content(){return $0.Content},getReader(){return $0.GetReader()},get history(){return $0.History}}))")>]
    let asEngineMap<'K, 'V> (_m: amap<'K, 'V>) : amap<'K, 'V> = jsNative

    /// KeyValuePair accessors — `AMap.toASet` yields these.
    [<Emit("$0.key")>]
    let kvpKey<'K> (_kvp: obj) : 'K = jsNative
    [<Emit("$0.value")>]
    let kvpValue<'V> (_kvp: obj) : 'V = jsNative

    // ---------------- alist / clist ----------------

    /// FDA-shaped, implementable alist (4 core members). See `aset`.
    [<AllowNullLiteral>]
    type alist<'T> =
        [<Emit("$0.isConstant")>] abstract IsConstant: bool
        [<Emit("$0.content")>] abstract Content: aval<IndexList<'T>>
        [<Emit("$0.getReader()")>] abstract GetReader: unit -> obj
        [<Emit("$0.history")>] abstract History: obj

    [<AllowNullLiteral>]
    type clist<'T> =
        inherit alist<'T>
        [<Emit("$0.add($1)")>] abstract Add: 'T -> obj
        [<Emit("$0.prepend($1)")>] abstract Prepend: 'T -> obj
        [<Emit("$0.removeAt($1)")>] abstract RemoveAt: int -> obj
        [<Emit("$0.clear()")>] abstract Clear: unit -> unit
        [<Emit("$0.itemAt($1)")>] abstract ItemAt: int -> 'T
        [<Emit("$0.currentCount")>] abstract CurrentCount: int
        /// Incremental update to a new snapshot — returns whether anything changed.
        [<Emit("$0.updateTo($1)")>] abstract UpdateTo: IndexList<'T> -> bool
        /// FDA-parity overloads (real clist.UpdateTo also takes list/seq/array):
        /// the JS side rebuilds an IndexList from the materialised array. F#
        /// lists and seqs compile to iterables under Fable, so Array.from applies.
        [<Emit("$0.updateToArray(Array.from($1))")>] abstract UpdateTo: list<'T> -> bool
        [<Emit("$0.updateToArray(Array.from($1))")>] abstract UpdateTo: seq<'T> -> bool
        [<Emit("$0.updateToArray($1)")>] abstract UpdateTo: 'T[] -> bool

    [<Import("clist", from="@aardworx/wombat.adaptive")>]
    let clistNew<'T> (): clist<'T> = jsNative

    [<Import("clist", from="@aardworx/wombat.adaptive")>]
    let clistOfSeq<'T> (_initial: seq<'T>): clist<'T> = jsNative

    type IAListNs =
        abstract empty<'T>: unit -> alist<'T>
        abstract single<'T>: 'T -> alist<'T>
        abstract ofSeq<'T>: seq<'T> -> alist<'T>
        abstract ofArray<'T>: 'T[] -> alist<'T>
        abstract map<'A, 'B>: ('A -> 'B) * alist<'A> -> alist<'B>
        abstract filter<'T>: ('T -> bool) * alist<'T> -> alist<'T>
        abstract choose<'A, 'B>: ('A -> 'B option) * alist<'A> -> alist<'B>
        abstract append<'T>: alist<'T> * alist<'T> -> alist<'T>
        abstract count<'T>: alist<'T> -> aval<int>
        abstract force<'T>: alist<'T> -> obj
        abstract bind<'A, 'B>: ('A -> alist<'B>) * aval<'A> -> alist<'B>
        // §1 combinator gaps. Indexed mappings take the Index as `obj`
        // (declared later); the shim casts to the FSharp.Data.Adaptive
        // `Index`. `init`/`range` take `aval<int>` bounds (TS shape).
        abstract mapi<'A, 'B>: (obj -> 'A -> 'B) * alist<'A> -> alist<'B>
        abstract choosei<'A, 'B>: (obj -> 'A -> 'B option) * alist<'A> -> alist<'B>
        abstract filteri<'A>: (obj -> 'A -> bool) * alist<'A> -> alist<'A>
        abstract collect<'A, 'B>: ('A -> alist<'B>) * alist<'A> -> alist<'B>
        abstract isEmpty<'T>: alist<'T> -> aval<bool>
        abstract sum: alist<float> -> aval<float>
        abstract init<'T>: aval<int> * (int -> 'T) -> alist<'T>
        abstract range: aval<int> * aval<int> -> alist<int>
        abstract ofAVal<'T>: aval<seq<'T>> -> alist<'T>
        abstract ofIndexList<'T>: obj -> alist<'T>
        abstract toAVal<'T>: alist<'T> -> aval<seq<'T>>

    [<Import("AList", from="@aardworx/wombat.adaptive")>]
    let AList: IAListNs = jsNative

    /// camelCase normaliser for alist facades. See `asEngineSet`.
    [<Emit("(typeof $0.getReader==='function') ? $0 : ($0.__wbEngine || ($0.__wbEngine={get isConstant(){return $0.IsConstant},get content(){return $0.Content},getReader(){return $0.GetReader()},get history(){return $0.History}}))")>]
    let asEngineList<'T> (_l: alist<'T>) : alist<'T> = jsNative

