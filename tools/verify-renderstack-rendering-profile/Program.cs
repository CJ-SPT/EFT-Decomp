using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

internal sealed class Failure : Exception { }

internal sealed class Feature : FeatureProfileBase
{
    public Func<object, bool> Equal;

    public override bool Equals(object value) => Equal == null ? ReferenceEquals(this, value) : Equal(value);

    public override int GetHashCode() => base.GetHashCode();
}

internal sealed class EffectProfile : ImageEffectProfileBase
{
    public override Type EffectType => typeof(Effect);

    public override IImageEffect Create(ImageEffectContext context) => new Effect();

    public Func<object, bool> Equal;

    public override bool Equals(object value) => Equal == null ? ReferenceEquals(this, value) : Equal(value);

    public override int GetHashCode() => base.GetHashCode();
}

internal sealed class Effect : IImageEffect { }

internal sealed class Aa : AntialiasingSettings { }

internal sealed class Up : UpscalerSettings { }

internal sealed class Source<T> : IList<T>
{
    public readonly List<T> Values;
    public readonly List<string> Calls = new();
    public Action OnCount,
        OnCopy;

    public Source(params T[] values)
    {
        Values = new(values);
    }

    public int Count
    {
        get
        {
            Calls.Add("Count");
            OnCount?.Invoke();
            return Values.Count;
        }
    }
    public bool IsReadOnly => false;
    public T this[int index]
    {
        get => Values[index];
        set => Values[index] = value;
    }

    public void CopyTo(T[] destination, int index)
    {
        Calls.Add("CopyTo");
        OnCopy?.Invoke();
        Values.CopyTo(destination, index);
    }

    public IEnumerator<T> GetEnumerator()
    {
        Calls.Add("GetEnumerator");
        throw new Failure();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int IndexOf(T value) => Values.IndexOf(value);

    public bool Contains(T value) => Values.Contains(value);

    public void Add(T value) => Values.Add(value);

    public void Clear() => Values.Clear();

    public bool Remove(T value) => Values.Remove(value);

    public void Insert(int index, T value) => Values.Insert(index, value);

    public void RemoveAt(int index) => Values.RemoveAt(index);
}

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label);
    }

    private static FieldInfo Field(Type owner, string name) => owner.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);

    private static void Set(object owner, Type type, string name, object value) => Field(type, name).SetValue(owner, value);

    private static void Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            checks++;
            return;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static void ConstructorState()
    {
        Boundary.Reset();
        Profile profile = new();
        Check(Boundary.Calls.SequenceEqual(new[] { "ScriptableObject.ctor" }), "profile delegates external base once");
        Check(
            profile.Features == null
                && profile.ImageEffects == null
                && profile.OutputSettings == null
                && profile.FeaturesList == null
                && profile.ImageEffectsList == null,
            "all serialized collections remain null before deserialization"
        );
        Check(
            profile.Antialiasing == null && profile.Upscaler == null && profile.RenderOrder == null && profile.ImgEffectsPoint == null,
            "serialized references remain null"
        );
        Throws<NullReferenceException>(() => profile.AddFeature(null), "AddFeature does not lazily initialize");
        Throws<NullReferenceException>(() => profile.RemoveFeature(null), "RemoveFeature does not tolerate null list");
        Throws<NullReferenceException>(() => profile.AddEffect(null), "AddEffect does not lazily initialize");
        Throws<NullReferenceException>(() => profile.RemoveEffect(null), "RemoveEffect does not tolerate null list");
        List<FeatureProfileBase> serialized = new();
        Boundary.Constructor = value =>
        {
            if (value is Profile)
                Set(value, typeof(Profile), "_features", serialized);
        };
        Profile fromEngine = new();
        Check(ReferenceEquals(fromEngine.Features, serialized), "profile body preserves external base serialization publication");
        bool observed = false;
        Boundary.Constructor = value =>
        {
            if (value is EffectProfile effect)
            {
                Check(effect.IsEnabled && effect.CameraPurpose == null, "enabled initializer precedes external base");
                observed = true;
                Set(effect, typeof(ImageEffectProfileBase), "_isEnabled", false);
            }
        };
        EffectProfile restored = new();
        Check(observed && !restored.IsEnabled, "base serialization may replace enabled initializer before empty ctor body");
        Boundary.Reset();
        EffectProfile initial = new();
        Check(initial.IsEnabled && initial.CameraPurpose == null, "default image effect enabled and purpose null");
        CameraPurpose purpose = new();
        Set(initial, typeof(ImageEffectProfileBase), "_cameraPurpose", purpose);
        Check(
            ReferenceEquals(initial.CameraPurpose, purpose) && initial.EffectType == typeof(Effect) && initial.Create(null) is Effect,
            "retained leaves and abstract boundary shape"
        );
        ImageEffectProfileBase captured = null;
        Boundary.Constructor = value =>
        {
            if (value is EffectProfile effect)
            {
                captured = effect;
                throw new Failure();
            }
        };
        Throws<Failure>(() => _ = new EffectProfile(), "external base construction failure");
        Check(captured != null && captured.IsEnabled, "enabled write survives failed base boundary");
        Boundary.Reset();
        CameraOutputSettingsPair pair = new();
        Check(
            pair.CameraType == null && pair.Settings == null && Boundary.Calls.Count == 0,
            "pair constructor only Object base and no field initialization"
        );
        CameraType type = new();
        CameraOutputSettings settings = new();
        Set(pair, typeof(CameraOutputSettingsPair), "_cameraType", type);
        Set(pair, typeof(CameraOutputSettingsPair), "_settings", settings);
        CameraOutputSettingsPair[] output = { pair, null, pair };
        Set(profile, typeof(Profile), "_outputSettings", output);
        Check(
            ReferenceEquals(pair.CameraType, type)
                && ReferenceEquals(pair.Settings, settings)
                && ReferenceEquals(profile.OutputSettings, output),
            "pair leaves and output getter preserve serialized references"
        );
        output[0] = null;
        Check(profile.OutputSettings.First() == null, "output view is original array");
        RenderOrderProfile order = new();
        InjectionPoint point = new();
        Set(profile, typeof(Profile), "_orderProfile", order);
        Set(profile, typeof(Profile), "_imageEffectsPoint", point);
        Check(
            ReferenceEquals(profile.RenderOrder, order) && ReferenceEquals(profile.ImgEffectsPoint, point),
            "retained profile reference leaves"
        );
        Aa aa = new() { Destroyed = true };
        Up up = new() { Destroyed = true };
        profile.SetAntialiasing(aa);
        profile.SetUpscaler(up);
        Check(
            ReferenceEquals(profile.Antialiasing, aa) && ReferenceEquals(profile.Upscaler, up),
            "settings assignments do not apply Unity truthiness"
        );
        profile.SetAntialiasing(null);
        profile.SetUpscaler(null);
        Check(profile.Antialiasing == null && profile.Upscaler == null, "settings null assignment accepted");
        Boundary.Reset();
    }

    private static void Features()
    {
        Profile profile = new();
        Feature first = new(),
            second = new() { Destroyed = true };
        List<FeatureProfileBase> input = new() { first, null, first, second };
        profile.SetFeatures(input);
        Check(
            !ReferenceEquals(profile.Features, input) && profile.Features.SequenceEqual(input),
            "replacement clones ordered references including null/duplicates/destroyed"
        );
        Check(ReferenceEquals(profile.Features, profile.FeaturesList), "typed/non-generic feature views share identity");
        input.Clear();
        Check(profile.Features.Count() == 4, "later input mutation does not change snapshot");
        IEnumerable<FeatureProfileBase> old = profile.Features;
        IList oldList = profile.FeaturesList;
        profile.SetFeatures((IList<FeatureProfileBase>)profile.Features);
        Check(
            !ReferenceEquals(profile.Features, old) && profile.Features.SequenceEqual(old),
            "replacement from own list clones before publication"
        );
        profile.AddFeature(second);
        profile.AddFeature(null);
        Check(profile.Features.Count() == 6 && old.Count() == 4, "mutations affect current list while old view stays alive");
        profile.RemoveFeature(first);
        Check(
            profile.Features.SequenceEqual(new FeatureProfileBase[] { null, first, second, second, null }),
            "remove first equal occurrence"
        );
        profile.RemoveFeature(null);
        Check(profile.Features.SequenceEqual(new FeatureProfileBase[] { first, second, second, null }), "remove first null occurrence");
        profile.RemoveFeature(new Feature());
        Check(profile.Features.Count() == 4, "missing removal ignored");
        oldList.Add(second);
        Check(old.Count() == 5 && profile.Features.Count() == 4, "old IList alias remains independent after replacement");
        Throws<ArgumentException>(() => profile.FeaturesList.Add(new object()), "IList retains generic element type contract");
        IEnumerator<FeatureProfileBase> iterator = profile.Features.GetEnumerator();
        iterator.MoveNext();
        profile.AddFeature(first);
        Throws<InvalidOperationException>(() => iterator.MoveNext(), "Add invalidates current enumeration");
        Feature[] replacement = { new() };
        List<FeatureProfileBase> before = (List<FeatureProfileBase>)profile.Features;
        first.Equal = _ =>
        {
            profile.SetFeatures(replacement);
            return true;
        };
        profile.RemoveFeature(first);
        Check(
            profile.Features.SequenceEqual(replacement) && before.Count == 4,
            "Remove captures old receiver across equality callback replacement"
        );
        first.Equal = _ => throw new Failure();
        profile.SetFeatures(new FeatureProfileBase[] { first });
        Throws<Failure>(() => profile.RemoveFeature(second), "equality exception propagation");
        Check(profile.Features.Single() == first, "failed equality does not remove entry");
        first.Equal = null;
    }

    private static void ReplacementFailures()
    {
        Profile profile = new();
        Feature a = new(),
            b = new();
        profile.SetFeatures(new FeatureProfileBase[] { a });
        object prior = profile.Features;
        Throws<ArgumentNullException>(() => profile.SetFeatures(null), "null replacement collection");
        Check(ReferenceEquals(profile.Features, prior), "null construction failure leaves field unchanged");
        Source<FeatureProfileBase> source = new(b) { OnCount = () => throw new Failure() };
        Throws<Failure>(() => profile.SetFeatures(source), "Count callback failure");
        Check(
            ReferenceEquals(profile.Features, prior) && source.Calls.SequenceEqual(new[] { "Count" }),
            "Count precedes any publication/copy"
        );
        source.OnCount = () => Check(ReferenceEquals(profile.Features, prior), "old field visible during Count");
        source.OnCopy = () => throw new Failure();
        source.Calls.Clear();
        Throws<Failure>(() => profile.SetFeatures(source), "CopyTo callback failure");
        Check(
            ReferenceEquals(profile.Features, prior) && source.Calls.SequenceEqual(new[] { "Count", "CopyTo" }),
            "copy failure preserves field and does not enumerate"
        );
        source.OnCopy = () =>
        {
            profile.SetFeatures(new FeatureProfileBase[] { b });
            throw new Failure();
        };
        Throws<Failure>(() => profile.SetFeatures(source), "reentrant publication followed by failure");
        Check(profile.Features.Single() == b, "failed outer constructor does not roll back reentrant publication");
        source.OnCount = null;
        source.OnCopy = null;
        source.Calls.Clear();
        profile.SetFeatures(source);
        Check(
            source.Calls.SequenceEqual(new[] { "Count", "CopyTo" }) && profile.Features.Single() == b,
            "ICollection constructor fast path"
        );
        Source<FeatureProfileBase> empty = new() { OnCopy = () => throw new Failure() };
        profile.SetFeatures(empty);
        Check(!profile.Features.Any() && empty.Calls.SequenceEqual(new[] { "Count" }), "empty source publishes new list without CopyTo");
        Source<ImageEffectProfileBase> effects = new(new EffectProfile());
        profile.SetEffects(effects);
        object old = profile.ImageEffects;
        Throws<ArgumentNullException>(() => profile.SetEffects(null), "null effect collection");
        Check(ReferenceEquals(profile.ImageEffects, old), "null effect failure preserves existing field");
        effects.OnCopy = () => throw new Failure();
        Throws<Failure>(() => profile.SetEffects(effects), "effect CopyTo failure");
        Check(ReferenceEquals(profile.ImageEffects, old), "effect failure before publication");
    }

    private static void Effects()
    {
        Profile profile = new();
        EffectProfile a = new(),
            b = new() { Destroyed = true };
        List<ImageEffectProfileBase> values = new() { a, null, a, b };
        profile.SetEffects(values);
        IEnumerable<ImageEffectProfileBase> old = profile.ImageEffects;
        Check(
            !ReferenceEquals(profile.ImageEffects, values) && ReferenceEquals(profile.ImageEffects, profile.ImageEffectsList),
            "effect clone and exposed IList identity"
        );
        values.Clear();
        Check(profile.ImageEffects.Count() == 4, "effect snapshot independent of input");
        profile.SetEffects((IList<ImageEffectProfileBase>)profile.ImageEffects);
        Check(!ReferenceEquals(profile.ImageEffects, old) && profile.ImageEffects.SequenceEqual(old), "effect self replacement clones");
        profile.AddEffect(null);
        profile.AddEffect(b);
        profile.RemoveEffect(a);
        profile.RemoveEffect(null);
        Check(
            profile.ImageEffects.SequenceEqual(new ImageEffectProfileBase[] { a, b, null, b }) && old.Count() == 4,
            "effect mutations retain duplicates/order and old list"
        );
        profile.RemoveEffect(new EffectProfile());
        Check(profile.ImageEffects.Count() == 4, "absent effect removal ignored");
        ImageEffectProfileBase[] published = { new EffectProfile() };
        var original = (List<ImageEffectProfileBase>)profile.ImageEffects;
        a.Equal = _ =>
        {
            profile.SetEffects(published);
            return true;
        };
        profile.RemoveEffect(a);
        Check(profile.ImageEffects.SequenceEqual(published) && original.Count == 3, "effect equality callback uses captured old list");
        a.Equal = _ => throw new Failure();
        profile.SetEffects(new ImageEffectProfileBase[] { a });
        Throws<Failure>(() => profile.RemoveEffect(b), "effect equality failure propagates");
        Check(profile.ImageEffects.Single() == a, "effect equality failure leaves old element");
        a.Equal = null;
    }

    private static void Main()
    {
        ConstructorState();
        Features();
        ReplacementFailures();
        Effects();
        Console.WriteLine("RENDERSTACK_RENDERING_PROFILE_OK checks=" + checks);
    }
}
