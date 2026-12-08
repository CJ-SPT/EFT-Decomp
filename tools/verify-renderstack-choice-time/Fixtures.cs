// Explicit fixtures for the isolated source verifier. Unity code is not executed.
using System;

namespace UnityEngine
{
    internal sealed class SerializeField : Attribute { }

    public static class Mathf
    {
        // Matches retained native subtraction, floor, clamp and strict >180 branch.
        public static float DeltaAngle(float current, float target)
        {
            float delta = Repeat(target - current, 360f);
            return delta > 180f ? delta - 360f : delta;
        }

        public static float Repeat(float value, float length)
        {
            float repeated = value - MathF.Floor(value / length) * length;
            if (repeated < 0f)
                return 0f;
            if (repeated > length)
                return length;
            return repeated;
        }
    }
}

namespace UnityEngine.Animations
{
    internal sealed class NotKeyableAttribute : Attribute { }
}

namespace RenderStackStructure.Volumes
{
    internal sealed class VolumePropertyState
    {
        private readonly VolumeParameter.State[] _parameters;

        public VolumePropertyState(params VolumeParameter.State[] parameters)
        {
            _parameters = parameters;
        }

        public VolumeParameter.State this[VolumeParameter parameter] => _parameters[parameter.Index];
    }
}
