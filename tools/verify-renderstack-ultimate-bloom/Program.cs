using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.UltimateBloomStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static partial class Program
{
    private static int checks;

    private sealed class Failure : Exception { }

    private static readonly Type HandleType = typeof(UltimateBloom).GetNestedType("RTHandle", BindingFlags.NonPublic);

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException("ultimate bloom: " + label);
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
        throw new InvalidOperationException("missing " + typeof(T).Name + " " + label);
    }

    private static T Field<T>(object owner, string name) =>
        (T)owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(owner);

    private static void Set(object owner, string name, object value) =>
        owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(owner, value);

    private static object Call(UltimateBloom owner, string name, params object[] args)
    {
        var rows = typeof(UltimateBloom)
            .GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic)
            .Where(m => m.Name == name && m.GetParameters().Length == args.Length)
            .ToArray();
        if (rows.Length > 1)
            rows = rows.Where(m =>
                    m.GetParameters().Zip(args).All(p => p.Second is null || p.First.ParameterType.IsInstanceOfType(p.Second))
                )
                .ToArray();
        try
        {
            return rows.Single().Invoke(owner, args);
        }
        catch (TargetInvocationException e)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static object Handle(int id, int width = 80, int height = 40) =>
        Activator.CreateInstance(HandleType, new object[] { id, width, height, 0, RenderTextureFormat.ARGBHalf });

    private static Array Handles(params object[] values)
    {
        var r = Array.CreateInstance(HandleType, values.Length);
        for (int i = 0; i < values.Length; i++)
            r.SetValue(values[i], i);
        return r;
    }

    private static int Id(object handle) => Field<int>(handle, "Id");

    private static object[][] Calls(string op) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == op).Select(c => c.Arguments).ToArray();

    private static void Reset()
    {
        _ = Texture2D.Black;
        _ = Texture2D.White;
        Texture2D.Black.Destroyed = false;
        Texture2D.White.Destroyed = false;
        IntegrationBoundary.Visiting = null;
        IntegrationBoundary.Calls.Clear();
        Boundary.Reset();
        RenderUtilsBoundary.Calls.Clear();
        Application.Playing = true;
        Screen.Height = 1080;
    }

    private static UltimateBloomProfile Profile() =>
        new()
        {
            SamplingShader = new Shader(),
            BrightpassShader = new Shader(),
            CombineShader = new Shader(),
        };

    private static ImageEffectContext Context()
    {
        var c = new ImageEffectContext(new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        c.Prepare(new RenderTexture(80, 40, 0, RenderTextureFormat.ARGBHalf), new RenderTexture(80, 40, 0, RenderTextureFormat.ARGBHalf));
        return c;
    }

    private static UltimateBloom Effect(UltimateBloomProfile p = null)
    {
        var e = new UltimateBloom(null, p ?? Profile());
        Set(e, "_commandBuffer", new CommandBuffer());
        Set(e, "_mFormat", RenderTextureFormat.ARGBHalf);
        return e;
    }

    private static void ProfilesSettings()
    {
        Reset();
        bool before = false;
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "scriptable.ctor" && a[0] is UltimateBloomProfile p)
                before = p.m_BloomCurve is not null && p.m_BloomIntensities.Length == 8 && p.m_AnamorphicBloomUsages.All(x => x);
        };
        var profile = Profile();
        Check(before, "arrays before external base");
        Check(
            profile.IsEnabled
                && profile.m_SamplingMinHeight == 400
                && profile.m_ResSamplingPixelCount.Length == 6
                && profile.m_ResSamplingPixelCount.All(x => x == 0),
            "profile sampling defaults"
        );
        Check(
            profile.m_BloomIntensity == 1
                && profile.m_BloomThreshhold == .5f
                && profile.m_BloomThreshholdColor.Equals(Color.white)
                && profile.DirtIntensity == 1
                && profile.DirtLightIntensity == 0,
            "profile scalar defaults"
        );
        Check(
            profile.m_DownscaleCount == 5
                && profile.m_AnamorphicDownscaleCount == 3
                && profile.m_AnamorphicBlurPass == 2
                && profile.m_AnamorphicScale == 3,
            "profile counts"
        );
        Check(
            profile.m_AnamorphicSmallVerticalBlur
                && profile.m_TemporalStableDownsampling
                && !profile.m_DirectDownSample
                && !profile.m_DirectUpsample
                && !profile.m_UseAnamorphicFlare,
            "profile bool defaults"
        );
        Check(
            profile.m_BloomIntensities.All(x => x == 1)
                && profile.m_BloomColors.All(x => x.Equals(Color.white))
                && profile.m_BloomUsages.All(x => x),
            "all eight values"
        );
        Check(!ReferenceEquals(profile.m_BloomIntensities, profile.m_AnamorphicBloomIntensities), "distinct arrays");
        var fill = typeof(UltimateBloomProfile).GetMethod("CreateScaleValues", BindingFlags.Static | BindingFlags.NonPublic);
        object marker = new();
        var refs = (object[])fill.MakeGenericMethod(typeof(object)).Invoke(null, new[] { marker });
        Check(refs.Length == 8 && refs.All(x => ReferenceEquals(x, marker)), "generic reference fill");
        var floats = (float[])fill.MakeGenericMethod(typeof(float)).Invoke(null, new object[] { -0f });
        Check(floats.Length == 8 && floats.All(x => BitConverter.SingleToInt32Bits(x) == int.MinValue), "generic signedzero fill");
        var e = (UltimateBloom)profile.Create(null);
        Check(profile.EffectType == typeof(UltimateBloom) && e.IsEnabled, "generic factory");
        Check(
            ReferenceEquals(e.m_BloomUsages, profile.m_BloomUsages)
                && ReferenceEquals(e.m_BloomCurve, profile.m_BloomCurve)
                && ReferenceEquals(e.m_ResSamplingPixelCount, profile.m_ResSamplingPixelCount),
            "constructor reference aliases"
        );
        e.IsEnabled = false;
        Check(!e.VolumeValue.Baseline.Enabled && !e.IsEnabled, "actual VolumeValue baseline/current");
        Throws<NullReferenceException>(() => new UltimateBloom(null, null), "null profile");
        Reset();
        foreach (float v in new[] { float.NegativeInfinity, -1f, -0f, 0f, 1f, float.PositiveInfinity, float.NaN })
        {
            var s = new UltimateBloomSettings
            {
                Enabled = true,
                Intensity = v,
                Threshold = v,
                Tint = new Color(v, v, v, -9),
                AnamorphicEnabled = true,
                AnamorphicIntensity = v,
                Direction = (AnamorphicDirection)7,
                Stretch = v,
                DirtIntensity = v,
                DirtLightIntensity = v,
            };
            UltimateBloomSettings.Normalize(ref s);
            float keep =
                v > 0 ? v
                : v == 0 ? v
                : float.IsNaN(v) ? v
                : 0;
            Check(
                s.Intensity.Equals(keep)
                    && s.Threshold.Equals(keep)
                    && s.Tint.r.Equals(keep)
                    && s.Tint.g.Equals(keep)
                    && s.Tint.b.Equals(keep),
                "value-last Max NaN"
            );
            Check(
                s.AnamorphicIntensity.Equals(keep)
                    && s.Stretch.Equals(keep)
                    && s.Tint.a == 1
                    && s.Enabled
                    && s.AnamorphicEnabled
                    && (int)s.Direction == 7,
                "alpha/enum/bools"
            );
            Check(s.DirtIntensity.Equals(v > 0 ? v : 0f) && s.DirtLightIntensity.Equals(v > 0 ? v : 0f), "dirt reversed Max");
            Check(s.Equals(s), "reflexive including NaN");
            var other = s;
            other.Direction = (AnamorphicDirection)8;
            Check(!s.Equals(other), "enum differs");
        }
    }

    private static void PoolMaterials()
    {
        var e = Effect();
        Reset();
        var first = Call(e, "GetTemporaryRT", 0, -8, 7, RenderTextureFormat.ARGBHalf);
        var a = Calls("command.allocate").Single();
        Check(Field<int>(first, "Width") == 1 && Field<int>(first, "Height") == 1 && Field<int>(first, "Depth") == 7, "clamp dimensions");
        Check((int)a[4] == 7 && (FilterMode)a[5] == FilterMode.Bilinear && (int)a[8] == 1 && !(bool)a[9], "full allocation shape");
        Check(Id(first) == IntegrationBoundary.Id("_UltimateBloom_Temporary0") && Field<int>(e, "_temporaryRtIndex") == 1, "id and cursor");
        Set(e, "_temporaryRtIndex", 0);
        Reset();
        Check(ReferenceEquals(first, Call(e, "GetTemporaryRT", 1, 1, 7, RenderTextureFormat.ARGBHalf)), "same shape reuse");
        Set(e, "_temporaryRtIndex", 0);
        Reset();
        var changed = Call(e, "GetTemporaryRT", 8, 4, 0, RenderTextureFormat.DefaultHDR);
        Check(
            !ReferenceEquals(first, changed) && Id(first) == Id(changed) && Field<IList>(e, "_temporaryRts").Count == 1,
            "replace preserving id"
        );
        var next = Call(e, "GetTemporaryRT", 9, 5, 0, RenderTextureFormat.ARGBHalf);
        Reset();
        Call(e, "ReleaseTemporaryRTs");
        Check(Calls("command.release").Select(x => (int)x[1]).SequenceEqual(new[] { Id(next), Id(changed) }), "reverse release");
        Check(Field<int>(e, "_temporaryRtIndex") == 2 && Field<IList>(e, "_temporaryRts").Count == 2, "release retains cache/cursor");
        Reset();
        e = Effect();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "command.allocate")
                throw new Failure();
        };
        Throws<Failure>(() => Call(e, "GetTemporaryRT", 80, 40, 0, RenderTextureFormat.ARGBHalf), "allocation failure");
        Check(
            Field<int>(e, "_temporaryRtIndex") == 1 && Field<IList>(e, "_temporaryRts").Count == 1,
            "cache/cursor precede command failure"
        );
        Reset();
        e = Effect();
        Call(e, "CreateMaterials");
        Check(
            Calls("material.ctor").Length == 3 && Calls("object.hideflags").All(x => (HideFlags)x[1] == HideFlags.HideAndDontSave),
            "material order/hideflags"
        );
        var retained = e.m_BloomIntensities;
        retained[0] = 7;
        e.m_BloomColors = new Color[7];
        e.m_AnamorphicBloomUsages = null;
        Reset();
        Call(e, "CreateMaterials");
        Check(
            ReferenceEquals(retained, e.m_BloomIntensities)
                && retained[0] == 7
                && e.m_BloomColors.Length == 8
                && e.m_BloomColors.All(x => x.Equals(Color.white))
                && e.m_AnamorphicBloomUsages.All(x => x),
            "repair short arrays retain valid"
        );
        Check(Calls("material.ctor").Length == 0, "retain live materials");
        e.m_DownscaleCount = -1;
        Reset();
        Call(e, "CreateMaterials");
        Check(Field<Array>(e, "_mUpSamples").Length == 5, "counts alone do not rebuild");
        Call(e, "CleanResources");
        Reset();
        Throws<OverflowException>(() => Call(e, "CreateMaterials"), "negative upsample size");
        Check(
            Field<Array>(e, "_mDownSamples").Length == 0 && Field<Material>(e, "_mSamplingMaterial") is null,
            "earlier array published before failure"
        );
        Reset();
        e = Effect();
        int count = 0;
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.ctor" && ++count == 2)
                throw new Failure();
        };
        Throws<Failure>(() => Call(e, "CreateMaterials"), "second material failure");
        Check(
            Field<Material>(e, "_mSamplingMaterial") is not null
                && Field<Material>(e, "_mBrightpassMaterial") is null
                && Field<Material>(e, "_mCombineMaterial") is null,
            "partial material publication"
        );
        Reset();
        Call(e, "CreateMaterials");
        Check(Calls("material.ctor").Length == 2, "retry remaining only");
    }

    private static void SamplingPasses()
    {
        var e = Effect();
        foreach (int down in new[] { -2, 0, 3, 8 })
        foreach (int anam in new[] { -1, 0, 7 })
        foreach (bool on in new[] { false, true })
        {
            e.m_DownscaleCount = down;
            e.m_AnamorphicDownscaleCount = anam;
            var s = e.VolumeValue.Baseline;
            s.AnamorphicEnabled = on;
            e.VolumeValue.Baseline = s;
            Check((int)Call(e, "GetNeededDownsamples") == Math.Max(0, Math.Max(down, on ? anam : 0)), "needed maximum");
        }
        int[] pass = { 4, 3, 8, 9, 10, 2, 6, 7 };
        for (int i = -1; i <= 8; i++)
            Check((int)Call(e, "GetPassFromSamples", (BlurSampleCount)i) == (i >= 0 && i < 8 ? pass[i] : 2), "gaussian pass " + i);
        int[] quality = { 0, 2, 1, 3, 4, 5 };
        e.m_SamplingMode = SamplingMode.Fixed;
        for (int i = -1; i <= 6; i++)
        {
            e.m_UpsamplingQuality = (BloomSamplingQuality)i;
            Check((int)(BlurSampleCount)Call(e, "GetUpsamplingSize") == (i >= 0 && i < 5 ? quality[i] : 5), "fixed quality " + i);
        }
        e.m_SamplingMode = SamplingMode.HeightRelative;
        e.m_ResSamplingPixelCount = new[] { 100f, 300f, 500f, 700f, 900f, 1100f };
        for (int i = 0; i < 6; i++)
        {
            Screen.Height = 100 + 200 * i;
            Check((int)(BlurSampleCount)Call(e, "GetUpsamplingSize") == quality[i], "closest height " + i);
        }
        Screen.Height = 200;
        Check((BlurSampleCount)Call(e, "GetUpsamplingSize") == BlurSampleCount.Nine, "first tie");
        e.m_ResSamplingPixelCount = new[] { float.NaN, float.PositiveInfinity };
        Check((BlurSampleCount)Call(e, "GetUpsamplingSize") == BlurSampleCount.Nine, "nonfinite fallback");
        e.m_ResSamplingPixelCount = Array.Empty<float>();
        Check((BlurSampleCount)Call(e, "GetUpsamplingSize") == BlurSampleCount.Nine, "empty fallback");
        e.m_ResSamplingPixelCount = null;
        Reset();
        Throws<NullReferenceException>(() => Call(e, "GetUpsamplingSize"), "null heights");
        Check(Calls("screen.height").Length == 1, "screen read first");
        e.m_SamplingMinHeight = 90;
        e.m_ResSamplingPixelCount = new float[4];
        Call(e, "ComputeResolutionRelativeData");
        Check(e.m_ResSamplingPixelCount.SequenceEqual(new[] { 90f, 130f, 170f, 210f }), "9 13 17 21 relative sequence");
        Set(e, "_mDownSamples", Handles(Handle(1), Handle(2), Handle(3)));
        e.m_BloomUsages = new[] { true, false, false };
        e.m_AnamorphicBloomUsages = new[] { false, true, false };
        var st = e.VolumeValue.Baseline;
        st.AnamorphicEnabled = true;
        e.VolumeValue.Baseline = st;
        Call(e, "ComputeBufferOptimization");
        Check(Field<bool[]>(e, "_mBufferUsage").SequenceEqual(new[] { true, true, false }), "usage union");
        st.AnamorphicEnabled = false;
        e.VolumeValue.Baseline = st;
        Call(e, "ComputeBufferOptimization");
        Check(Field<bool[]>(e, "_mBufferUsage").SequenceEqual(new[] { true, false, false }), "usage clears before recompute");
    }

    private static void PrimitiveGraphs()
    {
        var e = Effect();
        Call(e, "CreateMaterials");
        object source = Handle(800),
            destination = Handle(900, 20, 10);
        var tint = new Color(.25f, .5f, .75f, .125f);
        for (int i = -1; i <= 5; i++)
        {
            Reset();
            Call(e, "RenderSimple", source, destination, .125f, .25f, (SimpleSampleCount)i);
            Check(Calls("command.vector").Length == 1, "offset first even invalid");
            var d = Calls("command.blit.identifiers.pass");
            int[] map = { 0, 1, 5, 11, 12 };
            Check(i >= 0 && i < 5 ? d.Length == 1 && (int)d[0][4] == map[i] : d.Length == 0, "simple pass " + i);
        }
        Reset();
        Call(e, "RenderSimple", null, null, 0f, 0f, (SimpleSampleCount)99);
        Check(Calls("command.vector").Length == 1, "invalid avoids handles");
        Reset();
        Call(e, "GaussianBlur1", source, destination, .125f, .25f, null, BlurSampleCount.Thirteen, tint, 2f);
        Check(
            Calls("command.vector").Length == 2
                && Calls("command.float").Length == 1
                && (int)Calls("command.blit.identifiers.pass").Single()[4] == 8,
            "single blur graph"
        );
        var v = (Vector4)Calls("command.vector")[0][2];
        Check(v.x == .125f && v.y == .25f && v.z == 0 && v.w == 0, "single offsets");
        Reset();
        Call(e, "GaussianBlur2", source, destination, -0f, .25f, null, BlurSampleCount.Nine, tint, 2f);
        var draw = Calls("command.blit.identifiers.pass");
        Check(
            draw.Length == 2 && draw.All(x => ((RenderTargetIdentifier)x[1]).Id == 800) && ((RenderTargetIdentifier)draw[1][2]).Id == 900,
            "two-pass original source twice"
        );
        Check(Calls("command.allocate").Length == 1 && Calls("command.release").Length == 0, "deferred intermediate release");
        Check(BitConverter.SingleToInt32Bits(((Vector4)Calls("command.vector")[2][2]).x) == 0, "negates negativezero");
        Reset();
        Call(e, "GaussianBlurSeparate", source, destination, .125f, .25f, null, BlurSampleCount.Seventeen, tint, 2f);
        draw = Calls("command.blit.identifiers.pass");
        int temp = (int)Calls("command.allocate").Single()[1];
        Check(
            draw.Length == 2
                && ((RenderTargetIdentifier)draw[0][1]).Id == 800
                && ((RenderTargetIdentifier)draw[0][2]).Id == temp
                && ((RenderTargetIdentifier)draw[1][1]).Id == temp
                && ((RenderTargetIdentifier)draw[1][2]).Id == 900,
            "separate pingpong"
        );
        v = (Vector4)Calls("command.vector")[2][2];
        var white = (Vector4)Calls("command.vector")[3][2];
        Check(v.x == .125f && v.y == 0 && v.z == .05f && v.w == .1f && white.x == 1 && white.w == 1, "separate second offsets/white");
        Check(Calls("command.float").Select(x => (float)x[2]).SequenceEqual(new[] { 2f, 1f }), "separate reset intensity");
    }

    private static void RenderGraphs()
    {
        var c = Context();
        var e = new UltimateBloom(c, Profile());
        e.IsEnabled = false;
        Reset();
        Check(e.Render(c) == RenderResult.Execute, "enabled not filtered");
        var alloc = Calls("command.allocate");
        Check(alloc.Length == 16 && Calls("command.release").Length == 16, "default allocation count");
        Check(
            Calls("command.release").Select(x => (int)x[1]).SequenceEqual(alloc.Select(x => (int)x[1]).Reverse()),
            "whole reverse release"
        );
        Check(Field<int>(e, "_temporaryRtIndex") == 16, "retains cursor after release");
        Check(
            Calls("material.ctor").Length == 3
                && Calls("material.float").Count(x => (int)x[1] == IntegrationBoundary.Id("_CurveExposure")) == 1,
            "curve applied once"
        );
        Check(
            (float)Calls("material.float").Single(x => (int)x[1] == IntegrationBoundary.Id("_FlareIntensity"))[2] == .25f,
            "fixed flare gain"
        );
        var pool = Field<IList>(e, "_temporaryRts");
        var old = pool.Cast<object>().ToArray();
        Reset();
        e.Render(c);
        Check(Calls("material.ctor").Length == 0 && pool.Cast<object>().SequenceEqual(old), "next frame cache identities");
        e.m_DownscaleCount = 0;
        e.m_AnamorphicDownscaleCount = 0;
        Reset();
        e.Render(c);
        Check(
            Calls("command.allocate").Length == 1
                && Calls("command.blit.texture").Length == 2
                && Field<object>(e, "_mLastBloomUpsample") is null,
            "zero levels direct copy"
        );
        e = Effect();
        e.m_IntensityManagement = BloomIntensityManagement.Threshold;
        e.m_BloomCurve = null;
        e.m_DownscaleCount = 1;
        e.m_AnamorphicDownscaleCount = 0;
        Reset();
        e.Render(c);
        Check(
            Calls("material.texture").Length == 1
                && Calls("command.blit.texture.pass").Length == 1
                && Calls("material.float").All(x => (int)x[1] != IntegrationBoundary.Id("_CurveExposure")),
            "threshold accepts null curve"
        );
        e = Effect();
        e.m_BlendMode = BlendMode.SCREEN;
        e.m_ScreenMaxIntensity = 7;
        e.m_InvertImage = true;
        Reset();
        e.Render(c);
        Check(
            (float)Calls("material.float").Single(x => (int)x[1] == IntegrationBoundary.Id("_ScreenMaxIntensity"))[2] == 7
                && (int)Calls("command.blit.identifiers.pass").Last()[4] == 1,
            "screen/invert"
        );
        var current = e.VolumeValue.Baseline;
        current.Intensity = 2;
        e.VolumeValue.Baseline = current;
        Reset();
        bool changed = false;
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "command.allocate" && !changed)
            {
                changed = true;
                var s = e.VolumeValue.Baseline;
                s.Intensity = 99;
                e.VolumeValue.Baseline = s;
            }
        };
        e.Render(c);
        Check(
            (float)Calls("material.float").Single(x => (int)x[1] == IntegrationBoundary.Id("_Intensity"))[2] == 2,
            "settings snapshot across callback"
        );
        foreach (
            string fail in new[]
            {
                "material.ctor",
                "command.allocate",
                "command.blit.texture",
                "command.blit.identifiers.pass",
                "command.release",
            }
        )
        {
            Reset();
            e = Effect();
            IntegrationBoundary.Visiting = (op, _) =>
            {
                if (op == fail)
                    throw new Failure();
            };
            Throws<Failure>(() => e.Render(c), "failure " + fail);
            Check(Calls("command.release").Length == 0, "no cleanup after " + fail);
        }
        Reset();
        e = Effect();
        Set(e, "_temporaryRtIndex", 9);
        var previous = Field<CommandBuffer>(e, "_commandBuffer");
        Throws<NullReferenceException>(() => e.Render(null), "null context");
        Check(
            ReferenceEquals(previous, Field<CommandBuffer>(e, "_commandBuffer")) && Field<int>(e, "_temporaryRtIndex") == 9,
            "null context before fields"
        );
        c.Prepare(c.Source, null);
        Throws<NullReferenceException>(() => e.Render(c), "null destination");
        Check(
            ReferenceEquals(c.CommandBuffer, Field<CommandBuffer>(e, "_commandBuffer")) && Field<int>(e, "_temporaryRtIndex") == 0,
            "command/cursor before destination failure"
        );
    }

    private static void Main()
    {
        ProfilesSettings();
        PoolMaterials();
        SamplingPasses();
        PrimitiveGraphs();
        RenderGraphs();
        DownUpChecks();
        StripeChecks();
        DisposeChecks();
        Console.WriteLine("RENDERSTACK_ULTIMATE_BLOOM_OK checks=" + checks);
    }
}
