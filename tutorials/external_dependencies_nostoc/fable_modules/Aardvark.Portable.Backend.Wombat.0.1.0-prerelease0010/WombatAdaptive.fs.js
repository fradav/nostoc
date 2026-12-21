
import { AbstractVal, markOutdated } from "@aardworx/wombat.adaptive";
import { Exception } from "../fable-library-js.5.28.0/Util.js";
import { class_type } from "../fable-library-js.5.28.0/Reflection.js";

/**
 * Inheritable adaptive-value base for the shim. Subclasses override the
 * F# `Compute`; the camelCase `compute` bridge below is what wombat's
 * `getValue` actually calls (Emit governs reads, not an implementor's
 * emitted member name — so the bridge must be a real `compute` method).
 * `IsAVal` exposes the (always-present) aval coercion for F# typing.
 */
export class AbstractVal$1 extends AbstractVal {
    constructor() {
        super();
    }
    compute(t) {
        const this$ = this;
        return this$.Compute(t);
    }
    MarkOutdated() {
        const this$ = this;
        markOutdated(this$);
    }
    Force() {
        throw new Exception("A function supposed to be replaced by native code has been called, please check.");
    }
    Map(_f) {
        throw new Exception("A function supposed to be replaced by native code has been called, please check.");
    }
    Bind(_f) {
        throw new Exception("A function supposed to be replaced by native code has been called, please check.");
    }
    AddCallback(_f) {
        throw new Exception("A function supposed to be replaced by native code has been called, please check.");
    }
}

export function AbstractVal$1_$reflection(gen0) {
    return class_type("Aardvark.Portable.Backend.Wombat.WombatAdaptive.AbstractVal`1", [gen0], AbstractVal$1, class_type("Aardvark.Portable.Backend.Wombat.WombatAdaptive.AbstractValBase`1", [gen0], AbstractVal));
}

