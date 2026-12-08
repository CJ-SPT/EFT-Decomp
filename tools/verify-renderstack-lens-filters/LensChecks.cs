using System;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.ChromaticAberrationStructure;
using RenderStackStructure.ImageEffects.FastVignetteStructure;
using RenderStackStructure.ImageEffects.SharpenStructure;
using RenderStackStructure.ImageEffects.VignetteStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static class LensChecks
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(label);
    }

    private static void Same(float actual, float expected, string label) =>
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), label);

    private static void Vector(Vector4 v, Vector4 e, string label) => Check(v.x == e.x && v.y == e.y && v.z == e.z && v.w == e.w, label);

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
        throw new InvalidOperationException("missing exception: " + label);
    }

    private static FieldInfo Field(Type type, string name)
    {
        for (Type t = type; t != null; t = t.BaseType)
        {
            FieldInfo f = t.GetField(
                name,
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly
            );
            if (f != null)
                return f;
        }
        throw new InvalidOperationException("missing field " + name);
    }

    private static T Get<T>(object obj, string name) => (T)Field(obj.GetType(), name).GetValue(obj);

    private static void Set(object obj, string name, object value) => Field(obj.GetType(), name).SetValue(obj, value);

    private static object[][] Calls(string op) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == op).Select(c => c.Arguments).ToArray();

    private static void Reset()
    {
        Boundary.Reset();
        IntegrationBoundary.Visiting = null;
        IntegrationBoundary.Calls.Clear();
        RenderUtilsBoundary.Calls.Clear();
        Application.Playing = true;
    }

    private static T Profile<T>()
        where T : ImageEffectProfileBase, new()
    {
        T p = new();
        Set(p, "_shader", new Shader());
        return p;
    }

    private static ImageEffectContext Context(out RenderTexture source, out RenderTexture destination)
    {
        ImageEffectContext c = new(new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        source = new RenderTexture(32, 16, 0, RenderTextureFormat.ARGB32);
        destination = new RenderTexture(16, 8, 0, RenderTextureFormat.ARGB32);
        c.Prepare(source, destination);
        return c;
    }

    private static void Settings()
    {
        VignetteSettings ctor = new(false, -2f, 3f, -4f, new Color(-1f, 2f, 3f, 0.2f));
        Check(
            !ctor.Enabled && ctor.Intensity == -2f && ctor.InnerRadius == 3f && ctor.OuterRadius == -4f && ctor.Color.a == 0.2f,
            "vignette ctor stores without normalization"
        );
        (float i, float o, float ei, float eo)[] radii =
        {
            (0.2f, 0.8f, 0.2f, 0.8f),
            (0.8f, 0.2f, 0.5f, 0.5f),
            (2f, -1f, 0.5f, 0.5f),
            (-4f, -2f, 0f, 0f),
            (2f, 4f, 1f, 1f),
            (-0f, 0f, -0f, 0f),
            (float.NaN, 0.3f, float.NaN, 0.3f),
            (0.3f, float.NaN, 0.3f, float.NaN),
        };
        foreach (bool enabled in new[] { false, true })
        foreach (var r in radii)
        {
            VignetteSettings v = new(enabled, -1f, r.i, r.o, new Color(-1f, 2f, float.NaN, -50f));
            VignetteSettings.Normalize(ref v);
            Check(v.Enabled == enabled && v.Intensity == 0f, "vignette bool/intensity");
            Same(v.InnerRadius, r.ei, "inner radius");
            Same(v.OuterRadius, r.eo, "outer radius");
            Check(v.Color.r == 0f && v.Color.g == 1f && float.IsNaN(v.Color.b) && v.Color.a == 1f, "RGB clamp and forced alpha");
            VignetteSettings copy = v;
            VignetteSettings.Normalize(ref copy);
            Check(v.Equals(copy), "normalization idempotence with NaN");
            copy.Enabled = !v.Enabled;
            Check(!v.Equals(copy), "vignette bool equality");
        }
        VignetteSettings extreme = new(
            true,
            float.NaN,
            float.PositiveInfinity,
            float.NegativeInfinity,
            new Color(-0f, 0f, 0.5f, float.NaN)
        );
        VignetteSettings.Normalize(ref extreme);
        Check(
            float.IsNaN(extreme.Intensity) && float.IsNaN(extreme.InnerRadius) && float.IsNaN(extreme.OuterRadius),
            "inverted infinities average before clamp"
        );
        Same(extreme.Color.r, -0f, "negative zero color");
        Check(extreme.Color.a == 1f, "alpha replaces NaN");
        VignetteSettings changed = extreme;
        changed.Color.a = float.NaN;
        Check(!extreme.Equals(changed), "color equality");
        SharpenSettings raw = new(true, 99f, -2f);
        Check(raw.Enabled && raw.Strength == 99f && raw.Clamp == -2f, "sharpen ctor stores without normalization");
        (float x, float s, float c, float shift)[] scalar =
        {
            (-1f, 0f, 0f, 0f),
            (-0f, -0f, -0f, -0f),
            (0f, 0f, 0f, 0f),
            (0.01f, 0.01f, 0.01f, 0.01f),
            (1f, 1f, 1f, 0.03f),
            (7f, 5f, 1f, 0.03f),
            (float.NaN, float.NaN, float.NaN, float.NaN),
            (float.NegativeInfinity, 0f, 0f, 0f),
            (float.PositiveInfinity, 5f, 1f, 0.03f),
        };
        foreach (var row in scalar)
        {
            SharpenSettings s = new(true, row.x, row.x);
            SharpenSettings.Normalize(ref s);
            Same(s.Strength, row.s, "strength clamp");
            Same(s.Clamp, row.c, "clamp bound");
            Check(s.Enabled && s.Equals(s), "sharpen bool and NaN equality");
            ChromaticAberrationSettings c = new() { Enabled = true, Shift = row.x };
            ChromaticAberrationSettings.Normalize(ref c);
            Same(c.Shift, row.shift, "shift clamp");
            Check(c.Equals(c), "chromatic NaN equality");
        }
        float nan = BitConverter.Int32BitsToSingle(0x7fc00001);
        ChromaticAberrationMainSettings m = new()
        {
            Enabled = true,
            Shift = nan,
            Width = -0f,
            Simple = true,
        };
        ChromaticAberrationMainSettings.Normalize(ref m);
        Same(m.Shift, nan, "main preserves NaN payload");
        Same(m.Width, -0f, "main preserves negative zero");
        Check(m.Enabled && m.Simple, "main normalization is empty");
        ChromaticAberrationMainSettings n = m;
        n.Shift = float.NaN;
        n.Width = 0f;
        Check(m.Equals(n), "main NaN and zero equality");
        n.Simple = false;
        Check(!m.Equals(n), "main simple equality");
        n = m;
        n.Width = 1f;
        Check(!m.Equals(n), "main width equality");
    }

    private static void Factories()
    {
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op != "scriptable.ctor")
                return;
            if (args[0] is SharpenProfile s)
                Check(s.IsEnabled && s.Strength == 0.6f && s.Clamp == 0.05f, "sharpen defaults before external ctor");
            if (args[0] is FastVignetteProfile f)
                Check(
                    f.IsEnabled
                        && f.Flicker != null
                        && f.Center.x == 0.5f
                        && f.Center.y == 0.5f
                        && f.Sharpness == 10f
                        && f.Darkness == 30f
                        && !f.Desaturate,
                    "fast defaults before external ctor"
                );
            if (args[0] is ChromaticAberrationProfile c)
                Check(c.IsEnabled && c.Shift == 0.01f && c.Aniso == 3 && !c.Simple, "chromatic defaults before external ctor");
            if (args[0] is ChromaticAberrationMainProfile m)
                Check(
                    m.IsEnabled && m.Shift == 0.01f && m.Width == 0.01f && m.Aniso == 3 && !m.Simple,
                    "main defaults before external ctor"
                );
        };
        ImageEffectProfileBase[] profiles =
        {
            Profile<VignetteProfile>(),
            Profile<SharpenProfile>(),
            Profile<FastVignetteProfile>(),
            Profile<ChromaticAberrationProfile>(),
            Profile<ChromaticAberrationMainProfile>(),
        };
        IntegrationBoundary.Visiting = null;
        foreach (ImageEffectProfileBase p in profiles)
        {
            IImageEffect a = p.Create(null),
                b = p.Create(null);
            Check(a.GetType() == p.EffectType && !ReferenceEquals(a, b), "actual generic factory creates new correct effect");
            a.Dispose();
            b.Dispose();
        }
        VignetteProfile empty = (VignetteProfile)profiles[0];
        Check(
            empty.Start == 0f && empty.End == 0f && empty.Strength == 0f && empty.Color.a == 0f,
            "vignette default serialized fields are zero"
        );
        Throws<NullReferenceException>(() => new Vignette(null, null), "vignette null profile");
        Throws<NullReferenceException>(() => new Sharpen(null, null), "sharpen null profile");
        Throws<NullReferenceException>(() => new FastVignette(null), "fast null profile");
        Throws<NullReferenceException>(() => new ChromaticAberration(null, null), "chromatic null profile");
        Throws<NullReferenceException>(() => new ChromaticAberrationMain(null), "main null profile");
        Reset();
    }

    private static void Vignette()
    {
        VignetteProfile p = Profile<VignetteProfile>();
        Set(p, "_strength", 2f);
        Set(p, "_start", 0.2f);
        Set(p, "_end", 0.8f);
        Set(p, "_color", new Color(0.1f, 0.2f, 0.3f, 0.4f));
        Vignette effect = new(null, p);
        ImageEffectContext context = Context(out _, out _);
        VolumeValue<VignetteSettings> value = effect.VolumeValue;
        Check(value.Baseline.Color.a == 1f && value.Baseline.Intensity == 2f, "actual vignette normalizer");
        effect.IsEnabled = false;
        Check(!effect.IsEnabled && value.Baseline.InnerRadius == 0.2f, "enabled setter preserves baseline");
        Reset();
        int count = 0;
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.float" && ++count == 1)
                value.Baseline = new VignetteSettings(true, 7f, 0.4f, 0.6f, new Color(0.9f, 0.8f, 0.7f, 1f));
        };
        Check(effect.Render(context) == RenderResult.Execute, "vignette renders despite disabled flag");
        IntegrationBoundary.Visiting = null;
        object[][] f = Calls("material.float");
        Check(
            f.Length == 3
                && (int)f[0][1] == IntegrationBoundary.Id("_VignetteStart")
                && (float)f[0][2] == 0.8f
                && (float)f[1][2] == 0.2f
                && (float)f[2][2] == 2f,
            "vignette snapshots and reversed uniform roles"
        );
        Color color = (Color)Calls("material.color").Single()[2];
        Check(color.r == 0.1f && color.g == 0.2f && color.b == 0.3f && color.a == 1f, "color snapshot");
        Check(Calls("command.blit.texture.material").Length == 1, "vignette draw");
        Reset();
        Throws<NullReferenceException>(() => effect.Render(null), "null context after parameters");
        Check(Calls("material.float").Length == 3 && Calls("material.color").Length == 1, "vignette parameters precede context failure");
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.color")
                throw new Failure();
        };
        Throws<Failure>(() => effect.Render(context), "color failure");
        Check(Calls("command.blit.texture.material").Length == 0, "color failure stops draw");
        Reset();
        effect.Dispose();
    }

    private static void Sharpen()
    {
        Sharpen effect = new(null, Profile<SharpenProfile>());
        ImageEffectContext context = Context(out _, out RenderTexture destination);
        effect.IsEnabled = false;
        Reset();
        Check(effect.Render(null) == RenderResult.Skip && IntegrationBoundary.Calls.Count == 0, "disabled sharpen skips null context");
        effect.VolumeValue.Baseline = new SharpenSettings(true, 0f, 0.5f);
        Check(effect.Render(null) == RenderResult.Skip, "zero strength skips");
        effect.VolumeValue.Baseline = new SharpenSettings(true, float.NaN, 0.25f);
        Reset();
        Check(effect.Render(context) == RenderResult.Execute && float.IsNaN((float)Calls("material.float")[2][2]), "NaN strength renders");
        effect.VolumeValue.Baseline = new SharpenSettings(true, 2f, 0.4f);
        Reset();
        int count = 0;
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.float" && ++count == 1)
                effect.VolumeValue.Baseline = new SharpenSettings(false, 5f, 1f);
        };
        effect.Render(context);
        IntegrationBoundary.Visiting = null;
        object[][] f = Calls("material.float");
        Check(
            f.Length == 4
                && (float)f[0][2] == 1f / destination.width
                && (float)f[1][2] == 1f / destination.height
                && (float)f[2][2] == 2f
                && (float)f[3][2] == 0.4f,
            "sharpen dimensions and snapshot"
        );
        Reset();
        effect.Dispose();
    }

    private static void Chromatic()
    {
        ChromaticAberrationProfile p = Profile<ChromaticAberrationProfile>();
        ChromaticAberration effect = new(null, p);
        ImageEffectContext context = Context(out RenderTexture source, out RenderTexture destination);
        Check(effect.Aniso == 3 && effect.Shift == 0.01f && effect.IsEnabled, "chromatic constructor");
        effect.Shift = 2f;
        Check(effect.Shift == 0.03f, "shift setter normalizes");
        effect.Shift = 0.02f;
        effect.IsEnabled = false;
        RenderTexture replacement = new(64, 32, 0, RenderTextureFormat.ARGB32);
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.vector")
            {
                effect.Shift = 0f;
                effect.Aniso = 7;
                Set(p, "_simple", true);
                context.Prepare(replacement, replacement);
            }
        };
        Check(effect.Render(context) == RenderResult.Execute, "chromatic render ignores enabled");
        IntegrationBoundary.Visiting = null;
        Vector((Vector4)Calls("material.vector").Single()[2], new Vector4(0.98f, 1.02f, 0.99f, 1.01f), "chromatic vector");
        Check(source.anisoLevel == 7 && source.filterMode == FilterMode.Bilinear, "captured source and live anisotropy");
        object[] blit = Calls("command.blit.texture.pass").Single();
        Check(
            ReferenceEquals(blit[1], source)
                && ReferenceEquals(((RenderTargetIdentifier)blit[2]).Texture, destination)
                && (int)blit[4] == 0,
            "captured targets and live profile mode"
        );
        Reset();
        effect.Dispose();
        ChromaticAberrationMain main = new(Profile<ChromaticAberrationMainProfile>());
        context = Context(out source, out destination);
        main.Width = -2f;
        main.Shift = 0.1f;
        main.Simple = false;
        main.IsEnabled = false;
        Check(main.Width == -2f && main.Shift == 0.1f && !main.Simple && !main.IsEnabled, "main setter/getters do not clamp");
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.float")
            {
                main.Width = 7f;
                main.Shift = 0f;
                main.Simple = true;
                context.Prepare(replacement, replacement);
            }
        };
        Check(main.Render(context) == RenderResult.Execute, "main render ignores enabled");
        IntegrationBoundary.Visiting = null;
        Check((float)Calls("material.float").Single()[2] == -2f, "width snapshot");
        Vector((Vector4)Calls("material.vector").Single()[2], new Vector4(0.9f, 1.1f, 0.95f, 1.05f), "main shift snapshot");
        blit = Calls("command.blit.texture.pass").Single();
        Check(
            ReferenceEquals(blit[1], source)
                && ReferenceEquals(((RenderTargetIdentifier)blit[2]).Texture, destination)
                && (int)blit[4] == 1,
            "main captured targets/simple flag"
        );
        Reset();
        main.Dispose();
    }

    private static void Fast()
    {
        FastVignetteProfile p = Profile<FastVignetteProfile>();
        FastVignette effect = new(p);
        ImageEffectContext context = Context(out _, out _);
        Check(
            effect.IsEnabled
                && effect.Center.x == 0.5f
                && effect.Center.y == 0.5f
                && effect.Sharpness == 10f
                && effect.Darkness == 30f
                && ReferenceEquals(effect.Flicker, p.Flicker),
            "fast copies profile"
        );
        effect.Center = new Vector2(0.2f, 0.7f);
        effect.Sharpness = -20f;
        effect.Darkness = 40f;
        effect.Desaturate = true;
        Set(effect, "_timer", 7f);
        effect.Flicker = new AnimationCurve();
        Reset();
        IntegrationBoundary.Evaluate = (_, _) => throw new Failure();
        Check(effect.Render(context) == RenderResult.Execute, "fast ignores flicker evaluation");
        Vector(
            (Vector4)Calls("material.vector").Single()[2],
            new Vector4(0.2f, 0.7f, BitConverter.Int32BitsToSingle(unchecked((int)0xbe4ccccc)), BitConverter.Int32BitsToSingle(0x3f4ccccc)),
            "fast scale"
        );
        Check((int)Calls("command.blit.texture.pass").Single()[4] == 1 && Get<float>(effect, "_timer") == 7f, "fast pass and unused timer");
        effect.IsEnabled = false;
        Reset();
        Check(effect.Render(null) == RenderResult.Skip && IntegrationBoundary.Calls.Count == 0, "fast disabled skips");
        Reset();
        effect.Dispose();
        IntegrationBoundary.Evaluate = (_, x) => x;
    }

    private static void Disposal()
    {
        Vignette effect = new(null, Profile<VignetteProfile>());
        VolumeValue<VignetteSettings> value = effect.VolumeValue;
        Material material = Get<Material>(effect, "_material");
        value.CurrentChanged += () => throw new Failure();
        value.BaselineChanged += () => throw new Failure();
        Reset();
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:"))
            {
                Check(
                    Get<object>(value, "m_CurrentChanged") == null && Get<object>(value, "m_BaselineChanged") == null,
                    "volume events clear before destruction"
                );
                throw new Failure();
            }
        };
        Throws<Failure>(() => effect.Dispose(), "destruction failure");
        Check(!material.Destroyed && ReferenceEquals(Get<Material>(effect, "_material"), material), "failure retains material");
        Reset();
        effect.Dispose();
        Check(material.Destroyed && ReferenceEquals(Get<Material>(effect, "_material"), material), "dispose retains destroyed reference");
        int count = Boundary.Calls.Count(c => c.StartsWith("destroy:"));
        effect.Dispose();
        Check(Boundary.Calls.Count(c => c.StartsWith("destroy:")) == count, "repeated dispose uses Unity liveness");
        Reset();
    }

    private static void BindingsAndConstruction()
    {
        Vignette v = new(null, Profile<VignetteProfile>());
        VolumeValue<VignetteSettings> vv = v.VolumeValue;
        vv.Baseline = new VignetteSettings(false, 2f, 0.1f, 0.9f, new Color(0.2f, 0.3f, 0.4f, 1f));
        vv.Bind();
        vv.Stage();
        vv.Staged.Enabled = true;
        vv.Staged.Intensity = 7f;
        vv.ApplyStaged();
        v.IsEnabled = true;
        v.IsEnabled = false;
        Check(
            v.IsEnabled && !vv.Baseline.Enabled && vv.Current.Intensity == 7f && vv.Baseline.Intensity == 2f,
            "vignette getters use applied current while setters preserve baseline"
        );
        vv.Unbind();
        Check(!v.IsEnabled && vv.Current.Intensity == 2f, "vignette unbind baseline");
        v.Dispose();

        Sharpen s = new(null, Profile<SharpenProfile>());
        VolumeValue<SharpenSettings> sv = s.VolumeValue;
        sv.Bind();
        sv.Stage();
        sv.Staged.Enabled = false;
        sv.Staged.Strength = 3f;
        sv.ApplyStaged();
        s.IsEnabled = false;
        s.IsEnabled = true;
        Check(
            !s.IsEnabled && sv.Baseline.Enabled && sv.Baseline.Strength == 0.6f && sv.Current.Strength == 3f,
            "sharpen current/baseline separation"
        );
        sv.Unbind();
        s.Dispose();

        ChromaticAberration c = new(null, Profile<ChromaticAberrationProfile>());
        VolumeValue<ChromaticAberrationSettings> cv = c.VolumeValue;
        cv.Bind();
        cv.Stage();
        cv.Staged.Enabled = false;
        cv.Staged.Shift = 0.02f;
        cv.ApplyStaged();
        c.IsEnabled = false;
        c.Shift = 2f;
        Check(
            !c.IsEnabled && c.Shift == 0.02f && !cv.Baseline.Enabled && cv.Baseline.Shift == 0.03f,
            "chromatic setters normalize baseline independently of applied current"
        );
        cv.Unbind();
        Check(c.Shift == 0.03f, "chromatic baseline restoration");
        c.Dispose();

        ChromaticAberrationMain m = new(Profile<ChromaticAberrationMainProfile>());
        VolumeValue<ChromaticAberrationMainSettings> mv = m.VolumeValue;
        mv.Bind();
        mv.Stage();
        mv.Staged = new ChromaticAberrationMainSettings
        {
            Enabled = false,
            Shift = 2f,
            Width = -3f,
            Simple = true,
        };
        mv.ApplyStaged();
        m.IsEnabled = false;
        m.Shift = -7f;
        m.Width = 8f;
        m.Simple = false;
        Check(!m.IsEnabled && m.Shift == 2f && m.Width == -3f && m.Simple, "main getters retain applied current");
        Check(
            !mv.Baseline.Enabled && mv.Baseline.Shift == -7f && mv.Baseline.Width == 8f && !mv.Baseline.Simple,
            "main setters preserve all independent baseline fields"
        );
        mv.Unbind();
        Check(m.Shift == -7f && m.Width == 8f && !m.Simple, "main baseline restoration");
        m.Dispose();

        VignetteProfile p = Profile<VignetteProfile>();
        Shader replacement = new();
        Type cacheType = typeof(Vignette).GetNestedType("_003C_003EO", BindingFlags.NonPublic);
        FieldInfo cache = cacheType.GetField("_003C0_003E__Normalize", BindingFlags.Public | BindingFlags.Static);
        object saved = cache.GetValue(null);
        int normalizations = 0;
        try
        {
            cache.SetValue(
                null,
                new VolumeValue<VignetteSettings>.Normalizer(
                    (ref VignetteSettings value) =>
                    {
                        normalizations++;
                        value.Intensity = 9f;
                        Set(p, "_shader", replacement);
                    }
                )
            );
            Reset();
            Vignette constructed = new(null, p);
            Check(normalizations == 1 && constructed.VolumeValue.Current.Intensity == 9f, "constructor invokes existing normalizer once");
            Check(
                ReferenceEquals(Get<Material>(constructed, "_material").Shader, replacement),
                "material shader is read after normalization callback"
            );
            constructed.Dispose();
            cache.SetValue(null, new VolumeValue<VignetteSettings>.Normalizer((ref VignetteSettings _) => throw new Failure()));
            Reset();
            Throws<Failure>(() => new Vignette(null, p), "constructor normalizer failure");
            Check(Calls("material.ctor").Length == 0, "normalizer failure occurs before material construction");
        }
        finally
        {
            cache.SetValue(null, saved);
            Reset();
        }
    }

    internal static int Run()
    {
        checks = 0;
        Settings();
        Factories();
        Vignette();
        Sharpen();
        Chromatic();
        Fast();
        Disposal();
        BindingsAndConstruction();
        return checks;
    }
}
