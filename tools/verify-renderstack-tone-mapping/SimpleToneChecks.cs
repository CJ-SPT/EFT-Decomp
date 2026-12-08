using System;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.TonemappingStructure;
using UnityEngine;
using UnityEngine.Rendering;

internal static class SimpleToneChecks
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException("tonemapping: " + label);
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
        throw new InvalidOperationException("missing " + label);
    }

    private static FieldInfo Find(Type type, string name)
    {
        for (Type current = type; current != null; current = current.BaseType)
        {
            FieldInfo field = current.GetField(
                name,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly
            );
            if (field != null)
                return field;
        }
        throw new InvalidOperationException("missing field " + name);
    }

    private static void Set(object value, string field, object item) => Find(value.GetType(), field).SetValue(value, item);

    private static T Get<T>(object value, string field) => (T)Find(value.GetType(), field).GetValue(value);

    private static void Same(float a, float b, string label) =>
        Check(BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b), label);

    private static void Vector(Vector4 actual, Vector4 expected, string label) =>
        Check(actual.x == expected.x && actual.y == expected.y && actual.z == expected.z && actual.w == expected.w, label);

    private static object[][] Calls(string name) =>
        IntegrationBoundary.Calls.Where(c => c.Operation == name).Select(c => c.Arguments).ToArray();

    private static void Reset()
    {
        Application.Playing = true;
        IntegrationBoundary.Visiting = null;
        IntegrationBoundary.Calls.Clear();
        RenderUtilsBoundary.Calls.Clear();
        Boundary.Reset();
    }

    private static void SettingsChecks()
    {
        (float pivot, float contrast, float balance, float ep, float ec, float eb)[] cases =
        {
            (-1f, -1f, -1f, 0.001f, 0f, 0f),
            (-0f, -0f, -0f, 0.001f, -0f, -0f),
            (0f, 0f, 0f, 0.001f, 0f, 0f),
            (0.001f, 1f, 0.5f, 0.001f, 1f, 0.5f),
            (1f, 2f, 1f, 1f, 2f, 1f),
            (2f, 20f, 2f, 1f, 20f, 1f),
            (float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity, 0.001f, 0f, 0f),
            (float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity, 1f, float.PositiveInfinity, 1f),
            (float.NaN, float.NaN, float.NaN, float.NaN, float.NaN, float.NaN),
        };
        foreach (bool enabled in new[] { false, true })
        foreach (var sample in cases)
        {
            TonemappingSettings value = new()
            {
                Enabled = enabled,
                ShadowPivot = sample.pivot,
                ShadowContrast = sample.contrast,
                ShadowBalance = sample.balance,
            };
            TonemappingSettings.Normalize(ref value);
            Check(value.Enabled == enabled, "normalization preserves enabled");
            Same(value.ShadowPivot, sample.ep, "pivot clamp");
            Same(value.ShadowContrast, sample.ec, "contrast lower bound");
            Same(value.ShadowBalance, sample.eb, "balance clamp");
            TonemappingSettings copy = value;
            TonemappingSettings.Normalize(ref copy);
            Check(value.Equals(copy), "normalization is idempotent including NaN");
            copy.Enabled = !value.Enabled;
            Check(!value.Equals(copy), "enabled contributes to equality");
        }
        TonemappingSettings a = new()
        {
            Enabled = true,
            ShadowPivot = float.NaN,
            ShadowContrast = -0f,
            ShadowBalance = 1f,
        };
        TonemappingSettings b = a;
        b.ShadowPivot = BitConverter.Int32BitsToSingle(0x7fc00001);
        b.ShadowContrast = 0f;
        Check(a.Equals(b), "float Equals accepts different NaN payloads and zero signs");
        b.ShadowBalance = 0.5f;
        Check(!a.Equals(b), "balance contributes to equality");
        b = a;
        b.ShadowContrast = 1f;
        Check(!a.Equals(b), "contrast contributes to equality");
        b = a;
        b.ShadowPivot = 1f;
        Check(!a.Equals(b), "pivot contributes to equality");
    }

    internal static int Run()
    {
        checks = 0;
        Reset();
        SettingsChecks();
        IntegrationBoundary.Visiting = (operation, args) =>
        {
            if (operation != "scriptable.ctor" || args[0] is not TonemappingProfile p)
                return;
            Check(
                p.IsEnabled && p.Values.x == -1f && p.Values.y == 2.72f && p.Values.z == 0.15f,
                "profile defaults precede external base constructor"
            );
            Check(
                p.SecondaryToneValues.x == 0.59f && p.SecondaryToneValues.y == 0.14f && p.SecondaryToneValues.z == 0.14f,
                "secondary defaults precede external constructor"
            );
            Vector(p.ShadowToneValues, new Vector4(0.201f, 0.7f, 2f, 0.5f), "shadow defaults precede external constructor");
        };
        TonemappingProfile profile = new();
        IntegrationBoundary.Visiting = null;
        Check(
            profile.Shader == null && profile.TonemapType == TonemapType.Filmic && profile.EffectType == typeof(Tonemapping),
            "serialized defaults and generic effect type"
        );
        Shader shader = new();
        Set(profile, "_shader", shader);
        FeatureContext feature = new();
        CommandBuffer command = new();
        ImageEffectContext context = new(feature, command, new InjectionPoint());
        RenderTexture source = new(16, 8, 0, RenderTextureFormat.ARGB32);
        RenderTexture destination = new(16, 8, 0, RenderTextureFormat.ARGB32);
        context.Prepare(source, destination);
        Tonemapping effect = (Tonemapping)((ImageEffectProfileBase)profile).Create(context);
        Tonemapping another = (Tonemapping)profile.Create(null);
        Check(!ReferenceEquals(effect, another), "profile creates a new effect and ignores context");
        Material material = Get<Material>(effect, "_material");
        Check(
            ReferenceEquals(material.Shader, shader) && ReferenceEquals(Get<TonemappingProfile>(effect, "_profile"), profile),
            "constructor retains shader/profile"
        );
        VolumeValue<TonemappingSettings> value = Get<VolumeValue<TonemappingSettings>>(effect, "_value");
        Check(
            ReferenceEquals(
                Get<object>(value, "_normalize"),
                Get<object>(Get<VolumeValue<TonemappingSettings>>(another, "_value"), "_normalize")
            ),
            "normalizer delegate cache is shared"
        );
        Check(
            effect.IsEnabled
                && value.Baseline.ShadowPivot == 0.201f
                && value.Baseline.ShadowContrast == 0.7f
                && value.Baseline.ShadowBalance == 0.5f,
            "constructor copies normalized shadow settings"
        );
        Check(effect.Values.x == -1f && effect.Values.y == 2.72f && effect.Values.z == 0.15f, "constructor copies value vector");
        effect.IsEnabled = false;
        Check(
            !effect.IsEnabled && !value.Baseline.Enabled && value.Baseline.ShadowPivot == 0.201f,
            "enabled setter preserves other baseline fields"
        );
        value.Bind();
        value.Stage();
        value.Staged.Enabled = true;
        value.ApplyStaged();
        effect.IsEnabled = true;
        effect.IsEnabled = false;
        Check(effect.IsEnabled && !value.Baseline.Enabled, "enabled getter follows applied current while setter edits baseline");
        value.Unbind();
        Check(!effect.IsEnabled, "unbind restores edited baseline");

        string[] keywords = { "PRISM_FILMIC_TONEMAP", "PRISM_ROMB_TONEMAP", "PRISM_ACES_TONEMAP" };
        for (int mode = -1; mode <= 3; mode++)
        {
            Set(profile, "_tonemapType", (TonemapType)mode);
            Reset();
            Check(effect.Render(context) == RenderResult.Execute, "every mode returns Execute regardless enabled");
            var calls = RenderUtilsBoundary.Calls.Where(c => c.Operation.StartsWith("material.")).ToArray();
            Check(calls.Length == (mode >= 0 && mode < 3 ? 4 : 3), "invalid modes disable all without enabling");
            for (int i = 0; i < 3; i++)
                Check(
                    calls[i].Operation == "material.disable" && (string)calls[i].Arguments[1] == keywords[i],
                    "all keywords disabled in order"
                );
            if (mode >= 0 && mode < 3)
                Check(
                    calls[3].Operation == "material.enable" && (string)calls[3].Arguments[1] == keywords[mode],
                    "selected keyword enabled"
                );
            Check(
                Calls("material.vector").Length == 3 && Calls("command.blit.texture.material").Length == 1,
                "three parameters then one render command"
            );
        }

        effect.Values = new Vector3(7f, 8f, 9f);
        Set(profile, "_secondaryToneValues", new Vector3(10f, 11f, 12f));
        value.Baseline = new TonemappingSettings
        {
            Enabled = true,
            ShadowPivot = 0.2f,
            ShadowContrast = 0.4f,
            ShadowBalance = 0.6f,
        };
        RenderTexture newSource = new(32, 16, 0, RenderTextureFormat.ARGB32);
        RenderTexture newDestination = new(32, 16, 0, RenderTextureFormat.ARGB32);
        Reset();
        int vectors = 0;
        IntegrationBoundary.Visiting = (operation, _) =>
        {
            if (operation != "material.vector")
                return;
            vectors++;
            if (vectors == 1)
            {
                effect.Values = new Vector3(30f, 31f, 32f);
                Set(profile, "_secondaryToneValues", new Vector3(20f, 21f, 22f));
                value.Baseline = new TonemappingSettings
                {
                    Enabled = false,
                    ShadowPivot = 0.8f,
                    ShadowContrast = 0.9f,
                    ShadowBalance = 0.7f,
                };
            }
            else if (vectors == 2)
                Set(profile, "_shadowToneValues", new Vector4(90f, 91f, 123f, 92f));
            else
                context.Prepare(newSource, newDestination);
        };
        effect.Render(context);
        IntegrationBoundary.Visiting = null;
        object[][] parameters = Calls("material.vector");
        Check(
            parameters.Length == 3
                && (int)parameters[0][1] == IntegrationBoundary.Id("_ToneParams")
                && (int)parameters[1][1] == IntegrationBoundary.Id("_SecondaryToneParams")
                && (int)parameters[2][1] == IntegrationBoundary.Id("_ShadowParams"),
            "parameter IDs and order"
        );
        Vector((Vector4)parameters[0][2], new Vector4(7f, 8f, 9f, 9f), "values snapshotted before first parameter call");
        Vector((Vector4)parameters[1][2], new Vector4(20f, 21f, 22f, 22f), "secondary profile values read after first callback");
        Vector(
            (Vector4)parameters[2][2],
            new Vector4(0.2f, 0.4f, 123f, 0.6f),
            "current settings snapshot combined with live profile shadow z"
        );
        object[] blit = Calls("command.blit.texture.material").Single();
        Check(
            ReferenceEquals(blit[0], command)
                && ReferenceEquals(blit[1], newSource)
                && ReferenceEquals(((RenderTargetIdentifier)blit[2]).Texture, newDestination)
                && ReferenceEquals(blit[3], material),
            "context source/destination read after parameter callbacks"
        );

        Reset();
        vectors = 0;
        IntegrationBoundary.Visiting = (operation, _) =>
        {
            if (operation == "material.vector" && ++vectors == 2)
                throw new Failure();
        };
        Throws<Failure>(() => effect.Render(context), "parameter failure propagates");
        Check(
            Calls("material.vector").Length == 1 && Calls("command.blit.texture.material").Length == 0,
            "parameter failure stops subsequent commands"
        );
        Reset();
        Boundary.Callback = operation =>
        {
            if (operation == "utils.engine:material.disable")
                throw new Failure();
        };
        Throws<Failure>(() => effect.Render(context), "keyword failure propagates");
        Check(Calls("material.vector").Length == 0, "keyword failure occurs before parameter writes");

        int events = 0;
        value.CurrentChanged += () => events++;
        value.BaselineChanged += () => events++;
        Reset();
        Boundary.Callback = operation =>
        {
            if (!operation.StartsWith("destroy:"))
                return;
            Check(
                Get<object>(value, "m_CurrentChanged") == null && Get<object>(value, "m_BaselineChanged") == null,
                "volume delegates disposed before external material destruction"
            );
            throw new Failure();
        };
        Throws<Failure>(() => effect.Dispose(), "destruction failure propagates");
        Check(!material.Destroyed && ReferenceEquals(Get<Material>(effect, "_material"), material), "failure retains material reference");
        Reset();
        effect.Dispose();
        Check(
            material.Destroyed && ReferenceEquals(Get<Material>(effect, "_material"), material) && events == 0,
            "dispose destroys material without clearing reference or invoking events"
        );
        int destroyed = Boundary.Calls.Count(c => c.StartsWith("destroy:"));
        effect.Dispose();
        Check(
            Boundary.Calls.Count(c => c.StartsWith("destroy:")) == destroyed,
            "repeated dispose respects destroyed Unity object boundary"
        );
        Throws<NullReferenceException>(() => new Tonemapping(context, null), "null profile constructor failure");
        Reset();
        return checks;
    }
}
