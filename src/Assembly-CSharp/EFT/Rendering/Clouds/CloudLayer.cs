// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x2002249")]
[CreateAssetMenu(menuName = "Settings/Clouds/Create CloudLayer Settings", fileName = "CloudLayerSettings", order = 0)]
public class CloudLayer : CloudSettings
{
    [Serializable]
    [Token(Token = "0x200224A")]
    public class CloudMap
    {
        [Token(Token = "0x400C578")]
        [FieldOffset(Offset = "0x0")]
        internal static Texture2D DefaultTexture;

        [Token(Token = "0x400C579")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Specify the texture HDRP uses to render the clouds ( in LatLong layout).")]
        public Texture2D CloudTexture;

        [NonSerialized]
        [Token(Token = "0x400C57A")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Opacity multiplier for the red channel.")]
        [Range(0f, 1f)]
        public float OpacityR;

        [NonSerialized]
        [Token(Token = "0x400C57B")]
        [FieldOffset(Offset = "0x1C")]
        [Tooltip("Opacity multiplier for the green channel .")]
        [Range(0f, 1f)]
        public float OpacityG;

        [NonSerialized]
        [Token(Token = "0x400C57C")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("Opacity multiplier for the  blue channel.")]
        [Range(0f, 1f)]
        public float OpacityB;

        [NonSerialized]
        [Token(Token = "0x400C57D")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("Opacity multiplier for the alpha channel.")]
        [Range(0f, 1f)]
        public float OpacityA;

        [Token(Token = "0x400C57E")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Altitude of the bottom of the cloud layer in meters.")]
        [Min(0f)]
        public float Altitude;

        [Token(Token = "0x400C57F")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("Sets the rotation of the clouds (in degrees).")]
        [Range(0f, 360f)]
        public float Rotation;

        [Token(Token = "0x400C580")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Specifies the color HDRP uses to tint the clouds.")]
        public Color Tint;

        [Token(Token = "0x400C581")]
        [FieldOffset(Offset = "0x40")]
        [InspectorName("Exposure Compensation")]
        [Tooltip("Sets the exposure compensation of the clouds in EV.")]
        public float Exposure;

        [Token(Token = "0x400C582")]
        [FieldOffset(Offset = "0x44")]
        [InspectorName("Orientation")]
        [Tooltip(
            "Controls the orientation of the wind relative  to the X world vector.\nThis value can be relative to the Global Wind Orientation defined in the Visual Environment."
        )]
        [Range(0f, 360f)]
        public float ScrollOrientation;

        [Token(Token = "0x400C583")]
        [FieldOffset(Offset = "0x48")]
        [InspectorName("Min Speed")]
        [Tooltip("Sets the minimal wind speed in kilometers per hour.")]
        public float MinScrollSpeed;

        [Token(Token = "0x400C584")]
        [FieldOffset(Offset = "0x4C")]
        [InspectorName("Max Speed")]
        [Tooltip("Sets the maximal wind speed in kilometers per hour.")]
        public float MaxScrollSpeed;

        [NonSerialized]
        [Token(Token = "0x400C585")]
        [FieldOffset(Offset = "0x50")]
        [HideInInspector]
        public float ScrollSpeed;

        [Token(Token = "0x400C586")]
        [FieldOffset(Offset = "0x54")]
        [InspectorName("Raymarching")]
        [Tooltip("Simulates cloud self-shadowing using raymarching.")]
        public bool Lighting;

        [NonSerialized]
        [Token(Token = "0x400C587")]
        [FieldOffset(Offset = "0x58")]
        [Tooltip("Number of raymarching steps.")]
        [Range(2f, 32f)]
        public int Steps;

        [Token(Token = "0x400C588")]
        [FieldOffset(Offset = "0x5C")]
        [InspectorName("Density")]
        [Tooltip("Density of the cloud layer.")]
        [Range(0f, 1f)]
        public float Thickness;

        [Token(Token = "0x400C589")]
        [FieldOffset(Offset = "0x60")]
        [Tooltip(
            "Controls the influence of the ambient probe on the cloud layer volume. A lower value will suppress the ambient light  and produce darker clouds overall."
        )]
        [Range(0f, 1f)]
        public float AmbientProbeDimmer;

        [NonSerialized]
        [Token(Token = "0x400C58A")]
        [FieldOffset(Offset = "0x64")]
        [Tooltip(
            "Projects a portion of the clouds around the sun  light to simulate cloud shadows. This will override the cookie of your directional light."
        )]
        public bool CastShadows;

        [NonSerialized]
        [Token(Token = "0x400C58B")]
        [FieldOffset(Offset = "0x68")]
        public float ScrollFactor;

        [Token(Token = "0x17001FAC")]
        internal int NumSteps
        {
            [Token(Token = "0x600DC9F")]
            [Address(RVA = "0xC03330", Offset = "0xC01D30", VA = "0x180C03330")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC9F token=0x600DC9F RVA=0xC03330"); }
        }

        [Token(Token = "0x17001FAD")]
        internal Vector4 Opacities
        {
            [Token(Token = "0x600DCA0")]
            [Address(RVA = "0xC03340", Offset = "0xC01D40", VA = "0x180C03340")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA0 token=0x600DCA0 RVA=0xC03340"); }
        }

        [Token(Token = "0x17001FAE")]
        internal Color Color
        {
            [Token(Token = "0x600DCA1")]
            [Address(RVA = "0xC03360", Offset = "0xC01D60", VA = "0x180C03360")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA1 token=0x600DCA1 RVA=0xC03360"); }
        }

        [Token(Token = "0x600DCA2")]
        [Address(RVA = "0xC03410", Offset = "0xC01E10", VA = "0x180C03410")]
        internal Vector4 GetRenderingParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA2 token=0x600DCA2 RVA=0xC03410");
        }

        [Token(Token = "0x600DCA3")]
        [Address(RVA = "0xC034B0", Offset = "0xC01EB0", VA = "0x180C034B0")]
        internal (Vector4, Vector4) GetBakingParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA3 token=0x600DCA3 RVA=0xC034B0");
        }

        [Token(Token = "0x600DCA4")]
        [Address(RVA = "0xC03560", Offset = "0xC01F60", VA = "0x180C03560")]
        internal int GetBakingHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA4 token=0x600DCA4 RVA=0xC03560");
        }

        [Token(Token = "0x600DCA5")]
        [Address(RVA = "0xC036F0", Offset = "0xC020F0", VA = "0x180C036F0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA5 token=0x600DCA5 RVA=0xC036F0");
        }

        [Token(Token = "0x600DCA6")]
        [Address(RVA = "0xC039D0", Offset = "0xC023D0", VA = "0x180C039D0")]
        public CloudMap()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCA6 token=0x600DCA6 RVA=0xC039D0");
        }
    }

    [Token(Token = "0x400C56D")]
    private const int ANGLE_TOLERANCE = 3;

    [Token(Token = "0x400C56E")]
    public const float DefaultPlanetRadius = 6378100f;

    [Token(Token = "0x400C56F")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Controls the global opacity of the cloud layer.")]
    [Range(0f, 1f)]
    public float Opacity;

    [NonSerialized]
    [Token(Token = "0x400C570")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Specifies the resolution of the texture HDRP  uses to represent the clouds.")]
    public CloudResolution Resolution;

    [Token(Token = "0x400C571")]
    [FieldOffset(Offset = "0x20")]
    [Header("Cloud Shadows")]
    [Tooltip("Controls the opacity of the cloud shadows.")]
    public float ShadowMultiplier;

    [Token(Token = "0x400C572")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Controls the tint of the cloud shadows.")]
    public Color ShadowTint;

    [NonSerialized]
    [Token(Token = "0x400C573")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Specifies the resolution of the texture HDRP uses to represent the cloud shadows.")]
    public CloudShadowsResolution ShadowResolution;

    [Token(Token = "0x400C574")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Specifies the size of the projected shadows.")]
    public float ShadowSize;

    [Token(Token = "0x400C575")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Specifies the position of the planet and its radius")]
    public Vector4 PlanetCenterRadius;

    [Token(Token = "0x400C576")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 0.5f)]
    public float StretchDistance;

    [Token(Token = "0x400C577")]
    [FieldOffset(Offset = "0x50")]
    public CloudMap LayerA;

    [Token(Token = "0x17001FAB")]
    internal bool CastShadows
    {
        [Token(Token = "0x600DC98")]
        [Address(RVA = "0xC02B20", Offset = "0xC01520", VA = "0x180C02B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC98 token=0x600DC98 RVA=0xC02B20"); }
    }

    [Token(Token = "0x600DC99")]
    [Address(RVA = "0xC02B40", Offset = "0xC01540", VA = "0x180C02B40")]
    private static Vector3Int CastToInt3(Vector3 vec, int tolerance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC99 token=0x600DC99 RVA=0xC02B40");
    }

    [Token(Token = "0x600DC9A")]
    [Address(RVA = "0xC02B90", Offset = "0xC01590", VA = "0x180C02B90")]
    private static int RoundWithTolerance(int value, int tolerance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC9A token=0x600DC9A RVA=0xC02B90");
    }

    [Token(Token = "0x600DC9B")]
    [Address(RVA = "0xC02BA0", Offset = "0xC015A0", VA = "0x180C02BA0")]
    internal int GetBakingHashCode(Light sunLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC9B token=0x600DC9B RVA=0xC02BA0");
    }

    [Token(Token = "0x600DC9C")]
    [Address(RVA = "0xC03060", Offset = "0xC01A60", VA = "0x180C03060", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC9C token=0x600DC9C RVA=0xC03060");
    }

    [Token(Token = "0x600DC9D")]
    [Address(RVA = "0xC030D0", Offset = "0xC01AD0", VA = "0x180C030D0")]
    [RuntimeInitializeOnLoadMethod]
    private static void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC9D token=0x600DC9D RVA=0xC030D0");
    }

    [Token(Token = "0x600DC9E")]
    [Address(RVA = "0xC03170", Offset = "0xC01B70", VA = "0x180C03170")]
    public CloudLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC9E token=0x600DC9E RVA=0xC03170");
    }
}
