// Explicit isolated dependency fixtures. Only VolumePropertyState and
// VolumePropertySet are actual recovered source; no engine/client executes.
using System;

namespace RenderStackStructure.Core
{
    public sealed class RenderStack { }
}

namespace Unity.Collections
{
    public struct NativeArray<T>
        where T : struct { }

    public enum Allocator
    {
        Persistent = 4,
    }

    public struct NativeList<T>
        where T : struct
    {
        public NativeList(Allocator allocator) => throw new NotImplementedException("Unused property-set fixture");

        public NativeArray<T> AsArray() => throw new NotImplementedException("Unused property-set fixture");

        public int Length => throw new NotImplementedException("Unused property-set fixture");
        public bool IsCreated => throw new NotImplementedException("Unused property-set fixture");
        public T this[int index] => throw new NotImplementedException("Unused property-set fixture");

        public void Add(T value) => throw new NotImplementedException("Unused property-set fixture");

        public void ResizeUninitialized(int length) => throw new NotImplementedException("Unused property-set fixture");

        public void Dispose() => throw new NotImplementedException("Unused property-set fixture");
    }
}

namespace RenderStackStructure.Volumes
{
    public class VolumeParameter
    {
        internal int Index;
        internal Func<State> Factory;

        internal State CreateState() => Factory();

        internal abstract class State
        {
            public bool Active;
            public virtual float Scale => 1f;

            public virtual void Reset()
            {
                Active = false;
            }

            internal void Blend(VolumeParameter parameter, float opacity, bool add)
            {
                Active = Active || opacity > 0;
                Accumulate(parameter, opacity, add);
            }

            protected abstract void Accumulate(VolumeParameter parameter, float opacity, bool add);
        }
    }

    public class VolumeParameter<T> : VolumeParameter
    {
        internal T Resolve(VolumePropertyState state, T baseline) => throw new NotImplementedException("Unused generic fixture");
    }

    public class VolumeValue<T>
        where T : struct, IEquatable<T>
    {
        internal T Staged;
#pragma warning disable CS0067 // Unused generic-binding boundary; this verifier does not invoke its events.
        internal event Action BaselineChanged;
#pragma warning restore CS0067

        internal void Bind() => throw new NotImplementedException("Unused generic fixture");

        internal void Unbind() => throw new NotImplementedException("Unused generic fixture");

        internal void Stage() => throw new NotImplementedException("Unused generic fixture");

        internal void ApplyStaged() => throw new NotImplementedException("Unused generic fixture");
    }

    public sealed class RenderStackVolumeProperty
    {
        internal Func<VolumeParameter[]> Read;
        internal VolumeParameter[] Parameters => Read();
        internal VolumePropertyMask Fields => throw new NotImplementedException("Unused property-set fixture");

        internal VolumeParameter[] PrepareParameters() => throw new NotImplementedException("Unused property-set fixture");

        internal VolumePropertyState Bind(RenderStackStructure.Core.RenderStack stack) =>
            throw new NotImplementedException("Unused property-set fixture");

        public sealed class MissingDependencyException : Exception
        {
            public Type RequiredType;
        }
    }

    public class RenderStackVolume
    {
        public string name;
        public System.Collections.Generic.IReadOnlyList<RenderStackVolumeProperty> Properties;
        public bool IsLocal => throw new NotImplementedException("Unused property-set fixture");

        public static implicit operator bool(RenderStackVolume value) => value != null;
    }

    internal readonly struct VolumePropertyMask
    {
#pragma warning disable CS0649 // Unused property-set boundary fields intentionally retain zero defaults.
        public readonly uint Override,
            Add,
            Discrete;
#pragma warning restore CS0649
    }

    public sealed class RenderStackPlayerVolume : RenderStackVolume { }

    internal sealed class VolumeBlendQuery
    {
        public struct BlendData
        {
#pragma warning disable CS0649 // Unused property-set boundary records intentionally retain zero defaults.
            public int PropertyIndex,
                StateIndex;
            public uint SetMask,
                AddMask;
            public float Opacity;
#pragma warning restore CS0649
        }
    }
}

namespace System.Runtime.CompilerServices
{
    // Used only by the verifier's runtime-generated callback fixture to implement
    // the actual source's private IBinding interface without altering its visibility.
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class IgnoresAccessChecksToAttribute : Attribute
    {
        public IgnoresAccessChecksToAttribute(string assemblyName)
        {
            AssemblyName = assemblyName;
        }

        public string AssemblyName { get; }
    }
}
