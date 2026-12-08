using System;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.FisheyeStructure;
using RenderStackStructure.ImageEffects.GrayscaleStructure;
using RenderStackStructure.ImageEffects.HueFocusStructure;
using RenderStackStructure.ImageEffects.TextureMaskStructure;
using RenderStackStructure.ImageEffects.VintageStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static class OpticalChecks
{
    private sealed class Failure : Exception { }

    private sealed class Holder : ITextureMaskHolder { }

    private static int checks;
    private static readonly float NegativeZero = BitConverter.Int32BitsToSingle(unchecked((int)0x80000000));
    private static readonly float NaN = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC00123));
    private static readonly float[] Scalars = { float.NegativeInfinity, -2f, NegativeZero, 0f, 0.25f, 1f, 2f, float.PositiveInfinity, NaN };

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(label);
    }

    private static void Same(float actual, float expected, string label) =>
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), label);

    private static void Vector(Vector4 value, Vector4 expected, string label)
    {
        Same(value.x, expected.x, label + " x");
        Same(value.y, expected.y, label + " y");
        Same(value.z, expected.z, label + " z");
        Same(value.w, expected.w, label + " w");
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
        throw new InvalidOperationException("missing exception: " + label);
    }

    private static FieldInfo Field(Type type, string name)
    {
        for (Type current = type; current != null; current = current.BaseType)
        {
            FieldInfo field = current.GetField(
                name,
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly
            );
            if (field != null)
                return field;
        }
        throw new InvalidOperationException("missing field " + name);
    }

    private static T Get<T>(object value, string name) => (T)Field(value.GetType(), name).GetValue(value);

    private static void Set(object value, string name, object item) => Field(value.GetType(), name).SetValue(value, item);

    private static object[][] Calls(string operation) =>
        IntegrationBoundary.Calls.Where(row => row.Operation == operation).Select(row => row.Arguments).ToArray();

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
        T profile = new();
        Set(profile, "_shader", new Shader());
        return profile;
    }

    private static ImageEffectContext Context(out RenderTexture source, out RenderTexture destination)
    {
        ImageEffectContext context = new(new FeatureContext(), new CommandBuffer(), new InjectionPoint());
        source = new RenderTexture(32, 16, 0, RenderTextureFormat.ARGB32);
        destination = new RenderTexture(16, 8, 0, RenderTextureFormat.ARGB32);
        context.Prepare(source, destination);
        return context;
    }

    private static float Clamp(float value) =>
        value < 0f ? 0f
        : value > 1f ? 1f
        : value;

    private static float FloorZero(float value) => 0f > value ? 0f : value;

    private static Texture2D Tex(int width = 2, int height = 2) => new(width, height, TextureFormat.ARGB32, 1, true);

    private static void Settings()
    {
        foreach (float intensity in Scalars)
        foreach (float x in Scalars)
        foreach (float y in Scalars)
        {
            FisheyeSettings value = new()
            {
                Enabled = true,
                Intensity = intensity,
                StrengthX = x,
                StrengthY = y,
            };
            FisheyeSettings.Normalize(ref value);
            Check(value.Enabled, "fisheye preserves enable");
            Same(value.Intensity, Clamp(intensity), "fisheye intensity clamp including NaN/zero bits");
            Same(value.StrengthX, FloorZero(x), "fisheye horizontal lower bound");
            Same(value.StrengthY, FloorZero(y), "fisheye vertical lower bound");
            FisheyeSettings copy = value;
            FisheyeSettings.Normalize(ref copy);
            Check(copy.Equals(value), "fisheye normalization stable with NaN equality");
            copy.Enabled = false;
            Check(!copy.Equals(value), "fisheye enable equality");
        }
        foreach (bool enabled in new[] { false, true })
        foreach (float amount in Scalars)
        {
            Texture2D texture = enabled ? Tex() : null;
            VintageSettings value = new(enabled, texture, amount);
            Same(value.Amount, amount, "vintage constructor stores raw amount");
            Check(value.Enabled == enabled && ReferenceEquals(value.LookupTexture, texture), "vintage constructor stores identity");
            VintageSettings.Normalize(ref value);
            Same(value.Amount, Clamp(amount), "vintage amount clamp");
            Check(value.Equals(new VintageSettings(enabled, texture, value.Amount)), "vintage scalar/reference equality");
        }
        Texture2D deadA = Tex(),
            deadB = Tex();
        deadA.Destroyed = deadB.Destroyed = true;
        Check(
            !new VintageSettings(false, deadA, NaN).Equals(new VintageSettings(false, deadB, NaN)),
            "vintage compares dead texture references"
        );
        Check(
            new VintageSettings(false, deadA, NaN).Equals(new VintageSettings(false, deadA, float.NaN)),
            "vintage NaNs equal and reference retained"
        );
        foreach (Texture2D texture in new[] { null, deadA })
        {
            VintageSettings invalid = new(true, texture, -2f);
            try
            {
                VintageSettings.Normalize(ref invalid);
                throw new Failure();
            }
            catch (InvalidOperationException error)
            {
                Check(error.Message == "Vintage LUT is missing", "vintage exact missing lookup exception");
                Same(invalid.Amount, -2f, "lookup validation precedes normalization writes");
            }
        }
    }

    private static void DefaultsAndFactories()
    {
        Reset();
        IntegrationBoundary.Visiting = (operation, arguments) =>
        {
            if (operation != "scriptable.ctor")
                return;
            if (arguments[0] is FisheyeProfile f)
                Check(f.Intensity == 1f && f.StrengthX == 0.05f && f.StrengthY == 0.05f, "fisheye defaults before base");
            if (arguments[0] is HueFocusProfile h)
                Check(h.Hue == 0f && h.Range == 30f && h.Boost == 0.5f && h.Amount == 1f, "hue defaults before base");
        };
        FisheyeProfile fisheye = Profile<FisheyeProfile>();
        HueFocusProfile hue = Profile<HueFocusProfile>();
        VintageProfile vintage = Profile<VintageProfile>();
        TextureMaskProfile mask = Profile<TextureMaskProfile>();
        GrayscaleProfile gray = new();
        Check(
            fisheye.IsEnabled && hue.IsEnabled && vintage.IsEnabled && mask.IsEnabled && gray.IsEnabled,
            "actual base enables every profile"
        );
        Check(gray.Material == null && gray.EffectAmount == 0f && vintage.Amount == 0f && !vintage.LookupTexture, "zero profile defaults");
        Check(mask.Color.Equals(default(Color)) && !mask.Stretch, "mask profile raw color and stretch defaults");
        Set(vintage, "_lookupTexture", Tex());
        ImageEffectContext context = Context(out _, out _);
        Reset();
        Check(
            fisheye.Create(context) is Fisheye
                && hue.Create(context) is HueFocus
                && vintage.Create(context) is Vintage
                && mask.Create(context) is TextureMask
                && gray.Create(context) is Grayscale,
            "actual generic factories invoke all recovered factories"
        );
        MethodInfo create = typeof(FisheyeProfile).GetMethod("CreateInternal", BindingFlags.Instance | BindingFlags.NonPublic);
        Check(create.Invoke(fisheye, new object[] { null }) is Fisheye, "fisheye factory ignores context");
        Check(
            typeof(HueFocusProfile)
                .GetMethod("CreateInternal", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(hue, new object[] { null }) is HueFocus,
            "hue factory ignores context"
        );
        Check(
            typeof(GrayscaleProfile)
                .GetMethod("CreateInternal", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(gray, new object[] { null }) is Grayscale,
            "gray factory ignores context"
        );
        Reset();
    }

    private static void FisheyeBehavior()
    {
        FisheyeProfile profile = Profile<FisheyeProfile>();
        ImageEffectContext context = Context(out RenderTexture source, out RenderTexture destination);
        Fisheye effect = new(profile);
        effect.StrengthX = 0.4f;
        effect.StrengthY = 0.8f;
        effect.Intensity = 0.5f;
        effect.IsEnabled = false;
        Reset();
        Check(
            effect.Render(null) == RenderResult.Skip && IntegrationBoundary.Calls.Count == 0,
            "disabled fisheye skips before frame access"
        );
        effect.IsEnabled = true;
        Reset();
        Check(effect.Render(context) == RenderResult.Execute, "fisheye executes");
        Vector(
            (Vector4)Calls("material.vector")[0][2],
            new Vector4(0.5f * (2f * 0.4f * 0.15625f), 0.5f * (0.8f * 0.15625f), 0f, 0f),
            "fisheye exact association"
        );
        object[] draw = Calls("command.blit.texture.material").Single();
        Check(
            ReferenceEquals(draw[1], source) && ReferenceEquals(draw[3], Get<Material>(effect, "_material")),
            "fisheye source/material draw"
        );
        Reset();
        RenderTexture replacement = new(12, 8, 0, RenderTextureFormat.ARGB32);
        Boundary.Callback = label =>
        {
            if (label == "width.get")
            {
                Boundary.Callback = null;
                context.Prepare(replacement, destination);
                effect.StrengthX = 0.6f;
            }
        };
        effect.Render(context);
        Vector(
            (Vector4)Calls("material.vector")[0][2],
            new Vector4(0.5f * (4f * 0.6f * 0.15625f), 0.5f * (0.8f * 0.15625f), 0f, 0f),
            "fisheye captures width but rereads source height/current strength"
        );
        Check(ReferenceEquals(Calls("command.blit.texture.material")[0][1], replacement), "fisheye final draw rereads source");
        effect.VolumeValue.Bind();
        effect.VolumeValue.Stage();
        effect.VolumeValue.Staged = new FisheyeSettings
        {
            Enabled = true,
            Intensity = 0.25f,
            StrengthX = 2f,
            StrengthY = 3f,
        };
        effect.VolumeValue.ApplyStaged();
        effect.StrengthX = 9f;
        Check(
            effect.StrengthX == 2f && effect.VolumeValue.Baseline.StrengthX == 9f,
            "fisheye setter edits baseline while getter reads bound current"
        );
        effect.VolumeValue.Unbind();
        Check(effect.StrengthX == 9f, "fisheye unbind restores baseline");
        Reset();
        effect.Intensity = 0f;
        Check(effect.Render(context) == RenderResult.Execute, "zero intensity still draws");
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.vector")
                throw new Failure();
        };
        Throws<Failure>(() => effect.Render(context), "fisheye uniform failure");
        Check(Calls("command.blit.texture.material").Length == 0, "uniform failure prevents draw");
        Reset();
    }

    private static void VintageBehavior()
    {
        VintageProfile profile = Profile<VintageProfile>();
        Texture2D lookup = Tex();
        Set(profile, "_lookupTexture", lookup);
        Set(profile, "_amount", 0.3f);
        ImageEffectContext context = Context(out _, out _);
        Vintage effect = new(context, profile);
        effect.IsEnabled = false;
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.texture")
                effect.VolumeValue.Baseline = new VintageSettings(false, Tex(), 0.9f);
        };
        Check(effect.Render(context) == RenderResult.Execute, "vintage render ignores enabled");
        Check(ReferenceEquals(Calls("material.texture")[0][2], lookup), "vintage lookup snapshot");
        Same((float)Calls("material.float")[0][2], 0.3f, "vintage amount snapshot survives callback");
        Check((int)Calls("command.blit.texture.pass")[0][4] == 0, "vintage explicit pass zero");
        Reset();
        effect.VolumeValue.Bind();
        effect.VolumeValue.Stage();
        effect.VolumeValue.Staged = new VintageSettings(false, lookup, 0.4f);
        effect.VolumeValue.ApplyStaged();
        effect.IsEnabled = true;
        Check(!effect.IsEnabled && effect.VolumeValue.Baseline.Enabled, "vintage current/baseline separation");
        Check(ReferenceEquals(effect.LookupTexture, lookup), "lookup getter uses current");
        effect.VolumeValue.Unbind();
        Reset();
    }

    private static void HueBehavior()
    {
        HueFocusProfile profile = Profile<HueFocusProfile>();
        Set(profile, "_hue", 180f);
        Set(profile, "_range", 45f);
        HueFocus effect = new(profile);
        ImageEffectContext context = Context(out _, out _);
        effect.IsEnabled = false;
        Reset();
        Check(effect.Render(null) == RenderResult.Skip && IntegrationBoundary.Calls.Count == 0, "hue disabled skip");
        effect.IsEnabled = true;
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.vector" && Calls(op).Length == 0)
            {
                Set(profile, "_hue", 360f);
                Set(profile, "_boost", 2f);
                Set(profile, "_amount", 0.2f);
            }
        };
        Check(effect.Render(context) == RenderResult.Execute, "hue draws");
        Vector((Vector4)Calls("material.vector")[0][2], new Vector4(0.25f, 0.75f, 0f, 0f), "hue and range scale");
        Vector(
            (Vector4)Calls("material.vector")[1][2],
            new Vector4(0.5f, 3f, 0.2f, 0f),
            "hue snapshot with live boost/amount after callback"
        );
        Reset();
    }

    private static void GrayscaleBehavior()
    {
        GrayscaleProfile profile = new();
        Grayscale effect = new(profile);
        Reset();
        Check(effect.Render(null) == RenderResult.Skip, "gray zero amount skips before material");
        Set(profile, "_effectAmount", 0.8f);
        Check(effect.Render(null) == RenderResult.Skip, "gray missing material skips");
        Material first = new(new Shader()),
            second = new(new Shader());
        Set(profile, "_material", first);
        effect.IsEnabled = false;
        ImageEffectContext context = Context(out _, out _);
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.float")
            {
                Set(profile, "_effectAmount", 0.1f);
                Set(profile, "_material", second);
            }
        };
        Check(effect.Render(context) == RenderResult.Execute, "gray ignores enable flag");
        Check(ReferenceEquals(Calls("material.float")[0][0], first), "gray first material captured");
        Same((float)Calls("material.float")[0][2], 0.8f, "gray amount captured");
        Check(ReferenceEquals(Calls("command.blit.texture.material")[0][3], second), "gray draw rereads shared material");
        Reset();
        Set(profile, "_effectAmount", NaN);
        Check(effect.Render(context) == RenderResult.Execute && float.IsNaN((float)Calls("material.float")[0][2]), "gray NaN proceeds");
        Reset();
        Boundary.Callback = _ => throw new Failure();
        effect.Dispose();
        Check(
            !first.Destroyed && !second.Destroyed && Boundary.Calls.Count == 0,
            "gray dispose genuinely empty and shared material retained"
        );
        Reset();
    }

    private static void MaskBehavior()
    {
        TextureMaskProfile profile = Profile<TextureMaskProfile>();
        ImageEffectContext context = Context(out RenderTexture source, out _);
        Reset();
        TextureMask effect = new(context, profile);
        Check(!effect.IsEnabled && effect.Mask == null && effect.Size == 0f, "mask constructor does not invent defaults");
        Check(
            Calls("material.color").Length == 1 && Calls("material.texture").Length == 1 && Calls("material.float").Length == 3,
            "constructor applies all uniforms"
        );
        effect.IsEnabled = true;
        Check(!effect.IsEnabled, "mask setter genuinely empty");
        Holder holder = new();
        Reset();
        effect.TryToEnable(holder, true);
        effect.TryToEnable(holder, true);
        Check(effect.IsEnabled, "mask holder deduplicates");
        effect.TryToEnable(holder, false);
        Check(!effect.IsEnabled, "mask holder removal");
        effect.TryToEnable(null, true);
        Check(effect.IsEnabled, "null holder is retained by actual BCL set");
        effect.TryToEnable(null, false);
        Check(!effect.IsEnabled, "null holder removed");
        foreach (float size in Scalars)
        {
            Reset();
            Texture2D overlay = Tex();
            effect.SetOverlay(overlay, size);
            bool valid = size > 0f && float.IsFinite(size);
            Check(effect.IsEnabled == valid, "overlay enable requires finite positive size");
            Check(ReferenceEquals(Calls("material.texture")[0][2], valid ? overlay : null), "overlay texture conditional publication");
            Same((float)Calls("material.float")[0][2], valid ? 1f / size : 1f, "overlay reciprocal/fallback");
        }
        Reset();
        Texture2D texture = Tex(8, 4);
        effect.Mask = texture;
        effect.Size = 2f;
        effect.ApplySettings();
        Same((float)Calls("material.float")[0][2], 0.5f, "mask inverse size");
        Same((float)Calls("material.float")[1][2], 0.5f, "mask height over width");
        Same((float)Calls("material.float")[2][2], context.Camera.Aspect, "camera aspect uniform");
        Texture2D replacement = Tex(16, 2);
        Reset();
        Boundary.Callback = label =>
        {
            if (label == "height.get")
            {
                Boundary.Callback = null;
                effect.Mask = replacement;
            }
        };
        effect.ApplySettings();
        Same((float)Calls("material.float")[1][2], 0.25f, "mask height captured and width rereads replacement");
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.texture")
                throw new Failure();
        };
        Throws<Failure>(() => effect.SetOverlay(texture, 1f), "overlay texture failure");
        Check(effect.IsEnabled && Calls("material.float").Length == 0, "overlay state publishes before texture failure");
        Reset();
        effect.IsEnabled = false;
        Check(effect.IsEnabled, "mask setter cannot override overlay state");
        Check(
            effect.Render(context) == RenderResult.Execute && ReferenceEquals(Calls("command.blit.texture.material")[0][1], source),
            "mask render draws without own enable/settings check"
        );
        Reset();
    }

    private static void LifetimeAndConstructorOrder()
    {
        FisheyeProfile f = Profile<FisheyeProfile>();
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.ctor")
            {
                Set(f, "_intensity", 0.4f);
                Set(f, "_strengthX", 0.6f);
            }
        };
        Fisheye fisheye = new(f);
        Check(fisheye.Intensity == 0.4f && fisheye.StrengthX == 0.6f, "fisheye profile read follows material allocation");
        VintageProfile v = Profile<VintageProfile>();
        Set(v, "_lookupTexture", Tex());
        Set(v, "_amount", 0.2f);
        Reset();
        IntegrationBoundary.Visiting = (op, _) =>
        {
            if (op == "material.ctor")
                Set(v, "_amount", 0.7f);
        };
        Vintage vintage = new(null, v);
        Check(vintage.VolumeValue.Current.Amount == 0.2f, "vintage volume initializes before material allocation");
        foreach (
            (IImageEffect effect, object value) in new[]
            {
                ((IImageEffect)fisheye, (object)fisheye.VolumeValue),
                ((IImageEffect)vintage, (object)vintage.VolumeValue),
            }
        )
        {
            Reset();
            Set(value, "m_CurrentChanged", new Action(() => throw new Failure()));
            Set(value, "m_BaselineChanged", new Action(() => throw new Failure()));
            Material material = Get<Material>(effect, "_material");
            Boundary.Callback = label =>
            {
                if (label.StartsWith("destroy:"))
                {
                    Check(
                        Get<Action>(value, "m_CurrentChanged") == null && Get<Action>(value, "m_BaselineChanged") == null,
                        "events clear before material destruction"
                    );
                    throw new Failure();
                }
            };
            Throws<Failure>(() => effect.Dispose(), "material destruction failure");
            Check(
                ReferenceEquals(Get<Material>(effect, "_material"), material) && !material.Destroyed,
                "failed disposal retains reference"
            );
            Reset();
            effect.Dispose();
            Check(
                material.Destroyed && ReferenceEquals(Get<Material>(effect, "_material"), material),
                "retry destroys without clearing field"
            );
        }
        Reset();
    }

    internal static int Run()
    {
        checks = 0;
        Settings();
        DefaultsAndFactories();
        FisheyeBehavior();
        VintageBehavior();
        HueBehavior();
        GrayscaleBehavior();
        MaskBehavior();
        LifetimeAndConstructorOrder();
        return checks;
    }
}
