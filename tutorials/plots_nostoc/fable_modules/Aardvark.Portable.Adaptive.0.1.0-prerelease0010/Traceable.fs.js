
import { toArray as toArray_2, map } from "../fable-library-js.5.28.0/Seq.js";
import { IndexList, clist, transact, cval, HashMap } from "@aardworx/wombat.adaptive";
import { ChangeableConstructors_cmap } from "./Adaptive.fs.js";
import { array_type, list_type, class_type } from "../fable-library-js.5.28.0/Reflection.js";
import { HashMap_empty } from "../Aardvark.Portable.Collections.0.1.0-prerelease0010/Collections.fs.js";
import { equals, disposeSafe, getEnumerator } from "../fable-library-js.5.28.0/Util.js";
import { value as value_2 } from "../fable-library-js.5.28.0/Option.js";
import { initialize, map as map_1, fill, setItem, item } from "../fable-library-js.5.28.0/Array.js";
import { max } from "../fable-library-js.5.28.0/Double.js";
import { toArray as toArray_1 } from "../fable-library-js.5.28.0/List.js";

/**
 * Hash-keyed map of sub-models. Each key owns a connector (`init`/`update`);
 * the exposed `amap<'K,'A>` is a native cmap of `view`s kept in sync.
 */
export class ChangeableModelMap$4 {
    constructor(initial, init, update, view) {
        let xs;
        this.init = init;
        this.update = update;
        this.view = view;
        this.connectors = ((xs = map((tupledArg) => [tupledArg[0], this.init(tupledArg[1])], initial), HashMap.ofSeq(xs)));
        this.current = cval(initial);
        this.store = ChangeableConstructors_cmap(map((tupledArg_1) => [tupledArg_1[0], this.view(tupledArg_1[1])], this.connectors));
    }
    get IsConstant() {
        const _ = this;
        return _.store.isConstant;
    }
    get Content() {
        const _ = this;
        return _.store.content;
    }
    GetReader() {
        const _ = this;
        return _.store.getReader();
    }
    get History() {
        const _ = this;
        return _.store.history;
    }
}

export function ChangeableModelMap$4_$reflection(gen0, gen1, gen2, gen3) {
    return class_type("FSharp.Data.Traceable.ChangeableModelMap`4", [gen0, gen1, gen2, gen3], ChangeableModelMap$4);
}

export function ChangeableModelMap$4_$ctor_Z4DBA4F21(initial, init, update, view) {
    return new ChangeableModelMap$4(initial, init, update, view);
}

export function ChangeableModelMap$4__get_Current(_) {
    return _.current;
}

export function ChangeableModelMap$4__Update_BA5DE49(_, value) {
    transact(() => {
        let next = HashMap_empty();
        const enumerator = getEnumerator(value);
        try {
            while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
                let m_1;
                const forLoopVar = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
                const v = forLoopVar[1];
                const k = forLoopVar[0];
                let c;
                let matchValue;
                const m = _.connectors;
                matchValue = (m.tryFind(k));
                c = ((matchValue == null) ? _.init(v) : _.update(value_2(matchValue), v));
                next = ((m_1 = next, m_1.add(k, c)));
            }
        }
        finally {
            disposeSafe(enumerator);
        }
        _.connectors = next;
        _.current.value = value;
        let views;
        const xs = map((tupledArg) => [tupledArg[0], _.view(tupledArg[1])], next);
        views = HashMap.ofSeq(xs);
        _.store.updateTo(views);
    });
}

function ListReconcile_lcsMatch(cmp, prev, next) {
    const n = prev.length | 0;
    const m = next.length | 0;
    const w = (m + 1) | 0;
    const dp = new Int32Array(Math.imul(n + 1, w));
    for (let i = (n - 1) | 0; i >= 0; i--) {
        for (let j = (m - 1) | 0; j >= 0; j--) {
            setItem(dp, (Math.imul(i, w) + j) | 0, (cmp(prev[i] ?? item(i, prev), next[j] ?? item(j, next)) ? ((item((Math.imul(i + 1, w) + (j + 1)) | 0, dp) + 1) | 0) : max(item((Math.imul(i + 1, w) + j) | 0, dp), item((Math.imul(i, w) + (j + 1)) | 0, dp))) | 0);
        }
    }
    const matchOf = fill(new Int32Array(m), 0, m, -1);
    let i_1 = 0;
    let j_1 = 0;
    while ((i_1 < n) && (j_1 < m)) {
        if (cmp(prev[i_1] ?? item(i_1, prev), next[j_1] ?? item(j_1, next))) {
            setItem(matchOf, j_1, i_1 | 0);
            i_1 = ((i_1 + 1) | 0);
            j_1 = ((j_1 + 1) | 0);
        }
        else if (item((Math.imul(i_1 + 1, w) + j_1) | 0, dp) >= item((Math.imul(i_1, w) + (j_1 + 1)) | 0, dp)) {
            i_1 = ((i_1 + 1) | 0);
        }
        else {
            j_1 = ((j_1 + 1) | 0);
        }
    }
    return matchOf;
}

/**
 * Ordered list of sub-models. Connectors follow their element via an
 * LCS diff (structural element equality); the exposed `alist<'A>` is a
 * native clist of `view`s synced via `UpdateTo`.
 */
export class ChangeableModelList$3 {
    constructor(initial, init, update, view) {
        this.init = init;
        this.update = update;
        this.view = view;
        this.elems = (initial.toArray());
        this.connectors = map_1(this.init, this.elems);
        this.current = cval(initial);
        this.store = clist(map_1(this.view, this.connectors));
    }
    get IsConstant() {
        const _ = this;
        return _.store.isConstant;
    }
    get Content() {
        const _ = this;
        return _.store.content;
    }
    GetReader() {
        const _ = this;
        return _.store.getReader();
    }
    get History() {
        const _ = this;
        return _.store.history;
    }
}

export function ChangeableModelList$3_$reflection(gen0, gen1, gen2) {
    return class_type("FSharp.Data.Traceable.ChangeableModelList`3", [gen0, gen1, gen2], ChangeableModelList$3);
}

export function ChangeableModelList$3_$ctor_5EA98292(initial, init, update, view) {
    return new ChangeableModelList$3(initial, init, update, view);
}

export function ChangeableModelList$3__get_Current(_) {
    return _.current;
}

export function ChangeableModelList$3__Update_Z78F8E77B(_, value) {
    transact(() => {
        const views = ChangeableModelList$3__reconcile(_, equals, value.toArray());
        _.current.value = value;
        _.store.updateTo(views);
    });
}

export function ChangeableModelList$3__reconcile(this$, cmp, arr) {
    const matchOf = ListReconcile_lcsMatch(cmp, this$.elems, arr);
    const next = initialize(arr.length, (j) => (((matchOf[j] ?? item(j, matchOf)) >= 0) ? this$.update(item(matchOf[j] ?? item(j, matchOf), this$.connectors), arr[j] ?? item(j, arr)) : this$.init(arr[j] ?? item(j, arr))));
    this$.connectors = next;
    this$.elems = arr;
    const xs = map_1(this$.view, next);
    return IndexList.ofArray(xs);
}

/**
 * Generic ordered source (`'S` via `toArray`), reconciled by the supplied
 * `cmp` through the same LCS diff — move-stable connector reuse.
 */
export class ChangeableModelListGeneric$4 {
    constructor(initial, toArray, cmp, init, update, view) {
        this.toArray = toArray;
        this.cmp = cmp;
        this.init = init;
        this.update = update;
        this.view = view;
        this.elems = this.toArray(initial);
        this.connectors = map_1(this.init, this.elems);
        this.current = cval(initial);
        this.store = clist(map_1(this.view, this.connectors));
    }
    get IsConstant() {
        const _ = this;
        return _.store.isConstant;
    }
    get Content() {
        const _ = this;
        return _.store.content;
    }
    GetReader() {
        const _ = this;
        return _.store.getReader();
    }
    get History() {
        const _ = this;
        return _.store.history;
    }
}

export function ChangeableModelListGeneric$4_$reflection(gen0, gen1, gen2, gen3) {
    return class_type("FSharp.Data.Traceable.ChangeableModelListGeneric`4", [gen0, gen1, gen2, gen3], ChangeableModelListGeneric$4);
}

export function ChangeableModelListGeneric$4_$ctor_3406EE55(initial, toArray, cmp, init, update, view) {
    return new ChangeableModelListGeneric$4(initial, toArray, cmp, init, update, view);
}

export function ChangeableModelListGeneric$4__get_Current(_) {
    return _.current;
}

export function ChangeableModelListGeneric$4__Update_2B595(_, value) {
    transact(() => {
        let xs;
        const arr = _.toArray(value);
        const matchOf = ListReconcile_lcsMatch(_.cmp, _.elems, arr);
        const next = initialize(arr.length, (j) => (((matchOf[j] ?? item(j, matchOf)) >= 0) ? _.update(item(matchOf[j] ?? item(j, matchOf), _.connectors), arr[j] ?? item(j, arr)) : _.init(arr[j] ?? item(j, arr))));
        _.connectors = next;
        _.elems = arr;
        _.current.value = value;
        _.store.updateTo((xs = map_1(_.view, next), IndexList.ofArray(xs)));
    });
}

export class ChangeableModelListList$3 extends ChangeableModelListGeneric$4 {
    constructor(initial, cmp, init, update, view) {
        super(initial, toArray_1, cmp, init, update, view);
    }
}

export function ChangeableModelListList$3_$reflection(gen0, gen1, gen2) {
    return class_type("FSharp.Data.Traceable.ChangeableModelListList`3", [gen0, gen1, gen2], ChangeableModelListList$3, ChangeableModelListGeneric$4_$reflection(list_type(gen0), gen0, gen1, gen2));
}

export function ChangeableModelListList$3_$ctor_Z7DF9D7B6(initial, cmp, init, update, view) {
    return new ChangeableModelListList$3(initial, cmp, init, update, view);
}

export class ChangeableModelListArray$3 extends ChangeableModelListGeneric$4 {
    constructor(initial, cmp, init, update, view) {
        super(initial, (x) => x, cmp, init, update, view);
    }
}

export function ChangeableModelListArray$3_$reflection(gen0, gen1, gen2) {
    return class_type("FSharp.Data.Traceable.ChangeableModelListArray`3", [gen0, gen1, gen2], ChangeableModelListArray$3, ChangeableModelListGeneric$4_$reflection(array_type(gen0), gen0, gen1, gen2));
}

export function ChangeableModelListArray$3_$ctor_Z514A095D(initial, cmp, init, update, view) {
    return new ChangeableModelListArray$3(initial, cmp, init, update, view);
}

export class ChangeableModelListSeq$3 extends ChangeableModelListGeneric$4 {
    constructor(initial, cmp, init, update, view) {
        super(initial, toArray_2, cmp, init, update, view);
    }
}

export function ChangeableModelListSeq$3_$reflection(gen0, gen1, gen2) {
    return class_type("FSharp.Data.Traceable.ChangeableModelListSeq`3", [gen0, gen1, gen2], ChangeableModelListSeq$3, () => ChangeableModelListGeneric$4_$reflection(class_type("System.Collections.Generic.IEnumerable`1", [gen0]), gen0, gen1, gen2));
}

export function ChangeableModelListSeq$3_$ctor_69CD0BC7(initial, cmp, init, update, view) {
    return new ChangeableModelListSeq$3(initial, cmp, init, update, view);
}

