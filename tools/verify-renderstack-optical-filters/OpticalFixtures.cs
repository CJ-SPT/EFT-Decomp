// Typed external SDK members needed by unchanged selected game sources.
using System;

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SpaceAttribute : Attribute
    {
        public SpaceAttribute() { }

        public SpaceAttribute(float height) { }
    }

    public sealed partial class AnimationCurve
    {
        public static AnimationCurve EaseInOut(float startTime, float startValue, float endTime, float endValue)
        {
            AnimationCurve curve = new(new Keyframe(startTime, startValue), new Keyframe(endTime, endValue));
            IntegrationBoundary.Hit("curve.ease", curve, startTime, startValue, endTime, endValue);
            return curve;
        }
    }

    public partial struct Color : IEquatable<Color>
    {
        public bool Equals(Color other) => r.Equals(other.r) && g.Equals(other.g) && b.Equals(other.b) && a.Equals(other.a);
    }

    public sealed partial class Material
    {
        public void SetTexture(int nameID, Texture value) => IntegrationBoundary.Hit("material.texture", this, nameID, value);

        public void SetFloat(int nameID, float value) => IntegrationBoundary.Hit("material.float", this, nameID, value);

        public void SetColor(int nameID, Color value) => IntegrationBoundary.Hit("material.color", this, nameID, value);
    }

    public partial class Texture
    {
        private int aniso;
        public int anisoLevel
        {
            get
            {
                IntegrationBoundary.Hit("texture.aniso.get", this);
                return aniso;
            }
            set
            {
                IntegrationBoundary.Hit("texture.aniso.set", this, value);
                aniso = value;
            }
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }
}
