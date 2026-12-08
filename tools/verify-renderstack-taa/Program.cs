using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using RenderStackStructure.Core;
using RenderStackStructure.TAA;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private static int checks;

    private sealed class Marker : Exception { }

    private delegate void Constructor(TemporalAntialiasing target, TemporalAntialiasingSettings settings, FeatureContext context);
    private delegate void Grab(out RenderTexture read, out RenderTexture write);
    private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly Constructor Initialize = MakeInitializer();

    private static T Get<T>(object target, string name) => (T)target.GetType().GetField(name, Flags).GetValue(target);

    private static void Set(object target, string name, object value) => target.GetType().GetField(name, Flags).SetValue(target, value);

    private static void Check(bool value, string message)
    {
        checks++;
        if (!value)
            throw new Exception(message + " calls=" + string.Join(",", Boundary.Calls.Select(c => c.Name)));
    }

    private static void Bits(float actual, float expected, string message) =>
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), message);

    private static void Near(float actual, double expected, string message) => Check(Math.Abs(actual - expected) < 0.0000003, message);

    private static void Calls(params string[] names) => Check(Boundary.Calls.Select(c => c.Name).SequenceEqual(names), "ordered calls");

    private static T Throws<T>(Action action)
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
        throw new Exception("Missing " + typeof(T).Name);
    }

    private static object Invoke(object target, string method, params object[] args)
    {
        try
        {
            return target.GetType().GetMethod(method, Flags).Invoke(target, args);
        }
        catch (TargetInvocationException e)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static Constructor MakeInitializer()
    {
        DynamicMethod m = new(
            "RecoveredTaaCtor",
            typeof(void),
            new[] { typeof(TemporalAntialiasing), typeof(TemporalAntialiasingSettings), typeof(FeatureContext) },
            typeof(Program).Module,
            true
        );
        var il = m.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Call, typeof(TemporalAntialiasing).GetConstructors().Single());
        il.Emit(OpCodes.Ret);
        return (Constructor)m.CreateDelegate(typeof(Constructor));
    }

    private static TemporalAntialiasingSettings Settings()
    {
        var s = new TemporalAntialiasingSettings();
        Set(s, "_shader", new Shader());
        Set(s, "_copyShader", new Shader());
        Set(s, "_injectionPoint", new InjectionPoint());
        return s;
    }

    private static (TemporalAntialiasing taa, FeatureContext context, TemporalAntialiasingSettings settings) Make()
    {
        var s = Settings();
        var c = new FeatureContext { Camera = new Camera() };
        var t = new TemporalAntialiasing(s, c);
        Boundary.Reset();
        return (t, c, s);
    }

    private static double Radical(int n, int radix)
    {
        long a = 0,
            b = 1;
        do
        {
            a = a * radix + n % radix;
            b *= radix;
            n /= radix;
        } while (n != 0);
        return (double)a / b;
    }

    private static void Main()
    {
        RuntimeHelpers.RunClassConstructor(typeof(TemporalAntialiasing).TypeHandle);
        Check(
            Boundary
                .IdNames.Take(6)
                .SequenceEqual(new[] { "_Jitter", "_Sharpness", "_MoveSpeed", "_FinalBlendParameters", "_HistoryTex", "_JitterOffsets" }),
            "static ID order"
        );
        Check((typeof(TemporalAntialiasing).Attributes & TypeAttributes.BeforeFieldInit) != 0, "BeforeFieldInit");
        Check(
            Marshal.SizeOf<Vector2>() == 8
                && Marshal.OffsetOf<Matrix4x4>("m02").ToInt32() == 32
                && Marshal.OffsetOf<Matrix4x4>("m12").ToInt32() == 36,
            "selected fixture numeric offsets"
        );
        Numeric();
        Projection();
        Construction();
        Prepare();
        History();
        Render();
        Disposal();
        Boundary.Reset();
        Console.WriteLine("RENDERSTACK_TAA_OK checks=" + checks);
    }

    private static void Numeric()
    {
        var j = new JitterMath(1);
        Check(j.SampleCount == 18 && Get<int>(j, "_sampleIndex") == 0, "constructor18");
        Bits(j.Jitter.x, 0, "initial jitter");
        foreach (int w in new[] { -7, 0, 1, 4, int.MaxValue })
        foreach (int o in new[] { int.MinValue, -9, 0, 1, 5, 7, 9, 11, int.MaxValue })
        {
            Set(j, "_sampleIndex", 17);
            j.SetSampleCount(new(w, -99), new(o, int.MaxValue));
            float r = (float)o / Math.Max(1, w);
            double d = Math.Round((double)((r * 8f) * r), MidpointRounding.ToEven);
            int n = d >= int.MinValue && d <= int.MaxValue ? (int)d : int.MinValue;
            Check(j.SampleCount == Math.Max(8, n), "sample ratio/int boundary");
            Check(Get<int>(j, "_sampleIndex") == 17, "sample count retains index");
        }
        j.SetSampleCount(new(4, 0), new(5, 0));
        Check(j.SampleCount == 12, "12.5 even");
        j.SetSampleCount(new(4, 0), new(7, 0));
        Check(j.SampleCount == 24, "24.5 even");
        foreach (int i in Enumerable.Range(0, 1024).Concat(new[] { -1, -1025, int.MinValue, int.MaxValue }))
        {
            j.SampleCount = int.MaxValue;
            Set(j, "_sampleIndex", i);
            Vector2 v = (Vector2)Invoke(j, "GenerateRandomOffset");
            int n = (i & 1023) + 1;
            Bits(v.x, (float)(Radical(n, 2) - 0.5), "base2 rational");
            Near(v.y, Radical(n, 3) - 0.5, "base3 rational");
            int next = unchecked(i + 1);
            Check(Get<int>(j, "_sampleIndex") == (next >= int.MaxValue ? 0 : next), "unchecked index/reset");
        }
        foreach (int n in new[] { int.MinValue, -1, 0, 1, 8, 18 })
        {
            j.SampleCount = n;
            Set(j, "_sampleIndex", 0);
            j.CalculateJitter();
            Check(Get<int>(j, "_sampleIndex") == (1 >= n ? 0 : 1), "zero/negative samples");
        }
        foreach (float f in new[] { -0f, -3f, 0.75f, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
        {
            j = new(f);
            j.CalculateJitter();
            if (float.IsNaN(f) || float.IsInfinity(f))
                Check(float.IsNaN(j.Jitter.x), "nonfinite spread");
            else
                Bits(j.Jitter.x, 0f * f, "spread zero sign");
            Bits(j.JitterPixelSpace.y, 0, "Calculate does not touch pixel state");
        }
    }

    private static void Projection()
    {
        foreach (bool ortho in new[] { false, true })
        foreach (int width in new[] { -8, 0, 120 })
        {
            var j = new JitterMath(0.75f);
            var c = new Camera
            {
                WidthValue = width,
                HeightValue = 80,
                OrthographicValue = ortho,
            };
            c.NonJitteredValue.m02 = 0.625f;
            c.NonJitteredValue.m12 = -1.25f;
            c.NonJitteredValue.m33 = 77;
            Boundary.Reset();
            var m = j.CalculateJitteredProjectionMatrix(c, out Vector2 v);
            Bits(v.x, 0, "first x");
            Near(v.y, -0.125, "first y");
            Bits(j.JitterPixelSpace.y, v.y, "pixel copy");
            if (width == 0)
                Check(float.IsNaN(j.Jitter.x), "zero width normalization");
            else
                Bits(j.Jitter.x, v.x / width, "normalized x");
            Bits(j.Jitter.y, v.y / 80, "normalized y");
            if (ortho)
            {
                Calls(
                    "camera.orthographic",
                    "camera.size",
                    "camera.aspect",
                    "camera.width",
                    "camera.height",
                    "camera.near",
                    "camera.far",
                    "matrix.ortho",
                    "camera.width",
                    "camera.height"
                );
                var a = Boundary.Calls.Single(x => x.Name == "matrix.ortho").Args;
                float x = (7.5f / (width * 0.5f)) * v.x,
                    y = (5f / 40f) * v.y;
                if (width == 0)
                    Check(float.IsNaN((float)a[0]), "zero ortho offset");
                else
                    Bits((float)a[0], x - 7.5f, "ortho left");
                Bits((float)a[2], y - 5f, "ortho bottom");
                Bits((float)a[3], y + 5f, "ortho top");
                Bits(m.m33, 91, "opaque Ortho result");
            }
            else
            {
                Calls("camera.orthographic", "camera.width", "camera.height", "camera.nonjittered", "camera.width", "camera.height");
                if (width == 0)
                    Check(float.IsNaN(m.m02), "zero perspective offset");
                else
                    Bits(m.m02, v.x / (width * 0.5f) + 0.625f, "perspective02");
                Bits(m.m12, v.y / 40f - 1.25f, "perspective12");
                Bits(m.m33, 77, "preserves matrix");
            }
        }
        foreach (string fail in new[] { "camera.orthographic", "camera.nonjittered", "camera.width", "camera.height" })
        foreach (int nth in new[] { 1, 2 })
        {
            if (nth == 2 && fail is not ("camera.width" or "camera.height"))
                continue;
            var j = new JitterMath(1);
            var c = new Camera();
            var error = new Marker();
            int seen = 0;
            Vector2 output = new(77, 88);
            Boundary.Reset();
            Boundary.Hook = x =>
            {
                if (x.Name == fail && ++seen == nth)
                    throw error;
            };
            Check(
                ReferenceEquals(Throws<Marker>(() => j.CalculateJitteredProjectionMatrix(c, out output)), error),
                "projection error identity"
            );
            Check(Get<int>(j, "_sampleIndex") == 1, "advance before failure");
            if (nth == 1)
            {
                Bits(output.x, 77, "out not yet written");
                Bits(j.JitterPixelSpace.y, 0, "pixel not yet written");
            }
            else
            {
                Near(output.y, -1.0 / 6, "out before normalize failure");
                Near(j.JitterPixelSpace.y, -1.0 / 6, "pixel before normalize failure");
                Near(j.Jitter.y, -1.0 / 6, "raw jitter retained");
            }
        }
        var re = new JitterMath(1);
        bool once = false;
        Boundary.Reset();
        Boundary.Hook = x =>
        {
            if (x.Name == "camera.width" && !once)
            {
                once = true;
                re.CalculateJitter();
            }
        };
        re.CalculateJitteredProjectionMatrix(new Camera(), out Vector2 later);
        Near(later.x, -0.25, "rereads jitter after getter reentry");
        Check(Get<int>(re, "_sampleIndex") == 2, "reentrant advance");
        Boundary.Reset();
        var n = new JitterMath(1);
        Throws<NullReferenceException>(() => n.CalculateJitteredProjectionMatrix(null, out _));
        Check(Get<int>(n, "_sampleIndex") == 1, "null still advances");
    }

    private static void Construction()
    {
        Boundary.Reset();
        Boundary.Hook = x =>
        {
            if (x.Name == "scriptable.ctor" && x.Args[0] is TemporalAntialiasingSettings s)
            {
                Bits(s.JitterSpread, 0.75f, "spread before base");
                Bits(s.Sharpness, 0.25f, "sharpness before base");
                Bits(s.StationaryBlending, 0.95f, "stationary before base");
                Bits(s.MotionBlending, 0.85f, "motion before base");
            }
        };
        _ = new TemporalAntialiasingSettings();
        var item = Make();
        Check(
            item.taa.DepthTextureMode == (DepthTextureMode)5
                && Get<RenderTargetIdentifier[]>(item.taa, "_renderResults").Length == 2
                && Get<bool>(item.taa, "_doResetHistory"),
            "constructor fields"
        );
        foreach (int count in new[] { int.MinValue, 0, 1, 2, 9 })
        foreach (bool motion in new[] { false, true })
        {
            Boundary.Reset();
            SystemInfo.Targets = count;
            SystemInfo.Motion = motion;
            Check(item.taa.IsSupported() == (count >= 2 && motion), "support");
            Calls(count >= 2 ? new[] { "system.targets", "system.motion" } : new[] { "system.targets" });
        }
        foreach (string fail in new[] { "command.ctor", "command.name", "properties.ctor", "material.ctor", "context.add" })
        {
            var s = Settings();
            var c = new FeatureContext { Camera = new Camera() };
            var t = (TemporalAntialiasing)RuntimeHelpers.GetUninitializedObject(typeof(TemporalAntialiasing));
            var error = new Marker();
            Boundary.Reset();
            Boundary.Hook = x =>
            {
                if (x.Name == fail)
                    throw error;
            };
            Check(ReferenceEquals(Throws<Marker>(() => Initialize(t, s, c)), error), "ctor error identity");
            Check(
                Get<bool>(t, "_doResetHistory") && Get<RenderTargetIdentifier[]>(t, "_renderResults").Length == 2,
                "initializers before failure"
            );
            Check(!Boundary.Calls.Any(x => x.Name is "command.dispose" or "utils.destroy"), "no ctor rollback");
            Check(
                (Get<CommandBuffer>(t, "_commandBuffer") != null) == (fail is not ("command.ctor" or "command.name")),
                "publish buffer after naming"
            );
        }
        Boundary.Reset();
        var empty = (TemporalAntialiasing)RuntimeHelpers.GetUninitializedObject(typeof(TemporalAntialiasing));
        Throws<NullReferenceException>(() => Initialize(empty, null, null));
        Check(Get<bool>(empty, "_doResetHistory") && Get<CommandBuffer>(empty, "_commandBuffer") == null, "null settings order");
        item = Make();
        Boundary.Reset();
        var created = item.settings.Create(item.context);
        Check(
            created is TemporalAntialiasing && ReferenceEquals(Get<TemporalAntialiasingSettings>(created, "_settings"), item.settings),
            "factory receiver"
        );
    }

    private static void Prepare()
    {
        foreach (string tag in new[] { "MainCamera", "OpticCamera", "Other" })
        foreach (bool play in new[] { false, true })
        {
            var (t, c, _) = Make();
            c.Camera.GameObjectValue.Tag = tag;
            Application.Playing = play;
            t.PrepareRender(c);
            Check(Boundary.Calls.Count(x => x.Name == "application.playing") == 2, "two playing reads");
            var k = Boundary.Calls.Where(x => x.Name.StartsWith("keyword.")).ToArray();
            Check(
                k.Length == 2
                    && k[0].Name == (play && tag == "MainCamera" ? "keyword.enable" : "keyword.disable")
                    && (string)k[0].Args[1] == "MAINCAMERA",
                "main keyword"
            );
            Check(
                k[1].Name == (play && tag == "OpticCamera" ? "keyword.enable" : "keyword.disable") && (string)k[1].Args[1] == "OPTICCAMERA",
                "optic keyword"
            );
            Check(Boundary.Calls.Count(x => x.Name == "gameobject.tag") == (play ? 2 : 0), "tag short circuit");
            Vector4 v = (Vector4)Boundary.Calls.Single(x => x.Name == "shader.vector").Args[1];
            Bits(v.x, Boundary.UvResult.x, "UV boundary x");
            Bits(v.w, 0, "UV vector w");
            Check(c.Camera.TransparentValue, "transparent flag");
        }
        foreach (
            string fail in new[]
            {
                "shader.float",
                "application.playing",
                "keyword.disable",
                "camera.projection",
                "camera.transparent",
                "utils.uv",
                "shader.vector",
            }
        )
        {
            var (t, c, _) = Make();
            Application.Playing = false;
            var error = new Marker();
            Boundary.Hook = x =>
            {
                if (x.Name == fail)
                    throw error;
            };
            Check(ReferenceEquals(Throws<Marker>(() => t.PrepareRender(c)), error), "prepare exception");
            Check(
                Get<int>(Get<JitterMath>(t, "_jitterMath"), "_sampleIndex")
                    == (fail is "shader.float" or "application.playing" or "keyword.disable" ? 0 : 1),
                "prepare partial jitter"
            );
        }
        var item = Make();
        Camera original = item.context.Camera,
            second = new(),
            third = new();
        Application.Playing = false;
        Boundary.Hook = x =>
        {
            if (x.Name == "camera.nonjittered")
                item.context.Camera = second;
            if (x.Name == "camera.transparent")
                item.context.Camera = third;
        };
        item.taa.PrepareRender(item.context);
        Check(ReferenceEquals(Boundary.Calls.Single(x => x.Name == "camera.projection").Args[0], original), "projection captured camera");
        Check(ReferenceEquals(Boundary.Calls.Single(x => x.Name == "camera.transparent").Args[0], second), "transparent reread");
        Check(ReferenceEquals(Boundary.Calls.Single(x => x.Name == "utils.uv").Args[0], third), "UV reread");
        Boundary.Reset();
        item.taa.NotifySizeChanged();
        Calls();
        Check(Get<bool>(item.taa, "_doResetHistory"), "size no-op");
    }

    private static RenderTexture Texture(int w = 1920, int h = 1080) => new() { WidthValue = w, HeightValue = h };

    private static void Prefix(FeatureContext c) =>
        Check(
            Boundary.Calls.Take(3).Select(x => x.Name).SequenceEqual(new[] { "context.active", "context.size", "context.descriptor" })
                && Boundary.Calls.Take(3).All(x => ReferenceEquals(x.Args[0], c)),
            "history context order"
        );

    private static void History()
    {
        foreach (bool reset in new[] { false, true })
        foreach (string state in new[] { "good", "null", "dead", "uncreated", "width", "height" })
        {
            var (t, c, _) = Make();
            var old = state == "null" ? null : Texture();
            if (old != null)
            {
                old.Alive = state != "dead";
                old.Created = state != "uncreated";
                if (state == "width")
                    old.WidthValue--;
                if (state == "height")
                    old.HeightValue--;
            }
            Set(t, "_historyTextures", new[] { old, Texture() });
            Set(t, "_doResetHistory", reset);
            var result = (RenderTexture)Invoke(t, "CheckHistory", 0);
            bool replace = reset || state != "good";
            Check((!ReferenceEquals(result, old)) == replace && Get<bool>(t, "_doResetHistory") == reset, "history/reset state");
            Prefix(c);
            if (replace)
            {
                Check(
                    ReferenceEquals(Get<RenderTexture[]>(t, "_historyTextures")[0], result)
                        && result.name == "Temporal Anti-aliasing History id #0",
                    "published/named history"
                );
                int release = Boundary.Calls.FindIndex(x => x.Name == "texture.release"),
                    allocate = Boundary.Calls.FindIndex(x => x.Name == "texture.allocate"),
                    draw = Boundary.Calls.FindIndex(x => x.Name == "command.draw");
                bool initial = reset || state is "null" or "dead" or "uncreated";
                Check(initial ? release < allocate : release > draw, "release path order");
                Check(result.Descriptor.Sentinel == 397, "descriptor fields");
                var source = (RenderTargetIdentifier)Boundary.Calls.Single(x => x.Name == "command.texture").Args[2];
                Check(initial ? Equals(source.Value, 11) : ReferenceEquals(source.Value, old), "history copy source");
            }
            else
                Check(!Boundary.Calls.Any(x => x.Name is "texture.allocate" or "texture.release"), "stable reuse");
        }
        foreach (int id in new[] { -1, 2, int.MinValue, int.MaxValue })
        {
            var (t, c, _) = Make();
            Throws<IndexOutOfRangeException>(() => Invoke(t, "CheckHistory", id));
            Check(Get<RenderTexture[]>(t, "_historyTextures").Length == 2, "array before bounds");
            Prefix(c);
        }
        foreach (
            string fail in new[]
            {
                "texture.release",
                "texture.allocate",
                "object.name",
                "texture.filter",
                "command.texture",
                "command.target",
                "command.draw",
            }
        )
        {
            var (t, _, _) = Make();
            var error = new Marker();
            Boundary.Hook = x =>
            {
                if (x.Name == fail)
                    throw error;
            };
            Check(ReferenceEquals(Throws<Marker>(() => Invoke(t, "CheckHistory", 1)), error), "history failure");
            Check((Get<RenderTexture[]>(t, "_historyTextures")[1] != null) == fail.StartsWith("command."), "publication before copy");
            Check(Get<int>(t, "_historyPingPong") == 0 && Get<bool>(t, "_doResetHistory"), "failed history state");
        }
        var item = Make();
        Set(item.taa, "_doResetHistory", false);
        var stale = Texture(1, 1);
        var replacement = Texture();
        Set(item.taa, "_historyTextures", new[] { stale, Texture() });
        Boundary.Hook = x =>
        {
            if (x.Name == "texture.release")
                Get<RenderTexture[]>(item.taa, "_historyTextures")[0] = replacement;
        };
        Check(ReferenceEquals(Invoke(item.taa, "CheckHistory", 0), replacement), "history return reread");
        item = Make();
        Set(item.taa, "_doResetHistory", false);
        var a = Texture();
        var b = Texture();
        Set(item.taa, "_historyTextures", new[] { a, b });
        Grab grab = (Grab)typeof(TemporalAntialiasing).GetMethod("GrabHistoryTextures", Flags).CreateDelegate(typeof(Grab), item.taa);
        bool once = false;
        Boundary.Hook = x =>
        {
            if (x.Name == "texture.created" && !once)
            {
                once = true;
                Set(item.taa, "_historyPingPong", 99);
            }
        };
        grab(out var read, out var write);
        Check(ReferenceEquals(read, b) && ReferenceEquals(write, a) && Get<int>(item.taa, "_historyPingPong") == 1, "ping snapshot");
        Boundary.Reset();
        RenderTexture alias = null;
        grab(out alias, out alias);
        Check(ReferenceEquals(alias, b), "aliased outs last write");
    }

    private static void Render()
    {
        var (t, owner, settings) = Make();
        var parameter = new FeatureContext
        {
            Camera = new Camera { OrthographicValue = true, VelocityValue = new(3, 4, 12) },
        };
        Boundary.Reset();
        t.Render(parameter);
        Check(!Get<bool>(t, "_doResetHistory") && Get<int>(t, "_historyPingPong") == 1, "frame commits");
        Check(
            Boundary.Calls.Where(x => x.Name.StartsWith("context.")).All(x => ReferenceEquals(x.Args[0], owner)),
            "stored context targets/history"
        );
        Check(
            ReferenceEquals(Boundary.Calls.Single(x => x.Name == "camera.velocity").Args[0], parameter.Camera),
            "parameter velocity camera"
        );
        var p = Get<MaterialPropertyBlock>(t, "_propertyBlock");
        Bits((float)p.Values[Shader.Ids["_MoveSpeed"]], 13, "velocity magnitude boundary");
        var blend = (Vector4)p.Values[Shader.Ids["_FinalBlendParameters"]];
        Bits(blend.x, settings.StationaryBlending, "stationary");
        Bits(blend.y, settings.MotionBlending, "motion");
        Bits(blend.z, 6000, "amplification");
        Bits(blend.w, 0, "blend w");
        var h = Get<RenderTexture[]>(t, "_historyTextures");
        Check(ReferenceEquals(p.Values[Shader.Ids["_HistoryTex"]], h[1]), "first read1");
        var mrt = Boundary.Calls.Single(x => x.Name == "utils.mrt");
        var targets = (RenderTargetIdentifier[])mrt.Args[3];
        Check(
            ReferenceEquals(mrt.Args[2], Get<RenderTargetIdentifier[]>(t, "_renderResults")) && ReferenceEquals(targets[1].Value, h[0]),
            "MRT same array/write0"
        );
        Check((int)mrt.Args[7] == 1 && !(bool)mrt.Args[8] && mrt.Args[9] == null, "pass/optional args");
        Check(Equals(targets[0].Value, ((RenderTargetIdentifier)mrt.Args[4]).Value), "temporary depth");
        var alloc = Boundary.Calls.Single(x => x.Name == "command.allocate");
        Check(
            ((RenderTextureDescriptor)alloc.Args[2]).Sentinel == 397 && (FilterMode)alloc.Args[3] == FilterMode.Bilinear,
            "temporary descriptor/filter"
        );
        Check(
            Boundary.Calls.TakeLast(3).Select(x => x.Name).SequenceEqual(new[] { "utils.mrt", "command.blit", "command.release" }),
            "final order"
        );
        Boundary.Reset();
        owner.Descriptor.Sentinel = 999;
        t.Render(parameter);
        Check(Boundary.Allocations.Count == 0 && Get<int>(t, "_historyPingPong") == 0, "stable next frame despite descriptor change");
        Check(ReferenceEquals(p.Values[Shader.Ids["_HistoryTex"]], h[0]), "second read0");
        foreach (
            string fail in new[]
            {
                "context.active",
                "context.target",
                "context.descriptor",
                "camera.orthographic",
                "command.clear",
                "texture.allocate",
                "properties.vector",
                "properties.float",
                "properties.texture",
                "command.allocate",
                "utils.mrt",
                "command.blit",
                "command.release",
            }
        )
        {
            var item = Make();
            var error = new Marker();
            Boundary.Hook = x =>
            {
                if (x.Name == fail)
                    throw error;
            };
            Check(ReferenceEquals(Throws<Marker>(() => item.taa.Render(item.context)), error), "render failure");
            Check(Get<bool>(item.taa, "_doResetHistory"), "failure retains reset");
            if (
                fail
                is "properties.vector"
                    or "properties.float"
                    or "properties.texture"
                    or "command.allocate"
                    or "utils.mrt"
                    or "command.blit"
                    or "command.release"
            )
                Check(Get<int>(item.taa, "_historyPingPong") == 1, "history already advanced");
            Check(
                Boundary.Calls.Count(x => x.Name == "command.release") == (fail == "command.release" ? 1 : 0),
                "no render finally release"
            );
        }
        var nested = Make();
        bool once = false;
        Boundary.Hook = x =>
        {
            if (x.Name == "command.clear" && !once)
            {
                once = true;
                nested.taa.Render(nested.context);
            }
        };
        nested.taa.Render(nested.context);
        Check(Get<int>(nested.taa, "_historyPingPong") == 0 && !Get<bool>(nested.taa, "_doResetHistory"), "nested frame order");
    }

    private static void Disposal()
    {
        var (t, _, _) = Make();
        var first = Texture();
        var second = Texture();
        var dead = Texture();
        dead.Alive = false;
        Set(t, "_historyTextures", new[] { first, dead, second });
        t.Dispose();
        var h = Get<RenderTexture[]>(t, "_historyTextures");
        Check(h[0] == null && ReferenceEquals(h[1], dead) && h[2] == null, "clear only live");
        Calls("context.remove", "texture.release", "texture.release", "command.dispose", "utils.destroy", "utils.destroy");
        Boundary.Reset();
        t.Dispose();
        Calls("context.remove", "command.dispose", "utils.destroy", "utils.destroy");
        foreach (string fail in new[] { "context.remove", "texture.release", "command.dispose", "utils.destroy" })
        {
            var item = Make();
            Set(item.taa, "_historyTextures", new[] { Texture() });
            var error = new Marker();
            Boundary.Hook = x =>
            {
                if (x.Name == fail)
                    throw error;
            };
            Check(ReferenceEquals(Throws<Marker>(item.taa.Dispose), error), "dispose failure");
            Check(
                (Get<RenderTexture[]>(item.taa, "_historyTextures")[0] == null) == (fail is "command.dispose" or "utils.destroy"),
                "completed prefix retained"
            );
            Check(Boundary.Calls.Count(x => x.Name == "utils.destroy") == (fail == "utils.destroy" ? 1 : 0), "stop first failure");
        }
        var replaced = Make();
        var oldFirst = Texture();
        var oldSecond = Texture();
        var old = new[] { oldFirst, oldSecond };
        var current = new[] { Texture() };
        Set(replaced.taa, "_historyTextures", old);
        Boundary.Hook = x =>
        {
            if (x.Name == "texture.release")
                Set(replaced.taa, "_historyTextures", current);
        };
        replaced.taa.Dispose();
        Check(current[0] == null && ReferenceEquals(old[0], oldFirst) && ReferenceEquals(old[1], oldSecond), "dispose array reread");
    }
}
