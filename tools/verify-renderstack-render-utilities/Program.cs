using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using RenderStackStructure.Utils;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Rendering;

internal static class Program
{
    private sealed class Failure : Exception { }

    private static int checks;
    private static readonly FieldInfo CachedMesh = typeof(RenderStackUtils).GetField(
        "s_FullscreenTriangle",
        BindingFlags.NonPublic | BindingFlags.Static
    );

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + "; calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            checks++;
            return error;
        }
        throw new Exception("Missing " + typeof(T).Name + ": " + label);
    }

    private static void Reset()
    {
        Boundary.Reset();
        RenderUtilsBoundary.Calls.Clear();
    }

    private static void Ops(params string[] expected) =>
        Check(RenderUtilsBoundary.Calls.Select(c => c.Operation).SequenceEqual(expected), "exact engine operations");

    private static object[] Args(string operation, int index = 0) =>
        RenderUtilsBoundary.Calls.Where(c => c.Operation == operation).ElementAt(index).Arguments;

    private static void Fail(string operation) =>
        Boundary.Callback = call =>
        {
            if (call == operation)
                throw new Failure();
        };

    private static bool Same(float a, float b) => BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private static bool V2(Vector2 a, Vector2 b) => Same(a.x, b.x) && Same(a.y, b.y);

    private static bool V3(Vector3 a, Vector3 b) => Same(a.x, b.x) && Same(a.y, b.y) && Same(a.z, b.z);

    private static bool Matrix(Matrix4x4 a, Matrix4x4 b) => Enumerable.Range(0, 16).All(i => Same(a[i % 4, i / 4], b[i % 4, i / 4]));

    private static Matrix4x4 Numbers(float start)
    {
        Matrix4x4 value = default;
        for (int i = 0; i < 16; i++)
            value[i % 4, i / 4] = start + i;
        return value;
    }

    private static void Cache(Mesh value) => CachedMesh.SetValue(null, value);

    private static Mesh Cache() => (Mesh)CachedMesh.GetValue(null);

    private static void Meshes()
    {
        Reset();
        Mesh quad = RenderStackUtils.CreateQuad();
        Ops("mesh.ctor", "mesh.vertices", "mesh.uv", "mesh.triangles");
        Check(ReferenceEquals(Args("mesh.vertices")[0], quad) && ReferenceEquals(Args("mesh.uv")[0], quad), "quad receiver identity");
        Vector3[] v = (Vector3[])Args("mesh.vertices")[1];
        Vector2[] uv = (Vector2[])Args("mesh.uv")[1];
        int[] triangles = (int[])Args("mesh.triangles")[1];
        Vector3[] expected = { new(-1, -1, 0), new(1, -1, 0), new(1, 1, 0), new(-1, 1, 0) };
        Vector2[] expectedUv = { new(0, 0), new(1, 0), new(1, 1), new(0, 1) };
        Check(v.Length == 4 && v.Zip(expected).All(p => V3(p.First, p.Second)), "quad vertex order");
        Check(uv.Length == 4 && uv.Zip(expectedUv).All(p => V2(p.First, p.Second)), "quad UV order");
        Check(triangles.SequenceEqual(new[] { 0, 1, 2, 2, 3, 0 }), "quad winding");
        Reset();
        Mesh other = RenderStackUtils.CreateQuad();
        Check(!ReferenceEquals(quad, other), "quad factory creates each time");
        foreach (string name in new[] { "named", null, "" })
        {
            Reset();
            Mesh named = RenderStackUtils.GetQuadMesh(name);
            Ops("mesh.ctor", "mesh.vertices", "mesh.uv", "mesh.triangles", "mesh.recalculate");
            v = (Vector3[])Args("mesh.vertices")[1];
            uv = (Vector2[])Args("mesh.uv")[1];
            Check(
                v.Zip(new[] { new Vector3(-1, -1, .1f), new Vector3(1, -1, .1f), new Vector3(-1, 1, .1f), new Vector3(1, 1, .1f) })
                    .All(p => V3(p.First, p.Second)),
                "named quad has distinct Z/order"
            );
            Check(
                uv.Zip(new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) })
                    .All(p => V2(p.First, p.Second)),
                "named quad UV order"
            );
            Check(((int[])Args("mesh.triangles")[1]).SequenceEqual(new[] { 0, 1, 3, 3, 2, 0 }), "metadata RVA quad triangles");
            Check(
                ReferenceEquals(Args("mesh.recalculate")[0], named)
                    && (MeshUpdateFlags)Args("mesh.recalculate")[1] == MeshUpdateFlags.Default,
                "exact bounds update flag"
            );
            Check(Boundary.Calls[^2] == "name.set:" + name, "name set before bounds");
        }
        int[] cubeTriangles =
        {
            0,
            2,
            3,
            0,
            1,
            2,
            0,
            7,
            4,
            0,
            3,
            7,
            3,
            6,
            7,
            3,
            2,
            6,
            1,
            4,
            5,
            1,
            0,
            4,
            2,
            5,
            6,
            2,
            1,
            5,
            7,
            5,
            4,
            7,
            6,
            5,
        };
        foreach (
            float extent in new[]
            {
                2f,
                -3f,
                0f,
                BitConverter.Int32BitsToSingle(unchecked((int)0x80000000)),
                float.MaxValue,
                float.PositiveInfinity,
                BitConverter.Int32BitsToSingle(0x7FC12345),
            }
        )
        {
            Reset();
            Mesh cube = RenderStackUtils.CreateCube("cube", extent);
            Ops("mesh.ctor", "mesh.vertices", "mesh.triangles", "mesh.recalculate");
            v = (Vector3[])Args("mesh.vertices")[1];
            int[] signs = { 7, 6, 2, 3, 5, 4, 0, 1 };
            for (int i = 0; i < 8; i++)
            {
                int bits = BitConverter.SingleToInt32Bits(extent);
                Check(BitConverter.SingleToInt32Bits(v[i].x) == (bits ^ ((signs[i] & 1) != 0 ? int.MinValue : 0)), "cube X exact sign bit");
                Check(BitConverter.SingleToInt32Bits(v[i].y) == (bits ^ ((signs[i] & 2) != 0 ? int.MinValue : 0)), "cube Y exact sign bit");
                Check(BitConverter.SingleToInt32Bits(v[i].z) == (bits ^ ((signs[i] & 4) != 0 ? int.MinValue : 0)), "cube Z exact sign bit");
            }
            Check(((int[])Args("mesh.triangles")[1]).SequenceEqual(cubeTriangles), "metadata RVA cube triangle order");
            Check(ReferenceEquals(Args("mesh.recalculate")[0], cube), "cube bounds receiver");
        }
        foreach (string stage in new[] { "mesh.ctor", "mesh.vertices", "mesh.uv", "mesh.triangles", "mesh.recalculate" })
        {
            Reset();
            Fail("utils.engine:" + stage);
            Throws<Failure>(() => RenderStackUtils.GetQuadMesh("failure"), "mesh factory failure " + stage);
            Check(Boundary.Calls[^1] == "utils.engine:" + stage, "mesh factory stops without cleanup");
        }
    }

    private static void Fullscreen()
    {
        Cache(null);
        Reset();
        Mesh triangle = RenderStackUtils.fullscreenTriangle;
        Ops("mesh.ctor", "mesh.setvertices", "mesh.setuvs", "mesh.setindices", "mesh.upload");
        Check(Boundary.Calls[1] == "name.set:Fullscreen Triangle", "fullscreen name before publication/population");
        Check(
            ((List<Vector3>)Args("mesh.setvertices")[1])
                .Zip(new[] { new Vector3(-1, -1, 0), new Vector3(-1, 3, 0), new Vector3(3, -1, 0) })
                .All(p => V3(p.First, p.Second)),
            "fullscreen vertices"
        );
        Check(
            (int)Args("mesh.setuvs")[1] == 0
                && ((List<Vector2>)Args("mesh.setuvs")[2])
                    .Zip(new[] { new Vector2(0, 0), new Vector2(0, 2), new Vector2(2, 0) })
                    .All(p => V2(p.First, p.Second)),
            "fullscreen UV channel/values"
        );
        object[] indices = Args("mesh.setindices");
        Check(
            ((int[])indices[1]).SequenceEqual(new[] { 0, 1, 2 })
                && (MeshTopology)indices[2] == MeshTopology.Triangles
                && (int)indices[3] == 0
                && !(bool)indices[4]
                && (int)indices[5] == 0,
            "fullscreen full SetIndices arguments"
        );
        Check(!(bool)Args("mesh.upload")[1], "CPU mesh data remains readable");
        Reset();
        Check(ReferenceEquals(RenderStackUtils.fullscreenTriangle, triangle), "cached fullscreen identity");
        Ops();
        triangle.Destroyed = true;
        Reset();
        Check(!ReferenceEquals(RenderStackUtils.fullscreenTriangle, triangle), "destroyed mesh replaced");
        foreach (
            string stage in new[]
            {
                "utils.engine:mesh.ctor",
                "name.set:Fullscreen Triangle",
                "utils.engine:mesh.setvertices",
                "utils.engine:mesh.setuvs",
                "utils.engine:mesh.setindices",
                "utils.engine:mesh.upload",
            }
        )
        {
            Reset();
            Mesh old = new() { Destroyed = true };
            Cache(old);
            Reset();
            Fail(stage);
            Throws<Failure>(() => _ = RenderStackUtils.fullscreenTriangle, "fullscreen failed " + stage);
            bool beforePublication = stage is "utils.engine:mesh.ctor" or "name.set:Fullscreen Triangle";
            Check(ReferenceEquals(Cache(), old) == beforePublication, "exact cache publication point");
            Check(
                Boundary.Calls[^1] == stage && !Boundary.Calls.Any(c => c.StartsWith("destroy")),
                "fullscreen failure has no invented cleanup"
            );
        }
        Mesh replacement = new();
        Cache(null);
        Reset();
        Boundary.Callback = call =>
        {
            if (call == "utils.engine:mesh.setvertices")
                Cache(replacement);
        };
        Mesh final = RenderStackUtils.fullscreenTriangle;
        Check(!ReferenceEquals(Args("mesh.setvertices")[0], replacement), "vertices receiver snapped before callback");
        Check(
            ReferenceEquals(Args("mesh.setuvs")[0], replacement)
                && ReferenceEquals(Args("mesh.setindices")[0], replacement)
                && ReferenceEquals(Args("mesh.upload")[0], replacement)
                && ReferenceEquals(final, replacement),
            "cache reread for each subsequent operation and return"
        );
        Cache(null);
        Reset();
        Boundary.Callback = call =>
        {
            if (call == "utils.engine:mesh.setuvs")
                Cache(null);
        };
        Throws<NullReferenceException>(() => _ = RenderStackUtils.fullscreenTriangle, "null cache callback reaches next receiver");
        Check(!RenderUtilsBoundary.Calls.Any(c => c.Operation == "mesh.setindices"), "no stale cached local used after null publication");
        Cache(new());
        Reset();
    }

    private static void Projection()
    {
        Camera camera = new()
        {
            OrthoSize = 8f,
            Aspect = 2f,
            PixelWidth = 8,
            PixelHeight = 4,
            Near = .25f,
            Far = 100f,
            Projection = Numbers(10),
            NonJittered = Numbers(100),
        };
        Matrix4x4 controlled = Numbers(-20);
        controlled.m31 = BitConverter.Int32BitsToSingle(unchecked((int)0x80000000));
        controlled.m33 = BitConverter.Int32BitsToSingle(0x7FC12345);
        RenderUtilsBoundary.OrthoResult = controlled;
        Reset();
        Check(
            Matrix(RenderStackUtils.GetJitteredOrthographicProjectionMatrix(camera, new(1, -.5f)), controlled),
            "Ortho engine result forwarded verbatim"
        );
        Check(
            Boundary.Calls.SequenceEqual(
                new[]
                {
                    "camera.orthoSize",
                    "utils.engine:camera.aspect",
                    "utils.engine:camera.pixelwidth",
                    "utils.engine:camera.pixelheight",
                    "camera.near",
                    "camera.far",
                    "utils.engine:matrix.ortho",
                }
            ),
            "orthographic getter order"
        );
        Check(
            Args("matrix.ortho").Cast<float>().SequenceEqual(new[] { -12f, 20f, -10f, 6f, .25f, 100f }),
            "orthographic bounds/near/far arguments"
        );
        foreach (int mode in new[] { 0, 1, 2, -1, 3, int.MinValue, int.MaxValue })
        {
            RenderStackUtils.UseProj = (RenderStackUtils.USE_PROJ)mode;
            Reset();
            Matrix4x4 actual = RenderStackUtils.GetJitteredPerspectiveProjectionMatrix(camera, new(1, -.5f));
            Matrix4x4 expected;
            if (mode is 1 or 2)
            {
                expected = camera.Projection;
                if (mode == 1)
                {
                    for (int row = 0; row < 4; row++)
                        expected[row, 3] =
                            (camera.Projection[row, 3] + camera.Projection[row, 0] * .25f) + camera.Projection[row, 1] * -.25f;
                }
                else
                {
                    for (int col = 0; col < 4; col++)
                    {
                        expected[0, col] = camera.Projection[0, col] + .25f * camera.Projection[3, col];
                        expected[1, col] = camera.Projection[1, col] + -.25f * camera.Projection[3, col];
                    }
                }
                Check(
                    Boundary.Calls.SequenceEqual(
                        new[]
                        {
                            "utils.engine:camera.pixelwidth",
                            "utils.engine:camera.pixelheight",
                            "camera.nonJittered",
                            "camera.projection",
                            "matrix.multiply",
                        }
                    ),
                    "translated branch still reads nonjittered first"
                );
            }
            else
            {
                expected = camera.NonJittered;
                expected.m02 += .25f;
                expected.m12 += -.25f;
                Check(
                    Boundary.Calls.SequenceEqual(
                        new[] { "utils.engine:camera.pixelwidth", "utils.engine:camera.pixelheight", "camera.nonJittered" }
                    ),
                    "default/invalid mode getter order"
                );
            }
            Check(Matrix(actual, expected), "projection mode and multiplication order " + mode);
        }
        RenderStackUtils.UseProj = RenderStackUtils.USE_PROJ.OFFSETED;
        Reset();
        Boundary.Callback = call =>
        {
            if (call == "camera.nonJittered")
                RenderStackUtils.UseProj = RenderStackUtils.USE_PROJ.TR_2;
        };
        _ = RenderStackUtils.GetJitteredPerspectiveProjectionMatrix(camera, new(1, 1));
        Check(Boundary.Calls.Contains("camera.projection"), "mode read after camera callback");
        foreach (
            (int size, float input, float expected) in new[]
            {
                (8, 1f, .25f),
                (-8, 1f, -.25f),
                (1, 1f, 2f),
                (int.MaxValue, 1f, MathF.ScaleB(1f, -30)),
                (int.MinValue, 1f, -MathF.ScaleB(1f, -30)),
                (0, 1f, float.PositiveInfinity),
                (0, -1f, float.NegativeInfinity),
            }
        )
        {
            camera.PixelWidth = size;
            camera.PixelHeight = -8;
            Reset();
            Vector2 uv = RenderStackUtils.GetJitterPerspectiveOffsetsUV(camera, new(input, -2));
            Check(Same(uv.x, expected) && Same(uv.y, .5f), "unclamped UV denominator edge " + size);
            Ops("camera.pixelwidth", "camera.pixelheight");
        }
        camera.PixelWidth = 0;
        camera.PixelHeight = 0;
        Reset();
        Vector2 singular = RenderStackUtils.GetJitterPerspectiveOffsetsUV(camera, default);
        Check(float.IsNaN(singular.x) && float.IsNaN(singular.y), "zero over zero remains NaN");
        foreach (
            string stage in new[]
            {
                "camera.orthoSize",
                "utils.engine:camera.aspect",
                "utils.engine:camera.pixelwidth",
                "utils.engine:camera.pixelheight",
                "camera.near",
                "camera.far",
                "utils.engine:matrix.ortho",
            }
        )
        {
            Reset();
            Fail(stage);
            Throws<Failure>(
                () => RenderStackUtils.GetJitteredOrthographicProjectionMatrix(camera, new(1, 1)),
                "projection failure " + stage
            );
            Check(Boundary.Calls[^1] == stage, "projection failure stops next getter");
        }
        foreach (
            Action action in new Action[]
            {
                () => RenderStackUtils.GetJitteredOrthographicProjectionMatrix(null, default),
                () => RenderStackUtils.GetJitteredPerspectiveProjectionMatrix(null, default),
                () => RenderStackUtils.GetJitterPerspectiveOffsetsUV(null, default),
            }
        )
        {
            Reset();
            Throws<NullReferenceException>(action, "null camera");
            Check(Boundary.Calls.Count == 0, "null camera before engine call");
        }
        RenderStackUtils.UseProj = RenderStackUtils.USE_PROJ.OFFSETED;
    }

    private static void Blits()
    {
        Texture source = new() { Label = "source" },
            destination = new() { Label = "destination" },
            depthTexture = new() { Label = "depth" };
        RenderTargetIdentifier src = new(source),
            dst = new(destination),
            depth = new(depthTexture);
        RenderTargetIdentifier[] destinations = { dst, new(source) };
        RenderTexture renderTexture = new(8, 4, 0, RenderTextureFormat.ARGB32);
        Material material = new();
        MaterialPropertyBlock block = new();
        CommandBuffer cmd = new();
        Rect viewport = new(1, 2, 3, 4);
        Cache(new());
        List<(Action Action, string[] Ops)> cases = new()
        {
            (
                () => cmd.BlitProceduralTriangle(src, dst, material, 7, block),
                new[] { "command.target", "command.globaltexture.element", "command.drawprocedural" }
            ),
            (
                () => cmd.BlitFullscreenTriangle(source, dst, material, 8, block, true, viewport),
                new[]
                {
                    "command.globaltexture.element",
                    "command.target",
                    "command.viewport",
                    "command.clear.target",
                    "command.viewprojection",
                    "block.texture",
                    "command.drawmesh",
                }
            ),
            (
                () => cmd.BlitFullscreenTriangle(src, destinations, depth, material, block, 9, true, viewport),
                new[] { "command.globaltexture.element", "command.targets", "command.viewport", "command.clear.target", "command.drawmesh" }
            ),
            (
                () => cmd.BlitFullscreenTriangle(renderTexture, dst, material, block, 10),
                new[] { "block.texture", "command.target", "command.viewprojection", "command.drawmesh" }
            ),
            (
                () =>
                    cmd.BlitFullscreenTriangle(
                        renderTexture,
                        dst,
                        material,
                        block,
                        11,
                        RenderBufferLoadAction.Clear,
                        RenderBufferStoreAction.Resolve
                    ),
                new[] { "block.texture", "command.target.loadstore", "command.viewprojection", "command.drawmesh" }
            ),
            (
                () => cmd.BlitFullscreenTriangle(src, dst, material, 12, block),
                new[] { "command.globaltexture.element", "command.target.loadstore", "command.drawmesh" }
            ),
        };
        foreach (var test in cases)
        {
            Reset();
            test.Action();
            Ops(test.Ops);
            string[] all = Boundary.Calls.ToArray();
            foreach (string stage in all.Distinct())
            {
                Reset();
                Fail(stage);
                Throws<Failure>(test.Action, "blit stage " + stage);
                Check(Boundary.Calls.SequenceEqual(all.Take(Array.IndexOf(all, stage) + 1)), "exact blit failure prefix");
            }
        }
        Reset();
        cases[0].Action();
        object[] procedural = Args("command.drawprocedural");
        Check(
            ReferenceEquals(procedural[0], cmd)
                && Matrix((Matrix4x4)procedural[1], Matrix4x4.identity)
                && ReferenceEquals(procedural[2], material)
                && (int)procedural[3] == 7
                && (MeshTopology)procedural[4] == MeshTopology.Triangles
                && (int)procedural[5] == 3
                && (int)procedural[6] == 1
                && ReferenceEquals(procedural[7], block),
            "full procedural call arguments"
        );
        object[] global = Args("command.globaltexture.element");
        Check(
            (int)global[1] == 71
                && ReferenceEquals(((RenderTargetIdentifier)global[2]).Texture, source)
                && (RenderTextureSubElement)global[3] == RenderTextureSubElement.Default,
            "global source ID and element"
        );
        for (int flags = 0; flags < 8; flags++)
        {
            bool clear = (flags & 1) != 0;
            Rect? area = (flags & 2) != 0 ? viewport : null;
            MaterialPropertyBlock properties = (flags & 4) != 0 ? block : null;
            Reset();
            cmd.BlitFullscreenTriangle(source, dst, material, 3, properties, clear, area);
            List<string> expected = new() { "command.globaltexture.element", "command.target" };
            if (area.HasValue)
                expected.Add("command.viewport");
            if (clear)
                expected.Add("command.clear.target");
            expected.Add("command.viewprojection");
            if (properties != null)
                expected.Add("block.texture");
            expected.Add("command.drawmesh");
            Ops(expected.ToArray());
            object[] draw = Args("command.drawmesh");
            Check(
                ReferenceEquals(draw[0], cmd)
                    && ReferenceEquals(draw[1], Cache())
                    && Matrix((Matrix4x4)draw[2], Matrix4x4.identity)
                    && ReferenceEquals(draw[3], material)
                    && (int)draw[4] == 0
                    && (int)draw[5] == 3
                    && ReferenceEquals(draw[6], properties),
                "texture blit draw arguments"
            );
            object[] vp = Args("command.viewprojection");
            Check(
                Matrix((Matrix4x4)vp[1], Matrix4x4.identity) && Matrix((Matrix4x4)vp[2], Matrix4x4.identity),
                "identity view/projection arguments"
            );
            if (clear)
            {
                object[] c = Args("command.clear.target");
                Color color = (Color)c[3];
                Check(
                    (bool)c[1]
                        && (bool)c[2]
                        && Same(color.r, 0)
                        && Same(color.g, 0)
                        && Same(color.b, 0)
                        && Same(color.a, 0)
                        && Same((float)c[4], 1)
                        && (uint)c[5] == 0,
                    "clear depth/color/background/depth/stencil"
                );
            }
            Reset();
            cmd.BlitFullscreenTriangle(src, destinations, depth, material, properties, 4, clear, area);
            expected = new() { "command.globaltexture.element", "command.targets" };
            if (area.HasValue)
                expected.Add("command.viewport");
            if (clear)
                expected.Add("command.clear.target");
            expected.Add("command.drawmesh");
            Ops(expected.ToArray());
            object[] targets = Args("command.targets");
            Check(
                ReferenceEquals(targets[1], destinations) && ReferenceEquals(((RenderTargetIdentifier)targets[2]).Texture, depthTexture),
                "MRT array/depth identities"
            );
            Check(
                (int)Args("command.drawmesh")[5] == 4 && ReferenceEquals(Args("command.drawmesh")[6], properties),
                "MRT pass/property forwarding"
            );
        }
        Reset();
        cases[5].Action();
        object[] target = Args("command.target.loadstore");
        Check(
            (RenderBufferLoadAction)target[2] == RenderBufferLoadAction.DontCare
                && (RenderBufferStoreAction)target[3] == RenderBufferStoreAction.Store,
            "RTI blit uses DontCare/Store"
        );
        Reset();
        cases[4].Action();
        target = Args("command.target.loadstore");
        Check(
            (RenderBufferLoadAction)target[2] == RenderBufferLoadAction.Clear
                && (RenderBufferStoreAction)target[3] == RenderBufferStoreAction.Resolve,
            "explicit load/store forwarded"
        );
        Reset();
        Throws<NullReferenceException>(
            () => RenderStackUtils.BlitFullscreenTriangle(null, renderTexture, dst, material, null, 0),
            "null block precedes null command"
        );
        Check(Boundary.Calls.Count == 0, "no command access before null block failure");
        Reset();
        Throws<NullReferenceException>(
            () => RenderStackUtils.BlitFullscreenTriangle(null, renderTexture, dst, material, block, 0),
            "command failure after block update"
        );
        Ops("block.texture");
        Reset();
        Throws<NullReferenceException>(
            () => RenderStackUtils.BlitFullscreenTriangle(null, source, dst, material, 0, null, false, null),
            "null command texture source"
        );
        Check(Boundary.Calls.SequenceEqual(new[] { "identifier" }), "texture identifier formed before null command");
        Reset();
        cmd.BlitFullscreenTriangle((Texture)null, dst, material);
        Check(
            Args("command.globaltexture.element")[2] is RenderTargetIdentifier id && id.Texture == null,
            "null texture forwarded to engine identifier"
        );
        Reset();
        cmd.BlitFullscreenTriangle(src, null, depth, material, null, 0);
        Check(Args("command.targets")[1] == null, "null MRT array stays external boundary");
    }

    private static void Other()
    {
        foreach (float time in new[] { 0f, -3f, float.PositiveInfinity, BitConverter.Int32BitsToSingle(0x7FC12345) })
        {
            Time.Current = time;
            Reset();
            Check(Same(RenderStackUtils.CurrentTime, time), "Time.time direct forwarding");
            Ops("time");
        }
        Material material = new() { Destroyed = true };
        CommandBuffer command = new();
        foreach (bool enabled in new[] { false, true })
        {
            Reset();
            material.ToggleKeyword(enabled, null);
            Ops(enabled ? "material.enable" : "material.disable");
            Check(
                ReferenceEquals(RenderUtilsBoundary.Calls[0].Arguments[0], material) && RenderUtilsBoundary.Calls[0].Arguments[1] == null,
                "material raw reference/keyword forwarding"
            );
            Reset();
            command.ToggleKeyword(enabled, "KEY");
            Ops(enabled ? "command.keyword.enable" : "command.keyword.disable");
            Check((string)RenderUtilsBoundary.Calls[0].Arguments[1] == "KEY", "command keyword forwarding");
            Reset();
            Throws<NullReferenceException>(() => RenderStackUtils.ToggleKeyword((Material)null, enabled, "KEY"), "null material");
            Ops();
            Reset();
            Throws<NullReferenceException>(
                () => RenderStackUtils.ToggleKeyword((CommandBuffer)null, enabled, "KEY"),
                "null command keyword"
            );
            Ops();
        }
        NativeArray<int> array = default;
        Reset();
        RenderStackUtils.DisposeIfCreated(ref array);
        Ops();
        array = new(new[] { 3, 4 });
        Reset();
        RenderStackUtils.DisposeIfCreated(ref array);
        Ops("nativearray.dispose");
        Check(array.IsCreated && array[0] == 3, "helper does not assign default after controlled Dispose boundary");
        NativeArray<Vector3> vectors = new(new[] { new Vector3(1, 2, 3) });
        Reset();
        RenderStackUtils.DisposeIfCreated(ref vectors);
        Check(Args("nativearray.dispose")[0] is Type t && t == typeof(Vector3), "generic array type forwarding");
        foreach (bool created in new[] { false, true })
        {
            NativeList<int> list = new() { Created = created };
            Reset();
            RenderStackUtils.DisposeIfCreated(ref list);
            Ops(created ? new[] { "nativelist.created", "nativelist.dispose" } : new[] { "nativelist.created" });
            Check(list.Created == created, "list helper leaves fixture state unmodified");
            TransformAccessArray transforms = new() { Created = created };
            Reset();
            RenderStackUtils.DisposeIfCreated(ref transforms);
            Ops(created ? new[] { "transforms.created", "transforms.dispose" } : new[] { "transforms.created" });
            Check(transforms.Created == created, "transform helper leaves controlled fixture state unmodified");
        }
        Reset();
        Fail("utils.engine:nativearray.dispose");
        Throws<Failure>(() => RenderStackUtils.DisposeIfCreated(ref array), "array dispose failure propagates");
        Check(array.IsCreated && array[0] == 3, "no array reset after controlled failing Dispose");
        NativeList<int> failing = new() { Created = true };
        Reset();
        Fail("utils.engine:nativelist.dispose");
        Throws<Failure>(() => RenderStackUtils.DisposeIfCreated(ref failing), "dispose failure propagates");
        Check(failing.Created, "no invented final reset on failure");
        Reset();
        Fail("utils.engine:nativelist.created");
        Throws<Failure>(() => RenderStackUtils.DisposeIfCreated(ref failing), "list getter failure propagates");
        Check(Boundary.Calls.SequenceEqual(new[] { "utils.engine:nativelist.created" }), "list getter fails before disposal");
        TransformAccessArray failedTransforms = new() { Created = true };
        foreach (string operation in new[] { "transforms.created", "transforms.dispose" })
        {
            Reset();
            Fail("utils.engine:" + operation);
            Throws<Failure>(() => RenderStackUtils.DisposeIfCreated(ref failedTransforms), "transform failure " + operation);
            Check(failedTransforms.Created && Boundary.Calls[^1] == "utils.engine:" + operation, "no transform reset/cleanup on failure");
        }
        foreach ((int token, int index) in new[] { (0x0600129E, 5), (0x0600129F, 5), (0x0600129F, 7), (0x060012A0, 8), (0x060012A3, 5) })
        {
            MethodInfo method = typeof(RenderStackUtils)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(m =>
                    m.GetCustomAttributesData()
                        .Any(a =>
                            a.AttributeType.FullName == "Il2CppDummyDll.TokenAttribute"
                            && a.NamedArguments.Any(v =>
                                v.MemberName == "Token" && Convert.ToUInt32((string)v.TypedValue.Value, 16) == token
                            )
                        )
                );
            ParameterInfo parameter = method.GetParameters()[index];
            Check(
                parameter.IsOptional && parameter.HasDefaultValue && parameter.DefaultValue == null,
                "native null default metadata retained"
            );
        }
    }

    private static void Main()
    {
        Boundary.Reset();
        RuntimeHelpers.RunClassConstructor(typeof(RenderStackUtils).TypeHandle);
        Check(
            Boundary.Calls.SequenceEqual(new[] { "property.id:_MainTex" })
                && RenderStackUtils.UseProj == RenderStackUtils.USE_PROJ.OFFSETED,
            "ordered static defaults"
        );
        Meshes();
        Fullscreen();
        Projection();
        Blits();
        Other();
        Console.WriteLine("RENDERSTACK_RENDER_UTILITIES_OK checks=" + checks);
    }
}
