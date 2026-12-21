
import { class_type } from "../fable-library-js.5.28.0/Reflection.js";
import { transact, cmap, AList, AMap, ASet } from "@aardworx/wombat.adaptive";
import { disposeSafe, getEnumerator } from "../fable-library-js.5.28.0/Util.js";

/**
 * Minimal `ShallowEqualityComparer` — reference identity. Used by the
 * puresg Connector's redundant-update guard (`if not (ShallowEquals(cur,
 * next))`). Safe: distinct instances fall through to `computeDelta`,
 * which is an empty (no-op) delta when the contents actually match.
 */
export class ShallowEqualityComparer$1 {
    constructor() {
    }
}

export function ShallowEqualityComparer$1_$reflection(gen0) {
    return class_type("FSharp.Data.Adaptive.ShallowEqualityComparer`1", [gen0], ShallowEqualityComparer$1);
}

export function ShallowEqualityComparer$1_ShallowEquals_5BDDA0(a, b) {
    return a === b;
}

export function ASet_empty() {
    return ASet.empty();
}

export function AMap_empty() {
    return AMap.empty();
}

export function AList_empty() {
    return AList.empty();
}

export function ChangeableConstructors_cmap(xs) {
    const m = cmap();
    transact(() => {
        const enumerator = getEnumerator(xs);
        try {
            while (enumerator["System.Collections.IEnumerator.MoveNext"]()) {
                const forLoopVar = enumerator["System.Collections.Generic.IEnumerator`1.get_Current"]();
                m.set(forLoopVar[0], forLoopVar[1]);
            }
        }
        finally {
            disposeSafe(enumerator);
        }
    });
    return m;
}

export class Builders_AdaptiveBuilder {
    constructor() {
    }
}

export function Builders_AdaptiveBuilder_$reflection() {
    return class_type("FSharp.Data.Adaptive.Builders.AdaptiveBuilder", undefined, Builders_AdaptiveBuilder);
}

export function Builders_AdaptiveBuilder_$ctor() {
    return new Builders_AdaptiveBuilder();
}

export class Builders_AsetBuilder {
    constructor() {
    }
}

export function Builders_AsetBuilder_$reflection() {
    return class_type("FSharp.Data.Adaptive.Builders.AsetBuilder", undefined, Builders_AsetBuilder);
}

export function Builders_AsetBuilder_$ctor() {
    return new Builders_AsetBuilder();
}

export class Builders_AlistBuilder {
    constructor() {
    }
}

export function Builders_AlistBuilder_$reflection() {
    return class_type("FSharp.Data.Adaptive.Builders.AlistBuilder", undefined, Builders_AlistBuilder);
}

export function Builders_AlistBuilder_$ctor() {
    return new Builders_AlistBuilder();
}

export class Builders_AmapBuilder {
    constructor() {
    }
}

export function Builders_AmapBuilder_$reflection() {
    return class_type("FSharp.Data.Adaptive.Builders.AmapBuilder", undefined, Builders_AmapBuilder);
}

export function Builders_AmapBuilder_$ctor() {
    return new Builders_AmapBuilder();
}

export const Builders_adaptive = Builders_AdaptiveBuilder_$ctor();

export const Builders_aset = Builders_AsetBuilder_$ctor();

export const Builders_alist = Builders_AlistBuilder_$ctor();

export const Builders_amap = Builders_AmapBuilder_$ctor();

