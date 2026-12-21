namespace Aardvark.Portable.Backend.Wombat

open Fable.Core
open Fable.Core.JsInterop

/// Bindings to `@aardworx/wombat.dom`.
///
/// VNodes are plain objects of shape `{ _tag: "element"|"fragment"|"component", tag?, props }`.
/// We construct them directly with `createObj` rather than calling `jsx()` —
/// the dispatch in `mount.ts` only inspects `_tag`/`tag`/`props`, and the
/// extra factory call buys us nothing.
///
/// Event listeners and attribute values both go in `props` keyed by
/// camelCase name (`onClick`, `class`, `id`, `style`, `value`, ...);
/// `bindings/attr.ts` routes them.
///
/// The scene subpath `@aardworx/wombat.dom/scene` exposes the `SgNode`
/// tagged-union (kind discriminator). We construct nodes the same way:
/// `createObj [ "kind" ==> "Group"; "children" ==> ... ]`.
module WombatDom =

    // ---------------- Disposable / MountResult ----------------

    [<AllowNullLiteral>]
    type IDisposableJs =
        [<Emit("$0.dispose()")>] abstract Dispose: unit -> unit

    [<AllowNullLiteral>]
    type Scope =
        inherit IDisposableJs
        [<Emit("$0.isDisposed")>] abstract IsDisposed: bool

    [<AllowNullLiteral>]
    type MountResult =
        [<Emit("$0.scope")>]    abstract Scope: Scope
        [<Emit("$0.dispose()")>] abstract Dispose: unit -> unit

    // ---------------- VNode ----------------

    /// Opaque VNode handle (plain JS object — `{ _tag, tag, props }`).
    /// We hide the internals; consumers go through the helpers below.
    [<AllowNullLiteral>]
    type VNode = interface end

    /// Build an element VNode: `{ _tag:"element", tag, props }`.
    /// `props` is a plain object keyed by camelCase attr/event name.
    let inline mkElement (tag: string) (props: obj) : VNode =
        createObj [
            "_tag" ==> "element"
            "tag"  ==> tag
            "props" ==> props
        ] |> unbox

    /// Build a fragment VNode: `{ _tag:"fragment", props:{children} }`.
    let inline mkFragment (children: obj) : VNode =
        createObj [
            "_tag" ==> "fragment"
            "props" ==> createObj [ "children" ==> children ]
        ] |> unbox

    // ---------------- mount() ----------------

    /// `mount(root, vnode, opts?)` from `@aardworx/wombat.dom`.
    [<Import("mount", from="@aardworx/wombat.dom")>]
    let mount (_root: obj) (_vnode: VNode) : MountResult = jsNative

    /// Convenience: lookup an element via querySelector and mount.
    [<Emit("document.querySelector($0)")>]
    let querySelector (_selector: string) : obj = jsNative

    // ---------------- Scene subpath ----------------

    /// `SgNode` is a tagged union via the `.kind` field (string). We
    /// represent it as an opaque interface; constructors below build
    /// the right object shapes per `dist/scene/sg.d.ts`.
    [<AllowNullLiteral>]
    type SgNode = interface end

    /// `SgEmpty`. Most scene-tree algorithms tolerate Empty as a no-op.
    let inline sgEmpty () : SgNode =
        createObj [ "kind" ==> "Empty" ] |> unbox

    /// Ordered group: `kind:"Group"`, `children: alist<SgNode>`.
    /// The portable Dom layer hands us an alist; we forward it as-is.
    let inline sgGroup (children: obj) : SgNode =
        createObj [
            "kind" ==> "Group"
            "children" ==> children
        ] |> unbox

    /// Trafo scope: `kind:"Trafo"`, `value: TrafoValue`, `child: SgNode`.
    let inline sgTrafo (value: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "Trafo"
            "value" ==> value
            "child" ==> child
        ] |> unbox

    /// Shader scope: `kind:"Shader"`, `effect: Effect`, `child: SgNode`.
    let inline sgShader (effect: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "Shader"
            "effect" ==> effect
            "child" ==> child
        ] |> unbox

    /// Active scope: `kind:"Active"`, `active: aval<bool>`, `child: SgNode`.
    let inline sgActive (active: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "Active"
            "active" ==> active
            "child" ==> child
        ] |> unbox

    /// CullMode scope.
    let inline sgCullMode (mode: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "CullMode"
            "mode" ==> mode
            "child" ==> child
        ] |> unbox

    /// DepthTest scope.
    let inline sgDepthTest (mode: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "DepthTest"
            "mode" ==> mode
            "child" ==> child
        ] |> unbox

    /// BlendMode scope (NOT adaptive — pipeline-cache invariant).
    let inline sgBlendMode (mode: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "BlendMode"
            "mode" ==> mode
            "child" ==> child
        ] |> unbox

    /// Mode (primitive topology) scope.
    let inline sgMode (mode: obj) (child: SgNode) : SgNode =
        createObj [
            "kind" ==> "Mode"
            "mode" ==> mode
            "child" ==> child
        ] |> unbox

    // The full SgUniform / SgLeaf / SgInstanced / picking constructors
    // require interop with wombat.rendering BufferView / DrawCall types,
    // which are not yet bound. Phase 5 ships the scopes above (enough for
    // the shape of a scene tree); leaf/uniform constructors land alongside
    // the runtime-binding work in Phase 6.

    /// `sgVNode(node)` from `@aardworx/wombat.dom/scene` — wraps an
    /// SgNode in a Fragment-shaped VNode so it can sit inside JSX-style
    /// children. Useful for embedding a scene tree as a child of a DOM
    /// element.
    [<Import("sgVNode", from="@aardworx/wombat.dom/scene")>]
    let sgVNode (_node: SgNode) : VNode = jsNative

    /// `compileScene(sg, output, opts?)` — turns an SgNode into an
    /// `alist<Command>` that wombat.rendering's Runtime consumes.
    /// Phase 6 wires this to the runtime; here it is for completeness.
    [<Import("compileScene", from="@aardworx/wombat.dom/scene")>]
    let compileScene (_sg: SgNode) (_output: obj) (_opts: obj) : obj = jsNative

    // ---------------- Imperative Sg namespace + RenderControl ----------------
    //
    // These are the surface used by the portable Sg combinator routing
    // (Aardvark.Portable.Dom/Sg.fs Fable side). The `Sg` namespace
    // exports a curried/uncurried mix of factories from
    // `@aardworx/wombat.dom/scene` (constructors.ts). We bind them as
    // raw `obj` and call them through dynamic interop — that keeps the
    // binding boilerplate small and matches the heterogeneous arities
    // (e.g. `Sg.shader(effect, child)` vs `Sg.depthTest(mode)(child)`).

    /// The `Sg` namespace object — `Sg.shader`, `Sg.trafo`, `Sg.view`,
    /// `Sg.proj`, `Sg.group`, `Sg.uniform`, `Sg.onClick`, `Sg.cullMode`,
    /// `Sg.depthTest`, `Sg.mode`, `Sg.active`, `Sg.leaf` etc. all hang
    /// off this single object. See `wombat.dom/src/scene/constructors.ts`.
    [<Import("Sg", from="@aardworx/wombat.dom/scene")>]
    let SgNs : obj = jsNative

    /// The `<RenderControl>` JSX component. Used as the `type` field of
    /// a ComponentVNode so wombat.dom's mount.ts recognises and invokes
    /// it (calling its `ref`-callback to attach to a freshly-mounted
    /// canvas, etc.).
    [<Import("RenderControl", from="@aardworx/wombat.dom/scene")>]
    let RenderControlComponent : obj = jsNative

    /// Build a wombat ComponentVNode `{ _tag:"component", type, props }`.
    /// mount.ts calls `type(props)` to expand this into an element/
    /// fragment subtree at mount time.
    let inline mkComponent (componentFn: obj) (props: obj) : VNode =
        Fable.Core.JsInterop.createObj [
            "_tag" ==> "component"
            "type" ==> componentFn
            "props" ==> props
        ] |> unbox

    // ---------------- IBuffer / BufferView / ElementType ----------------
    //
    // Minimal bindings for the leaf-construction path used by
    // `Sg.Adapter (g: IndexedGeometry)` on Fable. See
    // `wombat.rendering/core/iBuffer.ts` + `core/elementType.ts`.

    /// `IBuffer` namespace helper — `IBuffer.fromHost(arrayBuffer)`.
    type IIBufferNs =
        abstract fromHost : data: obj -> obj
        abstract fromGPU  : buffer: obj * ?sizeBytes: float -> obj

    [<Import("IBuffer", from="@aardworx/wombat.rendering/core")>]
    let IBufferNs : IIBufferNs = jsNative

    /// `ElementType` namespace — fixed singletons for vertex / index
    /// formats. Only the fields we use are typed; the rest live on the
    /// JS object and can be reached via `?` if needed.
    type IElementTypeNs =
        [<Emit("$0.V3f")>] abstract V3f : obj
        [<Emit("$0.V4f")>] abstract V4f : obj
        [<Emit("$0.V2f")>] abstract V2f : obj
        [<Emit("$0.U32")>] abstract U32 : obj
        [<Emit("$0.U16")>] abstract U16 : obj

    [<Import("ElementType", from="@aardworx/wombat.rendering/core")>]
    let ElementTypeNs : IElementTypeNs = jsNative
