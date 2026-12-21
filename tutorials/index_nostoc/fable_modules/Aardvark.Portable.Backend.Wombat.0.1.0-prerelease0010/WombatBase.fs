namespace Aardvark.Portable.Backend.Wombat

open Fable.Core

/// Bindings to @aardworx/wombat.base math types.
/// Conventions:
///   - All math classes are constructed with `new`. Bound here as [<Erase>]
///     types whose constructors are [<Emit>] to produce `new V3d(...)`.
///   - Operator overloads are statics with bracketed names (`["+"]`, `["-"]`,
///     `["*"]`, `["/"]`). Bound through [<Emit>] static members and surfaced
///     as F# operators on the type.
///   - "Standard" matrices (M*) compose as `a.mul(b) = b first, then a`.
///     Trafo3d is FLIPPED: `a.mul(b) = a first, then b` — left-to-right.
///     Both backends already agree; documented here.
module WombatBase =

    // ---------------- Float vectors ----------------

    [<Import("V2d", from="@aardworx/wombat.base")>]
    type V2d (x: float, y: float) =
        new () = V2d(0.0, 0.0)

        member _.X with [<Emit("$0.x")>] get(): float = jsNative
        member _.Y with [<Emit("$0.y")>] get(): float = jsNative
        member _.XX with [<Emit("$0.xx")>] get(): V2d = jsNative
        member _.XY with [<Emit("$0.xy")>] get(): V2d = jsNative
        member _.YX with [<Emit("$0.yx")>] get(): V2d = jsNative
        member _.YY with [<Emit("$0.yy")>] get(): V2d = jsNative

        [<Emit("$0.add($1)")>] member _.Add(_other: V2d): V2d = jsNative
        [<Emit("$0.sub($1)")>] member _.Sub(_other: V2d): V2d = jsNative
        [<Emit("$0.neg()")>]   member _.Neg(): V2d = jsNative
        [<Emit("$0.mul($1)")>] member _.Mul(_other: V2d): V2d = jsNative
        [<Emit("$0.mul($1)")>] member _.MulScalar(_s: float): V2d = jsNative
        [<Emit("$0.dot($1)")>] member _.Dot(_other: V2d): float = jsNative
        [<Emit("$0.crossZ($1)")>] member _.CrossZ(_other: V2d): float = jsNative
        [<Emit("$0.length()")>] member _.Length(): float = jsNative
        [<Emit("$0.lengthSquared()")>] member _.LengthSquared(): float = jsNative
        [<Emit("$0.normalize()")>] member _.Normalize(): V2d = jsNative
        [<Emit("$0.toArray()")>] member _.ToArray(): float[] = jsNative

        [<Emit("V2d[\"+\"]($0, $1)")>] static member ( + ) (_a: V2d, _b: V2d): V2d = jsNative
        [<Emit("V2d[\"-\"]($0, $1)")>] static member ( - ) (_a: V2d, _b: V2d): V2d = jsNative
        [<Emit("V2d[\"*\"]($0, $1)")>] static member ( * ) (_a: V2d, _b: V2d): V2d = jsNative
        [<Emit("V2d[\"*\"]($0, $1)")>] static member MulSV (_s: float, _a: V2d): V2d = jsNative
        [<Emit("V2d[\"*\"]($0, $1)")>] static member MulVS (_a: V2d, _s: float): V2d = jsNative

        [<Emit("V2d.zero")>] static member Zero: V2d = jsNative
        [<Emit("V2d.one")>] static member One: V2d = jsNative
        [<Emit("V2d.unitX")>] static member UnitX: V2d = jsNative
        [<Emit("V2d.unitY")>] static member UnitY: V2d = jsNative

    [<Import("V3d", from="@aardworx/wombat.base")>]
    type V3d (x: float, y: float, z: float) =
        new () = V3d(0.0, 0.0, 0.0)

        member _.X with [<Emit("$0.x")>] get(): float = jsNative
        member _.Y with [<Emit("$0.y")>] get(): float = jsNative
        member _.Z with [<Emit("$0.z")>] get(): float = jsNative
        // 2-comp swizzles — all 9 combinations on V3d.
        member _.XX  with [<Emit("$0.xx")>]  get(): V2d = jsNative
        member _.XY  with [<Emit("$0.xy")>]  get(): V2d = jsNative
        member _.XZ  with [<Emit("$0.xz")>]  get(): V2d = jsNative
        member _.YX  with [<Emit("$0.yx")>]  get(): V2d = jsNative
        member _.YY  with [<Emit("$0.yy")>]  get(): V2d = jsNative
        member _.YZ  with [<Emit("$0.yz")>]  get(): V2d = jsNative
        member _.ZX  with [<Emit("$0.zx")>]  get(): V2d = jsNative
        member _.ZY  with [<Emit("$0.zy")>]  get(): V2d = jsNative
        member _.ZZ  with [<Emit("$0.zz")>]  get(): V2d = jsNative
        // Useful 3-comp swizzles on V3d.
        member _.XYZ with [<Emit("$0.xyz")>] get(): V3d = jsNative
        member _.XZY with [<Emit("$0.xzy")>] get(): V3d = jsNative
        member _.YXZ with [<Emit("$0.yxz")>] get(): V3d = jsNative
        member _.YZX with [<Emit("$0.yzx")>] get(): V3d = jsNative
        member _.ZXY with [<Emit("$0.zxy")>] get(): V3d = jsNative
        member _.ZYX with [<Emit("$0.zyx")>] get(): V3d = jsNative

        [<Emit("$0.add($1)")>] member _.Add(_other: V3d): V3d = jsNative
        [<Emit("$0.sub($1)")>] member _.Sub(_other: V3d): V3d = jsNative
        [<Emit("$0.neg()")>]   member _.Neg(): V3d = jsNative
        [<Emit("$0.mul($1)")>] member _.Mul(_other: V3d): V3d = jsNative
        [<Emit("$0.mul($1)")>] member _.MulScalar(_s: float): V3d = jsNative
        [<Emit("$0.dot($1)")>] member _.Dot(_other: V3d): float = jsNative
        [<Emit("$0.cross($1)")>] member _.Cross(_other: V3d): V3d = jsNative
        [<Emit("$0.length()")>] member _.Length(): float = jsNative
        [<Emit("$0.lengthSquared()")>] member _.LengthSquared(): float = jsNative
        [<Emit("$0.normalize()")>] member _.Normalize(): V3d = jsNative
        [<Emit("$0.toString()")>] member _.ToWombatString(): string = jsNative
        [<Emit("$0.toArray()")>] member _.ToArray(): float[] = jsNative

        [<Emit("V3d[\"+\"]($0, $1)")>] static member ( + ) (_a: V3d, _b: V3d): V3d = jsNative
        [<Emit("V3d[\"-\"]($0, $1)")>] static member ( - ) (_a: V3d, _b: V3d): V3d = jsNative
        [<Emit("V3d[\"*\"]($0, $1)")>] static member ( * ) (_a: V3d, _b: V3d): V3d = jsNative
        [<Emit("V3d[\"*\"]($0, $1)")>] static member ( * ) (_a: V3d, _s: float): V3d = jsNative
        [<Emit("V3d[\"*\"]($0, $1)")>] static member ( * ) (_s: float, _a: V3d): V3d = jsNative
        [<Emit("V3d[\"*\"]($0, $1)")>] static member MulSV (_s: float, _a: V3d): V3d = jsNative
        [<Emit("V3d[\"*\"]($0, $1)")>] static member MulVS (_a: V3d, _s: float): V3d = jsNative

        [<Emit("V3d.zero")>] static member Zero: V3d = jsNative
        [<Emit("V3d.one")>] static member One: V3d = jsNative
        [<Emit("V3d.unitX")>] static member UnitX: V3d = jsNative
        [<Emit("V3d.unitY")>] static member UnitY: V3d = jsNative
        [<Emit("V3d.unitZ")>] static member UnitZ: V3d = jsNative

    [<Import("V4d", from="@aardworx/wombat.base")>]
    type V4d (x: float, y: float, z: float, w: float) =
        new () = V4d(0.0, 0.0, 0.0, 0.0)
        /// V3d + scalar w — FShade-canonical `V4d(v.Pos, 1.0)` shape.
        /// The shader plugin recognises this constructor and lowers it
        /// to `NewVector [v.x; v.y; v.z; w]`. At runtime it simply
        /// forwards to the 4-scalar ctor (the .Force-style runtime path
        /// for non-shader call sites).
        new (v: V3d, w: float) = V4d(v.X, v.Y, v.Z, w)

        member _.X with [<Emit("$0.x")>] get(): float = jsNative
        member _.Y with [<Emit("$0.y")>] get(): float = jsNative
        member _.Z with [<Emit("$0.z")>] get(): float = jsNative
        member _.W with [<Emit("$0.w")>] get(): float = jsNative
        // Useful 2-comp swizzles on V4d.
        member _.XY   with [<Emit("$0.xy")>]   get(): V2d = jsNative
        member _.XZ   with [<Emit("$0.xz")>]   get(): V2d = jsNative
        member _.XW   with [<Emit("$0.xw")>]   get(): V2d = jsNative
        member _.YX   with [<Emit("$0.yx")>]   get(): V2d = jsNative
        member _.YZ   with [<Emit("$0.yz")>]   get(): V2d = jsNative
        member _.YW   with [<Emit("$0.yw")>]   get(): V2d = jsNative
        member _.ZX   with [<Emit("$0.zx")>]   get(): V2d = jsNative
        member _.ZY   with [<Emit("$0.zy")>]   get(): V2d = jsNative
        member _.ZW   with [<Emit("$0.zw")>]   get(): V2d = jsNative
        member _.WX   with [<Emit("$0.wx")>]   get(): V2d = jsNative
        member _.WY   with [<Emit("$0.wy")>]   get(): V2d = jsNative
        member _.WZ   with [<Emit("$0.wz")>]   get(): V2d = jsNative
        // Useful 3-comp swizzles on V4d.
        member _.XYZ  with [<Emit("$0.xyz")>]  get(): V3d = jsNative
        member _.XYW  with [<Emit("$0.xyw")>]  get(): V3d = jsNative
        member _.XZW  with [<Emit("$0.xzw")>]  get(): V3d = jsNative
        member _.YZW  with [<Emit("$0.yzw")>]  get(): V3d = jsNative
        member _.ZYX  with [<Emit("$0.zyx")>]  get(): V3d = jsNative
        member _.WZY  with [<Emit("$0.wzy")>]  get(): V3d = jsNative
        // Useful 4-comp swizzles on V4d.
        member _.XYZW with [<Emit("$0.xyzw")>] get(): V4d = jsNative
        member _.WZYX with [<Emit("$0.wzyx")>] get(): V4d = jsNative
        member _.YXWZ with [<Emit("$0.yxwz")>] get(): V4d = jsNative

        [<Emit("$0.add($1)")>] member _.Add(_other: V4d): V4d = jsNative
        [<Emit("$0.sub($1)")>] member _.Sub(_other: V4d): V4d = jsNative
        [<Emit("$0.dot($1)")>] member _.Dot(_other: V4d): float = jsNative
        [<Emit("$0.length()")>] member _.Length(): float = jsNative
        [<Emit("$0.toArray()")>] member _.ToArray(): float[] = jsNative

        [<Emit("V4d[\"+\"]($0, $1)")>] static member ( + ) (_a: V4d, _b: V4d): V4d = jsNative
        [<Emit("V4d[\"-\"]($0, $1)")>] static member ( - ) (_a: V4d, _b: V4d): V4d = jsNative
        [<Emit("V4d[\"*\"]($0, $1)")>] static member ( * ) (_a: V4d, _b: V4d): V4d = jsNative
        [<Emit("V4d[\"*\"]($0, $1)")>] static member ( * ) (_a: V4d, _s: float): V4d = jsNative
        [<Emit("V4d[\"*\"]($0, $1)")>] static member ( * ) (_s: float, _a: V4d): V4d = jsNative

        [<Emit("V4d.zero")>] static member Zero: V4d = jsNative
        [<Emit("V4d.one")>] static member One: V4d = jsNative

    // ---------------- Int vectors ----------------

    [<Import("V2i", from="@aardworx/wombat.base")>]
    type V2i (x: int, y: int) =
        new () = V2i(0, 0)
        member _.X with [<Emit("$0.x")>] get(): int = jsNative
        member _.Y with [<Emit("$0.y")>] get(): int = jsNative
        member _.XX with [<Emit("$0.xx")>] get(): V2i = jsNative
        member _.XY with [<Emit("$0.xy")>] get(): V2i = jsNative
        member _.YX with [<Emit("$0.yx")>] get(): V2i = jsNative
        member _.YY with [<Emit("$0.yy")>] get(): V2i = jsNative
        [<Emit("V2i[\"+\"]($0, $1)")>] static member ( + ) (_a: V2i, _b: V2i): V2i = jsNative
        [<Emit("V2i[\"-\"]($0, $1)")>] static member ( - ) (_a: V2i, _b: V2i): V2i = jsNative
        [<Emit("V2i.zero")>] static member Zero: V2i = jsNative

    [<Import("V3i", from="@aardworx/wombat.base")>]
    type V3i (x: int, y: int, z: int) =
        new () = V3i(0, 0, 0)
        member _.X with [<Emit("$0.x")>] get(): int = jsNative
        member _.Y with [<Emit("$0.y")>] get(): int = jsNative
        member _.Z with [<Emit("$0.z")>] get(): int = jsNative
        member _.XY  with [<Emit("$0.xy")>]  get(): V2i = jsNative
        member _.XZ  with [<Emit("$0.xz")>]  get(): V2i = jsNative
        member _.YX  with [<Emit("$0.yx")>]  get(): V2i = jsNative
        member _.YZ  with [<Emit("$0.yz")>]  get(): V2i = jsNative
        member _.ZX  with [<Emit("$0.zx")>]  get(): V2i = jsNative
        member _.ZY  with [<Emit("$0.zy")>]  get(): V2i = jsNative
        member _.XYZ with [<Emit("$0.xyz")>] get(): V3i = jsNative
        member _.ZYX with [<Emit("$0.zyx")>] get(): V3i = jsNative
        [<Emit("V3i[\"+\"]($0, $1)")>] static member ( + ) (_a: V3i, _b: V3i): V3i = jsNative
        [<Emit("V3i[\"-\"]($0, $1)")>] static member ( - ) (_a: V3i, _b: V3i): V3i = jsNative
        [<Emit("V3i.zero")>] static member Zero: V3i = jsNative

    [<Import("V4i", from="@aardworx/wombat.base")>]
    type V4i (x: int, y: int, z: int, w: int) =
        new () = V4i(0, 0, 0, 0)
        member _.X with [<Emit("$0.x")>] get(): int = jsNative
        member _.Y with [<Emit("$0.y")>] get(): int = jsNative
        member _.Z with [<Emit("$0.z")>] get(): int = jsNative
        member _.W with [<Emit("$0.w")>] get(): int = jsNative
        member _.XY   with [<Emit("$0.xy")>]   get(): V2i = jsNative
        member _.ZW   with [<Emit("$0.zw")>]   get(): V2i = jsNative
        member _.XYZ  with [<Emit("$0.xyz")>]  get(): V3i = jsNative
        member _.YZW  with [<Emit("$0.yzw")>]  get(): V3i = jsNative
        member _.XYZW with [<Emit("$0.xyzw")>] get(): V4i = jsNative
        [<Emit("V4i.zero")>] static member Zero: V4i = jsNative

    // ---------------- Float32 vectors ----------------

    [<Import("V2f", from="@aardworx/wombat.base")>]
    type V2f (x: float32, y: float32) =
        new () = V2f(0.0f, 0.0f)
        member _.X with [<Emit("$0.x")>] get(): float32 = jsNative
        member _.Y with [<Emit("$0.y")>] get(): float32 = jsNative
        member _.XX with [<Emit("$0.xx")>] get(): V2f = jsNative
        member _.XY with [<Emit("$0.xy")>] get(): V2f = jsNative
        member _.YX with [<Emit("$0.yx")>] get(): V2f = jsNative
        member _.YY with [<Emit("$0.yy")>] get(): V2f = jsNative
        [<Emit("V2f[\"+\"]($0, $1)")>] static member ( + ) (_a: V2f, _b: V2f): V2f = jsNative
        [<Emit("V2f.zero")>] static member Zero: V2f = jsNative

    [<Import("V3f", from="@aardworx/wombat.base")>]
    type V3f (x: float32, y: float32, z: float32) =
        new () = V3f(0.0f, 0.0f, 0.0f)
        member _.X with [<Emit("$0.x")>] get(): float32 = jsNative
        member _.Y with [<Emit("$0.y")>] get(): float32 = jsNative
        member _.Z with [<Emit("$0.z")>] get(): float32 = jsNative
        member _.XY  with [<Emit("$0.xy")>]  get(): V2f = jsNative
        member _.XZ  with [<Emit("$0.xz")>]  get(): V2f = jsNative
        member _.YX  with [<Emit("$0.yx")>]  get(): V2f = jsNative
        member _.YZ  with [<Emit("$0.yz")>]  get(): V2f = jsNative
        member _.ZX  with [<Emit("$0.zx")>]  get(): V2f = jsNative
        member _.ZY  with [<Emit("$0.zy")>]  get(): V2f = jsNative
        member _.XYZ with [<Emit("$0.xyz")>] get(): V3f = jsNative
        member _.ZYX with [<Emit("$0.zyx")>] get(): V3f = jsNative
        [<Emit("$0.cross($1)")>] member _.Cross(_other: V3f): V3f = jsNative
        [<Emit("V3f[\"+\"]($0, $1)")>] static member ( + ) (_a: V3f, _b: V3f): V3f = jsNative
        [<Emit("V3f.zero")>] static member Zero: V3f = jsNative

    [<Import("V4f", from="@aardworx/wombat.base")>]
    type V4f (x: float32, y: float32, z: float32, w: float32) =
        new () = V4f(0.0f, 0.0f, 0.0f, 0.0f)
        member _.X with [<Emit("$0.x")>] get(): float32 = jsNative
        member _.Y with [<Emit("$0.y")>] get(): float32 = jsNative
        member _.Z with [<Emit("$0.z")>] get(): float32 = jsNative
        member _.W with [<Emit("$0.w")>] get(): float32 = jsNative
        member _.XY   with [<Emit("$0.xy")>]   get(): V2f = jsNative
        member _.ZW   with [<Emit("$0.zw")>]   get(): V2f = jsNative
        member _.XYZ  with [<Emit("$0.xyz")>]  get(): V3f = jsNative
        member _.YZW  with [<Emit("$0.yzw")>]  get(): V3f = jsNative
        member _.XYZW with [<Emit("$0.xyzw")>] get(): V4f = jsNative
        member _.WZYX with [<Emit("$0.wzyx")>] get(): V4f = jsNative
        [<Emit("V4f.zero")>] static member Zero: V4f = jsNative

    // ---------------- Square matrices ----------------

    [<Import("M22d", from="@aardworx/wombat.base")>]
    type M22d () =
        [<Emit("$0.add($1)")>] member _.Add(_o: M22d): M22d = jsNative
        [<Emit("$0.mul($1)")>] member _.Mul(_o: M22d): M22d = jsNative
        [<Emit("$0.transpose()")>] member _.Transpose(): M22d = jsNative
        [<Emit("$0.determinant()")>] member _.Determinant(): float = jsNative
        [<Emit("$0.inverse()")>] member _.Inverse(): M22d = jsNative
        [<Emit("M22d.identity")>] static member Identity: M22d = jsNative
        [<Emit("M22d.zero")>] static member Zero: M22d = jsNative

    [<Import("M33d", from="@aardworx/wombat.base")>]
    type M33d () =
        [<Emit("$0.add($1)")>] member _.Add(_o: M33d): M33d = jsNative
        [<Emit("$0.mul($1)")>] member _.Mul(_o: M33d): M33d = jsNative
        [<Emit("$0.transpose()")>] member _.Transpose(): M33d = jsNative
        [<Emit("$0.determinant()")>] member _.Determinant(): float = jsNative
        [<Emit("$0.inverse()")>] member _.Inverse(): M33d = jsNative
        [<Emit("M33d.identity")>] static member Identity: M33d = jsNative
        [<Emit("M33d.zero")>] static member Zero: M33d = jsNative
        [<Emit("M33d.rotation($0)")>] static member Rotation(_rad: float): M33d = jsNative

    [<Import("M44d", from="@aardworx/wombat.base")>]
    type M44d () =
        [<Emit("$0.add($1)")>] member _.Add(_o: M44d): M44d = jsNative
        [<Emit("$0.sub($1)")>] member _.Sub(_o: M44d): M44d = jsNative
        [<Emit("$0.mul($1)")>] member _.Mul(_o: M44d): M44d = jsNative
        [<Emit("$0.mul($1)")>] member _.MulVec(_v: V4d): V4d = jsNative
        [<Emit("$0.transformPos($1)")>] member _.TransformPos(_v: V3d): V3d = jsNative
        [<Emit("$0.transformDir($1)")>] member _.TransformDir(_v: V3d): V3d = jsNative
        [<Emit("$0.transpose()")>] member _.Transpose(): M44d = jsNative
        [<Emit("$0.determinant()")>] member _.Determinant(): float = jsNative
        [<Emit("$0.inverse()")>] member _.Inverse(): M44d = jsNative

        [<Emit("M44d[\"*\"]($0, $1)")>] static member ( * ) (_a: M44d, _b: M44d): M44d = jsNative
        [<Emit("$0.mul($1)")>] static member ( * ) (_a: M44d, _b: V4d): V4d = jsNative

        [<Emit("M44d.identity")>] static member Identity: M44d = jsNative
        [<Emit("M44d.zero")>] static member Zero: M44d = jsNative
        [<Emit("M44d.translation($0)")>] static member Translation(_v: V3d): M44d = jsNative
        [<Emit("M44d.scaling($0)")>] static member Scaling(_v: V3d): M44d = jsNative
        [<Emit("M44d.scalingUniform($0)")>] static member ScalingUniform(_s: float): M44d = jsNative
        [<Emit("M44d.rotationX($0)")>] static member RotationX(_rad: float): M44d = jsNative
        [<Emit("M44d.rotationY($0)")>] static member RotationY(_rad: float): M44d = jsNative
        [<Emit("M44d.rotationZ($0)")>] static member RotationZ(_rad: float): M44d = jsNative
        [<Emit("M44d.rotation($0, $1)")>] static member Rotation(_axis: V3d, _rad: float): M44d = jsNative
        [<Emit("M44d.lookAt($0, $1, $2)")>] static member LookAt(_eye: V3d, _target: V3d, _up: V3d): M44d = jsNative
        [<Emit("M44d.perspectiveProjection($0, $1, $2, $3)")>]
        static member PerspectiveProjection(_fovY: float, _aspect: float, _near: float, _far: float): M44d = jsNative

    // ---------------- M44f ----------------
    // wombat.base ships a single 4x4 matrix class (M44d); `M44f` is the
    // float32-typed F# view of it, used so shaders authored with float32 GPU
    // types (V4f positions, M44f uniforms) type-check. On the shader path the
    // plugin replaces the body, so these Emit bodies never run; they exist for
    // type-checking and the rare non-shader use.
    [<Import("M44d", from="@aardworx/wombat.base")>]
    type M44f () =
        [<Emit("$0.mul($1)")>] member _.MulVec(_v: V4f): V4f = jsNative
        [<Emit("$0.transpose()")>] member _.Transpose(): M44f = jsNative
        [<Emit("$0.inverse()")>] member _.Inverse(): M44f = jsNative
        [<Emit("M44d[\"*\"]($0, $1)")>] static member ( * ) (_a: M44f, _b: M44f): M44f = jsNative
        [<Emit("$0.mul($1)")>] static member ( * ) (_a: M44f, _b: V4f): V4f = jsNative
        [<Emit("M44d.identity")>] static member Identity: M44f = jsNative
        [<Emit("M44d.zero")>] static member Zero: M44f = jsNative

    /// wombat.base M33f — minimal binding (the portable shader layer only
    /// needs the type for typed uniforms like NormalMatrix today).
    [<Import("M33f", from="@aardworx/wombat.base")>]
    type M33f () =
        [<Emit("$0.mul($1)")>] member _.Mul(_o: M33f): M33f = jsNative
        [<Emit("M33f.identity")>] static member Identity: M33f = jsNative

    // ---------------- Ray3d ----------------

    /// wombat.base Ray3d (origin/direction lowercase on JS); exposed with
    /// Aardvark.Base.Ray3d's PascalCase member names.
    [<Import("Ray3d", from="@aardworx/wombat.base")>]
    type Ray3d (origin: V3d, direction: V3d) =
        [<Emit("$0.origin")>]    member _.Origin: V3d = jsNative
        [<Emit("$0.direction")>] member _.Direction: V3d = jsNative
        [<Emit("$0.pointAt($1)")>] member _.GetPointOnRay(_t: float): V3d = jsNative

    // ---------------- Packed vector arrays ----------------
    //
    // wombat.base's ArrayBuffer-backed packed arrays (V2fArray/V3fArray/
    // V4fArray). Fable cannot lay out struct arrays flat (V3f[] compiles
    // to a JS array of heap objects), so these are THE upload-friendly
    // representation on the web: `Buffer` hands the raw ArrayBuffer to
    // `queue.writeBuffer` / wombat BufferViews with zero copies.

    [<Import("V2fArray", from="@aardworx/wombat.base")>]
    type V2fArray (length: int) =
        [<Emit("$0.length")>] member _.Length: int = jsNative
        /// Raw backing ArrayBuffer (length * 8 bytes). Zero-copy.
        [<Emit("$0.buffer")>] member _.Buffer: obj = jsNative
        member _.Item
            with [<Emit("$0.get($1)")>] get (_i: int) : V2f = jsNative
            and  [<Emit("$0.set($1, $2)")>] set (_i: int) (_v: V2f) = jsNative
        [<Emit("$0.setComponents($1, $2, $3)")>]
        member _.SetComponents (_i: int, _x: float32, _y: float32) : unit = jsNative
        [<Emit("$0.toArray()")>] member _.ToArray () : V2f[] = jsNative
        [<Import("V2fArray", from="@aardworx/wombat.base"); Emit("$0.fromIterable($1)")>]
        static member OfArray (_xs: V2f[]) : V2fArray = jsNative

    [<Import("V3fArray", from="@aardworx/wombat.base")>]
    type V3fArray (length: int) =
        [<Emit("$0.length")>] member _.Length: int = jsNative
        /// Raw backing ArrayBuffer (length * 12 bytes). Zero-copy.
        [<Emit("$0.buffer")>] member _.Buffer: obj = jsNative
        member _.Item
            with [<Emit("$0.get($1)")>] get (_i: int) : V3f = jsNative
            and  [<Emit("$0.set($1, $2)")>] set (_i: int) (_v: V3f) = jsNative
        [<Emit("$0.setComponents($1, $2, $3, $4)")>]
        member _.SetComponents (_i: int, _x: float32, _y: float32, _z: float32) : unit = jsNative
        [<Emit("$0.toArray()")>] member _.ToArray () : V3f[] = jsNative
        [<Import("V3fArray", from="@aardworx/wombat.base"); Emit("$0.fromIterable($1)")>]
        static member OfArray (_xs: V3f[]) : V3fArray = jsNative

    [<Import("V4fArray", from="@aardworx/wombat.base")>]
    type V4fArray (length: int) =
        [<Emit("$0.length")>] member _.Length: int = jsNative
        /// Raw backing ArrayBuffer (length * 16 bytes). Zero-copy.
        [<Emit("$0.buffer")>] member _.Buffer: obj = jsNative
        member _.Item
            with [<Emit("$0.get($1)")>] get (_i: int) : V4f = jsNative
            and  [<Emit("$0.set($1, $2)")>] set (_i: int) (_v: V4f) = jsNative
        [<Emit("$0.setComponents($1, $2, $3, $4, $5)")>]
        member _.SetComponents (_i: int, _x: float32, _y: float32, _z: float32, _w: float32) : unit = jsNative
        [<Emit("$0.toArray()")>] member _.ToArray () : V4f[] = jsNative
        [<Import("V4fArray", from="@aardworx/wombat.base"); Emit("$0.fromIterable($1)")>]
        static member OfArray (_xs: V4f[]) : V4fArray = jsNative

    // ---------------- Trafo3d ----------------

    /// IMPORTANT: composition is FLIPPED — `a.mul(b) = a first, then b`.
    /// This matches Aardvark.Base.Trafo3d so chains like `model * view * proj`
    /// read left-to-right. Both backends already agree.
    [<Import("Trafo3d", from="@aardworx/wombat.base")>]
    type Trafo3d () =
        [<Emit("$0.forward")>]  member _.Forward: M44d = jsNative
        [<Emit("$0.backward")>] member _.Backward: M44d = jsNative
        [<Emit("$0.transform($1)")>] member _.Transform(_p: V3d): V3d = jsNative
        [<Emit("$0.transformPos($1)")>] member _.TransformPos(_p: V3d): V3d = jsNative
        [<Emit("$0.transformDir($1)")>] member _.TransformDir(_d: V3d): V3d = jsNative
        [<Emit("$0.inverseTransform($1)")>] member _.InverseTransform(_p: V3d): V3d = jsNative
        /// FLIPPED composition: `a.mul(b)` = "do a first, then b".
        [<Emit("$0.mul($1)")>] member _.Mul(_o: Trafo3d): Trafo3d = jsNative
        [<Emit("$0.then($1)")>] member _.Then(_o: Trafo3d): Trafo3d = jsNative
        [<Emit("$0.inverse()")>] member _.Inverse(): Trafo3d = jsNative
        [<Emit("$0.toMatrix()")>] member _.ToMatrix(): M44d = jsNative

        [<Emit("Trafo3d[\"*\"]($0, $1)")>] static member ( * ) (_a: Trafo3d, _b: Trafo3d): Trafo3d = jsNative

        [<Emit("Trafo3d.identity")>] static member Identity: Trafo3d = jsNative
        [<Emit("Trafo3d.translation($0)")>] static member Translation(_v: V3d): Trafo3d = jsNative
        [<Emit("Trafo3d.scaling($0)")>] static member Scaling(_v: V3d): Trafo3d = jsNative
        [<Emit("Trafo3d.scaling($0)")>] static member ScalingUniform(_s: float): Trafo3d = jsNative
        [<Emit("Trafo3d.rotation($0, $1)")>] static member Rotation(_axis: V3d, _rad: float): Trafo3d = jsNative
        [<Emit("Trafo3d.rotationX($0)")>] static member RotationX(_rad: float): Trafo3d = jsNative
        [<Emit("Trafo3d.rotationY($0)")>] static member RotationY(_rad: float): Trafo3d = jsNative
        [<Emit("Trafo3d.rotationZ($0)")>] static member RotationZ(_rad: float): Trafo3d = jsNative
        /// Build a Trafo3d from a single forward matrix (computes the
        /// backward via `m.inverse()`).
        [<Emit("Trafo3d.fromMatrix($0)")>] static member FromMatrix(_m: M44d): Trafo3d = jsNative
        /// Build a Trafo3d from explicit forward/backward matrices.
        [<Emit("Trafo3d.fromMatrices($0, $1)")>] static member FromMatrices(_fw: M44d, _bw: M44d): Trafo3d = jsNative

    // ---------------- Boxes & ranges ----------------

    [<Import("Range1d", from="@aardworx/wombat.base")>]
    type Range1d (min: float, max: float) =
        new () = Range1d(0.0, 0.0)
        member _.Min with [<Emit("$0.min")>] get(): float = jsNative
        member _.Max with [<Emit("$0.max")>] get(): float = jsNative
        [<Emit("$0.size()")>] member _.Size(): float = jsNative
        [<Emit("$0.center()")>] member _.Center(): float = jsNative
        [<Emit("$0.union($1)")>] member _.Union(_o: Range1d): Range1d = jsNative
        [<Emit("$0.intersection($1)")>] member _.Intersection(_o: Range1d): Range1d = jsNative
        [<Emit("Range1d.empty")>] static member Empty: Range1d = jsNative

    [<Import("Box2d", from="@aardworx/wombat.base")>]
    type Box2d (minX: float, minY: float, maxX: float, maxY: float) =
        new () = Box2d(0.0, 0.0, 0.0, 0.0)
        member _.Min with [<Emit("$0.min")>] get(): V2d = jsNative
        member _.Max with [<Emit("$0.max")>] get(): V2d = jsNative
        [<Emit("$0.size()")>] member _.Size(): V2d = jsNative
        [<Emit("$0.center()")>] member _.Center(): V2d = jsNative
        [<Emit("$0.area()")>] member _.Area(): float = jsNative
        [<Emit("$0.union($1)")>] member _.Union(_o: Box2d): Box2d = jsNative
        [<Emit("Box2d.empty")>] static member Empty: Box2d = jsNative
        [<Emit("Box2d.fromMinMax($0, $1)")>] static member FromMinMax(_min: V2d, _max: V2d): Box2d = jsNative

    [<Import("Box3d", from="@aardworx/wombat.base")>]
    type Box3d (minX: float, minY: float, minZ: float, maxX: float, maxY: float, maxZ: float) =
        new () = Box3d(0.0, 0.0, 0.0, 0.0, 0.0, 0.0)
        member _.Min with [<Emit("$0.min")>] get(): V3d = jsNative
        member _.Max with [<Emit("$0.max")>] get(): V3d = jsNative
        [<Emit("$0.size()")>] member _.Size(): V3d = jsNative
        [<Emit("$0.center()")>] member _.Center(): V3d = jsNative
        [<Emit("$0.volume()")>] member _.Volume(): float = jsNative
        [<Emit("$0.union($1)")>] member _.Union(_o: Box3d): Box3d = jsNative
        [<Emit("$0.intersection($1)")>] member _.Intersection(_o: Box3d): Box3d = jsNative
        [<Emit("$0.contains($1)")>] member _.Contains(_p: V3d): bool = jsNative
        [<Emit("Box3d.empty")>] static member Empty: Box3d = jsNative
        [<Emit("Box3d.fromMinMax($0, $1)")>] static member FromMinMax(_min: V3d, _max: V3d): Box3d = jsNative
        [<Emit("Box3d.fromCenterRadius($0, $1)")>] static member FromCenterRadius(_c: V3d, _r: float): Box3d = jsNative

    [<Import("Sphere3d", from="@aardworx/wombat.base")>]
    type Sphere3d (center: V3d, radius: float) =
        member _.Center with [<Emit("$0.center")>] get(): V3d = jsNative
        member _.Radius with [<Emit("$0.radius")>] get(): float = jsNative
        [<Emit("$0.contains($1)")>] member _.Contains(_p: V3d): bool = jsNative

    [<Import("Cone3d", from="@aardworx/wombat.base")>]
    type Cone3d (origin: V3d, direction: V3d, angle: float) =
        member _.Origin    with [<Emit("$0.origin")>]    get(): V3d = jsNative
        member _.Direction with [<Emit("$0.direction")>] get(): V3d = jsNative
        member _.Angle     with [<Emit("$0.angle")>]     get(): float = jsNative
        [<Emit("$0.getRadius($1)")>] member _.GetRadius(_h: float): float = jsNative
