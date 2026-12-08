using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.FastBlurStructure;
using RenderStackStructure.ImageEffects.InventoryBlurStructure;
using RenderStackStructure.ImageEffects.KawaseBlurStructure;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using UnityEngine;
using UnityEngine.Rendering;
using FDimensions = RenderStackStructure.ImageEffects.FastBlurStructure.Dimensions;
using IDimensions = RenderStackStructure.ImageEffects.InventoryBlurStructure.InventoryBlurProfile.Dimensions;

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

    private static void Same(float actual, float expected, string label) =>
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), label);

    private static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    private static T Field<T>(object target, string name) =>
        (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);

    private static T Invoke<T>(object target, string name, params object[] args)
    {
        try
        {
            return (T)target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, args);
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
        throw new InvalidOperationException("Expected " + typeof(T).Name + " " + label);
    }

    private static void Reset()
    {
        Boundary.Reset();
        IntegrationBoundary.Calls.Clear();
        IntegrationBoundary.Visiting = null;
        IntegrationBoundary.Evaluate = (_, t) => t;
        RenderUtilsBoundary.Calls.Clear();
        Time.Delta = .1f;
    }

    private static object[][] Calls(string op) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == op).Select(c => c.Arguments).ToArray();

    private static FastBlurProfile FastProfile()
    {
        var p = new FastBlurProfile();
        Set(p, "_material", new Material(new Shader()));
        Set(p, "_hitCurve", new AnimationCurve());
        Set(p, "_deathCurve", new AnimationCurve());
        return p;
    }

    private static InventoryBlurProfile InventoryProfile()
    {
        var p = new InventoryBlurProfile();
        Set(p, "_material", new Material(new Shader()));
        return p;
    }

    private static KawaseBlurProfile KawaseProfile()
    {
        var p = new KawaseBlurProfile();
        Set(p, "_shader", new Shader());
        return p;
    }

    private static MotionBlurProfile MotionProfile()
    {
        var p = new MotionBlurProfile();
        Set(p, "_shader", new Shader());
        return p;
    }

    private static ImageEffectContext Context(FeatureContext feature = null)
    {
        var c = new ImageEffectContext(feature ?? new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        c.Prepare(new RenderTexture(80, 40, 0, RenderTextureFormat.ARGBHalf), new RenderTexture(80, 40, 0, RenderTextureFormat.ARGBHalf));
        return c;
    }

    private static float Clamp(float x, float hi = 1f) =>
        x < 0 ? 0
        : x > hi ? hi
        : x;

    private static readonly float[] Floats =
    {
        -float.PositiveInfinity,
        -3,
        -0f,
        0,
        float.Epsilon,
        .2f,
        .5f,
        .92f,
        1,
        4,
        5,
        float.PositiveInfinity,
        float.NaN,
        BitConverter.Int32BitsToSingle(unchecked((int)0xffc12345)),
    };

    private static void ProfilesAndDefaults()
    {
        Reset();
        int constructed = 0;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "scriptable.ctor")
            {
                constructed++;
                if (args[0] is FastBlurProfile f)
                    Check(f.HitTime == .5f && f.DeathTime == 1.5f && f.BlurCount == 4, "Fast defaults before base");
                if (args[0] is KawaseBlurProfile k)
                    Check(k.Intensity == 1 && k.Radius == 1 && k.Iterations == 4 && k.Downsample == 2, "Kawase defaults before base");
            }
        };
        var fast = FastProfile();
        var inv = InventoryProfile();
        var kaw = KawaseProfile();
        var motion = MotionProfile();
        Check(constructed == 4, "four actual profile constructors");
        Check(
            fast.IsEnabled
                && fast.UpsampleTexDimension == FDimensions._512
                && fast.DownsampleTexDimension == FDimensions._256
                && fast.Value == 0,
            "Fast profile defaults"
        );
        Check(
            inv.IsEnabled
                && inv.UpsampleTexDimension == IDimensions._512
                && inv.DownsampleTexDimension == IDimensions._256
                && inv.BlurCount == 4,
            "Inventory profile defaults"
        );
        Same(motion.BlurAmount, .8f, "Motion profile default");
        Check(
            fast.Create(null) is FastBlur
                && inv.Create(null) is InventoryBlur
                && kaw.Create(null) is KawaseBlur
                && motion.Create(null) is MotionBlur,
            "actual generic factories"
        );
        Check(
            fast.EffectType == typeof(FastBlur)
                && inv.EffectType == typeof(InventoryBlur)
                && kaw.EffectType == typeof(KawaseBlur)
                && motion.EffectType == typeof(MotionBlur),
            "actual generic types"
        );
        var parameter = typeof(InventoryBlur).GetMethod("Enable").GetParameters()[0];
        Check(parameter.IsOptional && parameter.HasDefaultValue && (float)parameter.DefaultValue == .5f, "native optional0.5 default");
        var v = new InventoryBlur(inv);
        typeof(InventoryBlur).GetMethod("Enable").Invoke(v, new[] { Type.Missing });
        Same(Field<float>(v, "_time"), .5f, "binder optional default");
        Throws<NullReferenceException>(() => new FastBlur(null), "Fast null profile");
        Throws<NullReferenceException>(() => new InventoryBlur(null), "Inventory null profile");
        Throws<NullReferenceException>(() => new KawaseBlur(null), "Kawase null profile");
        Throws<NullReferenceException>(() => new MotionBlur(null, null), "Motion null profile");
    }

    private static void Settings()
    {
        foreach (float a in Floats)
        foreach (float b in Floats)
        {
            var x = new MotionBlurSettings { Enabled = true, Amount = a };
            var y = new MotionBlurSettings { Enabled = true, Amount = b };
            Check(x.Equals(y) == a.Equals(b), "settings NaN/value equality");
            y.Enabled = false;
            Check(!x.Equals(y), "settings bool first");
        }
        foreach (float x in Floats)
        {
            var s = new MotionBlurSettings { Enabled = true, Amount = x };
            MotionBlurSettings.Normalize(ref s);
            Same(s.Amount, Clamp(x, .92f), "settings normalization rawbits");
            Check(s.Enabled, "normalize preserves enabled");
        }
    }

    private static void FastState()
    {
        var p = FastProfile();
        var f = new FastBlur(p);
        Check(f.IsEnabled && Field<float>(f, "_timer") == 1 && Field<float>(f, "_currentTime") == 1, "Fast constructor state");
        Check(ReferenceEquals(Field<AnimationCurve>(f, "_currentCurve"), p.HitCurve), "Fast initial curve");
        f.Hit(.4f);
        Check(f.IsEnabled && Field<float>(f, "_timer") == 0 && Field<float>(f, "_currentTime") == .5f, "Hit resets timer");
        f.Die();
        Check(Field<bool>(f, "_isDead") && ReferenceEquals(Field<AnimationCurve>(f, "_currentCurve"), p.DeathCurve), "Die switches curve");
        Same(Field<float>(f, "_power"), .4f, "Die retains hit power");
        f.Hit(2);
        Same(Field<float>(f, "_power"), .4f, "dead ignores hit");
        f.Die();
        Same(Field<float>(f, "_timer"), 0, "dead ignores die");
        f.Reset();
        Check(
            !f.IsEnabled && !Field<bool>(f, "_isDead") && Field<float>(f, "_timer") == 1 && Field<float>(f, "_value") == 0,
            "Reset flags"
        );
        Same(Field<float>(f, "_currentTime"), 1.5f, "Reset retains duration");
        Same(Field<float>(f, "_power"), .4f, "Reset retains power");
        Set(f, "_profile", null);
        f.IsEnabled = true;
        Set(f, "_isDead", true);
        Throws<NullReferenceException>(f.Reset, "Reset failure");
        Check(!f.IsEnabled && !Field<bool>(f, "_isDead") && Field<float>(f, "_timer") == 1, "Reset partial effects before profile failure");
        var broken = new FastBlur(p);
        Set(broken, "_profile", null);
        Set(broken, "_timer", 3f);
        broken.IsEnabled = false;
        Throws<NullReferenceException>(() => broken.Hit(7), "Hit partial failure");
        Same(Field<float>(broken, "_timer"), 0, "Hit timer published before profile failure");
        Check(!broken.IsEnabled && Field<float>(broken, "_power") == 0, "Hit failure retains later fields");
        f = new FastBlur(p);
        f.Hit(1);
        Reset();
        Time.Delta = .25f;
        Invoke<object>(f, "UpdateTimer");
        Same(Field<float>(f, "_timer"), .25f, "timer addition");
        Same(Field<float>(f, "_value"), .5f, "curve normalized progress");
        Check(f.IsEnabled, "half progress enabled");
        Invoke<object>(f, "UpdateTimer");
        Check(!f.IsEnabled && Field<float>(f, "_value") == 1, "completion disables after curve");
        foreach (float x in Floats)
        {
            f = new FastBlur(p);
            Set(f, "_timer", x);
            Set(f, "_currentTime", 1f);
            Set(f, "_power", 1f);
            Reset();
            Time.Delta = 0;
            Invoke<object>(f, "UpdateTimer");
            float progress = Clamp(x + 0f);
            Same(Field<float>(f, "_value"), Clamp(progress), "Fast numeric progress");
            Check(f.IsEnabled == !(progress >= 1), "Fast ordered completion");
        }
        f = new FastBlur(p);
        f.Hit(1);
        Reset();
        Time.Delta = .2f;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "time.delta")
            {
                Set(f, "_timer", 99f);
                Set(f, "_currentTime", 2f);
            }
        };
        Invoke<object>(f, "UpdateTimer");
        Same(Field<float>(f, "_timer"), .2f, "old timer snapshotted before time callback");
        Same(Field<float>(f, "_value"), .1f, "duration reread after time callback");
        f = new FastBlur(p);
        f.Hit(1);
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "curve.evaluate")
                throw new Failure();
        };
        Throws<Failure>(() => Invoke<object>(f, "UpdateTimer"), "curve failure");
        Same(Field<float>(f, "_timer"), .1f, "timer retained on curve failure");
        Same(Field<float>(f, "_value"), 0, "value not published on curve failure");
    }

    private static void FastAndInventoryGraphs()
    {
        foreach (int count in new[] { -1, 0, 1, 3, 8 })
        {
            var p = FastProfile();
            Set(p, "_blurCount", count);
            var f = new FastBlur(p);
            Set(f, "_value", .7f);
            var c = Context();
            Reset();
            Check(Invoke<RenderResult>(f, "RenderInternal", c) == RenderResult.Execute, "Fast graph execute");
            Check(Calls("command.allocate.square").Length == 2, "Fast two fixed allocations");
            Check(Calls("command.blit.identifiers").Length == Math.Max(0, count) * 2, "Fast pair count");
            Check(Calls("command.release").Length == 2, "Fast release both");
            Check(ReferenceEquals(Calls("command.blit.texture.material")[0][3], p.Material), "Fast shared material");
            var ip = InventoryProfile();
            Set(ip, "_blurCount", count);
            var inv = new InventoryBlur(ip);
            Set(inv, "_value", .7f);
            c = Context();
            Reset();
            Check(Invoke<RenderResult>(inv, "RenderInternal", c) == RenderResult.Execute, "Inventory graph execute");
            Check(Calls("command.allocate.square").Length == 2, "Inventory two pool allocations");
            Check(Calls("command.blit.identifiers").Length == Math.Max(0, count) * 2, "Inventory pair count");
            Check(Calls("material.float").Length == 1 && Calls("command.float").Length == 0, "Inventory material value");
            Check(Calls("command.release").Length == 2, "Inventory release both");
        }
        foreach (float value in new[] { 0f, -0f, -.5f, float.Epsilon, float.NaN })
        {
            var f = new FastBlur(FastProfile());
            Set(f, "_value", value);
            Reset();
            Check(
                Invoke<RenderResult>(f, "RenderInternal", Context())
                    == (Mathf.Epsilon > Math.Abs(value) ? RenderResult.Skip : RenderResult.Execute),
                "Fast epsilon absolute ordered"
            );
            var i = new InventoryBlur(InventoryProfile());
            Set(i, "_value", value);
            Reset();
            Check(
                Invoke<RenderResult>(i, "RenderInternal", Context()) == (Mathf.Epsilon > value ? RenderResult.Skip : RenderResult.Execute),
                "Inventory raw epsilon ordered"
            );
        }
        var profile = FastProfile();
        Set(profile, "_blurCount", 5);
        var fast = new FastBlur(profile);
        Set(fast, "_value", .5f);
        var ctx = Context();
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.blit.identifiers")
                Set(profile, "_blurCount", 0);
        };
        Invoke<RenderResult>(fast, "RenderInternal", ctx);
        Check(Calls("command.blit.identifiers").Length == 2, "loop rereads count after pair");
        Reset();
        Boundary.Callback = s =>
        {
            if (s == "utils.engine:command.globaltexture")
                Set(fast, "_value", .9f);
        };
        Invoke<RenderResult>(fast, "RenderInternal", ctx);
        Same((float)Calls("command.float")[0][2], .9f, "value reread after global texture");
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.blit.texture.material")
                throw new Failure();
        };
        Throws<Failure>(() => Invoke<RenderResult>(fast, "RenderInternal", ctx), "Fast render failure");
        Check(Calls("command.release").Length == 0, "no invented cleanup on Fast failure");
        Reset();
        fast.Dispose();
        Check(Boundary.Calls.Count == 0, "Fast Dispose is empty");
        var inv2 = new InventoryBlur(InventoryProfile());
        Reset();
        inv2.Dispose();
        Check(Boundary.Calls.Count == 0, "Inventory Dispose is empty");
    }

    private static void InventoryState()
    {
        foreach (float time in Floats)
        foreach (bool enable in new[] { false, true })
        {
            var i = new InventoryBlur(InventoryProfile());
            i.Enable(time);
            if (!enable)
                i.Disable();
            Set(i, "_value", .4f);
            Reset();
            Time.Delta = .2f;
            Invoke<object>(i, "UpdateTimer");
            float delta = time > 0 ? .2f / time : 1;
            float expected = Clamp(enable ? .4f + delta : .4f - delta);
            if (!enable && Mathf.Epsilon > expected)
                expected = 0;
            Same(Field<float>(i, "_value"), expected, "Inventory timer edge");
            Check(i.IsEnabled == (enable || !(Mathf.Epsilon > expected)), "Inventory enabled completion");
            Check(Calls("time.delta").Length == (time > 0 ? 1 : 0), "Inventory time short circuit");
        }
        var x = new InventoryBlur(InventoryProfile());
        x.Enable(1);
        Set(x, "_value", .3f);
        x.Disable();
        Check(x.IsEnabled, "Disable preserves active fade");
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "time.delta")
            {
                x.Enable(2);
                Set(x, "_value", .5f);
            }
        };
        Invoke<object>(x, "UpdateTimer");
        Same(Field<float>(x, "_value"), .55f, "Inventory rereads time/enable/value after callback");
        x.Enable(0);
        Reset();
        Check(x.Render(Context()) == RenderResult.Execute && Field<float>(x, "_value") == 1, "zero duration enabling full render");
        x.Disable();
        Reset();
        Check(x.Render(null) == RenderResult.Skip && !x.IsEnabled, "zero duration disabling skips without context");
    }

    private static void KawaseGraphs()
    {
        var p = KawaseProfile();
        var k = new KawaseBlur(p);
        foreach (float x in Floats)
        {
            k.Intensity = x;
            Same(k.Intensity, Clamp(x), "Intensity clamp");
            k.Radius = x;
            Same(k.Radius, Clamp(x, 4), "Radius clamp");
        }
        foreach (int x in new[] { int.MinValue, -1, 0, 1, 2, 4, 8, 9, int.MaxValue })
        {
            k.Iterations = x;
            Check(k.Iterations == Math.Clamp(x, 1, 8), "Iterations clamp");
            k.Downsample = x;
            Check(k.Downsample == Math.Clamp(x, 1, 4), "Downsample clamp");
        }
        for (int count = 1; count <= 8; count++)
        {
            p = KawaseProfile();
            k = new KawaseBlur(p);
            k.Iterations = count;
            k.Radius = 2;
            k.Downsample = 4;
            var fc = new FeatureContext
            {
                Descriptor = new RenderTextureDescriptor
                {
                    width = 101,
                    height = 51,
                    depthBufferBits = 24,
                },
            };
            var ctx = Context(fc);
            Reset();
            Check(k.Render(ctx) == RenderResult.Execute, "Kawase execute");
            var allocations = Calls("command.allocate.descriptor");
            Check(allocations.Length == (count > 1 ? 2 : 1), "Kawase temporary count");
            var d = (RenderTextureDescriptor)allocations[0][2];
            Check(d.width == 25 && d.height == 12 && d.depthBufferBits == 0, "Kawase descriptor resize");
            Check(Calls("command.vector").Length == count, "Kawase step count");
            var steps = Calls("command.vector");
            for (int i = 0; i < count; i++)
            {
                var v = (Vector4)steps[i][2];
                Same(v.x, (i + .5f) * 2 / 25, "step x");
                Same(v.y, (i + .5f) * 2 / 12, "step y");
                Check(v.z == 0 && v.w == 0, "step zero components");
            }
            Check(Calls("command.blit.identifiers.pass").Length == count - 1, "Kawase pingpong count");
            Check(Calls("command.blit.texture.pass").Length == 2, "Kawase first/final pass");
            Check(
                (int)Calls("command.blit.texture.pass")[0][4] == 0 && (int)Calls("command.blit.texture.pass")[1][4] == 1,
                "Kawase pass indices"
            );
            Check(Calls("command.release").Length == allocations.Length, "Kawase exact releases");
        }
        k = new KawaseBlur(KawaseProfile());
        var c = Context();
        k.IsEnabled = false;
        Reset();
        Check(k.Render(null) == RenderResult.Skip && Boundary.Calls.Count == 0, "Kawase early enabled skip");
        k.IsEnabled = true;
        k.Intensity = 0;
        Check(k.Render(null) == RenderResult.Skip, "Kawase zero intensity skip");
        k.Intensity = 1;
        k.Radius = 0;
        Check(k.Render(null) == RenderResult.Skip, "Kawase zero radius skip");
        k.Radius = float.NaN;
        k.Intensity = float.NaN;
        Reset();
        Check(k.Render(c) == RenderResult.Execute, "Kawase NaN proceeds");
        k = new KawaseBlur(KawaseProfile());
        k.Iterations = 4;
        c = Context();
        Reset();
        var active = k;
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.allocate.descriptor" && Calls(op).Length == 1)
                active.Iterations = 1;
        };
        k.Render(c);
        Check(
            Calls("command.allocate.descriptor").Length == 2
                && Calls("command.blit.identifiers.pass").Length == 0
                && Calls("command.release").Length == 2,
            "snapshot releases while loop rereads"
        );
        k = new KawaseBlur(KawaseProfile());
        c = Context();
        Reset();
        IntegrationBoundary.Visiting = (op, args) =>
        {
            if (op == "command.vector")
                throw new Failure();
        };
        Throws<Failure>(() => k.Render(c), "Kawase step failure");
        Check(Calls("command.release").Length == 0, "Kawase no implicit cleanup");
        Reset();
        k.Dispose();
        Check(Field<Material>(k, "_material").Destroyed, "Kawase destroys owned material");
    }

    private static void MotionHistory()
    {
        var m = new MotionBlur(null, MotionProfile());
        Check(m.IsEnabled && m.VolumeValue.Current.Amount == .8f, "Motion initial VolumeValue");
        Check(Field<bool>(m, "_appliedEnabled"), "Motion applied initial flag");
        var c = Context();
        Reset();
        m.Render(c);
        var rt = Field<RenderTexture>(m, "_accumTexture");
        Check(rt && rt.width == 80 && rt.height == 40 && rt.Format == RenderTextureFormat.Default, "Motion accumulation descriptor");
        Check(
            Calls("command.blit.texture").Length == 2 && Calls("command.blit.texture.material").Length == 1,
            "Motion history initialize+update+copy"
        );
        Same((float)Calls("material.float")[0][2], 1 - .8f, "Motion inverse amount");
        Check(rt.name == "MotionBlur RT", "Motion name");
        Reset();
        m.Render(c);
        Check(Calls("command.blit.texture").Length == 1, "Motion retained history no initial copy");
        m.IsEnabled = false;
        Check(
            !m.IsEnabled && !Field<bool>(m, "_appliedEnabled") && ReferenceEquals(rt, Field<RenderTexture>(m, "_accumTexture")),
            "disable retains history"
        );
        m.IsEnabled = true;
        Check(
            rt.Destroyed && Field<RenderTexture>(m, "_accumTexture") == null && Field<bool>(m, "_appliedEnabled"),
            "re-enable clears history"
        );
        Reset();
        m.Render(c);
        rt = Field<RenderTexture>(m, "_accumTexture");
        c.Source.width = 90;
        Reset();
        m.Render(c);
        Check(rt.Destroyed && Field<RenderTexture>(m, "_accumTexture").width == 90, "resize recreates history");
        rt = Field<RenderTexture>(m, "_accumTexture");
        m.IsEnabled = false;
        Reset();
        Boundary.Callback = s =>
        {
            if (s == "texture.release")
                throw new Failure();
        };
        Throws<Failure>(() => m.IsEnabled = true, "reenable release failure");
        Check(
            m.IsEnabled && !Field<bool>(m, "_appliedEnabled") && ReferenceEquals(rt, Field<RenderTexture>(m, "_accumTexture")),
            "release failure preserves history/applied state after VolumeValue commit"
        );
        Reset();
        m.Dispose();
        Check(
            Field<RenderTexture>(m, "_accumTexture") == null && Field<Material>(m, "_material").Destroyed,
            "Motion Dispose releases owned resources"
        );
        m.VolumeValue.Baseline = new MotionBlurSettings { Enabled = false, Amount = .4f };
        Check(!m.IsEnabled, "disposed value remains usable without callback");
        m = new MotionBlur(null, MotionProfile());
        c = Context();
        Reset();
        Boundary.Callback = s =>
        {
            if (s == "name.set:MotionBlur RT")
                throw new Failure();
        };
        Throws<Failure>(() => m.Render(c), "name failure");
        Check(
            Field<RenderTexture>(m, "_accumTexture") != null && Calls("command.blit.texture").Length == 0,
            "new history published before name failure"
        );
        Reset();
        m.Render(c);
        Check(Calls("command.blit.texture").Length == 1, "retry retains partially configured history");
        m = new MotionBlur(null, MotionProfile());
        c = Context();
        Reset();
        Boundary.Callback = s =>
        {
            if (s.StartsWith("texture.ctor:"))
                throw new Failure();
        };
        Throws<Failure>(() => m.Render(c), "allocation failure");
        Check(Field<RenderTexture>(m, "_accumTexture") == null, "allocation failure prevents publication");
    }

    private static void Main()
    {
        ProfilesAndDefaults();
        Settings();
        FastState();
        FastAndInventoryGraphs();
        InventoryState();
        KawaseGraphs();
        MotionHistory();
        Console.WriteLine("RENDERSTACK_BLUR_CHAIN_OK checks=" + checks);
    }
}
