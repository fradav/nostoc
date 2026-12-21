// ─────────────────────────────────────────────────────────────────────────
// FSharp.Data.Adaptive persistent collections — Fable shim, backed by
// @aardworx/wombat.adaptive. Companion to Aardvark.Portable.Adaptive's
// Adaptive.fs: together the two files own `namespace FSharp.Data.Adaptive`
// on Fable (this one contributes HashSet / HashMap / IndexList + deltas).
//
// On .NET the file is empty; the real FSharp.Data.Adaptive NuGet package
// provides these types. See Adaptive.fs for the full rationale + the
// paket `Fable` group that keeps the real package out of the Fable crack.
// ─────────────────────────────────────────────────────────────────────────

#if FABLE_COMPILER
namespace FSharp.Data.Adaptive

open Aardvark.Portable.Backend.Wombat

type HashSet<'T> = WombatAdaptive.HashSet<'T>
type HashMap<'K, 'V> = WombatAdaptive.HashMap<'K, 'V>
type IndexList<'T> = WombatAdaptive.IndexList<'T>
type Index = WombatAdaptive.Index
type HashSetDelta<'T> = WombatAdaptive.HashSetDelta<'T>
type HashMapDelta<'K, 'V> = WombatAdaptive.HashMapDelta<'K, 'V>
type IndexListDelta<'T> = WombatAdaptive.IndexListDelta<'T>
type SetOperation<'T> = WombatAdaptive.SetOperation<'T>
type ElementOperation<'T> = WombatAdaptive.ElementOperation<'T>

module HashSet =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let empty<'T> () : HashSet<'T> = HashSet.empty<'T>()
    let inline single (x: 'T) : HashSet<'T> = HashSet.single x
    let inline ofSeq (xs: seq<'T>) : HashSet<'T> = HashSet.ofSeq xs
    let inline ofList (xs: 'T list) : HashSet<'T> = HashSet.ofArray (List.toArray xs)
    let inline ofArray (xs: 'T[]) : HashSet<'T> = HashSet.ofArray xs

    let inline add (v: 'T) (s: HashSet<'T>) : HashSet<'T> = s.Add(v)
    let inline remove (v: 'T) (s: HashSet<'T>) : HashSet<'T> = s.Remove(v)
    let inline contains (v: 'T) (s: HashSet<'T>) : bool = s.Contains(v)
    let inline tryFind (v: 'T) (s: HashSet<'T>) : 'T option =
        if s.Contains(v) then Some v else None
    let inline count (s: HashSet<'T>) : int = s.Count
    let inline union (a: HashSet<'T>) (b: HashSet<'T>) : HashSet<'T> = a.UnionWith(b)
    let inline intersect (a: HashSet<'T>) (b: HashSet<'T>) : HashSet<'T> = a.IntersectWith(b)
    let inline map (f: 'T -> 'U) (s: HashSet<'T>) : HashSet<'U> = s.HsMap(f)
    let inline filter (p: 'T -> bool) (s: HashSet<'T>) : HashSet<'T> = s.HsFilter(p)
    let inline choose (f: 'T -> 'U option) (s: HashSet<'T>) : HashSet<'U> = s.HsChoose(f)
    let inline fold (folder: 'S -> 'T -> 'S) (state: 'S) (s: HashSet<'T>) : 'S = s.Fold(folder, state)
    let inline toArray (s: HashSet<'T>) : 'T[] = s.ToArray()
    let inline toList (s: HashSet<'T>) : 'T list = s.ToArray() |> Array.toList
    let inline toSeq (s: HashSet<'T>) : seq<'T> = s.ToArray() :> seq<_>
    /// Delta `current → next` as a HashSetDelta (`count>0` add, `<0` remove).
    let inline computeDelta (current: HashSet<'T>) (next: HashSet<'T>) : HashSetDelta<'T> =
        HashSetDeltaNs.ofHashMap (unbox (current.ComputeDeltaStd next))

module HashMap =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let empty<'K, 'V> () : HashMap<'K, 'V> = HashMap.empty<'K, 'V>()
    let inline single (k: 'K) (v: 'V) : HashMap<'K, 'V> = HashMap.single (k, v)
    let inline ofSeq (xs: seq<'K * 'V>) : HashMap<'K, 'V> = HashMap.ofSeq xs
    let inline ofList (xs: ('K * 'V) list) : HashMap<'K, 'V> = HashMap.ofArray (List.toArray xs)
    let inline ofArray (xs: ('K * 'V)[]) : HashMap<'K, 'V> = HashMap.ofArray xs

    let inline add (k: 'K) (v: 'V) (m: HashMap<'K, 'V>) : HashMap<'K, 'V> = m.Add(k, v)
    let inline remove (k: 'K) (m: HashMap<'K, 'V>) : HashMap<'K, 'V> = m.Remove(k)
    let inline tryFind (k: 'K) (m: HashMap<'K, 'V>) : 'V option = m.TryFind(k)
    let inline contains (k: 'K) (m: HashMap<'K, 'V>) : bool = m.ContainsKey(k)
    /// FDA spelling for membership (alias of `contains`).
    let inline containsKey (k: 'K) (m: HashMap<'K, 'V>) : bool = m.ContainsKey(k)
    let inline count (m: HashMap<'K, 'V>) : int = m.Count
    let inline fold (folder: 'S -> 'K -> 'V -> 'S) (state: 'S) (m: HashMap<'K, 'V>) : 'S = m.Fold(folder, state)
    let inline toArray (m: HashMap<'K, 'V>) : obj[] = m.ToArray()
    /// Engine `toArray` yields `[k,v]` JS arrays = Fable `'K*'V` tuples.
    let inline toSeq (m: HashMap<'K, 'V>) : seq<'K * 'V> = unbox (m.ToArray())

/// Set-delta ops — `HashSetDelta.toSeq` yields `SetOperation`s (`Count`/`Value`).
module HashSetDelta =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let inline ofHashMap (m: HashMap<'T, int>) : HashSetDelta<'T> = HashSetDeltaNs.ofHashMap m
    let inline toArray (d: HashSetDelta<'T>) : SetOperation<'T>[] = unbox (d.ToArray())
    let inline toSeq (d: HashSetDelta<'T>) : seq<SetOperation<'T>> = upcast (toArray d)

module IndexList =
    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    let empty<'T> () : IndexList<'T> = IndexList.empty<'T>()
    let inline single (x: 'T) : IndexList<'T> = IndexList.single x
    let inline ofSeq (xs: seq<'T>) : IndexList<'T> = IndexList.ofSeq xs
    let inline ofList (xs: 'T list) : IndexList<'T> = IndexList.ofArray (List.toArray xs)
    let inline ofArray (xs: 'T[]) : IndexList<'T> = IndexList.ofArray xs

    let inline add (v: 'T) (l: IndexList<'T>) : IndexList<'T> = l.Add(v)
    let inline count (l: IndexList<'T>) : int = l.Count
    let inline toArray (l: IndexList<'T>) : 'T[] = l.ToArray()
    let inline toList (l: IndexList<'T>) : 'T list = l.ToArray() |> Array.toList
    let inline toSeq (l: IndexList<'T>) : seq<'T> = l.ToArray() :> seq<_>
    let inline filter (p: 'T -> bool) (l: IndexList<'T>) : IndexList<'T> = l.IlFilter(p)

#else
// .NET: empty — the real FSharp.Data.Adaptive (NuGet) provides the surface.
module internal Aardvark.Portable.Collections.NetShim
#endif
