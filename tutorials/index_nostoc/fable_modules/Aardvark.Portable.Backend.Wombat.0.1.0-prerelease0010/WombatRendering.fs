namespace Aardvark.Portable.Backend.Wombat

open Fable.Core

/// Bindings to `@aardworx/wombat.rendering`.
///
/// Conventions (matching `WombatBase.fs` and `WombatAdaptive.fs`):
///   - TypeScript *interfaces* / *types* with no JS class behind them
///     are bound as `[<AllowNullLiteral>]` F# interfaces with abstract
///     getters carrying `[<Emit("$0.field")>]`. Records are read-only
///     so most members are getters; settable fields use a dedicated
///     setter (`SetX`) member because Fable does not honour `with set`
///     on a single Emit.
///   - TS classes with a real JS class behind them (e.g. `Runtime`)
///     are bound as `[<Import("Class", from="...")>]`-decorated F#
///     classes with an ordinary primary constructor and `[<Emit>]`
///     instance members. Do NOT add `[<Erase>]` and do NOT put
///     `[<Emit>]` on the constructor — that breaks Fable's class import
///     wiring (see Phase 2 lessons in the project docs).
///   - TS namespace *objects* (e.g. `RenderTree`, `IBuffer`,
///     `ITexture`, `ISampler`, `PipelineState`) are bound via the
///     "interface + import-let" pattern: declare an `IFooNs` interface
///     with abstract methods, then `[<Import("Foo", from="...")>] let
///     Foo: IFooNs = jsNative`.
///
/// Most handles (`GPUBuffer`, `GPUTexture`, `GPUSampler`, etc.) are
/// kept as `obj` on the F# side — the portable surface in
/// `Aardvark.Portable.Render` doesn't need to peek inside them; the
/// adapter layer that wraps these into `IBuffer` / `ITexture` etc.
/// holds them opaquely.
module WombatRendering =

    open Aardvark.Portable.Backend.Wombat.WombatAdaptive

    // ---------------- Pipeline state types ----------------
    //
    // TS string-literal unions become F# strings in our binding.
    // (Could be modelled as enums + StringEnum but the aliases are
    // load-bearing for the wombat side — strings cross the boundary
    // verbatim.)

    /// `"none" | "front" | "back"`.
    type CullMode = string
    /// `"ccw" | "cw"`.
    type FrontFace = string
    /// `GPUPrimitiveTopology` — `"point-list" | "line-list" |
    /// "line-strip" | "triangle-list" | "triangle-strip"`.
    type Topology = string

    [<AllowNullLiteral>]
    type DepthBias =
        [<Emit("$0.constant")>]   abstract Constant   : float
        [<Emit("$0.slopeScale")>] abstract SlopeScale : float
        [<Emit("$0.clamp")>]      abstract Clamp      : float

    [<AllowNullLiteral>]
    type RasterizerState =
        [<Emit("$0.topology")>]  abstract Topology  : aval<Topology>
        [<Emit("$0.cullMode")>]  abstract CullMode  : aval<CullMode>
        [<Emit("$0.frontFace")>] abstract FrontFace : aval<FrontFace>
        [<Emit("$0.depthBias")>] abstract DepthBias : aval<DepthBias> option

    [<AllowNullLiteral>]
    type DepthState =
        [<Emit("$0.write")>]   abstract Write   : aval<bool>
        /// `GPUCompareFunction` — `"never" | "less" | ...`.
        [<Emit("$0.compare")>] abstract Compare : aval<string>
        [<Emit("$0.clamp")>]   abstract Clamp   : aval<bool> option

    [<AllowNullLiteral>]
    type StencilFaceState =
        [<Emit("$0.compare")>]     abstract Compare     : aval<string>
        [<Emit("$0.failOp")>]      abstract FailOp      : aval<string>
        [<Emit("$0.depthFailOp")>] abstract DepthFailOp : aval<string>
        [<Emit("$0.passOp")>]      abstract PassOp      : aval<string>

    [<AllowNullLiteral>]
    type StencilState =
        [<Emit("$0.enabled")>]   abstract Enabled   : aval<bool>
        [<Emit("$0.reference")>] abstract Reference : aval<int>
        [<Emit("$0.readMask")>]  abstract ReadMask  : aval<int>
        [<Emit("$0.writeMask")>] abstract WriteMask : aval<int>
        [<Emit("$0.front")>]     abstract Front     : StencilFaceState
        [<Emit("$0.back")>]      abstract Back      : StencilFaceState

    [<AllowNullLiteral>]
    type BlendComponentState =
        [<Emit("$0.operation")>] abstract Operation : aval<string>
        [<Emit("$0.srcFactor")>] abstract SrcFactor : aval<string>
        [<Emit("$0.dstFactor")>] abstract DstFactor : aval<string>

    [<AllowNullLiteral>]
    type BlendState =
        [<Emit("$0.color")>]     abstract Color     : BlendComponentState
        [<Emit("$0.alpha")>]     abstract Alpha     : BlendComponentState
        [<Emit("$0.writeMask")>] abstract WriteMask : aval<int>

    [<AllowNullLiteral>]
    type PipelineState =
        [<Emit("$0.rasterizer")>]      abstract Rasterizer      : RasterizerState
        [<Emit("$0.depth")>]           abstract Depth           : DepthState option
        [<Emit("$0.stencil")>]         abstract Stencil         : StencilState option
        [<Emit("$0.alphaToCoverage")>] abstract AlphaToCoverage : aval<bool> option

    /// `PipelineState` namespace (the helper) — `PipelineState.constant(plain)`.
    type IPipelineStateNs =
        abstract constant : obj -> PipelineState

    [<Import("PipelineState", from="@aardworx/wombat.rendering")>]
    let PipelineState : IPipelineStateNs = jsNative

    // ---------------- Resource handles ----------------
    //
    // IBuffer / ITexture / ISampler are TS DUs (`{ kind: "gpu", ... } |
    // { kind: "host", ... } | { kind: "desc", ... }`). The TS side also
    // exports a `const IBuffer = { fromGPU, fromHost }` helper object
    // with the same name as the type. We bind the helper object via the
    // namespace pattern; the "value" side is opaque (`obj`).

    [<AllowNullLiteral>]
    type IBuffer =
        [<Emit("$0.kind")>]      abstract Kind      : string
        [<Emit("$0.sizeBytes")>] abstract SizeBytes : float

    type IIBufferNs =
        abstract fromGPU : buffer: obj * ?sizeBytes: float -> IBuffer
        abstract fromHost : data: obj -> IBuffer

    [<Import("IBuffer", from="@aardworx/wombat.rendering")>]
    let IBuffer : IIBufferNs = jsNative

    [<AllowNullLiteral>]
    type ITexture =
        [<Emit("$0.kind")>] abstract Kind : string

    type IITextureNs =
        abstract fromGPU : texture: obj -> ITexture
        abstract fromExternal : source: obj * ?opts: obj -> ITexture
        abstract fromRaw : raw: obj -> ITexture

    [<Import("ITexture", from="@aardworx/wombat.rendering")>]
    let ITexture : IITextureNs = jsNative

    [<AllowNullLiteral>]
    type ISampler =
        [<Emit("$0.kind")>] abstract Kind : string

    type IISamplerNs =
        abstract fromGPU : sampler: obj -> ISampler
        abstract fromDescriptor : descriptor: obj -> ISampler

    [<Import("ISampler", from="@aardworx/wombat.rendering")>]
    let ISampler : IISamplerNs = jsNative

    // ---------------- BufferView / DrawCall ----------------

    [<AllowNullLiteral>]
    type BufferView =
        [<Emit("$0.buffer")>] abstract Buffer : IBuffer
        [<Emit("$0.offset")>] abstract Offset : float
        [<Emit("$0.stride")>] abstract Stride : int
        [<Emit("$0.format")>] abstract Format : string
        [<Emit("$0.count")>]  abstract Count  : int

    /// `DrawCall = IndexedDrawCall | NonIndexedDrawCall`.
    [<AllowNullLiteral>]
    type DrawCall =
        [<Emit("$0.kind")>] abstract Kind : string

    [<AllowNullLiteral>]
    type IndexedDrawCall =
        inherit DrawCall
        [<Emit("$0.indexCount")>]    abstract IndexCount    : int
        [<Emit("$0.instanceCount")>] abstract InstanceCount : int
        [<Emit("$0.firstIndex")>]    abstract FirstIndex    : int
        [<Emit("$0.baseVertex")>]    abstract BaseVertex    : int
        [<Emit("$0.firstInstance")>] abstract FirstInstance : int

    [<AllowNullLiteral>]
    type NonIndexedDrawCall =
        inherit DrawCall
        [<Emit("$0.vertexCount")>]   abstract VertexCount   : int
        [<Emit("$0.instanceCount")>] abstract InstanceCount : int
        [<Emit("$0.firstVertex")>]   abstract FirstVertex   : int
        [<Emit("$0.firstInstance")>] abstract FirstInstance : int

    // ---------------- Framebuffer ----------------

    [<AllowNullLiteral>]
    type DepthStencilAttachmentSignature =
        [<Emit("$0.format")>]     abstract Format     : string
        [<Emit("$0.hasDepth")>]   abstract HasDepth   : bool
        [<Emit("$0.hasStencil")>] abstract HasStencil : bool

    [<AllowNullLiteral>]
    type FramebufferSignature =
        [<Emit("$0.colors")>]       abstract Colors       : obj  // HashMap<string, GPUTextureFormat>
        [<Emit("$0.colorNames")>]   abstract ColorNames   : string[]
        [<Emit("$0.depthStencil")>] abstract DepthStencil : DepthStencilAttachmentSignature option
        [<Emit("$0.sampleCount")>]  abstract SampleCount  : int

    [<AllowNullLiteral>]
    type IFramebuffer =
        [<Emit("$0.signature")>]            abstract Signature            : FramebufferSignature
        [<Emit("$0.colors")>]               abstract Colors               : obj  // HashMap<string, GPUTextureView>
        [<Emit("$0.depthStencil")>]         abstract DepthStencil         : obj option
        [<Emit("$0.colorTextures")>]        abstract ColorTextures        : obj option
        [<Emit("$0.resolveColors")>]        abstract ResolveColors        : obj option
        [<Emit("$0.depthStencilTexture")>]  abstract DepthStencilTexture  : obj option
        [<Emit("$0.width")>]                abstract Width                : int
        [<Emit("$0.height")>]               abstract Height               : int

    // ---------------- Clear / Command ----------------

    [<AllowNullLiteral>]
    type ClearValues =
        [<Emit("$0.colors")>]  abstract Colors  : obj option  // HashMap<string, V4f|V4i|V4ui>
        [<Emit("$0.depth")>]   abstract Depth   : float option
        [<Emit("$0.stencil")>] abstract Stencil : int option

    /// `Command = Render | Clear | Copy | Custom` — discriminated by `kind`.
    [<AllowNullLiteral>]
    type Command =
        [<Emit("$0.kind")>] abstract Kind : string

    // ---------------- RenderObject ----------------

    [<AllowNullLiteral>]
    type Effect =
        [<Emit("$0.id")>] abstract Id : string
        // TODO bind effect.compile({ target, fragmentOutputLayout })

    [<AllowNullLiteral>]
    type RenderObject =
        [<Emit("$0.effect")>]             abstract Effect             : Effect
        [<Emit("$0.pipelineState")>]      abstract PipelineState      : PipelineState
        [<Emit("$0.vertexAttributes")>]   abstract VertexAttributes   : obj  // HashMap<string, aval<BufferView>>
        [<Emit("$0.instanceAttributes")>] abstract InstanceAttributes : obj option
        [<Emit("$0.uniforms")>]           abstract Uniforms           : obj  // HashMap<string, aval<unknown>>
        [<Emit("$0.textures")>]           abstract Textures           : obj  // HashMap<string, aval<ITexture>>
        [<Emit("$0.samplers")>]           abstract Samplers           : obj  // HashMap<string, aval<ISampler>>
        [<Emit("$0.storageBuffers")>]     abstract StorageBuffers     : obj option
        [<Emit("$0.indices")>]            abstract Indices            : aval<BufferView> option
        [<Emit("$0.drawCall")>]           abstract DrawCall           : aval<DrawCall>

    // ---------------- RenderTree ----------------

    [<AllowNullLiteral>]
    type RenderTree =
        [<Emit("$0.kind")>] abstract Kind : string

    /// `RenderTree` namespace helper — see `core/renderTree.ts`.
    type IRenderTreeNs =
        abstract empty : RenderTree
        abstract leaf : RenderObject -> RenderTree
        abstract ordered : [<System.ParamArray>] children: RenderTree[] -> RenderTree
        abstract unordered : [<System.ParamArray>] children: RenderTree[] -> RenderTree
        abstract adaptive : aval<RenderTree> -> RenderTree
        abstract orderedFromList : alist<RenderTree> -> RenderTree
        abstract unorderedFromSet : aset<RenderTree> -> RenderTree

    [<Import("RenderTree", from="@aardworx/wombat.rendering")>]
    let RenderTree : IRenderTreeNs = jsNative

    // ---------------- Render task ----------------

    [<AllowNullLiteral>]
    type IRenderTask =
        [<Emit("$0.run($1)")>]   abstract Run     : token: obj -> unit
        [<Emit("$0.dispose()")>] abstract Dispose : unit -> unit

    // ---------------- Runtime ----------------

    [<Import("Runtime", from="@aardworx/wombat.rendering")>]
    type Runtime (opts: obj) =
        /// `runtime.device : GPUDevice`.
        member _.Device with [<Emit("$0.device")>] get(): obj = jsNative
        member _.IsDeviceLost with [<Emit("$0.isDeviceLost")>] get(): bool = jsNative
        [<Emit("$0.compile($1)")>]
        member _.Compile (_commands: alist<Command>) : IRenderTask = jsNative
        [<Emit("$0.renderTo($1, $2)")>]
        member _.RenderTo (_scene: RenderTree, _opts: obj) : obj = jsNative
        [<Emit("$0.disposeAll()")>]
        member _.DisposeAll () : unit = jsNative

    // ---------------- Window glue ----------------

    [<AllowNullLiteral>]
    type CanvasAttachment =
        [<Emit("$0.framebuffer")>] abstract Framebuffer : aval<IFramebuffer>
        [<Emit("$0.size")>]        abstract Size        : aval<obj>  // { width, height }
        [<Emit("$0.signature")>]   abstract Signature   : FramebufferSignature
        [<Emit("$0.markFrame()")>] abstract MarkFrame   : unit -> unit
        [<Emit("$0.dispose()")>]   abstract Dispose     : unit -> unit

    [<Import("attachCanvas", from="@aardworx/wombat.rendering")>]
    let attachCanvas (_device: obj) (_canvas: obj) (_opts: obj) : CanvasAttachment = jsNative

    [<AllowNullLiteral>]
    type FrameLoop =
        [<Emit("$0.stop()")>] abstract Stop : unit -> unit

    [<Import("runFrame", from="@aardworx/wombat.rendering")>]
    let runFrame (_attachment: CanvasAttachment) (_frame: obj -> obj -> unit) (_opts: obj) : FrameLoop = jsNative

    // ---------------- Resource preparers / mip generation ----------------

    /// `generateMips(device, texture, opts?)` from `@aardworx/wombat.rendering`.
    [<Import("generateMips", from="@aardworx/wombat.rendering")>]
    let generateMips (_device: obj) (_texture: obj) (_opts: obj) : unit = jsNative

    // TODO bind: prepareAdaptiveBuffer, prepareAdaptiveTexture,
    // prepareAdaptiveSampler, prepareUniformBuffer, prepareRenderObject,
    // prepareComputeShader, compileRenderPipeline, allocateFramebuffer,
    // generateMips, installShaderDiagnostics, sourceMapDecoder,
    // createFramebufferSignature, BufferUsage / ColorWrite / ShaderStage
    // / TextureUsage flag enums. The portable IRuntime wrapper that
    // sits on top of Runtime will eventually call these via this
    // module — defer until the IRuntime adapter is implemented.
