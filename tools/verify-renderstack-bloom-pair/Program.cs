using System;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.BloomStructure;
using RenderStackStructure.ImageEffects.FastBloomStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static partial class Program
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException("bloom pair: " + label);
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
        throw new InvalidOperationException("missing " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Info(object owner, string name)
    {
        for (Type t = owner.GetType(); t is not null; t = t.BaseType)
        {
            var f = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (f is not null)
                return f;
        }
        throw new InvalidOperationException(name);
    }

    private static void Set(object owner, string name, object value) => Info(owner, name).SetValue(owner, value);

    private static T Field<T>(object owner, string name) => (T)Info(owner, name).GetValue(owner);

    private static object[][] Calls(string op) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == op).Select(c => c.Arguments).ToArray();

    private static void Reset()
    {
        IntegrationBoundary.Visiting = null;
        IntegrationBoundary.Calls.Clear();
        Boundary.Reset();
        RenderUtilsBoundary.Calls.Clear();
        Application.Playing = true;
    }

    private static bool Same(float a, float b) =>
        float.IsNaN(a) ? float.IsNaN(b) : BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private static FastBloomProfile FastProfile()
    {
        var p = new FastBloomProfile();
        Set(p, "_shader", new Shader());
        return p;
    }

    private static BloomProfile ClassicProfile(HDRBloomMode mode = HDRBloomMode.Off)
    {
        var p = new BloomProfile();
        Set(p, "_hdr", mode);
        Set(p, "_separableBlurShader", new Shader());
        Set(p, "_screenBlendShader", new Shader());
        Set(p, "_brightPassFilterShader", new Shader());
        return p;
    }

    private static ImageEffectContext Context(int width = 83, int height = 41)
    {
        var c = new ImageEffectContext(new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        c.Prepare(
            new RenderTexture(width, height, 3, RenderTextureFormat.ARGBHalf),
            new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
        );
        return c;
    }

    private static void ProfilesAndSettings()
    {
        Reset();
        bool fb = false,
            cb = false;
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "scriptable.ctor" && a[0] is FastBloomProfile f)
                fb = f.IsEnabled && f.Threshold == .25f && f.Intensity == .75f && f.BlurSize == 1 && f.BlurIterations == 1;
            if (op == "scriptable.ctor" && a[0] is BloomProfile p)
                cb =
                    p.IsEnabled
                    && p.Hdr == HDRBloomMode.Off
                    && p.ScreenBlendMode == BloomScreenBlendMode.Add
                    && p.SepBlurSpread == 1.5f
                    && p.UseSrcAlphaAsMask == .5f
                    && p.BloomIntensity == 1
                    && p.BloomThreshold == .5f
                    && p.BloomBlurIterations == 2;
        };
        var f = FastProfile();
        var p = ClassicProfile();
        Check(fb && cb, "serialized defaults before external base");
        Check(f.GetResolution == FastBloomProfile.Resolution.Low && f.Blur == FastBloomProfile.BlurType.Standard, "zero enums");
        IntegrationBoundary.Visiting = null;
        var fast = (FastBloom)f.Create(null);
        var classic = (Bloom)p.Create(null);
        Check(f.EffectType == typeof(FastBloom) && p.EffectType == typeof(Bloom), "actual generic profile types");
        Check(
            fast.IsEnabled && fast.Intensity == .75f && fast.Threshold == .25f && fast.BlurSize == 1 && fast.BlurIterations == 1,
            "factory copied values"
        );
        Check(classic.IsEnabled && classic.VolumeValue.Current.ThresholdMax == .999f, "actual normalized classic value");
        int current = 0,
            baseline = 0;
        classic.VolumeValue.CurrentChanged += () => current++;
        classic.VolumeValue.BaselineChanged += () => baseline++;
        classic.IsEnabled = false;
        classic.IsEnabled = false;
        Check(!classic.VolumeValue.Baseline.Enabled && !classic.IsEnabled && current == 1 && baseline == 1, "baseline/current dedup");
        classic.IsEnabled = true;
        Check(current == 2 && baseline == 2, "reenable events");
        foreach (int mode in new[] { int.MinValue, -1, 0, 3, int.MaxValue })
        {
            var invalid = ClassicProfile((HDRBloomMode)mode);
            Reset();
            var e = Throws<InvalidOperationException>(() => new Bloom(null, invalid), "invalid HDR");
            Check(e.Message == "Bloom HDR mode is invalid" && Calls("material.ctor").Length == 0, "invalid before material effects");
        }
        Reset();
        Throws<NullReferenceException>(() => new Bloom(null, null), "null classic profile");
        Throws<NullReferenceException>(() => new FastBloom(null), "null fast profile");
        Check(Calls("material.ctor").Length == 0, "null cutoff");
        float nz = BitConverter.Int32BitsToSingle(int.MinValue);
        foreach (float v in new[] { float.NegativeInfinity, -2, nz, 0, .5f, 2, float.PositiveInfinity, float.NaN })
        foreach (float max in new[] { -1f, .999f, float.MaxValue, float.NaN })
        {
            BloomSettings s = new()
            {
                Enabled = true,
                Intensity = v,
                Threshold = v,
                Spread = v,
                ThresholdMax = max,
            };
            BloomSettings.Normalize(ref s);
            float positive = v < 0 ? 0 : v;
            float clamp =
                v < 0 ? 0
                : v > max ? max
                : v;
            Check(Same(s.Intensity, positive), "intensity value-last max");
            Check(Same(s.Spread, positive), "spread value-last max");
            Check(Same(s.Threshold, clamp), "ordered threshold clamp");
            Check(s.Enabled && Same(s.ThresholdMax, max), "preserved fields");
            Check(s.Equals(s), "self equality NaN");
        }
        var equal = new BloomSettings
        {
            Intensity = nz,
            Threshold = float.NaN,
            Spread = 2,
            ThresholdMax = 5,
        };
        var other = equal;
        other.Intensity = 0;
        Check(equal.Equals(other), "signed-zero equality");
        other.Enabled = true;
        Check(!equal.Equals(other), "enabled inequality");
        for (int i = 0; i < 4; i++)
        {
            other = equal;
            if (i == 0)
                other.Intensity = 1;
            if (i == 1)
                other.Threshold = 1;
            if (i == 2)
                other.Spread = 1;
            if (i == 3)
                other.ThresholdMax = 1;
            Check(!equal.Equals(other), "individual float inequality");
        }
        Check(new Bloom(null, ClassicProfile(HDRBloomMode.On)).VolumeValue.Current.ThresholdMax == float.MaxValue, "HDR ceiling");
    }

    private static void CallbacksAndFailures()
    {
        Reset();
        var p = FastProfile();
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "material.ctor")
            {
                Set(p, "_intensity", 4f);
                Set(p, "_threshold", 3f);
                Set(p, "_blurSize", 2f);
                Set(p, "_blurIterations", 7);
            }
        };
        var fast = new FastBloom(p);
        Check(
            fast.Intensity == 4 && fast.Threshold == 3 && fast.BlurSize == 2 && fast.BlurIterations == 7,
            "fast copies after material callback"
        );
        IntegrationBoundary.Visiting = null;
        fast.BlurIterations = 2;
        var c = Context();
        Reset();
        int vectors = 0;
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "command.blit.texture.pass" && (int)a[4] == 1)
                Set(p, "_blurType", FastBloomProfile.BlurType.Sgx);
            if (op == "command.vector" && ++vectors == 2)
            {
                Set(p, "_blurType", FastBloomProfile.BlurType.Standard);
                fast.Threshold = 8;
            }
        };
        fast.Render(c);
        Check(
            Calls("command.blit.identifiers.pass").Select(a => (int)a[4]).SequenceEqual(new[] { 4, 5, 4, 5 }),
            "post-prefilter cached blur type"
        );
        Check(((Vector4)Calls("command.vector")[2][2]).z == 8, "live threshold next iteration");
        Reset();
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "command.blit.identifiers.pass")
                fast.BlurIterations = 0;
        };
        fast.BlurIterations = 3;
        fast.Render(Context());
        Check(Calls("command.blit.identifiers.pass").Length == 2, "live loop bound after full pair");
        Reset();
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "command.blit.identifiers.pass")
                throw new Failure();
        };
        fast.BlurIterations = 1;
        Throws<Failure>(() => fast.Render(Context()), "fast blur failure");
        Check(Calls("command.allocate.short").Length == 2 && Calls("command.release").Length == 0, "no fast invented cleanup");
        Reset();
        var profile = ClassicProfile();
        Set(profile, "_bloomBlurIterations", 1);
        var classic = new Bloom(null, profile);
        c = Context();
        var original = c.CommandBuffer;
        var replacement = new CommandBuffer();
        bool changed = false;
        Reset();
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (!changed && op == "command.allocate.descriptor")
            {
                changed = true;
                Set(c, "CommandBuffer__BackingField", replacement);
                var b = classic.VolumeValue.Baseline;
                b.Intensity = 8;
                b.Threshold = .7f;
                b.Spread = 9;
                classic.VolumeValue.Baseline = b;
            }
            if (op == "material.vector")
            {
                Set(profile, "_useSrcAlphaAsMask", .9f);
                Set(profile, "_bloomBlurIterations", 2);
            }
        };
        classic.Render(c);
        Check(
            IntegrationBoundary.Calls.Where(x => x.Operation.StartsWith("command.")).All(x => ReferenceEquals(x.Arguments[0], original)),
            "classic captured command buffer"
        );
        Check(
            ((Vector4)Calls("material.vector")[0][2]).x == .5f && (float)Calls("material.float").Last()[2] == 1,
            "classic captured current"
        );
        Check((float)Calls("material.float").First()[2] == .9f && Calls("command.vector").Length == 4, "live mask and iterations");
        Check(Same(((Vector4)Calls("command.vector")[0][2]).y, 1.5f / 512), "captured spread");
        Reset();
        IntegrationBoundary.Visiting = (op, a) =>
        {
            if (op == "command.blit.identifiers.material")
                throw new Failure();
        };
        Throws<Failure>(() => classic.Render(Context()), "classic bright failure");
        Check(
            Calls("command.allocate").Length == 4
                && Calls("command.allocate.descriptor").Length == 1
                && Calls("command.release").Length == 0,
            "no classic invented cleanup"
        );
        Reset();
        var mat = Field<Material>(fast, "_material");
        fast.Dispose();
        Check(mat.Destroyed, "actual fast SafeDestroy");
        Reset();
        var sep = Field<Material>(classic, "_separableBlurMaterial");
        var screen = Field<Material>(classic, "_screenBlend");
        var bright = Field<Material>(classic, "_brightPassFilterMaterial");
        sep.Label = "separable";
        screen.Label = "screen";
        bright.Label = "bright";
        int events = 0;
        classic.VolumeValue.CurrentChanged += () => events++;
        classic.VolumeValue.BaselineChanged += () => events++;
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:screen:"))
                throw new Failure();
        };
        Throws<Failure>(classic.Dispose, "ordered destruction failure");
        Check(sep.Destroyed && !screen.Destroyed && !bright.Destroyed, "dispose cutoff");
        classic.IsEnabled = !classic.IsEnabled;
        Check(events == 0, "actual value events cleared first");
        Reset();
        classic.Dispose();
        Check(screen.Destroyed && bright.Destroyed, "dispose retry");
        Check(
            Boundary.Calls.Where(x => x.StartsWith("destroy:")).Select(x => x.Split(':')[1]).SequenceEqual(new[] { "screen", "bright" }),
            "retry skips dead material"
        );
    }

    private static void Main()
    {
        ProfilesAndSettings();
        FastGraphs();
        ClassicGraphs();
        CallbacksAndFailures();
        CallbackChecks();
        Console.WriteLine("RENDERSTACK_BLOOM_PAIR_OK checks=" + checks);
    }
}
