using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private sealed class Failure : Exception { }

    private sealed class HelperProbe : ColorCorrectionHelper { }

    private static int checks;

    private static void Check(bool ok, string label)
    {
        checks++;
        if (!ok)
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
            checks++;
            return e;
        }
        throw new Exception("Expected " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Find(Type type, string name)
    {
        for (Type t = type; t != null; t = t.BaseType)
        {
            var f = t.GetField(
                name,
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly
            );
            if (f != null)
                return f;
        }
        throw new Exception(name);
    }

    private static T Get<T>(object target, string name) => (T)Find(target.GetType(), name).GetValue(target);

    private static void Set(object target, string name, object value) => Find(target.GetType(), name).SetValue(target, value);

    private static object Call(object target, string name, params object[] arguments)
    {
        try
        {
            return target.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, arguments);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static int CurveHash(AnimationCurve curve)
    {
        try
        {
            return (int)
                typeof(ColorCorrectionHelper)
                    .GetMethod("GetCurveHash", BindingFlags.NonPublic | BindingFlags.Static)
                    .Invoke(null, new object[] { curve });
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static void InvokeCtor<T>(T target, Type[] types, params object[] arguments)
    {
        var ctor = typeof(T).GetConstructor(types);
        var method = new DynamicMethod("ActualCtor", typeof(void), new[] { typeof(T), typeof(object[]) }, typeof(Program).Module, true);
        var il = method.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        for (int i = 0; i < types.Length; i++)
        {
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Ldc_I4, i);
            il.Emit(OpCodes.Ldelem_Ref);
            il.Emit(types[i].IsValueType ? OpCodes.Unbox_Any : OpCodes.Castclass, types[i]);
        }
        il.Emit(OpCodes.Call, ctor);
        il.Emit(OpCodes.Ret);
        ((Action<T, object[]>)method.CreateDelegate(typeof(Action<T, object[]>)))(target, arguments);
    }

    private static bool Bits(float a, float b) => BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private static void Float(float a, float b, string label) => Check(Bits(a, b), label);

    private static void Near(float a, double b, double tolerance, string label) =>
        Check(
            double.IsNaN(b) ? float.IsNaN(a)
                : double.IsInfinity(b) ? a == (float)b
                : Math.Abs(a - b) <= tolerance,
            label + " got=" + a + " expected=" + b
        );

    private static object[][] Calls(string name) => ColorBoundary.Calls.Where(c => c.Name == name).Select(c => c.Arguments).ToArray();

    private static object[][] Engine(string name) =>
        RenderUtilsBoundary.Calls.Where(c => c.Operation == name).Select(c => c.Arguments).ToArray();

    private static void Reset() => ColorBoundary.Reset();

    private static RgbCurves Curves(float r = .2f, float g = .5f, float b = .8f) =>
        new(new(_ => r, "red"), new(_ => g, "green"), new(_ => b, "blue"));

    private static ColorCorrectionProfile Profile(ECorrectionMode mode = ECorrectionMode.None)
    {
        var p = new ColorCorrectionProfile();
        Set(p, "_shader", new Shader());
        Set(p, "_mode", mode);
        return p;
    }

    private static ColorCorrectionSettings Neutral() =>
        new()
        {
            Enabled = true,
            Contrast = 1f,
            Gamma = 1f,
            Saturation = 1f,
            ColorFilter = Color.white,
        };

    private static ImageEffectContext Context() =>
        new()
        {
            CommandBuffer = new(),
            Source = new RenderTexture(8, 4, 0, RenderTextureFormat.ARGB32),
            Destination = new RenderTexture(8, 4, 0, RenderTextureFormat.ARGB32),
        };

    private static void Current(ColorCorrection effect, ColorCorrectionSettings value) => effect.VolumeValue.Baseline = value;

    private static int Id(string name) => ColorBoundary.Id(name);

    private static float UploadedFloat(ColorCorrection effect, string name) =>
        (float)Get<MaterialPropertyBlock>(effect, "_propertyBlock").Values[Id(name)];

    private static int PrimitiveHash(float value)
    {
        int bits = BitConverter.SingleToInt32Bits(value);
        uint test = unchecked((uint)(bits - 1)) & 0x7fffffffU;
        return test >= 0x7f800000U ? bits & 0x7f800000 : bits;
    }

    private static int KeyHash(int seed, Keyframe k)
    {
        unchecked
        {
            int h = seed;
            foreach (float f in new[] { k.time, k.value, k.inTangent, k.outTangent, k.inWeight, k.outWeight })
                h = h * 31 + PrimitiveHash(f);
            return h * 31 + (int)k.weightedMode;
        }
    }

    private static void DefaultsAndConstructors()
    {
        Reset();
        var p = Profile();
        Check(p.IsEnabled && p.EnableAdjustments, "profile base enabled and adjustments default");
        Float(p.Contrast, 1, "contrast default");
        Float(p.Gamma, 1, "gamma default");
        Float(p.Saturation, 1, "saturation default");
        Check(
            !ReferenceEquals(p.RedChannel, p.GreenChannel) && !ReferenceEquals(p.GreenChannel, p.BlueChannel),
            "three distinct Linear allocations"
        );
        Check(
            Calls("curve.linear").Length == 3 && Calls("scriptable.ctor").Length == 1,
            "linear defaults precede actual profile base constructor"
        );
        Float(p.ColorFilter.r, 1, "white r");
        Float(p.ColorFilter.a, 1, "white alpha");
        Check(
            p.Lift.Equals(default(Vector4)) && p.GammaWheel.Equals(default(Vector4)) && p.Gain.Equals(default(Vector4)),
            "wheel zero defaults"
        );
        Check(p.EffectType == typeof(ColorCorrection), "actual generic effect type forwarding");
        Check(p.Create(null) is ColorCorrection, "actual generic factory forwards context/profile");
        new HelperProbe();
        var wheel = new ColorCorrectionWheelAttribute();
        Check(!wheel.applyToCollection && wheel.order == 0, "actual attribute base constructor boundary");
        for (int fail = 1; fail <= 3; fail++)
        {
            var target = (ColorCorrectionProfile)RuntimeHelpers.GetUninitializedObject(typeof(ColorCorrectionProfile));
            int n = 0;
            Reset();
            Boundary.Callback = op =>
            {
                if (op == "color:curve.linear" && ++n == fail)
                {
                    Check(!Get<bool>(target, "_enableAdjustments"), "profile flags not written before curve failure");
                    throw new Failure();
                }
            };
            Throws<Failure>(() => InvokeCtor(target, Type.EmptyTypes), "profile curve default failure");
            Check(
                (target.RedChannel != null) == (fail > 1) && (target.GreenChannel != null) == (fail > 2) && target.BlueChannel == null,
                "profile curve publication prefix"
            );
            Check(Calls("scriptable.ctor").Length == 0, "base not called after curve failure");
        }
        Reset();
        var source = Profile();
        Set(source, "_enableAdjustments", false);
        Set(source, "_brightness", .8f);
        Set(source, "_contrast", .3f);
        Set(source, "_gamma", 4f);
        Set(source, "_saturation", 1.7f);
        Set(source, "_temperature", 30f);
        Set(source, "_tint", -20f);
        Set(source, "_hueShift", 45f);
        Set(source, "_colorFilter", new Color(.2f, .3f, .4f, .5f));
        Set(source, "_lift", new Vector4(1, 1, 1, 1));
        var effect = new ColorCorrection(null, source);
        var initial = effect.VolumeValue.Current;
        Check(
            initial.Contrast == 1
                && initial.Gamma == 1
                && initial.Saturation == 1
                && initial.Brightness == 0
                && initial.Temperature == 0
                && initial.Tint == 0
                && initial.HueShift == 0
                && initial.Lift.Equals(default(Vector4))
                && initial.ColorFilter.Equals(Color.white),
            "disabled profile adjustments neutralize full grading group"
        );
        Check(
            Get<bool>(effect, "_curvesDirty") && !Get<bool>(effect, "_currentDirty") && Get<Color[]>(effect, "_curvePixels") == null,
            "constructor flags and lazy storage"
        );
        foreach (string failure in new[] { "color:material.ctor", "color:block.ctor" })
        {
            var target = (ColorCorrection)RuntimeHelpers.GetUninitializedObject(typeof(ColorCorrection));
            Reset();
            Boundary.Callback = op =>
            {
                if (op == failure)
                    throw new Failure();
            };
            Throws<Failure>(
                () => InvokeCtor(target, new[] { typeof(ImageEffectContext), typeof(ColorCorrectionProfile) }, null, source),
                failure
            );
            Check(
                target.VolumeValue != null && Get<RgbCurves>(target, "_curves").Equals(initial.Curves),
                "value and curves published before engine allocation"
            );
            Check(
                Get<MaterialPropertyBlock>(target, "_propertyBlock") == null,
                "property block publishes only after successful constructor"
            );
            Check(
                (Get<Material>(target, "_material") != null) == (failure == "color:block.ctor"),
                "material publication precedes block allocation"
            );
            Check(Get<Delegate>(target.VolumeValue, "m_CurrentChanged") != null, "current subscription precedes engine allocation");
        }
        Reset();
        var bad = Profile(ECorrectionMode.Lut2D);
        var failed = (ColorCorrection)RuntimeHelpers.GetUninitializedObject(typeof(ColorCorrection));
        var error = Throws<InvalidOperationException>(
            () => InvokeCtor(failed, new[] { typeof(ImageEffectContext), typeof(ColorCorrectionProfile) }, null, bad),
            "missing LUT during value normalization"
        );
        Check(
            error.Message == "Color correction LUT is missing"
                && failed.VolumeValue == null
                && Calls("material.ctor").Length == 0
                && Calls("block.ctor").Length == 0
                && Get<bool>(failed, "_curvesDirty"),
            "normalization failure happens before value publication"
        );
        Reset();
        var dead = Profile();
        dead.Destroyed = true;
        Check(new ColorCorrection(null, dead).IsEnabled, "constructor validates raw profile reference, not Unity liveness");
        Reset();
        var absent = (ColorCorrection)RuntimeHelpers.GetUninitializedObject(typeof(ColorCorrection));
        Throws<NullReferenceException>(
            () => InvokeCtor(absent, new[] { typeof(ImageEffectContext), typeof(ColorCorrectionProfile) }, null, null),
            "null profile"
        );
        Check(Get<bool>(absent, "_curvesDirty") && absent.VolumeValue == null, "instance dirty initializer before null profile read");
    }

    private static void SettingsAndMath()
    {
        float negativeZero = BitConverter.Int32BitsToSingle(unchecked((int)0x80000000));
        float nan = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC01234));
        foreach (
            float f in new[]
            {
                float.NegativeInfinity,
                -200f,
                -1f,
                negativeZero,
                0f,
                float.Epsilon,
                .25f,
                1f,
                2f,
                10f,
                200f,
                float.PositiveInfinity,
                nan,
            }
        )
        {
            var s = Neutral();
            s.Brightness = s.Contrast = s.Gamma = s.Saturation = s.Temperature = s.Tint = s.HueShift = f;
            s.Lift = s.GammaWheel = s.Gain = new Vector4(f, f, f, f);
            ColorCorrectionSettings.Normalize(ref s);
            float Clamp(float x, float low, float high) =>
                x < low ? low
                : x > high ? high
                : x;
            Float(s.Brightness, Clamp(f, -1, 1), "brightness normalization");
            Float(s.Contrast, Clamp(f, 0, 2), "contrast normalization");
            Float(s.Gamma, Clamp(f, .1f, 5), "gamma normalization");
            Float(s.Saturation, Clamp(f, 0, 2), "saturation normalization");
            Float(s.Temperature, Clamp(f, -100, 100), "temperature normalization");
            Float(s.Tint, Clamp(f, -100, 100), "tint normalization");
            Float(s.HueShift, Clamp(f, -180, 180), "hue normalization");
            foreach (var v in new[] { s.Lift, s.GammaWheel, s.Gain })
            foreach (float c in new[] { v.x, v.y, v.z, v.w })
                Float(c, Clamp(f, -1, 1), "all wheel components normalized");
        }
        var missing = Neutral();
        missing.Mode = ECorrectionMode.Lut2D;
        missing.Brightness = 50;
        Throws<InvalidOperationException>(() => ColorCorrectionSettings.Normalize(ref missing), "LUT validation first");
        Float(missing.Brightness, 50, "invalid LUT cannot partially clamp");
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, 1, true);
        texture.Destroyed = true;
        missing.Lut = texture;
        Throws<InvalidOperationException>(() => ColorCorrectionSettings.Normalize(ref missing), "destroyed LUT rejected");
        texture.Destroyed = false;
        ColorCorrectionSettings.Normalize(ref missing);
        Float(missing.Brightness, 1, "live LUT permits normalization");
        var a = Neutral();
        a.Brightness = nan;
        var b = a;
        Check(a.Equals(b), "scalar NaNs equal");
        a.Lift = new(nan, 0, 0, 0);
        b = a;
        Check(!a.Equals(b), "wheel equality rejects NaN");
        a = Neutral();
        a.ColorFilter = new(nan, 1, 1, nan);
        b = a;
        Check(a.Equals(b), "Color typed equality accepts NaNs");
        a = Neutral();
        a.Lut = texture;
        b = a;
        texture.Destroyed = true;
        Check(a.Equals(b), "LUT equality uses raw same reference");
        b.Lut = null;
        Check(!a.Equals(b), "destroyed LUT differs from raw null");
        var neutral = Neutral();
        neutral.Mode = (ECorrectionMode)99;
        neutral.Enabled = false;
        neutral.ColorFilter.a = nan;
        Check(ColorCorrectionMath.IsNeutral(in neutral), "grading neutrality ignores mode/enabled/filter alpha");
        Check(ColorCorrectionHelper.AreAdjustmentsNeutral(negativeZero, 1, 1, 1), "negative zero adjustment neutral");
        Check(ColorCorrectionHelper.AreAdjustmentsNeutral(0, MathF.BitIncrement(1), 1, 1), "relative approximate equality");
        Check(!ColorCorrectionHelper.AreAdjustmentsNeutral(nan, 1, 1, 1), "NaN adjustment nonneutral");
        foreach (int component in Enumerable.Range(0, 4))
        {
            var s = Neutral();
            Vector4 v = default;
            if (component == 0)
                v.x = 1e-5f;
            if (component == 1)
                v.y = 1e-5f;
            if (component == 2)
                v.z = 1e-5f;
            if (component == 3)
                v.w = 1e-5f;
            s.Lift = v;
            Check(!ColorCorrectionMath.IsNeutral(in s), "strict squared-vector equality boundary");
            if (component == 0)
                v.x = MathF.BitDecrement(v.x);
            if (component == 1)
                v.y = MathF.BitDecrement(v.y);
            if (component == 2)
                v.z = MathF.BitDecrement(v.z);
            if (component == 3)
                v.w = MathF.BitDecrement(v.w);
            s.Lift = v;
            Check(ColorCorrectionMath.IsNeutral(in s), "vector equality just below boundary");
        }
        foreach (float x in new[] { -2f, -1f, 0f, .2f, 1f, 2f })
        foreach (float y in new[] { -1f, 0f, .6f, 1f })
        foreach (float z in new[] { 0f, .5f, 1f })
        foreach (float w in new[] { -.5f, 0f, .5f })
        {
            var wheel = new Vector4(x, y, z, w);
            var lift = ColorCorrectionMath.ToLift(wheel);
            var gain = ColorCorrectionMath.ToGain(wheel);
            var inv = ColorCorrectionMath.ToInverseGamma(wheel);
            double l = (double)y * .7152 + (double)x * .2126 + (double)z * .0722;
            foreach (var row in new[] { (lift.x, x), (lift.y, y), (lift.z, z) })
                Near(row.Item1, row.Item2 - l + w, 3e-7, "independent luminance lift");
            foreach (var row in new[] { (gain.x, x), (gain.y, y), (gain.z, z) })
                Near(row.Item1, row.Item2 - l + w + 1, 4e-7, "independent gain");
            foreach (var row in new[] { (inv.x, gain.x), (inv.y, gain.y), (inv.z, gain.z) })
                Near(row.Item1, 1.0 / Math.Max(row.Item2, .001f), .00015, "inverse gamma finite reciprocal/cap");
            Float(lift.w, 0, "lift alpha");
            Float(gain.w, 0, "gain alpha");
            Float(inv.w, 0, "inverse alpha");
        }
        var balanced = ColorCorrectionMath.ColorBalance(0, 0);
        Near(balanced.x, 1, 3e-6, "neutral D65 L");
        Near(balanced.y, 1, 3e-6, "neutral D65 M");
        Near(balanced.z, 1, 3e-6, "neutral D65 S");
        Float(balanced.w, 0, "white balance alpha");
        foreach (
            float temperature in new[]
            {
                -100f,
                -65f,
                -1f,
                negativeZero,
                0f,
                1f,
                65f,
                100f,
                nan,
                float.PositiveInfinity,
                float.NegativeInfinity,
            }
        )
        foreach (float tint in new[] { -100f, 0f, 100f, nan })
        {
            var v = ColorCorrectionMath.ColorBalance(temperature, tint);
            Check(
                !float.IsNaN(v.x) && !float.IsNaN(v.y) && !float.IsNaN(v.z) && v.x >= 0 && v.y >= 0 && v.z >= 0,
                "white-balance denominator floors retain finite/nonnegative channels"
            );
            Float(v.w, 0, "whitebalance w always zero");
        }
    }

    private static void Hashing()
    {
        Reset();
        Check(CurveHash(null) == 0 && Calls("curve.length").Length == 0, "null curve hash boundary");
        var curve = new AnimationCurve(_ => 0);
        Check(CurveHash(curve) == 527, "empty curve hash");
        int[] words =
        {
            0,
            unchecked((int)0x80000000),
            1,
            -1,
            0x3F800000,
            0x7F800000,
            unchecked((int)0xFF800000),
            0x7F800001,
            0x7FC12345,
            unchecked((int)0xFFC01234),
        };
        foreach (int word in words)
        {
            float f = BitConverter.Int32BitsToSingle(word);
            var key = new Keyframe(f, -f)
            {
                inTangent = f,
                outTangent = -f,
                inWeight = f,
                outWeight = -f,
                weightedMode = (WeightedMode)word,
            };
            curve.Keys = new[] { key };
            Check(CurveHash(curve) == KeyHash(528, key), "independent original float bit hash and weighted mode order");
        }
        curve.Keys = new[] { new Keyframe(0, 1), new Keyframe(1, 2) };
        Reset();
        int lengths = 0;
        Boundary.Callback = op =>
        {
            if (op == "color:curve.length" && ++lengths == 2)
                curve.Keys = new[] { curve.Keys[0] };
        };
        Check(CurveHash(curve) == KeyHash(529, curve.Keys[0]), "hash retains seed initial length but rereads live loop length");
        Check(Calls("curve.key").Length == 1, "shortened live curve loop");
        Reset();
        var profile = Profile();
        var red = profile.RedChannel;
        var green = new AnimationCurve(_ => 0) { Keys = new[] { new Keyframe(7, 8) } };
        bool changed = false;
        Boundary.Callback = op =>
        {
            if (op == "color:curve.key" && !changed)
            {
                changed = true;
                Set(profile, "_greenChannel", green);
            }
        };
        int result = ColorCorrectionHelper.GetCurvesHash(profile);
        Boundary.Callback = null;
        int expected = unchecked(((527 + CurveHash(red)) * 31 + CurveHash(green)) * 31 + CurveHash(profile.BlueChannel));
        Check(result == expected, "profile curve references read after prior channel callback");
        Throws<NullReferenceException>(() => ColorCorrectionHelper.GetCurvesHash(null), "null profile hash");
        Throws<NullReferenceException>(() => ColorCorrectionHelper.AreAdjustmentsNeutral(null), "null profile neutrality");
    }

    private static void RenderAndCurves()
    {
        var context = Context();
        var p = Profile();
        var e = new ColorCorrection(null, p);
        Reset();
        Check(e.Render(context) == RenderResult.Execute, "none mode result");
        Check(
            Calls("block.clear").Length == 1 && Calls("block.texture").Length == 0 && Calls("curve.evaluate").Length == 0,
            "none mode keeps curve allocation lazy"
        );
        Float(UploadedFloat(e, "_UseAdjustments"), 0, "neutral adjustments flag");
        Float(UploadedFloat(e, "_UseColorGrading"), 0, "neutral grading flag");
        Check(Engine("command.drawprocedural").Length == 1, "actual procedural utility executes draw boundary");
        var value = e.VolumeValue.Baseline;
        value.Mode = (ECorrectionMode)98;
        Current(e, value);
        Reset();
        Throws<ArgumentOutOfRangeException>(() => e.Render(context), "invalid mode");
        Check(
            Calls("block.clear").Length == 1 && Engine("command.drawprocedural").Length == 0,
            "invalid mode clears block before throwing"
        );
        value.Mode = ECorrectionMode.None;
        value.HueShift = 180;
        value.ColorFilter = new(.4f, .5f, .6f, .7f);
        Current(e, value);
        Reset();
        e.Render(context);
        Float(UploadedFloat(e, "_UseWheels"), 0, "no wheels flag");
        Float(UploadedFloat(e, "_HueShift"), .5f, "hue turns");
        Check(Calls("block.vector").Length == 4, "all three wheel vectors uploaded even with wheels disabled");
        Float(UploadedFloat(e, "_UseWhiteBalance"), 0, "whitebalance disabled");
        Check(
            !Get<MaterialPropertyBlock>(e, "_propertyBlock").Values.ContainsKey(Id("_ColorBalance")),
            "whitebalance vector skipped only when neutral"
        );
        value.Temperature = 20;
        value.Tint = -10;
        value.Lift = new(.2f, 0, 0, .1f);
        Current(e, value);
        Reset();
        e.Render(context);
        Float(UploadedFloat(e, "_UseWheels"), 1, "wheels flag");
        Float(UploadedFloat(e, "_UseWhiteBalance"), 1, "whitebalance flag");
        Check(Calls("block.vector").Length == 5, "whitebalance plus all grading vectors");
        value = Neutral();
        value.Curves = Curves(-1, 2, float.NaN);
        value.Mode = ECorrectionMode.Curves;
        Current(e, value);
        Reset();
        e.Render(context);
        var texture = Get<Texture2D>(e, "_curvesTexture");
        Check(
            texture.Format == TextureFormat.RGBA32
                && texture.Linear
                && !texture.Mips
                && texture.wrapMode == TextureWrapMode.Clamp
                && texture.filterMode == FilterMode.Bilinear
                && texture.hideFlags == HideFlags.HideAndDontSave,
            "cold texture exact format/settings"
        );
        Check(texture.Uploaded.Length == 256 && Calls("curve.evaluate").Length == 768, "256 RGB samples");
        foreach (var pixel in texture.Uploaded)
        {
            Float(pixel.r, -1, "unclamped curve red");
            Float(pixel.g, 2, "unclamped curve green");
            Check(float.IsNaN(pixel.b), "unclamped curve NaN");
            Float(pixel.a, 1, "curve alpha");
        }
        Check(Calls("texture2d.apply").Single()[1] is false && Calls("texture2d.apply").Single()[2] is false, "curve Apply false false");
        Check(!Get<bool>(e, "_curvesDirty"), "dirty cleared only after upload");
        Reset();
        e.Render(context);
        Check(Calls("curve.evaluate").Length == 0, "clean curves skip regeneration");
        value = e.VolumeValue.Baseline;
        value.Saturation = 1.3f;
        Current(e, value);
        Reset();
        e.Render(context);
        Check(Calls("curve.evaluate").Length == 0, "noncurve current event does not dirty texture");
        var replacement = Curves(.8f, .9f, 1.1f);
        bool fired = false;
        value.Curves = Curves(.1f, .2f, .3f);
        Current(e, value);
        Reset();
        Boundary.Callback = op =>
        {
            if (op == "color:curve.evaluate" && !fired)
            {
                fired = true;
                Set(e, "_curves", replacement);
            }
        };
        e.Render(context);
        Boundary.Callback = null;
        texture = Get<Texture2D>(e, "_curvesTexture");
        Float(texture.Uploaded[0].r, .1f, "captured first red");
        Float(texture.Uploaded[0].g, .9f, "live green after callback");
        Float(texture.Uploaded[0].b, 1.1f, "live blue after callback");
        Float(texture.Uploaded[1].r, .8f, "live next red");
        Set(e, "_curvesDirty", true);
        var captured = Get<Color[]>(e, "_curvePixels");
        var diverted = new Color[256];
        fired = false;
        Reset();
        Boundary.Callback = op =>
        {
            if (op == "color:curve.evaluate" && !fired)
            {
                fired = true;
                Set(e, "_curvePixels", diverted);
            }
        };
        Call(e, "UpdateCurveTextureIfNeeded");
        Boundary.Callback = null;
        Float(captured[0].r, .8f, "periteration array captured before callbacks");
        Float(diverted[0].a, 0, "replacement lacks first sample");
        Float(diverted[1].a, 1, "next iteration rereads array");
        Set(e, "_curvesDirty", true);
        Reset();
        Boundary.Callback = op =>
        {
            if (op == "color:texture2d.apply")
                throw new Failure();
        };
        Throws<Failure>(() => Call(e, "UpdateCurveTextureIfNeeded"), "curve apply failure");
        Check(Get<bool>(e, "_curvesDirty"), "failed apply retains dirty");
        Reset();
        var newTex = new Texture2D(3, 3, TextureFormat.RGBA32, 1, true);
        bool rebound = false;
        Boundary.Callback = op =>
        {
            if (op == "width.get" && !rebound)
            {
                rebound = true;
                Set(e, "_curvesTexture", newTex);
                Set(e, "_curvePixels", new Color[1]);
            }
        };
        Call(e, "UpdateCurveTextureIfNeeded");
        Boundary.Callback = null;
        Check(
            ReferenceEquals(Calls("texture2d.setpixels").Single()[0], texture)
                && ReferenceEquals(Calls("texture2d.apply").Single()[0], newTex),
            "upload captures texture but Apply rereads field"
        );
        Check(((Color[])Calls("texture2d.setpixels").Single()[5]).Length == 256, "upload array captured before width getter");
        value = Neutral();
        value.Mode = ECorrectionMode.Curves;
        value.Curves = Curves(.1f, .2f, .3f);
        Current(e, value);
        Reset();
        fired = false;
        Boundary.Callback = op =>
        {
            if (op == "color:block.clear" && !fired)
            {
                fired = true;
                var live = e.VolumeValue.Baseline;
                live.Mode = ECorrectionMode.None;
                live.Brightness = .75f;
                Current(e, live);
            }
        };
        e.Render(context);
        Boundary.Callback = null;
        Check(Engine("material.enable").Any(a => (string)a[1] == "Curves"), "mode snapshot survives block-clear reentry");
        Float(UploadedFloat(e, "_UseAdjustments"), 0, "whole settings snapshot survives current replacement");
        Reset();
        var lut = new Texture2D(2, 2, TextureFormat.RGBA32, 1, true);
        value.Mode = ECorrectionMode.Lut2D;
        value.Lut = lut;
        Current(e, value);
        e.Render(context);
        Check(ReferenceEquals(Calls("block.texture").Last()[2], lut), "LUT passed through without conversion");
        Check(
            e.Mode == ECorrectionMode.Lut2D && ReferenceEquals(e.LutTexture, lut) && e.Curves.Equals(value.Curves),
            "actual current getters"
        );
        e.IsEnabled = false;
        Check(!e.IsEnabled && !e.VolumeValue.Baseline.Enabled, "enabled setter uses actual baseline");
    }

    private static void Lifetime()
    {
        var e = new ColorCorrection(null, Profile(ECorrectionMode.Curves));
        e.Render(Context());
        var material = Get<Material>(e, "_material");
        var texture = Get<Texture2D>(e, "_curvesTexture");
        var pixels = Get<Color[]>(e, "_curvePixels");
        e.VolumeValue.CurrentChanged += () => throw new Exception("must clear");
        Reset();
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:") || op.StartsWith("destroy.immediate:"))
                Check(Get<Delegate>(e.VolumeValue, "m_CurrentChanged") == null, "value events cleared before destruction");
        };
        e.Dispose();
        Check(
            material.Destroyed
                && texture.Destroyed
                && Get<Color[]>(e, "_curvePixels") == null
                && ReferenceEquals(Get<Material>(e, "_material"), material)
                && ReferenceEquals(Get<Texture2D>(e, "_curvesTexture"), texture),
            "dispose destroys then clears pixels while retaining handles"
        );
        var failing = new ColorCorrection(null, Profile(ECorrectionMode.Curves));
        failing.Render(Context());
        pixels = Get<Color[]>(failing, "_curvePixels");
        Reset();
        Boundary.Callback = op =>
        {
            if (op.StartsWith("destroy:") || op.StartsWith("destroy.immediate:"))
                throw new Failure();
        };
        Throws<Failure>(() => failing.Dispose(), "first destroy failure");
        Check(
            Get<Delegate>(failing.VolumeValue, "m_CurrentChanged") == null
                && ReferenceEquals(Get<Color[]>(failing, "_curvePixels"), pixels)
                && !Get<Texture2D>(failing, "_curvesTexture").Destroyed,
            "destroy failure prevents following effects"
        );
        Reset();
    }

    private static void Main()
    {
        RuntimeHelpers.RunClassConstructor(typeof(ColorCorrection).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(RenderStackUtils).TypeHandle);
        DefaultsAndConstructors();
        Reset();
        SettingsAndMath();
        Reset();
        Hashing();
        Reset();
        RenderAndCurves();
        Reset();
        Lifetime();
        Console.WriteLine("RENDERSTACK_COLOR_GRADING_OK checks=" + checks);
    }
}
