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

    public struct NativeList<T>
        where T : struct { }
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
        internal event Action BaselineChanged;

        internal void Bind() => throw new NotImplementedException("Unused generic fixture");

        internal void Unbind() => throw new NotImplementedException("Unused generic fixture");

        internal void Stage() => throw new NotImplementedException("Unused generic fixture");

        internal void ApplyStaged() => throw new NotImplementedException("Unused generic fixture");
    }

    public sealed class RenderStackVolumeProperty
    {
        internal Func<VolumeParameter[]> Read;
        internal VolumeParameter[] Parameters => Read();
    }

    public class RenderStackVolume { }

    public sealed class RenderStackPlayerVolume : RenderStackVolume { }

    internal sealed class VolumeBlendQuery
    {
        public struct BlendData { }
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
