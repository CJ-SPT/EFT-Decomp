using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.DigitalGlitchStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label);
    }

    private static void Equal(float actual, float expected, string label) =>
        Check(
            float.IsNaN(expected)
                ? float.IsNaN(actual)
                : BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected),
            label + ": " + actual + " expected " + expected
        );

    private static object Field(object owner, string name) =>
        owner.GetType().GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).GetValue(owner);

    private static T Field<T>(object owner, string name) => (T)Field(owner, name);

    private static void Set(object owner, string name, object value) =>
        owner.GetType().GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).SetValue(owner, value);

    private static object Call(object owner, string name, params object[] args)
    {
        try
        {
            return owner
                .GetType()
                .GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(owner, args);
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
        throw new Exception("Expected " + typeof(T).Name + ": " + label);
    }

    private static DigitalGlitchProfile Profile()
    {
        DigitalGlitchProfile p = new();
        Set(p, "_shader", new Shader());
        return p;
    }

    private static ImageEffectContext Context() =>
        new()
        {
            CommandBuffer = new CommandBuffer(),
            Source = new RenderTexture(67, 39, 8, RenderTextureFormat.ARGB32),
            Destination = new RenderTexture(99, 81, 0, RenderTextureFormat.ARGB32),
        };

    private static void Clear()
    {
        GlitchBoundary.Reset();
        RenderUtilsBoundary.Calls.Clear();
    }

    private static object[] MaterialValue(int id, string op = "material.float") =>
        ColorBoundary.Calls.Last(c => c.Name == op && (int)c.Arguments[1] == id).Arguments;

    private static float Float(int id) => (float)MaterialValue(id)[2];

    private static List<RenderTexture> Released() =>
        GlitchBoundary.Calls.Where(c => c.Name == "temp.release").Select(c => (RenderTexture)c.Arguments[0]).ToList();

    private static void OnlyBlur(DigitalGlitchProfile p)
    {
        Set(p, "_blurDuration", 10f);
        Set(p, "_blurFadeInTime", 0f);
        Set(p, "_pixelationIntensity", 0f);
        Set(p, "_overlayIntensity", 0f);
    }

    private static void InitializersAndPlayback()
    {
        DigitalGlitchProfile p = Profile();
        Check(p.IsEnabled && !p.AutoDisableOnComplete, "profile enables and does not auto-disable");
        foreach (
            (string name, float expected) in new[]
            {
                ("BlurIntensity", 1f),
                ("BlurDuration", .6f),
                ("BlurFadeInTime", .2f),
                ("BlurSpeed", 1f),
                ("BlurStrength", 22f),
                ("PixelationIntensity", 1f),
                ("PixelationDuration", .25f),
                ("PixelationFadeInTime", .1f),
                ("PixelationSpeed", 1f),
                ("PixelationStrength", 64f),
                ("OverlayIntensity", 1f),
                ("OverlayDuration", 2f),
                ("OverlayFadeInTime", .2f),
                ("OverlaySpeed", 1f),
                ("OverlayStrength", 1f),
                ("OverlayAlpha", 1f),
                ("OverlayAtlasFrameRate", 12f),
                ("OverlayAtlasContrast", .75f),
            }
        )
            Equal((float)p.GetType().GetProperty(name).GetValue(p), expected, name);
        Check(
            p.BlurQuality == 4 && p.OverlayAtlasSeed == 12345 && p.OverlayAtlasRandomize && p.OverlayAtlas == null,
            "quality and atlas defaults"
        );
        Equal(p.OverlayBackgroundColor.r, 0f, "background red");
        Equal(p.OverlayBackgroundColor.a, .95f, "background alpha");
        DigitalGlitch g = new(p);
        Material material = Field<Material>(g, "_material");
        Check(
            g.IsEnabled && ReferenceEquals(Field(g, "_profile"), p) && ReferenceEquals(material.Shader, p.Shader),
            "constructor publication"
        );
        Check(Field<int>(g, "_appliedBlurQuality") == -1 && !Field<bool>(g, "_isPlaying"), "initial playback/quality");
        DigitalGlitch made = (DigitalGlitch)Call(p, "CreateInternal", new object[] { null });
        Check(ReferenceEquals(Field(made, "_profile"), p), "factory ignores context");
        Throws<NullReferenceException>(() => new DigitalGlitch(null), "null profile");
        List<string> calls = new();
        Action a = () => calls.Add("a"),
            b = () => calls.Add("b");
        g.Started += a;
        g.Started += b;
        g.Started += a;
        g.Started -= a;
        Clear();
        GlitchBoundary.Clock = 4f;
        g.Play();
        Check(calls.SequenceEqual(new[] { "a", "b" }), "last-occurrence delegate removal");
        Check(g.IsEnabled && Field<bool>(g, "_isPlaying") && !Field<bool>(g, "_completionSent"), "Play flags");
        Equal(Field<float>(g, "_startTime"), 4f, "Play clock");
        calls.Clear();
        g.Stopped += a;
        g.Stopped += b;
        g.Stop(false);
        Check(calls.Count == 0 && !g.IsEnabled, "silent Stop");
        g.Play();
        calls.Clear();
        g.Stop();
        Check(calls.SequenceEqual(new[] { "a", "b" }), "omitted Stop invokes event");
        Check(!Field<bool>(g, "_isPlaying") && !Field<bool>(g, "_completionSent"), "Stop flags");
        g.IsEnabled = true;
        int completed = 0;
        g.Completed += () => completed++;
        Call(g, "CompletePlayback");
        Call(g, "CompletePlayback");
        Check(completed == 1 && g.IsEnabled && Field<bool>(g, "_completionSent"), "completion leaves enabled and fires once");
        g.Stop(false);
        Call(g, "CompletePlayback");
        Check(completed == 2, "Stop resets completion guard");
        Clear();
        g.IsEnabled = false;
        Set(g, "_startTime", 91f);
        Set(g, "_completionSent", true);
        GlitchBoundary.Callback = (name, args) =>
        {
            if (name == "clock")
                throw new InvalidOperationException();
        };
        Throws<InvalidOperationException>(() => g.Play(), "clock failure");
        Check(Field<bool>(g, "_isPlaying") && !Field<bool>(g, "_completionSent") && !g.IsEnabled, "clock fails after flags before enabled");
        Equal(Field<float>(g, "_startTime"), 91f, "clock failure retains start");
        Clear();
        DigitalGlitch failure = new(Profile());
        failure.Completed += () => throw new ApplicationException();
        Throws<ApplicationException>(() => Call(failure, "CompletePlayback"), "completion callback throws");
        Check(Field<bool>(failure, "_completionSent"), "completion committed before callback");
        Call(failure, "CompletePlayback");
        DigitalGlitch reenter = new(Profile());
        int count = 0;
        Action late = () => count += 100;
        reenter.Started += () =>
        {
            count++;
            reenter.Started += late;
            reenter.Stop(false);
        };
        reenter.Started += () => count += 10;
        reenter.Play();
        Check(count == 11 && !reenter.IsEnabled, "multicast snapshot and Stop reentry");
        DigitalGlitch concurrent = new(Profile());
        Action hit = () => System.Threading.Interlocked.Increment(ref count);
        count = 0;
        Parallel.For(0, 64, _ => concurrent.Started += hit);
        concurrent.Play();
        Check(count == 64, "CAS concurrent subscribe");
        Parallel.For(0, 64, _ => concurrent.Started -= hit);
        concurrent.Play();
        Check(count == 64, "CAS concurrent unsubscribe");
        Clear();
        g.Dispose();
        Check(material.Destroyed && ReferenceEquals(Field(g, "_material"), material), "Dispose leaves material handle");
        calls.Clear();
        g.Play();
        Check(calls.Count == 2, "Dispose retains events");
        ParameterInfo parameter = typeof(DigitalGlitch).GetMethod("Stop").GetParameters()[0];
        Check(parameter.IsOptional && parameter.HasDefaultValue && Equals(parameter.DefaultValue, true), "Stop true metadata default");
        Check((typeof(DigitalGlitchIds).Attributes & TypeAttributes.BeforeFieldInit) != 0, "ID type BeforeFieldInit");
        foreach (FieldInfo f in typeof(DigitalGlitchIds).GetFields().Where(f => f.IsStatic && f.IsInitOnly))
            Check((int)f.GetValue(null) == ColorBoundary.Id("_" + f.Name[..^2]), "shader ID " + f.Name);
        Check(new DigitalGlitchUtils() != null && new DigitalGlitchIds() != null, "empty constructors");
    }

    private static void Utilities()
    {
        foreach (
            (int q, string keyword) in new[]
            {
                (int.MinValue, "_BLUR_Q2"),
                (0, "_BLUR_Q2"),
                (1, "_BLUR_Q1"),
                (2, "_BLUR_Q2"),
                (3, "_BLUR_Q3"),
                (4, "_BLUR_Q4"),
                (5, "_BLUR_Q2"),
                (int.MaxValue, "_BLUR_Q2"),
            }
        )
            Check(DigitalGlitchUtils.GetBlurQualityKeyword(q) == keyword, "quality " + q);
        foreach (int v in new[] { int.MinValue, -37, -17, -16, -1, 0, 1, 16, 17, int.MaxValue })
        foreach (int m in new[] { -19, -4, 1, 4, 16, 19 })
        {
            long r = (long)v % m;
            int expected = unchecked((int)(r < 0 ? r + m : r));
            Check(DigitalGlitchUtils.PositiveModulo(v, m) == expected, "modulo " + v + "/" + m);
        }
        Throws<DivideByZeroException>(() => DigitalGlitchUtils.PositiveModulo(3, 0), "zero modulus");
        Throws<OverflowException>(() => DigitalGlitchUtils.PositiveModulo(int.MinValue, -1), "native IDIV overflow");
        foreach (int frame in new[] { int.MinValue, -65537, -16, -1, 0, 1, 16, 65537, int.MaxValue })
        foreach (int seed in new[] { int.MinValue, -1, 0, 12345, int.MaxValue })
        {
            ulong x = (uint)frame,
                h = (x ^ (((uint)seed + (x << 6) + (x >> 2) + 0x9E3779B9UL) & uint.MaxValue)) & uint.MaxValue;
            h = ((h ^ (h >> 16)) * 0x7FEB352DUL) & uint.MaxValue;
            h = ((h ^ (h >> 15)) * 0x846CA68BUL) & uint.MaxValue;
            Check(
                DigitalGlitchUtils.HashToAtlasCell(frame, seed) == (int)((h ^ (h >> 16)) & 15),
                "uint hash overflow " + frame + "/" + seed
            );
        }
        Equal(DigitalGlitchUtils.Smooth01(-0f), 0f, "smooth -0");
        Equal(DigitalGlitchUtils.Smooth01(float.NaN), float.NaN, "smooth NaN");
        Equal(DigitalGlitchUtils.Smooth01(float.PositiveInfinity), 1f, "smooth +inf");
        Equal(DigitalGlitchUtils.Smooth01(float.NegativeInfinity), 0f, "smooth -inf");
        for (int i = -16; i <= 272; i++)
        {
            double t = Math.Clamp(i / 256d, 0d, 1d);
            Check(Math.Abs(DigitalGlitchUtils.Smooth01(i / 256f) - t * t * (3d - 2d * t)) < .000001, "smooth cubic " + i);
        }
        Equal(DigitalGlitchUtils.EvaluateStageProgress(0f, 0f, 1f, 0f, 1f), 0f, "zero age before zero fade");
        Equal(DigitalGlitchUtils.EvaluateStageProgress(.25f, 0f, 1f, .5f, 1f), .5f, "half fade");
        Equal(DigitalGlitchUtils.EvaluateStageProgress(1f, 0f, 1f, 8f, 1f), 1f, "end before fade");
        Equal(DigitalGlitchUtils.EvaluateStageProgress(1f, 0f, 1f, 1f, .0001f), 0f, "epsilon speed disabled");
        Equal(DigitalGlitchUtils.EvaluateStageProgress(1f, 0f, 1f, 1f, float.NaN), float.NaN, "NaN speed");
        Equal(DigitalGlitchUtils.EvaluateStageProgress(1f, 0f, 1f, float.NaN, 1f), 1f, "stage end precedes NaN fade");
        Equal(DigitalGlitchUtils.CalculateStageEndTime(-1f, -2f, 1f), .001f, "minimum duration and start");
        Equal(DigitalGlitchUtils.CalculateStageEndTime(2f, 4f, 2f), 4f, "speed-scaled end");
        Equal(DigitalGlitchUtils.CalculateStageEndTime(2f, 4f, 0f), float.PositiveInfinity, "stalled duration");
        Equal(DigitalGlitchUtils.CalculateStageEndTime(2f, 4f, float.NaN), float.NaN, "NaN duration");
    }

    private static void StagesAndAtlas()
    {
        DigitalGlitchProfile p = Profile();
        DigitalGlitch g = new(p);
        object[] active = { false, false, false };
        Call(g, "GetActiveStages", active);
        Check((bool)active[0] && (bool)active[1] && !(bool)active[2], "initial active stages");
        Texture2D atlas = new(4, 4, TextureFormat.ARGB32, false, true);
        Set(p, "_overlayAtlas", atlas);
        Call(g, "GetActiveStages", active);
        Check((bool)active[2], "live atlas stage");
        atlas.Destroyed = true;
        Call(g, "GetActiveStages", active);
        Check(!(bool)active[2], "dead atlas stage");
        atlas.Destroyed = false;
        Set(p, "_blurIntensity", float.NaN);
        Set(p, "_pixelationStrength", 1f);
        Call(g, "GetActiveStages", active);
        Check(!(bool)active[0] && !(bool)active[1] && (bool)active[2], "NaN blur/unit pixel inactive");
        Set(p, "_blurIntensity", 1f);
        Set(p, "_pixelationStrength", 64f);
        Set(p, "_blurStartTime", 1f);
        Set(p, "_blurDuration", 2f);
        Set(p, "_pixelationStartTime", -1f);
        Set(p, "_pixelationDuration", 2f);
        Set(p, "_pixelationFadeInTime", 1f);
        Set(p, "_overlayStartTime", -.5f);
        Equal(
            (float)Call(g, "CalculateSequentialPlaybackDuration", true, true, false),
            5f,
            "duration clamps negative delays before accumulating"
        );
        object[] progress = { 2.5f, true, true, false, 0f, 0f, 0f };
        Call(g, "EvaluateSequentialStageProgress", progress);
        Equal((float)progress[4], 1f, "blur completed");
        Equal((float)progress[5], .5f, "progress uses raw negative delay");
        Equal((float)progress[6], 0f, "inactive progress");
        Equal((float)Call(g, "CalculateOverlayAbsoluteStartTime", true, true), 5f, "atlas clamps delays");
        Clear();
        Set(p, "_overlayAtlasRandomize", false);
        Set(p, "_overlayAtlasFrameRate", 2f);
        Call(g, "ApplyOverlayAtlasSettings", p, 1.5f, false, false);
        Vector4 frame = (Vector4)MaterialValue(DigitalGlitchIds.OverlayAtlasFrameId, "material.vector")[2];
        Equal(frame.x, 3f, "atlas column");
        Equal(frame.y, 3f, "atlas inverted row");
        Equal(frame.z, .25f, "atlas scale x");
        Equal(frame.w, .25f, "atlas scale y");
        Clear();
        Set(p, "_overlayAtlasFrameRate", float.NaN);
        Set(p, "_overlayAtlasRandomize", true);
        Call(g, "ApplyOverlayAtlasSettings", p, 1f, false, false);
        frame = (Vector4)MaterialValue(DigitalGlitchIds.OverlayAtlasFrameId, "material.vector")[2];
        int hashed = DigitalGlitchUtils.HashToAtlasCell(int.MinValue, p.OverlayAtlasSeed);
        Equal(frame.x, hashed % 4, "NaN frame hashes CVTT minimum");
        Equal(frame.y, 3 - hashed / 4, "NaN atlas row");
        Clear();
        atlas.Destroyed = true;
        Call(g, "ApplyOverlayAtlasSettings", p, float.NaN, true, true);
        Equal(Float(DigitalGlitchIds.OverlayAtlasEnabledId), 0f, "dead atlas uniform");
        Check(ReferenceEquals(MaterialValue(DigitalGlitchIds.OverlayAtlasId, "material.texture")[2], atlas), "raw dead atlas uploaded");
        frame = (Vector4)MaterialValue(DigitalGlitchIds.OverlayAtlasFrameId, "material.vector")[2];
        Equal(frame.x, 0f, "dead atlas fixed column");
        Equal(frame.y, 3f, "dead atlas fixed row");
    }

    private static void RenderFailures()
    {
        DigitalGlitchProfile p = Profile();
        OnlyBlur(p);
        DigitalGlitch g = new(p);
        ImageEffectContext context = Context();
        Clear();
        g.IsEnabled = false;
        Check(g.Render(null) == RenderResult.Skip && GlitchBoundary.Calls.Count == 0, "disabled skips all reads");
        g.IsEnabled = true;
        Clear();
        GlitchBoundary.Clock = 1f;
        Check(g.Render(context) == RenderResult.Execute && !Field<bool>(g, "_isPlaying"), "render works without starting playback");
        Check(GlitchBoundary.Temporaries.Count == 2, "both temporaries");
        Check(GlitchBoundary.Temporaries.All(t => t.width == 16 && t.height == 9 && t.Depth == 0), "quarter dimensions truncate");
        Check(Released().SequenceEqual(GlitchBoundary.Temporaries), "normal release order");
        Check(
            ColorBoundary.Calls.Where(c => c.Name == "command.blit4").Select(c => (int)c.Arguments[4]).SequenceEqual(new[] { 0, 1, 2 }),
            "all three passes"
        );
        Equal(Float(DigitalGlitchIds.SkipBlurId), 0f, "blur flag");
        Check(
            ReferenceEquals(MaterialValue(DigitalGlitchIds.BlurTexId, "material.texture")[2], GlitchBoundary.Temporaries[1]),
            "second blur texture"
        );
        Clear();
        Set(p, "_blurIntensity", 0f);
        GlitchBoundary.Clock = 1f;
        g.Render(context);
        Check(
            GlitchBoundary.Temporaries.Count == 0 && ColorBoundary.Calls.Count(c => c.Name == "command.blit4") == 1,
            "no blur single composite"
        );
        Equal(Float(DigitalGlitchIds.SkipBlurId), 1f, "skip flag");
        Set(p, "_blurIntensity", 1f);
        foreach (
            string phase in new[]
            {
                "second allocation",
                "first filter",
                "second filter",
                "first wrap",
                "second wrap",
                "downsample",
                "kawase",
                "bind blur",
                "composite",
                "first release",
            }
        )
        {
            Clear();
            GlitchBoundary.Clock = 1f;
            int temp = 0,
                filter = 0,
                wrap = 0,
                blit = 0;
            GlitchBoundary.Callback = (name, args) =>
            {
                if (name == "temp.get" && ++temp == 2 && phase == "second allocation" || name == "temp.release" && phase == "first release")
                    throw new ApplicationException(phase);
            };
            Boundary.Callback = name =>
            {
                if (
                    name.StartsWith("filter:")
                    && ++filter
                        == (
                            phase == "first filter" ? 1
                            : phase == "second filter" ? 2
                            : -1
                        )
                )
                    throw new ApplicationException(phase);
                if (
                    name == "color:texture.wrap"
                    && ++wrap
                        == (
                            phase == "first wrap" ? 1
                            : phase == "second wrap" ? 2
                            : -1
                        )
                )
                    throw new ApplicationException(phase);
                if (
                    name == "color:command.blit4"
                    && ++blit
                        == (
                            phase == "downsample" ? 1
                            : phase == "kawase" ? 2
                            : phase == "composite" ? 3
                            : -1
                        )
                )
                    throw new ApplicationException(phase);
                if (name == "color:material.texture" && phase == "bind blur" && ColorBoundary.Calls.Any(c => c.Name == "command.blit4"))
                    throw new ApplicationException(phase);
            };
            Throws<ApplicationException>(() => g.Render(context), phase);
            Check(Released().Count == (phase is "second allocation" or "first release" ? 1 : 2), phase + " cleanup count");
            Check(ReferenceEquals(Released()[0], GlitchBoundary.Temporaries[0]), phase + " first cleanup");
        }
        Clear();
        GlitchBoundary.Clock = 1f;
        GlitchBoundary.Callback = (name, args) =>
        {
            if (name == "temp.release")
                GlitchBoundary.Temporaries[1].Destroyed = true;
        };
        g.Render(context);
        Check(Released().Count == 1, "release reentry destroys second before its liveness check");
        Clear();
        GlitchBoundary.Clock = 1f;
        Boundary.Callback = name =>
        {
            if (name == "color:material.float")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => g.Render(context), "uniform failure before try");
        Check(GlitchBoundary.Temporaries.Count == 0 && Released().Count == 0, "no pre-try cleanup");
        Clear();
        Set(p, "_autoDisableOnComplete", true);
        Set(p, "_blurDuration", .5f);
        GlitchBoundary.Clock = 1f;
        int complete = 0;
        g.Completed += () => complete++;
        Check(g.Render(null) == RenderResult.Skip && complete == 1 && g.IsEnabled, "completion skips context and retains enabled");
        g.Render(null);
        Check(complete == 1, "completion notified once");
        Set(p, "_autoDisableOnComplete", false);
        OnlyBlur(p);
        Set(p, "_pixelationIntensity", float.NaN);
        Set(p, "_pixelationStrength", 64f);
        Clear();
        GlitchBoundary.Clock = 1f;
        g.Render(context);
        Check(GlitchBoundary.Temporaries.Count == 2, "NaN pixel blend permits blur");
    }

    private static void PartialEffectsAndRereads()
    {
        DigitalGlitchProfile p = Profile();
        OnlyBlur(p);
        DigitalGlitch g = new(p);
        Clear();
        Call(g, "ApplyBlurQualityKeyword", -20);
        Check(Field<int>(g, "_appliedBlurQuality") == 1, "quality lower clamp commits");
        Check(RenderUtilsBoundary.Calls.Count(c => c.Operation == "material.disable") == 0, "initial invalid quality skips disable");
        Check(
            (string)RenderUtilsBoundary.Calls.Last(c => c.Operation == "material.enable").Arguments[1] == "_BLUR_Q1",
            "lower quality keyword"
        );
        Clear();
        Call(g, "ApplyBlurQualityKeyword", 1);
        Check(RenderUtilsBoundary.Calls.Count == 0, "same quality skips all keyword calls");
        Boundary.Callback = name =>
        {
            if (name == "utils.engine:material.enable")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => Call(g, "ApplyBlurQualityKeyword", 2), "failed enable keyword");
        Check(Field<int>(g, "_appliedBlurQuality") == 1, "quality cache not committed after failed enable");
        Check(
            (string)RenderUtilsBoundary.Calls.Single(c => c.Operation == "material.disable").Arguments[1] == "_BLUR_Q1",
            "old keyword disabled first"
        );
        Clear();
        Call(g, "ApplyBlurQualityKeyword", int.MaxValue);
        Check(Field<int>(g, "_appliedBlurQuality") == 4, "upper quality clamp");

        ImageEffectContext context = Context();
        Clear();
        GlitchBoundary.Clock = 1f;
        Boundary.Callback = name =>
        {
            if (name == "color:command.blit4" && ColorBoundary.Calls.Count(c => c.Name == "command.blit4") == 2)
                throw new ApplicationException("body");
        };
        GlitchBoundary.Callback = (name, args) =>
        {
            if (name == "temp.release")
                throw new InvalidOperationException("cleanup");
        };
        bool replaced = false;
        try
        {
            g.Render(context);
        }
        catch (Exception error)
        {
            replaced = true;
            Check(error is InvalidOperationException && error.Message == "cleanup", "cleanup failure replaces body failure");
        }
        Check(replaced, "combined body/cleanup failure escapes");
        Check(Released().Count == 1, "failed first cleanup skips second despite pending body exception");
        Clear();
        GlitchBoundary.Clock = 1f;
        GlitchBoundary.Callback = (name, args) =>
        {
            if (name == "temp.release" && Released().Count == 2)
                throw new InvalidOperationException();
        };
        Throws<InvalidOperationException>(() => g.Render(context), "second release failure escapes");
        Check(Released().SequenceEqual(GlitchBoundary.Temporaries), "second release fails after first succeeds");

        Clear();
        context.Source = new RenderTexture(-7, 0, 0, RenderTextureFormat.ARGB32);
        GlitchBoundary.Clock = 1f;
        g.Render(context);
        Check(GlitchBoundary.Temporaries.All(t => t.width == 1 && t.height == 1), "zero/negative dimension readouts clamp to one");
        Clear();
        context.Source = new RenderTexture(67, 39, 0, RenderTextureFormat.ARGB32);
        GlitchBoundary.Clock = 1f;
        RenderTexture secondSource = new(100, 80, 0, RenderTextureFormat.ARGBHalf),
            thirdSource = new(3, 5, 0, RenderTextureFormat.ARGB32);
        int reads = 0,
            allocations = 0;
        GlitchBoundary.Callback = (name, args) =>
        {
            if (name == "context.source" && ++reads == 2)
                context.Source = secondSource;
            if (name == "temp.get" && ++allocations == 1)
                context.Source = thirdSource;
        };
        g.Render(context);
        Check(
            GlitchBoundary.Temporaries.All(t => t.width == 16 && t.height == 20),
            "width/height use separate live source reads before allocation"
        );
        Check(
            GlitchBoundary.Temporaries[0].Format == RenderTextureFormat.ARGBHalf
                && GlitchBoundary.Temporaries[1].Format == RenderTextureFormat.ARGB32,
            "second allocation rereads live source format"
        );
        Check(
            ColorBoundary.Calls.Where(c => c.Name == "command.blit4").First().Arguments[1] == thirdSource,
            "downsample source reread follows allocation callbacks"
        );
    }

    private static void Main()
    {
        InitializersAndPlayback();
        Utilities();
        StagesAndAtlas();
        RenderFailures();
        PartialEffectsAndRereads();
        Console.WriteLine("RENDERSTACK_DIGITAL_GLITCH_OK checks=" + checks);
    }
}
