namespace Aardvark.Portable.Backend.Wombat

open Fable.Core

/// Bindings to `@aardworx/wombat.shader`.
///
/// These are the surface the (phase C) translator-emitting plugin
/// will reach for when constructing the call site replacement for
/// a `[<ShaderEffect>]`-marked F# value. They mirror what
/// `@aardworx/wombat.shader-vite`'s plugin emits today:
///
///   import { stage as __wombat_stage,
///            computeShader as __wombat_compute }
///     from "@aardworx/wombat.shader";
///
///   __wombat_stage(<jsonModule>, <holes>, "<id>", <avalHoles>)
///
/// The `Module` / `HoleGetters` types are intentionally opaque to
/// F# — the plugin builds them as raw JS objects from the wombat
/// IR it produces; user F# code never constructs them by hand.
module WombatShader =

    // ─────────────────────────────────────────────────────────────
    // Opaque IR / hole types
    //
    // The wombat.shader IR `Module` is a JSON-shaped record. The
    // Vite plugin emits it as a literal `JSON.parse(...)` payload;
    // our plugin will do the same. F# never reads its fields, so
    // `obj` is the right shape on the F# side. No `[<Erase>]` —
    // these are aliases for `obj`, not imported nominals.
    // ─────────────────────────────────────────────────────────────

    /// Wombat IR `Module` (`packages/shader/src/ir/types.ts:Module`).
    /// JSON-shaped: `{ types: TypeDef[]; values: ValueDef[]; meta? }`.
    type Module = obj

    /// Closure-hole getter map. Values flow in at `compile()` time
    /// and become inlined IR constants
    /// (`ReadInput("Closure", name, type)` substitution).
    /// Shape: `Record<string, () => HoleValue>`.
    type HoleGetters = obj

    /// Aval-hole getter map. Values flow in at runtime via the
    /// rendering backend's uniform binding plumbing — never inlined.
    /// Shape: `Record<string, () => unknown>`.
    type AvalGetters = obj

    /// Compile target (`"glsl" | "wgsl"`).
    type Target = string

    // ─────────────────────────────────────────────────────────────
    // Effect / Stage / ComputeShader
    // ─────────────────────────────────────────────────────────────

    /// One IR template + its closure-getter map. Internal building
    /// block of `Effect`. Mirrors `runtime/stage.ts:Stage`.
    [<Import("Stage", from = "@aardworx/wombat.shader"); AllowNullLiteral>]
    type Stage =
        abstract template : Module
        abstract holes : HoleGetters
        abstract avalHoles : AvalGetters
        abstract id : string

    /// Compiled effect — what `Effect.compile({ target })` returns.
    /// The shape matches `runtime/compile.ts:CompiledEffect`. Treated
    /// as opaque on the F# side; the rendering backend reads the
    /// `interface` / `stages` fields directly via JS interop.
    [<AllowNullLiteral>]
    type CompiledEffect =
        abstract target : Target
        abstract stages : obj
        abstract ``interface`` : obj
        abstract avalBindings : obj

    /// Compile options passed to `Effect.compile(...)`. JSON-shaped
    /// record with one required field (`target`) plus a fistful of
    /// optional knobs. Built as an anonymous record on the F# side.
    [<AllowNullLiteral>]
    type CompileOptions =
        abstract target : Target

    /// User-facing graphics effect. Mirrors `runtime/stage.ts:Effect`.
    /// Imported as the real exported type from the package.
    [<Import("Effect", from = "@aardworx/wombat.shader"); AllowNullLiteral>]
    type Effect =
        abstract stages : obj
        abstract id : string
        abstract compile : CompileOptions -> CompiledEffect
        abstract dumpIR : unit -> string

    /// Compute pipeline peer of `Effect` — single stage, no
    /// graphics-pipeline composition machinery. Mirrors
    /// `runtime/stage.ts:ComputeShader`.
    [<Import("ComputeShader", from = "@aardworx/wombat.shader"); AllowNullLiteral>]
    type ComputeShader =
        abstract stage : Stage
        abstract id : string
        abstract compile : CompileOptions -> CompiledEffect
        abstract dumpIR : unit -> string

    // ─────────────────────────────────────────────────────────────
    // Factory functions
    //
    // These are the entries the phase-C plugin will emit calls to.
    // Each binding uses the canonical Fable pattern: `[<Import>]`
    // on the `let`, no `[<Emit>]` rewriting, no `[<Erase>]` — the
    // emitted JS is a plain function call `stage(template, holes,
    // id, avalHoles)`.
    // ─────────────────────────────────────────────────────────────

    /// `stage(template, holes, id?, avalHoles?)` — wrap a single IR
    /// stage into an `Effect`. Phase-C plugin emits a call to this
    /// (re-imported as `__wombat_stage` to match the Vite plugin's
    /// emitted call shape).
    [<Import("stage", from = "@aardworx/wombat.shader")>]
    let stage
        (_template : Module)
        (_holes : HoleGetters)
        (_id : string)
        (_avalHoles : AvalGetters)
        : Effect = jsNative

    /// `effect(...effects)` — compose any number of effects. Stage
    /// lists are flattened in argument order; the optimiser fuses
    /// v+v / f+f at compile time. Variadic on the JS side; we don't
    /// expose a typed F# variadic — pass an array and spread on the
    /// caller (the plugin won't need this directly).
    [<Import("effect", from = "@aardworx/wombat.shader"); Emit("effect(...$0)")>]
    let composeEffects (_effects : Effect[]) : Effect = jsNative

    /// `computeShader(template, holes, id?, avalHoles?)` — compute
    /// peer of `stage(...)`. The phase-C plugin will emit calls to
    /// this for `[<ShaderEffect>]`-marked compute shaders.
    [<Import("computeShader", from = "@aardworx/wombat.shader")>]
    let computeShader
        (_template : Module)
        (_holes : HoleGetters)
        (_id : string)
        (_avalHoles : AvalGetters)
        : ComputeShader = jsNative

    /// `compileShaderSource(source, entries, options)` — escape
    /// hatch that compiles a TypeScript shader source string
    /// straight through the wombat frontend. Bound here for
    /// completeness; the F# path doesn't go through this.
    [<Import("compileShaderSource", from = "@aardworx/wombat.shader")>]
    let compileShaderSource
        (_source : string)
        (_entries : obj)
        (_options : CompileOptions)
        : CompiledEffect = jsNative
