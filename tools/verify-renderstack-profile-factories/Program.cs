using System;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Data;

internal static class Program
{
    private static int checks;

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new InvalidOperationException(label);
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

    private sealed class Marker : Exception { }

    private sealed class Feature : IFeature { }

    private sealed class Effect : IImageEffect { }

    private sealed class DerivedFeature : FeatureProfile<Feature>
    {
        internal Feature Value;
        internal Exception Failure;
        internal int Calls;

        protected override Feature CreateInternal()
        {
            Calls++;
            if (Failure != null)
                throw Failure;
            return Value;
        }
    }

    private sealed class DerivedEffect : ImageEffectProfile<Effect>
    {
        internal Effect Value;
        internal Exception Failure;
        internal ImageEffectContext Context;
        internal int Calls;

        protected override Effect CreateInternal(ImageEffectContext context)
        {
            Calls++;
            Context = context;
            if (Failure != null)
                throw Failure;
            return Value;
        }
    }

    private sealed class Payload
    {
        internal static int Constructions;

        public Payload()
        {
            Constructions++;
        }
    }

    private enum Small : sbyte
    {
        High = 127,
        Low = -128,
        Zero = 0,
        Alias = 0,
    }

    private enum Wide : ulong
    {
        Huge = ulong.MaxValue,
        Zero = 0,
        One = 1,
    }

    private enum Empty : int { }

    private enum Ordinary : int
    {
        Low = -1,
        Medium = 3,
        High = 200,
    }

    private static FieldInfo Field(object owner, string name) =>
        owner.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);

    private static Array Containers(object owner) => (Array)Field(owner, "_containers").GetValue(owner);

    private static void SetContainers(object owner, Array value) => Field(owner, "_containers").SetValue(owner, value);

    private static Array NewContainers(object owner, int count) =>
        Array.CreateInstance(Field(owner, "_containers").FieldType.GetElementType(), count);

    private static object NewContainer(object owner, object key) =>
        Activator.CreateInstance(Field(owner, "_containers").FieldType.GetElementType(), key);

    private static void FactoryChecks()
    {
        Boundary.Calls.Clear();
        Boundary.Constructor = instance =>
        {
            if (instance is ImageEffectProfileBase effect)
                Check(effect.IsEnabled, "enabled field initialization precedes external base ctor");
        };
        DerivedFeature feature = new();
        DerivedEffect effect = new();
        Check(Boundary.Calls.Count == 2, "one external base constructor per profile");
        Check(feature.CameraPurpose == null && effect.CameraPurpose == null, "serialized camera purpose remains null");
        Check(effect.IsEnabled, "default enabled");
        Check(effect.EffectType == typeof(Effect), "effect generic type identity");
        Check(effect.Calls == 0, "EffectType does not create an effect");
        FeatureProfileBase featureBase = feature;
        ImageEffectProfileBase effectBase = effect;
        Check(featureBase.Create() == null && feature.Calls == 1, "feature forwards null result");
        Feature value = new();
        feature.Value = value;
        Check(ReferenceEquals(featureBase.Create(), value) && feature.Calls == 2, "feature virtual dispatch preserves result");
        Effect result = new();
        ImageEffectContext context = new();
        effect.Value = result;
        Check(
            ReferenceEquals(effectBase.Create(context), result) && ReferenceEquals(effect.Context, context) && effect.Calls == 1,
            "effect virtual dispatch preserves context/result"
        );
        effect.Value = null;
        Check(
            effectBase.Create(null) == null && effect.Context == null && effect.Calls == 2,
            "effect accepts null context and null result"
        );
        feature.Failure = new Marker();
        effect.Failure = new Marker();
        Throws<Marker>(() => featureBase.Create(), "feature exception propagation");
        Throws<Marker>(() => effectBase.Create(context), "effect exception propagation");
        Check(feature.Calls == 3 && effect.Calls == 3 && ReferenceEquals(effect.Context, context), "exception paths dispatch once");
        Check(typeof(FeatureProfile<Feature>).GetMethod("Create").IsFinal, "feature factory sealed");
        Check(
            typeof(ImageEffectProfile<Effect>).GetProperty("EffectType").GetMethod.IsFinal
                && typeof(ImageEffectProfile<Effect>).GetMethod("Create").IsFinal,
            "effect type and factory sealed"
        );
        Boundary.Constructor = _ => throw new Marker();
        Throws<Marker>(() => new DerivedFeature(), "feature external constructor failure");
        Throws<Marker>(() => new DerivedEffect(), "effect external constructor failure");
        Boundary.Constructor = null;
    }

    private static void EnumChecks<T>()
        where T : struct, Enum
    {
        Payload.Constructions = 0;
        QualitySettings<Payload, T> quality = new();
        Check(quality.Default.Equals(default(T)) && Containers(quality) == null, "uninitialized serialized fields " + typeof(T));
        Throws<NullReferenceException>(() => quality.Get(), "uninitialized lookup " + typeof(T));
        quality.OnAfterDeserialize();
        Check(Containers(quality) == null, "after deserialize is empty " + typeof(T));
        quality.OnBeforeSerialize();
        Array values = Enum.GetValues(typeof(T));
        Array items = Containers(quality);
        Check(items.Length == values.Length, "enum count includes aliases " + typeof(T));
        for (int i = 0; i < values.Length; i++)
        {
            object item = items.GetValue(i);
            Check(Field(item, "_quality").GetValue(item).Equals(values.GetValue(i)), "enum value order " + typeof(T));
            Check(Field(item, "_data").GetValue(item) == null, "data never constructed " + typeof(T));
            Check(quality.Get((T)values.GetValue(i)) == null, "null serialized data " + typeof(T));
        }
        Check(Payload.Constructions == 0, "new constraint does not imply data construction " + typeof(T));
        quality.OnBeforeSerialize();
        Check(ReferenceEquals(items, Containers(quality)), "same length preserves array identity " + typeof(T));
        quality.OnAfterDeserialize();
        Check(ReferenceEquals(items, Containers(quality)), "after deserialize preserves identity " + typeof(T));
        Array wrong = NewContainers(quality, values.Length + 1);
        SetContainers(quality, wrong);
        quality.OnBeforeSerialize();
        Check(
            !ReferenceEquals(wrong, Containers(quality)) && Containers(quality).Length == values.Length,
            "mismatched count replaces array " + typeof(T)
        );
        Array nulls = NewContainers(quality, values.Length);
        SetContainers(quality, nulls);
        quality.OnBeforeSerialize();
        Check(ReferenceEquals(nulls, Containers(quality)), "same length null slots preserved " + typeof(T));
        if (values.Length > 0)
            Throws<NullReferenceException>(() => quality.Get((T)values.GetValue(0)), "null container lookup " + typeof(T));
        else
            Check(quality.Get() == null, "empty enum lookup");
    }

    private static void LookupChecks()
    {
        QualitySettings<Payload, Ordinary> quality = new();
        quality.OnBeforeSerialize();
        Array items = Containers(quality);
        Payload first = new();
        Payload second = new();
        object a = NewContainer(quality, Ordinary.Medium);
        object b = NewContainer(quality, Ordinary.Medium);
        object c = NewContainer(quality, Ordinary.High);
        Field(a, "_data").SetValue(a, first);
        Field(b, "_data").SetValue(b, second);
        items.SetValue(a, 0);
        items.SetValue(b, 1);
        items.SetValue(c, 2);
        Check(ReferenceEquals(quality.Get(Ordinary.Medium), first), "first matching duplicate wins");
        Check(quality.Get(Ordinary.Low) == null && quality.Get((Ordinary)123) == null, "missing key returns null");
        Field(quality, "_default").SetValue(quality, Ordinary.Medium);
        Check(quality.Default == Ordinary.Medium && ReferenceEquals(quality.Get(), first), "parameterless lookup uses serialized default");
        quality.OnBeforeSerialize();
        Check(ReferenceEquals(quality.Get(), first) && ReferenceEquals(items, Containers(quality)), "same count preserves keys and data");
        Field(a, "_data").SetValue(a, null);
        Check(quality.Get(Ordinary.Medium) == null, "first matching null data stops lookup");
        items.SetValue(null, 0);
        Throws<NullReferenceException>(() => quality.Get(Ordinary.High), "null before later match throws");
        items.SetValue(a, 0);
        items.SetValue(null, 1);
        Check(quality.Get(Ordinary.Medium) == null, "early match avoids later null element");
        SetContainers(quality, NewContainers(quality, 0));
        quality.OnAfterDeserialize();
        Check(Containers(quality).Length == 0 && quality.Default == Ordinary.Medium, "deserialize does not repair or reset fields");
        quality.OnBeforeSerialize();
        Check(
            Containers(quality).Length == 3 && quality.Get(Ordinary.Medium) == null && quality.Default == Ordinary.Medium,
            "count repair discards prior data and preserves default"
        );
        Check(Payload.Constructions == 2, "serialization only created containers");
    }

    private static void Main()
    {
        FactoryChecks();
        EnumChecks<Small>();
        EnumChecks<Wide>();
        EnumChecks<Empty>();
        EnumChecks<Ordinary>();
        LookupChecks();
        Console.WriteLine($"RENDERSTACK_PROFILE_FACTORIES_OK checks={checks}");
    }
}
