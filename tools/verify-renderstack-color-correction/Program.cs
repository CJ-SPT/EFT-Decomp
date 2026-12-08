using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using ImageEffects.BcgStructure;
using ImageEffects.ColorCorrectionCurvesStructure;
using ImageEffects.ColorCorrectionLutStructure;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string label)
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
        throw new Exception("Expected " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Find(Type type, string name)
    {
        for (Type t = type; t != null; t = t.BaseType)
        {
            FieldInfo f = t.GetField(
                name,
                BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic
            );
            if (f != null)
                return f;
        }
        throw new Exception("Missing field " + name);
    }

    private static T Get<T>(object value, string name) => (T)Find(value.GetType(), name).GetValue(value);

    private static void Set(object value, string name, object field) => Find(value.GetType(), name).SetValue(value, field);

    private static object Call(Type type, object value, string name, params object[] arguments)
    {
        try
        {
            return type.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Invoke(value, arguments);
        }
        catch (TargetInvocationException error) when (error.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }

    private static bool Same(float a, float b) => BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private static void Float(float a, float b, string label) => Check(Same(a, b), label);

    private static object[][] Calls(string name) => ColorBoundary.Calls.Where(c => c.Name == name).Select(c => c.Arguments).ToArray();

    private static ColorCorrectionLutProfile LutProfile(Texture2D texture)
    {
        ColorCorrectionLutProfile p = new();
        Set(p, "_shader", new Shader());
        Set(p, "_twoDLookupTex", texture);
        return p;
    }

    private static ColorCorrectionCurvesProfile CurvesProfile(RgbCurves curves)
    {
        ColorCorrectionCurvesProfile p = new();
        Set(p, "_simpleColorCorrectionCurvesShader", new Shader());
        Set(p, "_redChannel", curves.Red);
        Set(p, "_greenChannel", curves.Green);
        Set(p, "_blueChannel", curves.Blue);
        return p;
    }

    private static BrightnessContrastGammaProfile BcgProfile()
    {
        BrightnessContrastGammaProfile p = new();
        Set(p, "_shader", new Shader());
        return p;
    }

    private static ImageEffectContext Context() =>
        new()
        {
            CommandBuffer = new CommandBuffer(),
            Source = new RenderTexture(8, 8, 0, RenderTextureFormat.ARGB32),
            Destination = new RenderTexture(8, 8, 0, RenderTextureFormat.ARGB32),
        };

    private static Texture2D Strip(int n, int extra = 0)
    {
        Texture2D t = new(n * n + extra, n, TextureFormat.ARGB32, false, false) { name = "strip" };
        t.Pixels = Enumerable.Range(0, n * (n * n + extra)).Select(i => new Color(i, -i, i + .25f, .5f)).ToArray();
        return t;
    }

    private static Texture3D Convert(Texture2D texture) => (Texture3D)Call(typeof(ColorCorrectionLut), null, "Convert", texture);

    private static bool Dimensions(Texture2D texture) => (bool)Call(typeof(ColorCorrectionLut), null, "ValidDimensions", texture);

    private static AnimationCurve Constant(float value, string label) => new(_ => value, label);

    private static RgbCurves Curves(float r = .2f, float g = .5f, float b = .8f) =>
        new(Constant(r, "red"), Constant(g, "green"), Constant(b, "blue"));

    private static void InvokeConstructor<T>(T target, Type[] types, params object[] args)
    {
        ConstructorInfo ctor = typeof(T).GetConstructor(types);
        DynamicMethod call = new("RecoveredCtor", typeof(void), new[] { typeof(T), typeof(object[]) }, typeof(Program).Module, true);
        ILGenerator il = call.GetILGenerator();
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
        ((Action<T, object[]>)call.CreateDelegate(typeof(Action<T, object[]>)))(target, args);
    }

    private static void DefaultsAndEquality()
    {
        ColorCorrectionLutProfile lut = new();
        ColorCorrectionCurvesProfile curve = new();
        BrightnessContrastGammaProfile bcg = new();
        Float(lut.LutLerpAmount, .6f, "LUT default amount");
        Float(lut.GammaCorrection, .6f, "LUT default gamma");
        Float(curve.Saturation, 1f, "curves default saturation");
        Check(lut.IsEnabled && curve.IsEnabled && bcg.IsEnabled, "actual generic/base constructors enable profiles");
        Check(
            lut.EffectType == typeof(ColorCorrectionLut)
                && curve.EffectType == typeof(ColorCorrectionCurves)
                && bcg.EffectType == typeof(BrightnessContrastGamma),
            "actual generic profile typeof"
        );
        Float(bcg.RedCoeff, .5f, "red coefficient");
        Float(bcg.GreenCoeff, .5f, "green coefficient");
        Float(bcg.BlueCoeff, .5f, "blue coefficient");
        Float(bcg.Gamma, 1f, "gamma default");
        float nan = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC01234));
        foreach (float v in new[] { float.NegativeInfinity, -1f, -0f, 0f, .5f, 1f, 2f, float.PositiveInfinity, nan })
        {
            ColorCorrectionLutSettings x =
                    new()
                    {
                        Enabled = true,
                        GammaExponent = v,
                        LutAmount = v,
                    },
                y = x;
            Check(x.Equals(y), "LUT self/NaN equality");
            y.Enabled = false;
            Check(!x.Equals(y), "LUT enabled participates");
            y = x;
            y.GammaExponent = 123f;
            Check(!x.Equals(y), "LUT gamma participates");
            y = x;
            y.LutAmount = 123f;
            Check(!x.Equals(y), "LUT amount participates");
            BrightnessContrastGammaSettings a =
                    new()
                    {
                        Enabled = true,
                        Brightness = v,
                        Contrast = v,
                        Gamma = v,
                    },
                b = a;
            Check(a.Equals(b), "BCG self/NaN equality");
            b.Contrast = 123f;
            Check(!a.Equals(b), "BCG contrast participates");
            b = a;
            b.Gamma = 123f;
            Check(!a.Equals(b), "BCG gamma participates");
            b = a;
            b.Brightness = 123f;
            Check(!a.Equals(b), "BCG brightness participates");
        }
        ColorCorrectionLutSettings positive = new() { GammaExponent = 0f, LutAmount = 0f },
            negative = new() { GammaExponent = -0f, LutAmount = -0f };
        Check(positive.Equals(negative), "signed zeros equal");
        RgbCurves rgb = Curves(),
            same = new(rgb.Red, rgb.Green, rgb.Blue),
            different = Curves();
        Check(rgb.Equals(same) && !rgb.Equals(different), "RGB raw reference equality");
        Check(default(RgbCurves).Equals(default), "RGB null references equal");
        ColorCorrectionCurvesSettings cs =
                new()
                {
                    Enabled = true,
                    Curves = rgb,
                    Saturation = nan,
                },
            ct = cs;
        Check(cs.Equals(ct), "curve settings NaN equality");
        ct.Curves = different;
        Check(!cs.Equals(ct), "curve references participate");
        ColorBoundary.Reset();
        RgbCurves linear = RgbCurves.Linear;
        object[][] calls = Calls("curve.linear");
        Check(calls.Length == 3, "three linear allocations");
        Check(
            !ReferenceEquals(linear.Red, linear.Green) && !ReferenceEquals(linear.Green, linear.Blue),
            "distinct linear curve identities"
        );
        foreach (object[] c in calls)
            Check((float)c[1] == 0f && (float)c[2] == 0f && (float)c[3] == 1f && (float)c[4] == 1f, "exact linear operands");
        RgbCurves again = RgbCurves.Linear;
        Check(!rgb.Equals(linear) && !linear.Equals(again), "linear property allocates each time");
    }

    private static void Normalizers()
    {
        float nan = BitConverter.Int32BitsToSingle(unchecked((int)0x7FC01234));
        foreach (
            (float input, float gamma, float amount) in new[]
            {
                (nan, 0f, nan),
                (float.NegativeInfinity, 0f, 0f),
                (-1f, 0f, 0f),
                (-0f, 0f, -0f),
                (0f, 0f, 0f),
                (.5f, .5f, .5f),
                (2f, 2f, 1f),
                (float.PositiveInfinity, float.PositiveInfinity, 1f),
            }
        )
        {
            ColorCorrectionLutSettings value = new()
            {
                Enabled = true,
                GammaExponent = input,
                LutAmount = input,
            };
            ColorCorrectionLutSettings.Normalize(ref value);
            Check(value.Enabled, "normalizer preserves enabled");
            Float(value.GammaExponent, gamma, "gamma max exceptional contract");
            Float(value.LutAmount, amount, "amount clamp exceptional contract");
        }
        foreach (
            (float input, float expected) in new[]
            {
                (nan, nan),
                (float.NegativeInfinity, 0f),
                (-0f, -0f),
                (0f, 0f),
                (1f, 1f),
                (2f, 2f),
                (3f, 2f),
                (float.PositiveInfinity, 2f),
            }
        )
        {
            RgbCurves curves = Curves();
            ColorCorrectionCurvesSettings value = new()
            {
                Enabled = true,
                Curves = curves,
                Saturation = input,
            };
            ColorCorrectionCurvesSettings.Normalize(ref value);
            Check(value.Enabled && value.Curves.Equals(curves), "curve normalizer leaves other fields");
            Float(value.Saturation, expected, "saturation clamp");
        }
        foreach (
            (float b, float c, float g, float eb, float ec, float eg) in new[]
            {
                (-101f, 101f, 0f, -100f, 100f, .1f),
                (float.PositiveInfinity, float.NegativeInfinity, float.PositiveInfinity, 100f, -100f, 9.9f),
                (-0f, -0f, -0f, -0f, -0f, .1f),
                (nan, nan, nan, nan, nan, nan),
                (-100f, 100f, .1f, -100f, 100f, .1f),
                (100f, -100f, 9.9f, 100f, -100f, 9.9f),
            }
        )
        {
            BrightnessContrastGammaSettings value = new()
            {
                Enabled = true,
                Brightness = b,
                Contrast = c,
                Gamma = g,
            };
            BrightnessContrastGammaSettings.Normalize(ref value);
            Check(value.Enabled, "BCG enabled unchanged");
            Float(value.Brightness, eb, "BCG brightness bounds");
            Float(value.Contrast, ec, "BCG contrast bounds");
            Float(value.Gamma, eg, "BCG gamma bounds");
        }
    }

    private sealed class ReadTexture : Texture2D
    {
        internal readonly System.Collections.Generic.Queue<int> Heights = new();

        internal ReadTexture(int w, int h)
            : base(w, h, TextureFormat.ARGB32, false, false) { }

        public override int height
        {
            get
            {
                Boundary.Hit("probe.height");
                return Heights.Count == 0 ? base.height : Heights.Dequeue();
            }
            set => base.height = value;
        }
    }

    private static void LutConversion()
    {
        Throws<NullReferenceException>(() => Convert(null), "null fails initial height read");
        ColorBoundary.Reset();
        Check(!Dimensions(null), "null dimensions false");
        Check(Boundary.Calls.Count == 0, "null dimensions short circuit");
        for (int n = 1; n <= 5; n++)
        {
            Texture2D strip = Strip(n);
            ColorBoundary.Reset();
            Texture3D lut = Convert(strip);
            Check(
                lut.width == n
                    && lut.height == n
                    && lut.Depth == n
                    && !lut.Mips
                    && lut.Format == TextureFormat.ARGB32
                    && lut.wrapMode == TextureWrapMode.Clamp,
                "LUT target exact shape"
            );
            for (int z = 0; z < n; z++)
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Color actual = lut.Uploaded[x + n * y + n * n * z];
                int source = (n - y - 1) * n * n + z * n + x;
                Float(actual.r, source, "flipped strip permutation R");
                Float(actual.g, -source, "permutation G");
                Float(actual.b, source + .25f, "permutation B");
                Float(actual.a, .5f, "alpha retained");
            }
            object[] apply = Calls("texture3d.apply").Single();
            Check((bool)apply[1] && !(bool)apply[2], "LUT apply true false");
        }
        Texture2D loose = Strip(2, 1);
        ColorBoundary.Reset();
        Check(Dimensions(loose), "predicate accepts floored square root");
        Texture3D converted = Convert(loose);
        Check(
            converted.Uploaded.Length == 10 && converted.Uploaded.Skip(8).All(c => c.r == 0 && c.g == 0 && c.b == 0 && c.a == 0),
            "loose dimensions forward zero tail"
        );
        Texture2D invalid = Strip(2);
        invalid.width = 3;
        ColorBoundary.Reset();
        Check(Convert(invalid) == null, "invalid dimensions return null");
        Check(
            (string)Calls("debug.warning").Single()[0] == "The given 2D texture strip cannot be used as a 3D LUT.",
            "exact invalid warning"
        );
        Check(Calls("texture2d.getpixels").Length == 0 && Calls("texture3d.ctor").Length == 0, "invalid path stops allocation");
        Texture2D destroyed = Strip(2);
        destroyed.Destroyed = true;
        ColorBoundary.Reset();
        Check(!Dimensions(destroyed), "destroyed dimensions false");
        Check(Boundary.Calls.Count == 0, "destroyed dimensions skip getters");
        ReadTexture changing = new(4, 2) { Pixels = new Color[4] };
        changing.Heights.Enqueue(1);
        changing.Heights.Enqueue(2);
        ColorBoundary.Reset();
        Texture3D snapshot = Convert(changing);
        Check(snapshot.Depth == 1 && snapshot.Uploaded.Length == 4, "initial height captured separately from validation");
        Texture2D shortPixels = Strip(2);
        shortPixels.Pixels = new Color[4];
        ColorBoundary.Reset();
        Throws<IndexOutOfRangeException>(() => Convert(shortPixels), "source bounds fail before texture allocation");
        Check(Calls("texture3d.ctor").Length == 0, "no target after conversion failure");
        Texture2D noPixels = Strip(2);
        noPixels.Pixels = null;
        ColorBoundary.Reset();
        Throws<NullReferenceException>(() => Convert(noPixels), "null pixels length failure");
    }

    private static void LutStateAndFailure()
    {
        ColorCorrectionLutProfile profile = LutProfile(Strip(2));
        ColorCorrectionLut lut = new(profile);
        Check(lut.IsEnabled, "enabled baseline initial");
        Check(lut.VolumeValue.Baseline.GammaExponent == .6f, "value initialized through actual normalizer");
        ImageEffectContext context = Context();
        ColorBoundary.Reset();
        ColorCorrectionLutSettings old = lut.VolumeValue.Current;
        Boundary.Callback = stage =>
        {
            if (stage == "color:material.float")
            {
                Boundary.Callback = null;
                ColorCorrectionLutSettings changed = lut.VolumeValue.Baseline;
                changed.GammaExponent = 9f;
                changed.LutAmount = .2f;
                lut.VolumeValue.Baseline = changed;
            }
        };
        Check(lut.Render(context) == RenderResult.Execute, "LUT render result");
        object[][] f = Calls("material.float");
        Check(f.Length == 4, "four LUT floats");
        Float((float)f[0][2], .5f, "LUT scale");
        Float((float)f[1][2], .25f, "LUT offset");
        Float((float)f[2][2], old.LutAmount, "LUT snapshot amount");
        Float((float)f[3][2], old.GammaExponent, "LUT snapshot gamma");
        Check(ReferenceEquals(Calls("command.blit").Single()[1], context.Source), "source forwards");
        Check(
            ReferenceEquals(((RenderTargetIdentifier)Calls("command.blit").Single()[2]).Texture, context.Destination),
            "destination forwards"
        );
        lut.IsEnabled = false;
        Check(!lut.IsEnabled && !lut.VolumeValue.Baseline.Enabled, "setter updates baseline");
        ColorBoundary.Reset();
        lut.Render(context);
        Check(Calls("command.blit").Length == 1, "render itself ignores enabled");
        int notifications = 0;
        lut.VolumeValue.CurrentChanged += () => notifications++;
        lut.VolumeValue.BaselineChanged += () => notifications++;
        ColorBoundary.Reset();
        lut.Dispose();
        int before = notifications;
        lut.IsEnabled = true;
        Check(notifications == before, "dispose clears foreign volume callbacks");
        Check(
            Get<Material>(lut, "_material").Destroyed && Get<Texture3D>(lut, "_lookupTexture3D").Destroyed,
            "actual Utils destroys both resources"
        );
        ColorCorrectionLut partial = (ColorCorrectionLut)RuntimeHelpers.GetUninitializedObject(typeof(ColorCorrectionLut));
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:material.ctor")
                throw new Failure();
        };
        Throws<Failure>(() => InvokeConstructor(partial, new[] { typeof(ColorCorrectionLutProfile) }, profile), "material ctor failure");
        Check(
            partial.VolumeValue != null
                && Get<Material>(partial, "_material") == null
                && Get<Texture3D>(partial, "_lookupTexture3D") == null,
            "value commits before material and texture"
        );
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:texture3d.apply")
                throw new Failure();
        };
        Throws<Failure>(() => InvokeConstructor(partial, new[] { typeof(ColorCorrectionLutProfile) }, profile), "conversion apply failure");
        Check(
            Get<Material>(partial, "_material") != null && Get<Texture3D>(partial, "_lookupTexture3D") == null,
            "material commits before texture apply"
        );
        Check(RenderUtilsBoundary.Calls.All(c => c.Operation != "material.enable"), "keyword setup skipped after conversion failure");
        ColorBoundary.Reset();
    }

    private static void CurvesStateAndFailure()
    {
        RgbCurves original = Curves(-.5f, .5f, 2f);
        ColorCorrectionCurves effect = new(null, CurvesProfile(original));
        Check(effect.Curves.Equals(original), "current curves accessor");
        Texture2D texture = Get<Texture2D>(effect, "_rgbChannelTex");
        Check(texture.width == 256 && texture.height == 4 && texture.Linear && !texture.Mips, "curves texture format and linear mode");
        ImageEffectContext context = Context();
        ColorBoundary.Reset();
        effect.Render(context);
        object[][] samples = Calls("curve.evaluate");
        Check(samples.Length == 768, "three channels times 256");
        for (int i = 0; i < 256; i++)
        {
            Check(
                ReferenceEquals(samples[i * 3][0], original.Red)
                    && ReferenceEquals(samples[i * 3 + 1][0], original.Green)
                    && ReferenceEquals(samples[i * 3 + 2][0], original.Blue),
                "per-sample RGB order"
            );
            Float((float)samples[i * 3][1], i / 255f, "exact sample time");
            Float(texture.Uploaded[i].r, 0f, "red clamp");
            Float(texture.Uploaded[i + 256].g, .5f, "green row");
            Float(texture.Uploaded[i + 512].b, 1f, "blue clamp");
            Float(texture.Uploaded[i].a, 1f, "row alpha");
        }
        Check(
            texture.Uploaded.Skip(768).All(c => Same(c.a, 0f) && Same(c.r, 0f) && Same(c.g, 0f) && Same(c.b, 0f)),
            "fourth row stays default"
        );
        Check(!Get<bool>(effect, "_curvesDirty") && !Get<bool>(effect, "_currentDirty"), "dirty flags clear after success");
        ColorBoundary.Reset();
        effect.Render(context);
        Check(Calls("curve.evaluate").Length == 0 && Calls("texture2d.setpixels").Length == 0, "stable render skips uploads");
        ColorCorrectionCurvesSettings value = effect.VolumeValue.Baseline;
        value.Saturation = .4f;
        effect.VolumeValue.Baseline = value;
        Check(Get<bool>(effect, "_currentDirty"), "current event dirties state");
        ColorBoundary.Reset();
        effect.Render(context);
        Check(Calls("curve.evaluate").Length == 0, "saturation alone skips curve rebuild");
        Float((float)Calls("material.float").Single()[2], .4f, "new saturation reaches material");
        value.Curves = Curves(.1f, .2f, .3f);
        effect.VolumeValue.Baseline = value;
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:texture2d.apply")
                throw new Failure();
        };
        Throws<Failure>(() => effect.Render(context), "upload apply failure");
        Check(Get<bool>(effect, "_curvesDirty") && !Get<bool>(effect, "_currentDirty"), "texture dirty remains but current flag consumed");
        Check(Calls("command.blit").Length == 0, "failed upload skips draw");
        ColorBoundary.Reset();
        effect.Render(context);
        Check(Calls("curve.evaluate").Length == 768 && !Get<bool>(effect, "_curvesDirty"), "retry re-evaluates after failed apply");
        RgbCurves next = Curves(.7f, .8f, .9f);
        value = effect.VolumeValue.Baseline;
        value.Curves = original;
        effect.VolumeValue.Baseline = value;
        bool once = false;
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:curve.evaluate" && !once)
            {
                once = true;
                ColorCorrectionCurvesSettings changed = effect.VolumeValue.Baseline;
                changed.Curves = next;
                effect.VolumeValue.Baseline = changed;
                Call(typeof(ColorCorrectionCurves), effect, "ApplyCurrent");
            }
        };
        effect.Render(context);
        Float(texture.Uploaded[0].r, 0f, "captured old first red evaluation");
        Float(texture.Uploaded[256].r, .8f, "green rereads changed curve");
        Float(texture.Uploaded[512].r, .9f, "blue rereads changed curve");
        Float(texture.Uploaded[1].r, .7f, "next sample uses new red");
        ColorBoundary.Reset();
        int foreign = 0;
        effect.VolumeValue.CurrentChanged += () => foreign++;
        effect.Dispose();
        value = effect.VolumeValue.Baseline;
        value.Enabled = !value.Enabled;
        effect.VolumeValue.Baseline = value;
        Check(foreign == 0, "dispose clears all subscribers");
        Check(Get<Material>(effect, "_material").Destroyed && texture.Destroyed, "curves disposal destroys resources");
        ColorCorrectionCurves partial = (ColorCorrectionCurves)RuntimeHelpers.GetUninitializedObject(typeof(ColorCorrectionCurves));
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:material.ctor")
                throw new Failure();
        };
        Throws<Failure>(
            () =>
                InvokeConstructor(
                    partial,
                    new[] { typeof(ImageEffectContext), typeof(ColorCorrectionCurvesProfile) },
                    null,
                    CurvesProfile(Curves())
                ),
            "curves ctor material failure"
        );
        Check(
            Get<Color[]>(partial, "_curvePixels").Length == 1024 && Get<bool>(partial, "_curvesDirty") && partial.VolumeValue != null,
            "field initializers and volume commit before material"
        );
        ColorBoundary.Reset();
    }

    private static void BcgStateAndFactories()
    {
        BrightnessContrastGammaProfile profile = BcgProfile();
        BrightnessContrastGamma effect = new(null, profile);
        ImageEffectContext context = Context();
        BrightnessContrastGammaSettings value = effect.VolumeValue.Baseline;
        value.Brightness = -50;
        value.Contrast = 25;
        value.Gamma = 2;
        effect.VolumeValue.Baseline = value;
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:material.vector")
            {
                Boundary.Callback = null;
                Set(profile, "_redCoeff", .1f);
                Set(profile, "_greenCoeff", .2f);
                Set(profile, "_blueCoeff", .3f);
            }
        };
        Check(effect.Render(context) == RenderResult.Execute, "BCG execute result");
        Vector4 bcg = (Vector4)Calls("material.vector")[0][2],
            coeff = (Vector4)Calls("material.vector")[1][2];
        Float(bcg.x, .5f, "brightness encoding");
        Float(bcg.y, 1.25f, "contrast encoding");
        Float(bcg.z, .5f, "gamma reciprocal");
        Float(bcg.w, 0, "BCG W");
        Float(coeff.x, .1f, "live profile red after callback");
        Float(coeff.y, .2f, "live profile green");
        Float(coeff.z, .3f, "live profile blue");
        Float(coeff.w, 1, "coeff W");
        ColorBoundary.Reset();
        Throws<NullReferenceException>(() => effect.Render(null), "null context after parameter setup");
        Check(Calls("material.vector").Length == 2, "null context still records parameter effects");
        effect.IsEnabled = false;
        Check(!effect.IsEnabled, "BCG enabled setter");
        ColorBoundary.Reset();
        effect.Render(context);
        Check(Calls("command.blit").Length == 1, "BCG render has no enabled guard");
        int eventCalls = 0;
        effect.VolumeValue.CurrentChanged += () => eventCalls++;
        ColorBoundary.Reset();
        effect.Dispose();
        effect.IsEnabled = true;
        Check(eventCalls == 0 && Get<Material>(effect, "_material").Destroyed, "BCG value and resource disposal");
        ColorBoundary.Reset();
        var lutProfile = LutProfile(Strip(1));
        Check(lutProfile.Create(null) is ColorCorrectionLut, "actual generic LUT factory");
        Check(CurvesProfile(Curves()).Create(null) is ColorCorrectionCurves, "actual generic curves factory");
        Check(profile.Create(null) is BrightnessContrastGamma, "actual generic BCG factory");
        BrightnessContrastGamma partial = (BrightnessContrastGamma)RuntimeHelpers.GetUninitializedObject(typeof(BrightnessContrastGamma));
        ColorBoundary.Reset();
        Boundary.Callback = s =>
        {
            if (s == "color:material.ctor")
                throw new Failure();
        };
        Throws<Failure>(
            () => InvokeConstructor(partial, new[] { typeof(ImageEffectContext), typeof(BrightnessContrastGammaProfile) }, null, profile),
            "BCG ctor material failure"
        );
        Check(
            partial.VolumeValue != null
                && Get<Material>(partial, "_material") == null
                && Get<BrightnessContrastGammaProfile>(partial, "_profile") == null,
            "BCG profile publishes last"
        );
        ColorBoundary.Reset();
    }

    private static void Main()
    {
        DefaultsAndEquality();
        Normalizers();
        LutConversion();
        LutStateAndFailure();
        CurvesStateAndFailure();
        BcgStateAndFactories();
        Console.WriteLine("RENDERSTACK_COLOR_CORRECTION_OK checks=" + checks);
    }
}
