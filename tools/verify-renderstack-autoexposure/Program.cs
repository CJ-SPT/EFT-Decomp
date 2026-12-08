using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.AutoexposureStructure;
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
            throw new InvalidOperationException(label);
    }

    private static void Same(float x, float y, string label) =>
        Check(BitConverter.SingleToInt32Bits(x) == BitConverter.SingleToInt32Bits(y), label);

    private static void Set(object o, string name, object value) =>
        o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(o, value);

    private static T Field<T>(object o, string name) =>
        (T)o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o);

    private static T Invoke<T>(object o, string name, params object[] args)
    {
        try
        {
            return (T)o.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(o, args);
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
        throw new InvalidOperationException("expected " + typeof(T).Name + " " + label);
    }

    private static void Reset()
    {
        Boundary.Reset();
        IntegrationBoundary.Calls.Clear();
        IntegrationBoundary.Visiting = null;
        RenderUtilsBoundary.Calls.Clear();
        Application.Playing = true;
    }

    private static object[][] Calls(string name) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == name).Select(c => c.Arguments).ToArray();

    private static AutoexposureProfile Profile()
    {
        var p = new AutoexposureProfile();
        Set(p, "_composeShader", new Shader());
        Set(p, "_exposurePyramid", new Shader());
        return p;
    }

    private static ImageEffectContext Context(int width = 80, int height = 40)
    {
        var c = new ImageEffectContext(new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        c.Prepare(
            new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf),
            new RenderTexture(width, height, 0, RenderTextureFormat.ARGBHalf)
        );
        return c;
    }

    private static readonly float[] Values =
    {
        float.NegativeInfinity,
        -6,
        -1,
        -0f,
        0,
        float.Epsilon,
        .001f,
        .12f,
        .5f,
        1,
        6,
        float.MaxValue,
        float.PositiveInfinity,
        float.NaN,
    };

    private static float Clamp(float v) =>
        v < .001f ? .001f
        : v > 1 ? 1
        : v;

    private static AutoexposureSettings Settings(float x, float y, float grey = .5f, float speed = .2f) =>
        new()
        {
            Enabled = true,
            TargetGrey = grey,
            Range = new Vector2(x, y),
            Speed = speed,
        };

    private static void SettingsCases()
    {
        foreach (float x in Values)
        foreach (float y in Values)
        {
            var s = Settings(x, y, x, y);
            AutoexposureSettings.Normalize(ref s);
            float a = x,
                b = y;
            if (x > y)
            {
                a = y * .5f + x * .5f;
                b = a;
            }
            Same(s.TargetGrey, Clamp(x), "grey clamp");
            Same(s.Speed, 0f > y ? 0f : y, "speed ordered max");
            Same(s.Range.x, a, "range x mean/retain");
            Same(s.Range.y, b, "range y mean/retain");
            Check(s.Enabled, "normalizer bool retained");
            var left = Settings(x, y);
            var right = left;
            Check(left.Equals(right) == (!float.IsNaN(x) && !float.IsNaN(y)), "Vector2 exact NaN inequality");
            right.Enabled = false;
            Check(!left.Equals(right), "boolean equality first");
        }
        foreach (float x in Values)
        {
            var a = Settings(0, 1, x, x);
            var b = a;
            Check(a.Equals(b), "scalar NaNs compare equal");
            b.TargetGrey = .7f;
            Check(a.Equals(b) == x.Equals(.7f), "grey scalar Equals");
        }
        var huge = Settings(float.MaxValue, float.MaxValue * .5f);
        AutoexposureSettings.Normalize(ref huge);
        Check(float.IsFinite(huge.Range.x), "average halves avoids addition overflow");
        var v = new VolumeValue<AutoexposureSettings>(Settings(float.NaN, 1), AutoexposureSettings.Normalize);
        int changed = 0;
        v.CurrentChanged += () => changed++;
        v.Baseline = v.Baseline;
        Check(changed == 1, "actual VolumeValue re-notifies identical NaN range");
    }

    private static void ConstructorAndProfiles()
    {
        Reset();
        int baseCalls = 0;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "scriptable.ctor")
            {
                var p = (AutoexposureProfile)args[0];
                Check(
                    p.IsEnabled
                        && p.ExposureSpeed == .18f
                        && p.ExposureMiddleGrey == .12f
                        && p.ExposureLowerLimit == -6
                        && p.ExposureUpperLimit == 6,
                    "defaults before ScriptableObject base"
                );
                baseCalls++;
            }
        };
        var profile = Profile();
        Check(baseCalls == 1 && profile.EffectType == typeof(Autoexposure), "actual generic profile type");
        Reset();
        var effect = (Autoexposure)profile.Create(null);
        Check(effect.IsEnabled && Field<bool>(effect, "_firstRun") && Field<bool>(effect, "_appliedEnabled"), "initial flags");
        var current = effect.VolumeValue.Current;
        Check(
            current.TargetGrey == .12f && current.Speed == .18f && current.Range.x == -6 && current.Range.y == 6,
            "actual settings construction"
        );
        Check(
            ReferenceEquals(Calls("material.ctor")[0][1], profile.ComposeShader)
                && ReferenceEquals(Calls("material.ctor")[1][1], profile.ExposurePyramid),
            "compose before pyramid material"
        );
        var rt = Field<RenderTexture>(effect, "_adaptationTex");
        Check(rt.width == 1 && rt.height == 1 && rt.Depth == 0 && rt.Format == RenderTextureFormat.ARGB32, "adaptation exact descriptor");
        Check(
            rt.name == "Current Adaptation Tex" && rt.filterMode == FilterMode.Bilinear && Calls("texture.automips").Length == 1,
            "adaptation configuration"
        );
        Check(!rt.Allocated && !Boundary.Calls.Contains("texture.create"), "no invented Create");
        Throws<NullReferenceException>(() => new Autoexposure(null, null), "null profile");
        effect.Dispose();
        var dm = new DynamicMethod(
            "CallManagedCtor",
            typeof(void),
            new[] { typeof(Autoexposure), typeof(ImageEffectContext), typeof(AutoexposureProfile) },
            typeof(Program).Module,
            true
        );
        var il = dm.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Ldarg_2);
        il.Emit(OpCodes.Call, typeof(Autoexposure).GetConstructors()[0]);
        il.Emit(OpCodes.Ret);
        var construct =
            (Action<Autoexposure, ImageEffectContext, AutoexposureProfile>)
                dm.CreateDelegate(typeof(Action<Autoexposure, ImageEffectContext, AutoexposureProfile>));
        foreach (string stop in new[] { "material.ctor", "texture.automips" })
        {
            var partial = (Autoexposure)RuntimeHelpers.GetUninitializedObject(typeof(Autoexposure));
            Reset();
            IntegrationBoundary.Visiting = (op, args) =>
            {
                if (op == stop)
                    throw new Failure();
            };
            Throws<Failure>(() => construct(partial, null, profile), "managed ctor failure " + stop);
            Check(
                Field<bool>(partial, "_firstRun") && Field<VolumeValue<AutoexposureSettings>>(partial, "_value") != null,
                "flags/value published before owned resources"
            );
            Check(Field<RenderTexture>(partial, "_adaptationTex") == null, "adaptation publication only after initializer");
        }
        var uninitialized = (Autoexposure)RuntimeHelpers.GetUninitializedObject(typeof(Autoexposure));
        Reset();
        Throws<NullReferenceException>(() => construct(uninitialized, null, null), "null profile preallocated");
        Check(
            Field<bool>(uninitialized, "_firstRun") && Field<VolumeValue<AutoexposureSettings>>(uninitialized, "_value") == null,
            "field initializer precedes profile null failure"
        );
    }

    private static void UniformsAndReentry()
    {
        var e = new Autoexposure(null, Profile());
        e.VolumeValue.Baseline = Settings(-2, 4, .4f, .8f);
        Reset();
        bool once = false;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "material.texture" && !once)
            {
                once = true;
                e.VolumeValue.Baseline = Settings(-8, 9, .9f, 2);
            }
        };
        Invoke<object>(e, "UpdateShaderValues");
        IntegrationBoundary.Visiting = null;
        Check(Calls("material.texture").Length == 2 && Calls("material.float").Length == 7, "two materials9 writes");
        var f = Calls("material.float");
        float[] values = { -2, 4, .4f, .8f, -2, 4, .4f };
        for (int i = 0; i < values.Length; i++)
            Same((float)f[i][2], values[i], "uniform current snapshot");
        Check(
            ReferenceEquals(f[0][0], Field<Material>(e, "_composeMaterial"))
                && ReferenceEquals(f[3][0], Field<Material>(e, "_pyramidMaterial")),
            "material ordering"
        );
        e.IsEnabled = false;
        Check(!Field<bool>(e, "_appliedEnabled"), "disable updates applied flag");
        Set(e, "_firstRun", false);
        e.IsEnabled = true;
        Check(Field<bool>(e, "_firstRun") && Field<bool>(e, "_appliedEnabled"), "rising enabled resets history");
        Set(e, "_firstRun", false);
        e.VolumeValue.Baseline = Settings(-4, 4, .6f);
        Check(!Field<bool>(e, "_firstRun"), "enabled value-only change retains history");
    }

    private static void Graphs()
    {
        foreach (int width in new[] { 0, 1, 2, 3, 4, 7, 8, 15, 16, 31, 38, 128, 1024 })
        {
            var e = new Autoexposure(null, Profile());
            var c = Context(width, 19);
            Reset();
            Check(e.Render(c) == RenderResult.Execute, "render execute");
            Check(!Field<bool>(e, "_firstRun"), "completed render clears first run");
            var alloc = Calls("command.allocate.descriptor");
            int size = (width / 2) / 2;
            var sizes = new System.Collections.Generic.List<int> { size };
            while (size > 1)
            {
                size = Math.Max(1, size / 2);
                sizes.Add(size);
            }
            Check(alloc.Length == sizes.Count + 1, "source plus pyramid allocations");
            var full = (RenderTextureDescriptor)alloc[0][2];
            Check(
                full.width == width && full.height == 19 && full.depthBufferBits == 24 && (FilterMode)alloc[0][3] == FilterMode.Point,
                "source descriptor copied/default point"
            );
            int id1 = IntegrationBoundary.Id("_ExposureTmp1"),
                id2 = IntegrationBoundary.Id("_ExposureTmp2");
            for (int i = 0; i < sizes.Count; i++)
            {
                var d = (RenderTextureDescriptor)alloc[i + 1][2];
                Check(
                    d.width == sizes[i] && d.height == sizes[i] && d.depthBufferBits == 0 && d.colorFormat == RenderTextureFormat.ARGBHalf,
                    "square HDR pyramid descriptor"
                );
                Check((int)alloc[i + 1][1] == (i % 2 == 0 ? id1 : id2), "allocation pingpong ID");
            }
            var passes = Calls("command.blit.identifiers.pass");
            Check(passes.Length == sizes.Count, "one pass per pyramid level");
            for (int i = 0; i < passes.Length; i++)
                Check((int)passes[i][4] == (i == 0 ? 0 : 1), "first luminance pass then reduction pass");
            Check(
                Calls("command.blit.identifiers").Length == 1 && Calls("command.blit.identifiers.material").Length == 1,
                "first seed then compose"
            );
            Check(Calls("command.release").Length == alloc.Length, "release every temporary on success");
            Check(Calls("command.begin").Length == 1 && Calls("command.end").Length == 1, "sample closed after pyramid success");
            var releases = Calls("command.release");
            Check((int)releases[^1][1] == (int)alloc[0][1], "source temp released last");
            Check(
                ReferenceEquals(Calls("command.blit.identifiers.material")[0][3], Field<Material>(e, "_composeMaterial")),
                "compose material"
            );
            Reset();
            e.Render(c);
            passes = Calls("command.blit.identifiers.pass");
            Check(
                passes.Length == sizes.Count + 1 && (int)passes[^1][4] == 2 && Calls("command.blit.identifiers").Length == 0,
                "subsequent adaptation pass2"
            );
        }
        var effect = new Autoexposure(null, Profile());
        var context = Context();
        effect.IsEnabled = false;
        Reset();
        Check(effect.Render(context) == RenderResult.Execute, "no invented enabled skip");
        effect = new Autoexposure(null, Profile());
        context = Context(80, 40);
        var replacement = new RenderTexture(36, 18, 0, RenderTextureFormat.ARGB32);
        Reset();
        Boundary.Callback = s =>
        {
            if (s == "descriptor")
            {
                Boundary.Callback = null;
                context.Prepare(replacement, context.Destination);
            }
        };
        effect.Render(context);
        Check(
            ((RenderTextureDescriptor)Calls("command.allocate.descriptor")[0][2]).width == 80
                && ReferenceEquals(Calls("command.blit.texture")[0][1], replacement),
            "descriptor capture before live source reread"
        );
        Check(((RenderTextureDescriptor)Calls("command.allocate.descriptor")[1][2]).width == 9, "pyramid rereads changed source width");
        Reset();
        effect.Render(context);
        Reset();
        bool once = false;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.begin" && !once)
            {
                once = true;
                effect.IsEnabled = false;
                effect.IsEnabled = true;
            }
        };
        effect.Render(context);
        Check(
            Calls("command.blit.identifiers").Length == 1 && !Field<bool>(effect, "_firstRun"),
            "late history reset read by pyramid/cleared after success"
        );
        Reset();
        once = false;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.begin" && !once)
            {
                once = true;
                effect.Render(context);
            }
        };
        effect.Render(context);
        Check(
            Calls("command.begin").Length == 2 && Calls("command.end").Length == 2 && !Field<bool>(effect, "_firstRun"),
            "controlled recursive rendering balances successful samples"
        );
        Reset();
        Throws<NullReferenceException>(() => effect.Render(null), "null context after uniform writes");
        Check(Calls("material.float").Length == 7, "uniforms precede context failure");
    }

    private static void FailurePaths()
    {
        var e = new Autoexposure(null, Profile());
        var c = Context(16, 8);
        Reset();
        e.Render(c);
        string[] trace = Boundary.Calls.ToArray();
        for (int stop = 0; stop < trace.Length; stop++)
        {
            Reset();
            e = new Autoexposure(null, Profile());
            c = Context(16, 8);
            Reset();
            int n = 0;
            Boundary.Callback = _ =>
            {
                if (n++ == stop)
                    throw new Failure();
            };
            Throws<Failure>(() => e.Render(c), "failure at boundary " + stop);
            Check(Field<bool>(e, "_firstRun"), "failed render does not clear first run");
            Check(Boundary.Calls.SequenceEqual(trace.Take(stop + 1)), "failure preserves exact executed prefix/no implicit cleanup");
        }
        Reset();
        e = new Autoexposure(null, Profile());
        c = Context();
        e.Render(c);
        var value = e.VolumeValue;
        int callbacks = 0;
        value.CurrentChanged += () => callbacks++;
        Reset();
        Boundary.Callback = s =>
        {
            if (s.StartsWith("destroy:"))
                throw new Failure();
        };
        Throws<Failure>(e.Dispose, "destroy failure after value disposal");
        Boundary.Callback = null;
        value.Baseline = Settings(-3, 4, .4f);
        Check(callbacks == 0, "Dispose clears all value observers before first destroy");
        Check(
            !Field<Material>(e, "_composeMaterial").Destroyed && !Field<Material>(e, "_pyramidMaterial").Destroyed,
            "first destroy failure stops material cleanup"
        );
        Reset();
        e.Dispose();
        Check(
            Field<RenderTexture>(e, "_adaptationTex").Destroyed
                && Field<Material>(e, "_composeMaterial").Destroyed
                && Field<Material>(e, "_pyramidMaterial").Destroyed,
            "Dispose destroys all owned resources"
        );
        Check(!Boundary.Calls.Contains("texture.release"), "Dispose has no invented RT Release");
    }

    private static void Main()
    {
        SettingsCases();
        ConstructorAndProfiles();
        UniformsAndReentry();
        Graphs();
        FailurePaths();
        Console.WriteLine("RENDERSTACK_AUTOEXPOSURE_OK checks=" + checks);
    }
}
