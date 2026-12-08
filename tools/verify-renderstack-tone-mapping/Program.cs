using System;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.PhotographicTonemapperStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private static int checks;

    private sealed class Failure : Exception { }

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException("photographic: " + label);
    }

    private static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    private static T Field<T>(object target, string name) =>
        (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);

    private static T Invoke<T>(object target, string name, params object[] arguments)
    {
        try
        {
            return (T)target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, arguments);
        }
        catch (TargetInvocationException e)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static void Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            Check(true, label);
            return;
        }
        throw new InvalidOperationException("photographic: expected " + typeof(T).Name + " " + label);
    }

    private static void Reset()
    {
        Boundary.Reset();
        IntegrationBoundary.Calls.Clear();
        IntegrationBoundary.Visiting = null;
        IntegrationBoundary.Evaluate = (_, value) => value;
        IntegrationBoundary.SupportRGHalf = true;
        RenderUtilsBoundary.Calls.Clear();
    }

    private static PhotographicTonemapperProfile Profile(Mode mode = Mode.SimpleReinhard, int size = 16)
    {
        var p = new PhotographicTonemapperProfile();
        Set(p, "_shader", new Shader());
        Set(p, "_mode", mode);
        Set(p, "_adaptiveTextureSize", (AdaptiveTexSize)size);
        Set(p, "_curve", new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(2f, 1f)));
        Set(p, "_exposure", 2.5f);
        Set(p, "_middleGrey", .4f);
        Set(p, "_white", -3f);
        Set(p, "_adaptionSpeed", .7f);
        return p;
    }

    private static ImageEffectContext Context()
    {
        var c = new ImageEffectContext(new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        c.Prepare(new RenderTexture(80, 40, 0, RenderTextureFormat.ARGBHalf), new RenderTexture(80, 40, 0, RenderTextureFormat.ARGBHalf));
        return c;
    }

    private static object[][] Calls(string op) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == op).Select(c => c.Arguments).ToArray();

    private static void ConstructorAndProfile()
    {
        Reset();
        var p = new PhotographicTonemapperProfile();
        Check(p.IsEnabled && p.Mode == Mode.SimpleReinhard && (int)p.AdaptiveTextureSize == 0, "inherited and zero enum defaults");
        Check(
            p.Curve is null && p.Shader is null && p.Exposure == 0 && p.MiddleGrey == 0 && p.White == 0 && p.AdaptionSpeed == 0,
            "no invented serialized defaults"
        );
        Check(p.EffectType == typeof(PhotographicTonemapper), "actual generic profile type");
        Throws<NullReferenceException>(() => new PhotographicTonemapper(p), "missing curve before material");
        Check(Calls("material.ctor").Length == 0, "no material on missing curve");
        Throws<NullReferenceException>(() => new PhotographicTonemapper(null), "null profile");
        foreach (Mode mode in Enum.GetValues<Mode>())
        {
            p = Profile(mode);
            Reset();
            var effect = (PhotographicTonemapper)p.Create(null);
            Check(
                effect.IsEnabled
                    && effect.Exposure == 2.5f
                    && effect.MiddleGrey == .4f
                    && effect.White == -3
                    && effect.AdaptionSpeed == .7f,
                "constructor copied scalars " + mode
            );
            Check(effect.Mode == mode && (int)effect.AdaptiveTextureSize == 16, "constructor copied enums " + mode);
            var curve = Field<AnimationCurve>(effect, "_remapCurve");
            Check(!ReferenceEquals(curve, p.Curve) && !ReferenceEquals(curve.StoredKeys, p.Curve.StoredKeys), "independent clone " + mode);
            p.Curve.StoredKeys[1] = new Keyframe(9, 8);
            Check(curve.StoredKeys[1].time == 2, "clone retained " + mode);
            Check(
                Calls("curve.keys").Length == 1 && Calls("curve.ctor").Length == 1 && Calls("material.ctor").Length == 1,
                "dependency inventory " + mode
            );
            var tex = Field<Texture2D>(effect, "_curveTex");
            Check((tex is not null) == (mode == Mode.UserCurve), "initial mode texture " + mode);
            if (tex is not null)
            {
                var a = Calls("texture2d.ctor").Single();
                Check(
                    (int)a[1] == 256 && (int)a[2] == 1 && (TextureFormat)a[3] == TextureFormat.ARGB32 && (int)a[4] == 1 && (bool)a[5],
                    "mip-count linear texture constructor"
                );
                Check(tex.name == "Tonemapping Curve" && tex.filterMode == FilterMode.Bilinear, "curve name/filter");
                Check(
                    (TextureWrapMode)Calls("texture.wrap").Single()[1] == TextureWrapMode.Clamp
                        && (HideFlags)Calls("object.hideflags").Single()[1] == HideFlags.DontSave,
                    "curve wrap/hide"
                );
            }
        }
        var switched = new PhotographicTonemapper(Profile());
        switched.Mode = Mode.UserCurve;
        Reset();
        Throws<NullReferenceException>(() => switched.Render(Context()), "mode change does not create texture");
        Check(Calls("texture2d.ctor").Length == 0 && Calls("command.float").Length == 0, "missing texture fails before globals");
    }

    private static void SimpleModes()
    {
        foreach (var item in new[] { (Mode.SimpleReinhard, 6), (Mode.Hable, 5), (Mode.Photographic, 8), (Mode.OptimizedHejiDawson, 7) })
        foreach (float exposure in new[] { float.NegativeInfinity, -1f, -0f, 0f, .0002f, .001f, 3f, float.PositiveInfinity, float.NaN })
        {
            var e = new PhotographicTonemapper(Profile(item.Item1));
            var c = Context();
            e.Exposure = exposure;
            e.IsEnabled = false;
            Reset();
            Check(e.Render(c) == RenderResult.Execute, "disabled still executes");
            float expected = exposure > .001f ? exposure : .001f;
            Check(e.Exposure.Equals(expected), "exposure NaN/infinity clamp");
            var g = Calls("command.float").Single();
            var b = Calls("command.blit.texture.pass").Single();
            Check((int)g[1] == IntegrationBoundary.Id("_ExposureAdjustment") && ((float)g[2]).Equals(expected), "global exposure");
            Check(
                ReferenceEquals(b[0], c.CommandBuffer)
                    && ReferenceEquals(b[1], c.Source)
                    && ReferenceEquals(((RenderTargetIdentifier)b[2]).Texture, c.Destination)
                    && (int)b[4] == item.Item2,
                "exact texture pass graph"
            );
            Check(
                IntegrationBoundary.Calls.Select(x => x.Operation).SequenceEqual(new[] { "command.float", "command.blit.texture.pass" }),
                "global then draw only"
            );
        }
        var invalid = new PhotographicTonemapper(Profile());
        invalid.Mode = (Mode)(-1);
        Reset();
        Throws<ArgumentOutOfRangeException>(() => invalid.Render(null), "negative mode before context");
        Check(IntegrationBoundary.Calls.Count == 0, "invalid mode no engine calls");
        invalid.Mode = (Mode)7;
        Throws<ArgumentOutOfRangeException>(() => invalid.Render(null), "upper invalid mode");
        foreach (int mode in new[] { int.MinValue, int.MaxValue, 65536 })
        {
            invalid.Mode = (Mode)mode;
            Throws<ArgumentOutOfRangeException>(() => invalid.Render(null), "large invalid mode " + mode);
        }
        invalid.Mode = Mode.Hable;
        invalid.Exposure = -1;
        Reset();
        Throws<NullReferenceException>(() => invalid.Render(null), "null context after clamp");
        Check(invalid.Exposure == .001f && IntegrationBoundary.Calls.Count == 0, "clamp before context failure");
        var e2 = new PhotographicTonemapper(Profile());
        var c2 = Context();
        e2.Exposure = -1;
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "command.float")
                throw new Failure();
        };
        Throws<Failure>(() => e2.Render(c2), "global failure");
        Check(e2.Exposure == .001f && Calls("command.blit.texture.pass").Length == 0, "no draw after failed global");
        Reset();
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "command.float")
            {
                c2.Prepare(null, c2.Source);
                e2.Exposure = 12;
            }
        };
        e2.Render(c2);
        Check(
            (float)Calls("command.float").Single()[2] == .001f && Calls("command.blit.texture.pass").Single()[1] is null,
            "source reread after callback"
        );
    }

    private static void CurveUpload()
    {
        var e = new PhotographicTonemapper(Profile(Mode.UserCurve));
        var c = Context();
        var tex = Field<Texture2D>(e, "_curveTex");
        Reset();
        IntegrationBoundary.Evaluate = (_, t) => t * 3 - 1;
        Check(e.Render(c) == RenderResult.Execute, "user curve execute");
        Check(tex.Pixels.Count == 256 && Calls("curve.evaluate").Length == 256, "incremental float sample count");
        Check(Calls("curve.length").Length == 3 && (int)Calls("curve.key").Single()[1] == 1, "length rereads and last key");
        foreach (int i in new[] { 0, 1, 2, 63, 127, 128, 254, 255 })
        {
            var p = tex.Pixels[i];
            float time = (float)Calls("curve.evaluate")[i][1];
            Check(
                p.X == i && p.Y == 0 && p.Color.r == time * 3 - 1 && p.Color.g == p.Color.r && p.Color.b == p.Color.r && p.Color.a == 1,
                "sample " + i
            );
        }
        Check((float)Calls("curve.evaluate")[0][1] == 0 && (float)Calls("curve.evaluate")[255][1] == 2, "sampling endpoints");
        Check((bool)Calls("texture2d.apply").Single()[1] && !(bool)Calls("texture2d.apply").Single()[2], "Apply flags");
        Check(
            (float)Calls("command.float").Single()[2] == .5f && (int)Calls("command.blit.texture.pass").Single()[4] == 4,
            "scale and pass"
        );
        Check(
            (RenderTextureSubElement)RenderUtilsBoundary.Calls.Single(x => x.Operation == "command.globaltexture.element").Arguments[3]
                == RenderTextureSubElement.Default,
            "exact global texture overload"
        );
        var empty = new PhotographicTonemapper(Profile(Mode.UserCurve));
        Set(empty, "_remapCurve", new AnimationCurve());
        Reset();
        Check(Invoke<float>(empty, "UpdateCurve") == .5f, "fallback horizon");
        var replacement = Field<AnimationCurve>(empty, "_remapCurve");
        Check(
            replacement.StoredKeys.Length == 2
                && replacement.StoredKeys[0].time == 0
                && replacement.StoredKeys[0].value == 0
                && replacement.StoredKeys[1].time == 2
                && replacement.StoredKeys[1].value == 1,
            "fallback keys"
        );
        Set(empty, "_remapCurve", new AnimationCurve(new Keyframe(0, 7)));
        Reset();
        Check(float.IsPositiveInfinity(Invoke<float>(empty, "UpdateCurve")), "unclamped zero horizon");
        Set(empty, "_remapCurve", null);
        Reset();
        Throws<NullReferenceException>(() => Invoke<float>(empty, "UpdateCurve"), "null curve no fallback");
        var fail = new PhotographicTonemapper(Profile(Mode.UserCurve));
        Reset();
        int attempts = 0;
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "texture2d.pixel" && ++attempts == 4)
                throw new Failure();
        };
        Throws<Failure>(() => fail.Render(c), "pixel upload failure");
        Check(
            Field<Texture2D>(fail, "_curveTex").Pixels.Count == 3
                && Calls("texture2d.apply").Length == 0
                && Calls("command.float").Length == 0,
            "partial upload without globals"
        );
        var beforeContext = new PhotographicTonemapper(Profile(Mode.UserCurve));
        Reset();
        Throws<NullReferenceException>(() => beforeContext.Render(null), "upload precedes null context");
        Check(
            Field<Texture2D>(beforeContext, "_curveTex").Pixels.Count == 256 && Calls("texture2d.apply").Length == 1,
            "complete upload before context failure"
        );
    }

    private static void AdaptiveGraphs()
    {
        foreach (bool auto in new[] { false, true })
        foreach (bool rg in new[] { false, true })
        foreach (int size in new[] { 16, 32, 128 })
        {
            var e = new PhotographicTonemapper(Profile(auto ? Mode.AdaptiveReinhardAutoWhite : Mode.AdaptiveReinhard, size));
            var c = Context();
            e.AdaptionSpeed = float.NaN;
            e.MiddleGrey = -1;
            e.Exposure = -7;
            Reset();
            IntegrationBoundary.SupportRGHalf = rg;
            Check(e.Render(c) == RenderResult.Execute, "adaptive execute");
            var history = Field<RenderTexture>(e, "_adaptationRt");
            int count =
                size == 16 ? 4
                : size == 32 ? 5
                : 7;
            Check(
                history.width == 1
                    && history.height == 1
                    && history.Depth == 0
                    && history.Format == (rg ? RenderTextureFormat.RGHalf : RenderTextureFormat.DefaultHDR)
                    && history.Allocated,
                "history creation format"
            );
            Check(history.name == "Tonemapping Adaptation RT" && history.filterMode == FilterMode.Bilinear, "history properties");
            var allocations = Calls("command.allocate");
            Check(allocations.Length == count + 1, "allocation count");
            for (int i = 0; i < allocations.Length; i++)
            {
                var a = allocations[i];
                int side = size >> i;
                Check(
                    (int)a[2] == side
                        && (int)a[3] == side
                        && (int)a[4] == 0
                        && (FilterMode)a[5] == FilterMode.Bilinear
                        && (RenderTextureFormat)a[6] == history.Format
                        && (RenderTextureReadWrite)a[7] == RenderTextureReadWrite.Default
                        && (int)a[8] == 1
                        && !(bool)a[9],
                    "exact allocation " + i
                );
            }
            int full = (int)allocations[0][1];
            var targets = Field<int[]>(e, "_downsampleTargets");
            Check(
                targets.SequenceEqual(allocations.Skip(1).Select(a => (int)a[1])) && targets.Distinct().Count() == count,
                "actual target pool identifiers"
            );
            var copy = Calls("command.blit.texture").Single();
            Check(ReferenceEquals(copy[1], c.Source) && ((RenderTargetIdentifier)copy[2]).Id == full, "source copy");
            var passes = Calls("command.blit.identifiers.pass");
            Check(
                ((RenderTargetIdentifier)passes[0][1]).Id == full
                    && ((RenderTargetIdentifier)passes[0][2]).Id == targets[0]
                    && (int)passes[0][4] == 1,
                "initial downsample pass"
            );
            Check(
                passes.Length == (auto ? count + 1 : 2) && Calls("command.blit.identifiers").Length == (auto ? 0 : count - 1),
                "downsample overload inventory"
            );
            for (int i = 0; i < count - 1; i++)
            {
                var a = auto ? passes[i + 1] : Calls("command.blit.identifiers")[i];
                Check(
                    ((RenderTargetIdentifier)a[1]).Id == targets[i]
                        && ((RenderTargetIdentifier)a[2]).Id == targets[i + 1]
                        && (!auto || (int)a[4] == 9),
                    "downsample link " + i
                );
            }
            var adapt = passes.Last();
            Check(
                ((RenderTargetIdentifier)adapt[1]).Id == targets.Last()
                    && ReferenceEquals(((RenderTargetIdentifier)adapt[2]).Texture, history)
                    && (int)adapt[4] == 3,
                "new adaptation pass"
            );
            Check(e.AdaptionSpeed == .001f && e.MiddleGrey == .001f && e.Exposure == -7, "adaptive-only clamps");
            var v = (Vector4)Calls("command.vector").Single()[2];
            Check(v.x == .001f && v.y == .001f && v.z == .001f && v.w == 9, "HDR vector");
            var final = Calls("command.blit.texture.pass").Single();
            Check(
                (int)final[4] == (auto ? 10 : 0)
                    && ReferenceEquals(final[1], c.Source)
                    && ReferenceEquals(((RenderTargetIdentifier)final[2]).Texture, c.Destination),
                "final source graph"
            );
            Check(Calls("command.release").Select(a => (int)a[1]).SequenceEqual(targets.Append(full)), "target release order");
            Check(
                IntegrationBoundary.Calls.FindIndex(x => x.Operation == "command.blit.texture.pass")
                    < IntegrationBoundary.Calls.FindIndex(x => x.Operation == "command.release"),
                "release after final draw"
            );
            Reset();
            IntegrationBoundary.SupportRGHalf = !rg;
            e.Render(c);
            Check(
                ReferenceEquals(history, Field<RenderTexture>(e, "_adaptationRt"))
                    && (int)Calls("command.blit.identifiers.pass").Last()[4] == 2,
                "history reuse despite format support change"
            );
            Check(Field<int[]>(e, "_downsampleTargets") == targets, "retain same-sized array");
            e.AdaptiveTextureSize = (AdaptiveTexSize)64;
            Reset();
            e.Render(c);
            Check(
                Field<int[]>(e, "_downsampleTargets").Length == 6
                    && !ReferenceEquals(targets, Field<int[]>(e, "_downsampleTargets"))
                    && ReferenceEquals(history, Field<RenderTexture>(e, "_adaptationRt")),
                "resize only target array"
            );
        }
    }

    private static void FailuresAndDispose()
    {
        var e = new PhotographicTonemapper(Profile(Mode.AdaptiveReinhard));
        Reset();
        Throws<NullReferenceException>(() => e.Render(null), "null adaptive context");
        Check(IntegrationBoundary.Calls.Count == 0 && Field<RenderTexture>(e, "_adaptationRt") is null, "context before format/allocation");
        Reset();
        Boundary.Callback = op =>
        {
            if (op == "texture.create")
                throw new Failure();
        };
        Throws<Failure>(() => Invoke<bool>(e, "EnsureAdaptationRenderTexture", RenderTextureFormat.RGHalf), "failed history Create");
        var h = Field<RenderTexture>(e, "_adaptationRt");
        Check(h is not null && !h.Allocated, "history published before Create");
        Reset();
        Check(
            !Invoke<bool>(e, "EnsureAdaptationRenderTexture", RenderTextureFormat.DefaultHDR) && Boundary.Calls.Count == 0,
            "live uncreated history reused"
        );
        h.Destroyed = true;
        Check(Invoke<bool>(e, "EnsureAdaptationRenderTexture", RenderTextureFormat.DefaultHDR), "dead history replaced");
        Check(
            !ReferenceEquals(h, Field<RenderTexture>(e, "_adaptationRt")) && !Boundary.Calls.Any(x => x.StartsWith("destroy:")),
            "dead history no extra destruction"
        );
        e = new PhotographicTonemapper(Profile(Mode.AdaptiveReinhard, 1));
        var c = Context();
        Reset();
        Throws<IndexOutOfRangeException>(() => e.Render(c), "size-one zero-count failure");
        Check(
            Calls("command.allocate").Length == 1
                && Calls("command.blit.texture").Length == 1
                && Calls("command.release").Length == 0
                && Field<int[]>(e, "_downsampleTargets").Length == 0,
            "partial size-one commands"
        );
        foreach (int size in new[] { -1, int.MinValue, 0 })
        {
            e = new PhotographicTonemapper(Profile(Mode.AdaptiveReinhard, size));
            var retained = Field<int[]>(e, "_downsampleTargets");
            Reset();
            Throws<OverflowException>(() => e.Render(c), "CVTT invalid logarithm sentinel " + size);
            Check(
                ReferenceEquals(retained, Field<int[]>(e, "_downsampleTargets"))
                    && Calls("command.allocate").Length == 1
                    && Calls("command.blit.texture").Length == 1
                    && Calls("command.release").Length == 0,
                "failed negative array retains field and partial commands " + size
            );
        }
        e = new PhotographicTonemapper(Profile(Mode.AdaptiveReinhard));
        Set(e, "_downsampleTargets", null);
        Reset();
        Throws<NullReferenceException>(() => e.Render(c), "null target array after copy");
        Check(
            Calls("command.allocate").Length == 1 && Calls("command.blit.texture").Length == 1 && Calls("command.release").Length == 0,
            "partial null-array commands"
        );
        foreach (
            string failure in new[] { "command.allocate", "command.blit.identifiers.pass", "command.blit.texture.pass", "command.release" }
        )
        {
            e = new PhotographicTonemapper(Profile(Mode.AdaptiveReinhard));
            Reset();
            IntegrationBoundary.Visiting = (op, _) =>
            {
                if (op == failure)
                    throw new Failure();
            };
            Throws<Failure>(() => e.Render(c), "boundary failure " + failure);
            Check(
                Calls("command.release").Length == 0 && Field<RenderTexture>(e, "_adaptationRt") is not null,
                "no invented finally/history clear " + failure
            );
        }
        e = new PhotographicTonemapper(Profile(Mode.UserCurve));
        Field<Material>(e, "_material").Label = "photo-material";
        Field<Texture2D>(e, "_curveTex").Label = "photo-curve";
        Invoke<bool>(e, "EnsureAdaptationRenderTexture", RenderTextureFormat.RGHalf);
        Field<RenderTexture>(e, "_adaptationRt").Label = "photo-history";
        Reset();
        e.Dispose();
        Check(
            Boundary
                .Calls.Where(x => x.StartsWith("destroy:"))
                .SequenceEqual(new[] { "destroy:photo-material:0", "destroy:photo-curve:0", "destroy:photo-history:0" }),
            "actual utility destruction order"
        );
        Check(
            Field<RenderTexture>(e, "_adaptationRt") is null && !Boundary.Calls.Contains("texture.release"),
            "history clear after destruction without Release"
        );
        e = new PhotographicTonemapper(Profile(Mode.UserCurve));
        Invoke<bool>(e, "EnsureAdaptationRenderTexture", RenderTextureFormat.RGHalf);
        h = Field<RenderTexture>(e, "_adaptationRt");
        Reset();
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:"))
                throw new Failure();
        };
        Throws<Failure>(() => e.Dispose(), "destruction failure");
        Check(
            ReferenceEquals(h, Field<RenderTexture>(e, "_adaptationRt")) && Boundary.Calls.Count(x => x.StartsWith("destroy:")) == 1,
            "failed first destruction preserves later objects/history"
        );
        Reset();
    }

    private static void Main()
    {
        ConstructorAndProfile();
        SimpleModes();
        CurveUpload();
        AdaptiveGraphs();
        FailuresAndDispose();
        Console.WriteLine("RENDERSTACK_TONE_MAPPING_OK checks=" + (checks + CurveChecks.Run() + SimpleToneChecks.Run()));
    }
}
