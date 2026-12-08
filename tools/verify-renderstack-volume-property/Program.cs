using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;
using UnityEngine;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(label);
    }

    private static TException Throws<TException>(Action action, string label)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException error)
        {
            Check(true, label);
            return error;
        }
        throw new InvalidOperationException(label);
    }

    private sealed class Probe : RenderStackVolumeProperty
    {
        public VolumeParameter[] Values;
        public int Reads;
        public bool Fail;
        public Action Reading;

        protected override VolumeParameter[] GetParameters()
        {
            Reads++;
            Reading?.Invoke();
            if (Fail)
                throw new ApplicationException();
            return Values;
        }

        internal override VolumePropertyState Bind(RenderStack stack) => throw new NotSupportedException();

        public Feature Require(RenderStack stack) => RequireFeature<Feature>(stack);

        public VolumePropertyState DirectWith(VolumeValue<float> value, VolumePropertyState.Resolver<float> resolver) =>
            BindValue(value, resolver);

        public VolumePropertyState RenderWith(
            RenderStack stack,
            Func<RendererValue, VolumeValue<float>> select,
            VolumePropertyState.Resolver<float> resolver
        ) => BindRenderer<RendererValue, float>(stack, select, resolver);

        public VolumePropertyState EffectWith(
            RenderStack stack,
            Func<EffectValue, VolumeValue<float>> select,
            VolumePropertyState.Resolver<float> resolver
        ) => BindImageEffect<EffectValue, float>(stack, select, resolver);
    }

    private sealed class Feature : IFeature { }

    private sealed class DecisionParameter : VolumeParameter<float>
    {
        public Action ReadChoice;

        public DecisionParameter()
            : base(0, true, RenderStackVolumeOperation.Set) { }

        public override bool IsChoice
        {
            get
            {
                ReadChoice?.Invoke();
                return false;
            }
        }

        internal override State CreateState() => throw new NotSupportedException();

        internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t) => throw new NotSupportedException();
    }

    private sealed class RendererValue : IFeatureRenderer
    {
        public VolumeValue<float> Value;
    }

    private class EffectValue : IImageEffect
    {
        public VolumeValue<float> Value;
    }

    private sealed class DerivedEffect : EffectValue { }

    private sealed class ProfileType : ImageEffectProfileBase
    {
        public Type Type;
        public int Reads;
        public Action Reading;
        public override Type EffectType
        {
            get
            {
                Reads++;
                Reading?.Invoke();
                return Type;
            }
        }
    }

    private sealed class TrackingCameras : IReadOnlyList<CameraRenderer>
    {
        public CameraRenderer Camera;
        public readonly List<string> Calls = new();
        public bool FailDispose;
        public int Count => 1;
        public CameraRenderer this[int index] => index == 0 ? Camera : throw new IndexOutOfRangeException();

        public IEnumerator<CameraRenderer> GetEnumerator()
        {
            Calls.Add("get");
            return new Iterator(this);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        private sealed class Iterator : IEnumerator<CameraRenderer>
        {
            private readonly TrackingCameras owner;
            private int index = -1;

            public Iterator(TrackingCameras owner)
            {
                this.owner = owner;
            }

            public CameraRenderer Current
            {
                get
                {
                    owner.Calls.Add("current");
                    return owner.Camera;
                }
            }
            object System.Collections.IEnumerator.Current => Current;

            public bool MoveNext()
            {
                owner.Calls.Add("move");
                return ++index == 0;
            }

            public void Reset() => throw new NotSupportedException();

            public void Dispose()
            {
                owner.Calls.Add("dispose");
                if (owner.FailDispose)
                    throw new ArithmeticException();
            }
        }
    }

    private static void Identity(ref float value) { }

    private static Probe One(float value = 1) => new Probe { Values = new VolumeParameter[] { new VolumeFloat(value, true) } };

    private static void Parameters()
    {
        var property = new Probe();
        foreach (VolumeParameter[] invalid in new[] { null, Array.Empty<VolumeParameter>(), new VolumeParameter[33] })
        {
            property.Values = invalid;
            string message = Throws<InvalidOperationException>(() => property.PrepareParameters(), "invalid parameter extent").Message;
            Check(message == "Volume property Probe must contain between 1 and 32 fields", "parameter count literal/type name");
        }
        var first = new VolumeFloat(1);
        property.Values = new VolumeParameter[] { first, first, new VolumeFloat(2) };
        VolumeParameter[] old = property.Parameters;
        Check(ReferenceEquals(old, property.Values) && first.Index == 1, "no copy or duplicate rejection; final index wins");
        int reads = property.Reads;
        property.Fail = true;
        Check(ReferenceEquals(property.Parameters, old) && property.Reads == reads, "cache hides later getter failure");
        Throws<ApplicationException>(() => property.PrepareParameters(), "forced prepare bypasses cache");
        property.Fail = false;
        var next = new VolumeFloat(3);
        next.Index = -8;
        property.Values = new VolumeParameter[] { next, null };
        Check(
            Throws<InvalidOperationException>(() => property.PrepareParameters(), "null parameter").Message
                == "Volume property Probe has a missing parameter at index 1",
            "missing parameter index literal"
        );
        Check(next.Index == 0 && ReferenceEquals(property.Parameters, old), "failed preparation leaves earlier indices and prior cache");
        ((ISerializationCallbackReceiver)property).OnBeforeSerialize();
        Check(ReferenceEquals(property.Parameters, old), "before serialization no cache effect");
        ((ISerializationCallbackReceiver)property).OnAfterDeserialize();
        Throws<InvalidOperationException>(() => _ = property.Parameters, "deserialize invalidates cache");
        property.Values = Enumerable.Range(0, 32).Select(_ => (VolumeParameter)new VolumeFloat(0)).ToArray();
        property.PrepareParameters();
        Check(property.Parameters.Select(p => p.Index).SequenceEqual(Enumerable.Range(0, 32)), "all 32 indices assigned");
    }

    private static void Masks()
    {
        for (int bit = 0; bit < 32; bit++)
        {
            var values = Enumerable.Range(0, 32).Select(_ => (VolumeParameter)new VolumeFloat(0)).ToArray();
            values[bit].Override = true;
            var property = new Probe { Values = values };
            foreach (
                var operation in new[] { RenderStackVolumeOperation.Set, RenderStackVolumeOperation.Add, (RenderStackVolumeOperation)255 }
            )
            {
                values[bit].Operation = operation;
                var mask = property.Fields;
                Check(
                    mask.Override == (1u << bit)
                        && mask.Add == (operation == RenderStackVolumeOperation.Add ? 1u << bit : 0)
                        && mask.Discrete == 0,
                    "linear mask exact flags"
                );
            }
            values[bit] = new VolumeChoice<int>(4, true);
            property.PrepareParameters();
            var choiceMask = property.Fields;
            Check(choiceMask.Override == (1u << bit) && choiceMask.Discrete == (1u << bit) && choiceMask.Add == 0, "choice discrete mask");
            values[bit].Override = false;
            Check(property.Fields.Override == 0, "disabled field omitted");
        }
    }

    private static void Interpolation()
    {
        var destination = One();
        var start = One(2);
        var end = One(6);
        Check(
            !destination.Lerp(start, end, 0.25f) && ((VolumeFloat)destination.Values[0]).Value == 3,
            "value interpolation without mask change"
        );
        start.Values[0].Override = false;
        Check(destination.Lerp(start, end, 0.25f) && !destination.Values[0].Override, "selected inactive endpoint changes mask");
        Check(
            destination.Lerp(null, end, float.NaN) && ((VolumeFloat)destination.Values[0]).Value == 6,
            "NaN selects end; missing endpoint collapses to selected value"
        );
        start.Values[0].Override = true;
        Check(
            !destination.Lerp(start, end, float.NaN) && float.IsNaN(((VolumeFloat)destination.Values[0]).Value),
            "NaN arithmetic when both endpoints override"
        );
        // A short source fails after preceding destination elements already ran.
        var two = new Probe { Values = new VolumeParameter[] { new VolumeFloat(0, true), new VolumeFloat(0, true) } };
        Throws<IndexOutOfRangeException>(() => two.Lerp(start, end, 1), "short source");
        Check(((VolumeFloat)two.Values[0]).Value == 6, "partial lerp survives later bounds failure");
        var missing = new RenderStackVolumeProperty.MissingDependencyException(typeof(Feature));
        Check(
            missing.RequiredType == typeof(Feature)
                && missing.Message == "Feature is missing"
                && missing.HResult == unchecked((int)0x80131509),
            "missing dependency payload"
        );
        Throws<NullReferenceException>(
            () => new RenderStackVolumeProperty.MissingDependencyException(null),
            "null dependency type dereferenced"
        );
    }

    private static void Bindings()
    {
        var property = One(5);
        var parameter = (VolumeFloat)property.Values[0];
        var first = new VolumeValue<float>(1, Identity);
        var state = property.DirectWith(first, (VolumePropertyState s, ref float result) => result = s.Resolve(parameter, result));
        state.Reset();
        state.Blend(property, 1, 0, 1);
        state.Stage();
        state.Evaluate();
        state.Apply();
        Check(first.Current == 5, "direct binding composes actual state/value/parameter");
        state.Dispose();
        Check(first.Current == 1, "direct binding disposal restores baseline");
        var stack = new RenderStack { FindFeature = _ => new Feature() };
        Check(property.Require(stack) != null, "required feature success");
        stack.FindFeature = _ => null;
        Check(
            Throws<RenderStackVolumeProperty.MissingDependencyException>(
                () => property.Require(stack),
                "required feature missing"
            ).RequiredType == typeof(Feature),
            "required feature type"
        );
        Throws<NullReferenceException>(() => property.Require(null), "null feature stack");
        var second = new VolumeValue<float>(2, Identity);
        var renderer1 = new RendererValue { Value = first };
        var renderer2 = new RendererValue { Value = second };
        var cameras = new List<CameraRenderer>
        {
            new CameraRenderer { FeatureRenderer = _ => renderer1 },
            new CameraRenderer { FeatureRenderer = _ => null },
            new CameraRenderer { FeatureRenderer = _ => renderer2 },
        };
        stack.Renderers = cameras;
        int selections = 0;
        state = property.RenderWith(
            stack,
            owner =>
            {
                selections++;
                return owner.Value;
            },
            (VolumePropertyState s, ref float result) => result += 10
        );
        Check(selections == 2, "null renderer owners skipped");
        state.Stage();
        state.Evaluate();
        state.Apply();
        Check(first.Current == 11 && second.Current == 12, "camera collection resolves each actual value");
        state.Dispose();
        Check(first.Current == 1 && second.Current == 2, "camera binding releases entries");
        var profile = new ProfileType { Type = typeof(DerivedEffect) };
        stack.Profile = new Profile { Read = () => new[] { profile } };
        var effect = new EffectValue { Value = first };
        cameras[0].ImageEffect = _ => effect;
        cameras[1].ImageEffect = _ => null;
        cameras[2].ImageEffect = _ => effect;
        state = property.EffectWith(stack, owner => owner.Value, (VolumePropertyState s, ref float result) => result += 2);
        Check(profile.Reads == 1, "assignable profile validates requested base effect");
        state.Stage();
        state.Evaluate();
        state.Apply();
        Check(first.Current == 3, "duplicate camera value is deduplicated by actual bindings");
        state.Dispose();
        profile.Type = typeof(string);
        Check(
            Throws<RenderStackVolumeProperty.MissingDependencyException>(
                () => property.EffectWith(stack, null, null),
                "effect absent"
            ).RequiredType == typeof(EffectValue),
            "effect type diagnostic precedes selector use"
        );
        stack.Profile.Read = () => null;
        Check(
            Throws<ArgumentNullException>(() => property.EffectWith(stack, null, null), "null profile enumeration").ParamName == "source",
            "Enumerable.Any retains source validation"
        );
        stack.Profile.Read = () => new ImageEffectProfileBase[] { null };
        Throws<NullReferenceException>(() => property.EffectWith(stack, null, null), "null profile element");
        Throws<NullReferenceException>(() => property.RenderWith(null, null, null), "null camera stack");
    }

    private static void FailureOrder()
    {
        var decision = new DecisionParameter();
        var property = new Probe { Values = new VolumeParameter[] { decision } };
        decision.ReadChoice = () =>
            typeof(VolumeParameter)
                .GetField("_operation", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(decision, RenderStackVolumeOperation.Add);
        Check(property.Fields.Add == 1, "operation is read after virtual choice callback");
        decision.ReadChoice = () => throw new ApplicationException();
        Throws<ApplicationException>(() => _ = property.Fields, "choice getter failure");
        Check(property.Reads == 1, "field failure retains prepared parameter cache");

        var order = new List<string>();
        var destination = One();
        var start = One(2);
        var end = One(6);
        destination.Reading = () => order.Add("destination");
        start.Reading = () => order.Add("start");
        end.Reading = () => order.Add("end");
        destination.Lerp(start, end, 0.5f);
        Check(order.SequenceEqual(new[] { "destination", "start", "end" }), "all factories run in destination/start/end order");
        var captured = destination.Values;
        ((ISerializationCallbackReceiver)start).OnAfterDeserialize();
        start.Reading = () =>
        {
            destination.Values = new VolumeParameter[] { new VolumeFloat(100, true) };
            ((ISerializationCallbackReceiver)destination).OnAfterDeserialize();
        };
        destination.Lerp(start, end, 1);
        Check(
            ((VolumeFloat)captured[0]).Value == 6 && ((VolumeFloat)destination.Values[0]).Value == 100,
            "destination array captured before source factory callback"
        );

        var invalid = new Probe();
        Throws<InvalidOperationException>(() => invalid.RenderWith(null, null, null), "parameter validation precedes null camera stack");
        var stack = new RenderStack { Profile = new Profile { Read = () => Array.Empty<ImageEffectProfileBase>() } };
        Throws<RenderStackVolumeProperty.MissingDependencyException>(
            () => invalid.EffectWith(stack, null, null),
            "profile validation precedes parameter factory"
        );
        Check(invalid.Reads == 1, "missing profile never invokes parameter factory");
        var matching = new ProfileType { Type = typeof(DerivedEffect) };
        stack.Profile.Read = () => new ImageEffectProfileBase[] { matching, null };
        var valid = One();
        var state = valid.EffectWith(stack, null, null);
        Check(matching.Reads == 1, "profile Any stops before later null entry");
        state.Stage();
        state.Evaluate();
        state.Apply();
        state.Dispose();
        Check(true, "empty camera collection tolerates unused null selector/resolver");
        stack.Profile = null;
        state = valid.RenderWith(stack, null, null);
        state.Dispose();
        Check(true, "renderer binding does not inspect profile");
        var profiles = new List<ImageEffectProfileBase>();
        var mutating = new ProfileType { Type = typeof(string), Reading = () => profiles.Clear() };
        profiles.Add(mutating);
        stack.Profile = new Profile { Read = () => profiles };
        Throws<InvalidOperationException>(
            () => valid.EffectWith(stack, null, null),
            "nonmatching profile mutation invalidates original enumerator"
        );
        Check(mutating.Reads == 1, "mutation observed before next version check");
        mutating.Type = typeof(DerivedEffect);
        profiles.Add(mutating);
        state = valid.EffectWith(stack, null, null);
        Check(mutating.Reads == 2 && profiles.Count == 0, "matching profile mutation short-circuits before another MoveNext");
        state.Dispose();
        var tracked = new TrackingCameras { Camera = new CameraRenderer { FeatureRenderer = _ => throw new ApplicationException() } };
        stack.Renderers = tracked;
        Throws<ApplicationException>(() => valid.RenderWith(stack, null, null), "camera finder failure");
        Check(tracked.Calls.SequenceEqual(new[] { "get", "move", "current", "dispose" }), "camera enumerator disposed when lookup fails");
        tracked.Calls.Clear();
        tracked.FailDispose = true;
        try
        {
            Throws<ArithmeticException>(() => valid.RenderWith(stack, null, null), "enumerator cleanup exception replaces lookup failure");
        }
        catch (ApplicationException error)
        {
            throw new InvalidOperationException("Enumerator cleanup failed to replace the lookup exception.", error);
        }
        Check(tracked.Calls.Last() == "dispose", "cleanup always reached");
    }

    private static void Main()
    {
        Parameters();
        Masks();
        Interpolation();
        Bindings();
        FailureOrder();
        Console.WriteLine("RENDERSTACK_VOLUME_PROPERTY_OK checks=" + checks);
    }
}
