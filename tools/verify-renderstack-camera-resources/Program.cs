using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private static int checks;

    private sealed class Failure : Exception
    {
        public Failure(string message)
            : base(message) { }
    }

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T e)
        {
            Check(true, label);
            return e;
        }
        throw new Exception("Expected " + typeof(T).Name + ": " + label);
    }

    private static T Field<T>(object target, string name) =>
        (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);

    private static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    private static T Private<T>(object target, Type type, string name, params object[] args)
    {
        try
        {
            return (T)type.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Invoke(target, args);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static void Sequence(params string[] expected) =>
        Check(Boundary.Calls.SequenceEqual(expected), "sequence " + string.Join(",", expected));

    private static bool Has(string call) => Boundary.Calls.Contains(call);

    private static RenderTexture Texture(string label)
    {
        var t = new RenderTexture(8, 9, 24, RenderTextureFormat.ARGBHalf) { Label = label };
        Boundary.Reset();
        return t;
    }

    private static Matrix4x4 Matrix(float seed)
    {
        Matrix4x4 m = default;
        for (int r = 0; r < 4; r++)
        for (int c = 0; c < 4; c++)
            m[r, c] = seed + (r * 4 + c) * .25f;
        return m;
    }

    private static void MatrixEqual(Matrix4x4 a, Matrix4x4 b, string label)
    {
        for (int r = 0; r < 4; r++)
        for (int c = 0; c < 4; c++)
            Check(a[r, c] == b[r, c], label + ":" + r + ":" + c);
    }

    private static Matrix4x4 Product(Matrix4x4 a, Matrix4x4 b)
    {
        Matrix4x4 result = default;
        for (int r = 0; r < 4; r++)
        for (int c = 0; c < 4; c++)
        {
            float sum = a[r, 0] * b[0, c];
            sum += a[r, 1] * b[1, c];
            sum += a[r, 2] * b[2, c];
            sum += a[r, 3] * b[3, c];
            result[r, c] = sum;
        }
        return result;
    }

    private static void Vector(Vector4 v, float x, float y, float z, float w, string label)
    {
        Check(v.x == x && v.y == y && v.z == z && v.w == w, label);
    }

    private static Camera Camera()
    {
        var c = new Camera()
        {
            View = Matrix(1),
            Projection = Matrix(3),
            NonJittered = Matrix(7),
            FieldOfView = 90,
            Near = .25f,
            Far = 100,
            OrthoSize = 2,
        };
        c.Transform.Position = new Vector3(11, 12, 13);
        GeometryUtility.Output = Enumerable.Range(0, 6).Select(i => new Plane(new Vector3(i + .1f, i + .2f, i + .3f), i + .4f)).ToArray();
        GL.Project = (matrix, render) =>
        {
            Check(render, "GPU projection renderIntoTexture true");
            matrix.m00 += 100;
            return matrix;
        };
        QualitySettings.Bias = 2;
        Time.Frame = 10;
        Time.Reads.Clear();
        Boundary.Reset();
        return c;
    }

    private static ConstantBuffer<CameraConstant> DataBuffer(CameraConstantBuffer buffer) => (ConstantBuffer<CameraConstant>)buffer.Buffer;

    private static GraphicsBuffer Gpu(CameraConstantBuffer buffer) => Field<GraphicsBuffer>(DataBuffer(buffer), "_gpuBuffer");

    private static void CameraTargets()
    {
        var a = Texture("a");
        var b = Texture("b");
        var dead = Texture("dead");
        dead.Destroyed = true;
        RenderTexture[] choices = { null, a, b, dead };
        foreach (var assigned in choices)
        foreach (var current in choices)
        foreach (var target in choices)
        {
            var camera = new Camera() { Target = assigned };
            var owner = new CameraTarget(camera);
            camera.Target = current;
            Boundary.Reset();
            owner.Set(target);
            bool manual =
                current is not null && !current.Destroyed && !ReferenceEquals(current, assigned) && ReferenceEquals(target, assigned);
            Check(ReferenceEquals(camera.Target, manual ? current : target), "manual target preservation");
            Check(ReferenceEquals(Field<RenderTexture>(owner, "_assigned"), manual ? assigned : target), "assigned publication");
            Check(Boundary.Calls.Count(x => x == "camera.target.get") == (manual ? 1 : 2), "Set rereads unless manual");
            Check(
                Boundary.Calls.Count(x => x.StartsWith("camera.target.set:")) == (!manual && !ReferenceEquals(current, target) ? 1 : 0),
                "raw target identity suppresses setter"
            );
        }
        var cam = new Camera() { Target = a };
        var holder = new CameraTarget(cam);
        cam.Target = b;
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("camera.target.set:"))
                throw new Failure(call);
        };
        Throws<Failure>(() => holder.Set(dead), "setter failure");
        Check(
            ReferenceEquals(cam.Target, b) && ReferenceEquals(Field<RenderTexture>(holder, "_assigned"), a),
            "setter failure preserves assigned"
        );
        Boundary.Reset();
        Boundary.Callback = call => throw new Failure(call);
        Throws<Failure>(() => holder.Set(b), "getter failure");
        Check(ReferenceEquals(Field<RenderTexture>(holder, "_assigned"), a), "getter failure before assignment");
        Boundary.Reset();
        Throws<NullReferenceException>(() => new CameraTarget(null), "constructor null camera");
        cam = new Camera() { Target = a };
        holder = new CameraTarget(cam);
        cam.TargetReads.Enqueue(b);
        cam.TargetReads.Enqueue(dead);
        Boundary.Reset();
        holder.Set(dead);
        Sequence("camera.target.get", "camera.target.get");
        Check(ReferenceEquals(Field<RenderTexture>(holder, "_assigned"), dead), "Assign uses second getter for raw equality");
        cam.Target = b;
        Set(holder, "_assigned", a);
        Boundary.Reset();
        Check(Private<bool>(holder, typeof(CameraTarget), "IsManualRender", a), "independent manual predicate");
    }

    private static void DynamicTargetsAndUtils()
    {
        RuntimeHelpers.RunClassConstructor(typeof(RenderStackUtils).TypeHandle);
        Check((int)RenderStackUtils.UseProj == 0, "original utility initialization mode");
        Check(
            (int)typeof(RenderStackUtils).GetField("MainTexId", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) == 71,
            "utility shader ID initializer"
        );
        Boundary.Reset();
        var dynamic = new DynamicRenderTarget("dynamic", RenderTextureFormat.ARGBHalf, new Vector2Int(7, 11));
        Sequence("texture.ctor:7:11:24:2", "name.set:dynamic", "randomWrite:True", "filter:0", "texture.create");
        RenderTexture texture = dynamic;
        Check(texture.Allocated && texture.enableRandomWrite && texture.filterMode == FilterMode.Point, "constructor configuration");
        Boundary.Reset();
        Check(dynamic.Size == new Vector2Int(7, 11), "dynamic size");
        Sequence("width.get", "height.get");
        Boundary.Reset();
        var descriptor = dynamic.Descriptor;
        Sequence("descriptor");
        Check(descriptor.width == 7 && descriptor.height == 11 && descriptor.depthBufferBits == 24, "descriptor forwarded");
        Boundary.Reset();
        RenderTargetIdentifier identifier = dynamic;
        Sequence("identifier");
        Check(ReferenceEquals(identifier.Texture, texture), "identifier constructor forwarding");
        Boundary.Reset();
        dynamic.ReCreate(new Vector2Int(7, 11));
        Sequence("texture.release", "width.set:7", "height.set:11", "texture.create");
        foreach (string stage in new[] { "texture.release", "width.set:20", "height.set:30", "texture.create" })
        {
            dynamic = new DynamicRenderTarget("failure", 0, new Vector2Int(7, 11));
            texture = dynamic;
            Boundary.Reset();
            Boundary.Callback = call =>
            {
                if (call == stage)
                    throw new Failure(call);
            };
            Throws<Failure>(() => dynamic.ReCreate(new Vector2Int(20, 30)), "recreate stage " + stage);
            Boundary.Callback = null;
            Check(ReferenceEquals((RenderTexture)dynamic, texture), "recreate retains original object " + stage);
            Check(texture.Allocated == (stage == "texture.release"), "release before resize " + stage);
            Check(texture.width == (stage is "height.set:30" or "texture.create" ? 20 : 7), "width partial state " + stage);
            Check(texture.height == (stage == "texture.create" ? 30 : 11), "height partial state " + stage);
        }
        foreach (string stage in new[] { "texture.ctor:7:11:24:2", "name.set:failure", "randomWrite:True", "filter:0", "texture.create" })
        {
            Boundary.Reset();
            int before = RenderTexture.Created.Count;
            Boundary.Callback = call =>
            {
                if (call == stage)
                    throw new Failure(call);
            };
            Throws<Failure>(
                () => new DynamicRenderTarget("failure", RenderTextureFormat.ARGBHalf, new Vector2Int(7, 11)),
                "constructor stage " + stage
            );
            Check(
                RenderTexture.Created.Count == before + 1 && !Boundary.Calls.Any(x => x.StartsWith("destroy")),
                "constructor adds no failure cleanup " + stage
            );
        }
        Boundary.Reset();
        dynamic = new DynamicRenderTarget("live", 0, new Vector2Int(1, 2));
        texture = dynamic;
        Application.Playing = true;
        Boundary.Reset();
        dynamic.Release();
        Sequence("texture.release", "isPlaying", "destroy:" + texture.Label + ":0");
        Check(ReferenceEquals((RenderTexture)dynamic, null) && !dynamic, "release clears live reference after destroy");
        Boundary.Reset();
        dynamic.Release();
        Sequence();
        Throws<NullReferenceException>(
            () =>
            {
                _ = dynamic.Descriptor;
            },
            "released descriptor raw null"
        );
        Throws<NullReferenceException>(
            () =>
            {
                _ = dynamic.Size;
            },
            "released size raw null"
        );
        Throws<NullReferenceException>(
            () =>
            {
                RenderTexture _ = (DynamicRenderTarget)null;
            },
            "null rendertexture conversion"
        );
        Throws<NullReferenceException>(
            () =>
            {
                RenderTargetIdentifier _ = (DynamicRenderTarget)null;
            },
            "null identifier conversion"
        );
        Throws<NullReferenceException>(
            () =>
            {
                bool _ = (DynamicRenderTarget)null;
            },
            "null bool conversion"
        );
        dynamic = new DynamicRenderTarget("dead", 0, new Vector2Int(1, 2));
        texture = dynamic;
        texture.Destroyed = true;
        Boundary.Reset();
        dynamic.Release();
        Sequence();
        Check(ReferenceEquals((RenderTexture)dynamic, texture) && !dynamic, "Unity destroyed release skips raw reference clear");
        foreach (bool playing in new[] { false, true })
        {
            var obj = Texture("object");
            Application.Playing = playing;
            Boundary.Reset();
            RenderStackUtils.SafeDestroy(obj);
            Sequence("isPlaying", playing ? "destroy:object:0" : "destroy.immediate:object:False");
            Check(obj.Destroyed, "destroy mode");
        }
        Boundary.Reset();
        RenderStackUtils.SafeDestroy(null);
        RenderStackUtils.SafeDestroy(texture);
        Sequence();
        foreach (string stage in new[] { "texture.release", "isPlaying", "destroy:tracked:0" })
        {
            var tracked = Texture("tracked");
            Application.Playing = true;
            Boundary.Reset();
            Boundary.Callback = call =>
            {
                if (call == stage)
                    throw new Failure(call);
            };
            Throws<Failure>(() => RenderStackUtils.ReleaseAndDestroyRt(ref tracked), "release helper stage " + stage);
            Check(tracked is not null, "failed release helper retains reference " + stage);
        }
        Boundary.Reset();
        var old = Texture("old");
        var replacement = Texture("replacement");
        var reference = old;
        Boundary.Callback = call =>
        {
            if (call == "texture.release")
                reference = replacement;
        };
        RenderStackUtils.ReleaseAndDestroyRt(ref reference);
        Check(!old.Destroyed && replacement.Destroyed && reference is null, "ref value reread after Release before destroy");
        Boundary.Reset();
    }

    private static void CameraConstants()
    {
        Check(
            Unsafe.SizeOf<CameraConstant>() == 480 && Unsafe.SizeOf<Matrix4x4>() == 64 && Unsafe.SizeOf<Plane>() == 16,
            "native fixture value layout"
        );
        string[] fields =
        {
            "View",
            "Projection",
            "ViewProjection",
            "NonJitteredViewProjection",
            "PreviousNonJitteredViewProjection",
            "Position",
            "Params",
            "InputSize",
            "FrustumPlane0",
            "FrustumPlane1",
            "FrustumPlane2",
            "FrustumPlane3",
            "FrustumPlane4",
            "FrustumPlane5",
            "LodParams",
        };
        int[] offsets = { 0, 64, 128, 192, 256, 320, 336, 352, 368, 384, 400, 416, 432, 448, 464 };
        for (int i = 0; i < fields.Length; i++)
            Check((int)Marshal.OffsetOf<CameraConstant>(fields[i]) == offsets[i], "camera constant field layout " + fields[i]);
        foreach (var size in new[] { new Vector2Int(0, -1), new Vector2Int(int.MinValue, int.MaxValue), new Vector2Int(4, 8) })
        {
            var value = Private<Vector4>(null, typeof(CameraConstant), "Size", size);
            float x = size.x < 1 ? 1 : size.x,
                y = size.y < 1 ? 1 : size.y;
            Vector(value, x, y, 1f / x, 1f / y, "size clamps independently");
        }
        var plane = new Plane(new Vector3(-2, 3, 4), -5);
        Vector(Private<Vector4>(null, typeof(CameraConstant), "Plane", plane), -2, 3, 4, -5, "plane conversion");
        var camera = Camera();
        var planes = new Plane[6];
        CameraConstant.CalculateFrustumPlanes(camera, planes);
        Sequence("camera.nonJittered", "camera.view", "matrix.multiply", "frustum:6");
        MatrixEqual(GeometryUtility.LastMatrix, Product(camera.NonJittered, camera.View), "nonGPU nonjittered frustum matrix");
        Check(planes.SequenceEqual(GeometryUtility.Output), "frustum output shared array");
        Boundary.Reset();
        var data = CameraConstant.Create(camera, new Vector2Int(640, 480), planes);
        Sequence(
            "camera.view",
            "camera.projection",
            "projection:True",
            "camera.nonJittered",
            "projection:True",
            "matrix.multiply",
            "camera.transform",
            "transform.position",
            "matrix.multiply",
            "camera.fov",
            "camera.near",
            "camera.far",
            "camera.ortho",
            "camera.ortho",
            "lodBias"
        );
        var projection = camera.Projection;
        projection.m00 += 100;
        var nonJittered = camera.NonJittered;
        nonJittered.m00 += 100;
        MatrixEqual(data.View, camera.View, "view");
        MatrixEqual(data.Projection, projection, "projection");
        MatrixEqual(data.ViewProjection, Product(projection, camera.View), "jittered view projection");
        MatrixEqual(data.NonJitteredViewProjection, Product(nonJittered, camera.View), "nonjittered view projection");
        MatrixEqual(data.PreviousNonJitteredViewProjection, data.NonJitteredViewProjection, "default history current");
        Check(
            data.Position.x == 11 && data.Position.y == 12 && data.Position.z == 13 && Math.Abs(data.Position.w - 1f) < 2e-7f,
            "position tangent boundary"
        );
        Vector(data.Params, .25f, 100, 0, 0, "perspective params");
        Vector(data.InputSize, 640, 480, 1f / 640, 1f / 480, "input size packing");
        Vector(data.LodParams, 2, 0, 0, 0, "lod packing");
        for (int i = 0; i < 6; i++)
        {
            var actual = (Vector4)typeof(CameraConstant).GetField("FrustumPlane" + i).GetValue(data);
            var p = planes[i];
            Vector(actual, p.normal.x, p.normal.y, p.normal.z, p.distance, "plane index " + i);
        }
        foreach (float orthoSize in new[] { 2f, 0f, -2f, float.NaN })
        {
            camera.Orthographic = true;
            camera.OrthoSize = orthoSize;
            Boundary.Reset();
            data = CameraConstant.Create(camera, new Vector2Int(0, -3), planes);
            float clamped = orthoSize > .0001f ? orthoSize : .0001f;
            Vector(data.Params, .25f, 100, 1, .5f / clamped, "orthographic minimum including NaN");
            Check(Boundary.Calls.Count(x => x == "camera.ortho") == 2 && Has("camera.orthoSize"), "orthographic getter read twice");
        }
        camera.OrthographicReads.Enqueue(true);
        camera.OrthographicReads.Enqueue(false);
        Boundary.Reset();
        data = CameraConstant.Create(camera, new Vector2Int(2, 3), planes);
        Check(data.Params.z == 1 && data.Params.w == 0 && !Has("camera.orthoSize"), "independent orthographic getter reads");
        camera.Orthographic = false;
        Boundary.Reset();
        Throws<NullReferenceException>(() => CameraConstant.Create(camera, new Vector2Int(), null), "null plane input after camera reads");
        Check(Has("camera.far") && !Has("lodBias"), "null plane failure before quality read");
        for (int n = 0; n < 6; n++)
        {
            Boundary.Reset();
            Throws<IndexOutOfRangeException>(() => CameraConstant.Create(camera, new Vector2Int(), new Plane[n]), "short plane array " + n);
            Check(!Has("lodBias"), "short plane failure before quality read " + n);
        }
        Boundary.Reset();
        Throws<ArgumentException>(
            () => CameraConstant.CalculateFrustumPlanes(camera, null),
            "null planes converted to empty span boundary"
        );
        Sequence("camera.nonJittered", "camera.view", "matrix.multiply", "frustum:0");
        Boundary.Reset();
        Throws<NullReferenceException>(() => CameraConstant.CalculateFrustumPlanes(null, planes), "null camera frustum");
        Sequence();
        Throws<NullReferenceException>(() => CameraConstant.Create(null, new Vector2Int(), planes), "null camera create");
        Sequence();
    }

    private static void CameraBuffer()
    {
        Boundary.Reset();
        var owner = new CameraConstantBuffer();
        Sequence("sizeof:CameraConstant", "buffer.ctor:512:0:1:480", "buffer.name:RsCameraCB", "property.id:RsCameraCB", "buffer.data");
        Check(
            owner.Planes.Length == 6
                && ReferenceEquals(owner.Planes, Field<Plane[]>(owner, "_planes"))
                && Field<int>(owner, "_frame") == -1,
            "camera buffer constructor and plane alias"
        );
        Check(ReferenceEquals(owner.Buffer, Field<ConstantBuffer<CameraConstant>>(owner, "_buffer")), "binding interface alias");
        var camera = Camera();
        var size = new Vector2Int(640, 480);
        Boundary.Reset();
        owner.Update(camera, size);
        Check(Boundary.Calls.Count(x => x == "frame") == 1 && Has("buffer.data"), "initial update skips history frame getter");
        var first = DataBuffer(owner).Data;
        MatrixEqual(first.PreviousNonJitteredViewProjection, first.NonJitteredViewProjection, "initial history absent");
        Check(
            owner.Position.x == 11 && owner.Position.y == 12 && owner.Position.z == 13 && Field<int>(owner, "_frame") == 10,
            "position/frame published"
        );
        camera.NonJittered = Matrix(17);
        Time.Frame = 11;
        Boundary.Reset();
        owner.Update(camera, size);
        var second = DataBuffer(owner).Data;
        Check(Boundary.Calls.Count(x => x == "frame") == 2, "history and commit read frame separately");
        MatrixEqual(second.PreviousNonJitteredViewProjection, first.NonJitteredViewProjection, "consecutive history retained");
        Time.Frame = 15;
        Boundary.Reset();
        owner.Update(camera, size);
        var gap = DataBuffer(owner).Data;
        MatrixEqual(gap.PreviousNonJitteredViewProjection, gap.NonJitteredViewProjection, "frame gap drops history");
        Time.Frame = 16;
        camera.NonJittered = Matrix(19);
        owner.Update(camera, new Vector2Int(641, 480));
        var resized = DataBuffer(owner).Data;
        MatrixEqual(resized.PreviousNonJitteredViewProjection, resized.NonJitteredViewProjection, "size change drops history");
        Set(owner, "_frame", 30);
        Set(owner, "_inputSize", size);
        Time.Frame = 20;
        Boundary.Reset();
        Check(Private<bool>(owner, typeof(CameraConstantBuffer), "HasHistory", size), "negative frame delta still qualifies");
        Set(owner, "_frame", int.MaxValue);
        Time.Frame = int.MinValue;
        Check(Private<bool>(owner, typeof(CameraConstantBuffer), "HasHistory", size), "frame delta uses unchecked wrap");
        Set(owner, "_frame", -1);
        Boundary.Reset();
        Check(!Private<bool>(owner, typeof(CameraConstantBuffer), "HasHistory", size), "negative stored frame invalidates");
        Sequence();
        Set(owner, "_frame", 20);
        Set(owner, "_inputSize", size);
        Time.Reads.Enqueue(21);
        Time.Reads.Enqueue(99);
        Boundary.Reset();
        owner.Update(camera, size);
        Check(Field<int>(owner, "_frame") == 99, "separate commit frame getter value");
        foreach (
            string stage in new[] { "camera.nonJittered", "frustum:6", "camera.view", "camera.fov", "lodBias", "frame", "buffer.data" }
        )
        {
            owner = new CameraConstantBuffer();
            camera = Camera();
            Time.Frame = 50;
            Boundary.Reset();
            Boundary.Callback = call =>
            {
                if (call == stage)
                    throw new Failure(call);
            };
            Throws<Failure>(() => owner.Update(camera, size), "update failure " + stage);
            if (stage == "buffer.data")
                Check(
                    Field<int>(owner, "_frame") == 50 && owner.Position.x == 11 && DataBuffer(owner).Data.Position.x == 11,
                    "upload failure follows CPU/history/position commits"
                );
            else if (stage == "frame")
                Check(
                    Field<int>(owner, "_frame") == -1 && Field<Vector2Int>(owner, "_inputSize") == size && owner.Position.x == 0,
                    "frame failure after previous/input commit before position"
                );
            else
                Check(Field<int>(owner, "_frame") == -1 && owner.Position.x == 0, "calculation failure before history commit " + stage);
            Boundary.Reset();
        }
        owner = new CameraConstantBuffer();
        camera = Camera();
        owner.Update(camera, size);
        var gpu = Gpu(owner);
        Boundary.Reset();
        owner.Dispose();
        Sequence("buffer.dispose");
        Check(!DataBuffer(owner).IsValid && gpu.Disposed, "actual constant-buffer disposal");
        Boundary.Reset();
        Time.Frame = 11;
        owner.Update(camera, size);
        Check(
            !Has("buffer.data") && Field<int>(owner, "_frame") == 11,
            "update after disposal still updates CPU/history without GPU upload"
        );
        owner = new CameraConstantBuffer();
        gpu = Gpu(owner);
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "buffer.dispose")
                throw new Failure(call);
        };
        Throws<Failure>(() => owner.Dispose(), "camera buffer dispose failure");
        Check(DataBuffer(owner).IsValid, "dispose failure keeps actual buffer reference");
        Boundary.Reset();
    }

    private static void Main()
    {
        CameraTargets();
        DynamicTargetsAndUtils();
        CameraConstants();
        CameraBuffer();
        Console.WriteLine("RENDERSTACK_CAMERA_RESOURCES_OK checks=" + checks);
    }
}
