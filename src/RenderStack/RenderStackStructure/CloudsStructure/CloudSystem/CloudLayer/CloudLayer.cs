// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;

[Token(Token = "0x2000366")]
[CreateAssetMenu(menuName = "Settings/Clouds/Create CloudLayer Settings", fileName = "CloudLayerSettings", order = 0)]
public class CloudLayer : CloudSettings
{
    [Serializable]
    [Token(Token = "0x2000367")]
    public class CloudMap
    {
        [Token(Token = "0x40016B9")]
        [FieldOffset(Offset = "0x0")]
        internal static Texture2D DefaultTexture;

        [Token(Token = "0x40016BA")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Specify the texture HDRP uses to render the clouds ( in LatLong layout).")]
        public Texture2D CloudTexture;

        [NonSerialized]
        [Token(Token = "0x40016BB")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Opacity multiplier for the red channel.")]
        [Range(0f, 1f)]
        public float OpacityR;

        [NonSerialized]
        [Token(Token = "0x40016BC")]
        [FieldOffset(Offset = "0x1C")]
        [Tooltip("Opacity multiplier for the green channel .")]
        [Range(0f, 1f)]
        public float OpacityG;

        [NonSerialized]
        [Token(Token = "0x40016BD")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("Opacity multiplier for the  blue channel.")]
        [Range(0f, 1f)]
        public float OpacityB;

        [NonSerialized]
        [Token(Token = "0x40016BE")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("Opacity multiplier for the alpha channel.")]
        [Range(0f, 1f)]
        public float OpacityA;

        [Token(Token = "0x40016BF")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Altitude of the bottom of the cloud layer in meters.")]
        [Min(0f)]
        public float Altitude;

        [Token(Token = "0x40016C0")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("Sets the rotation of the clouds (in degrees).")]
        [Range(0f, 360f)]
        public float Rotation;

        [Token(Token = "0x40016C1")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Specifies the color HDRP uses to tint the clouds.")]
        public Color Tint;

        [Token(Token = "0x40016C2")]
        [FieldOffset(Offset = "0x40")]
        [InspectorName("Exposure Compensation")]
        [Tooltip("Sets the exposure compensation of the clouds in EV.")]
        public float Exposure;

        [Token(Token = "0x40016C3")]
        [FieldOffset(Offset = "0x44")]
        [InspectorName("Orientation")]
        [Tooltip(
            "Controls the orientation of the wind relative  to the X world vector.\nThis value can be relative to the Global Wind Orientation defined in the Visual Environment."
        )]
        [Range(0f, 360f)]
        public float ScrollOrientation;

        [Token(Token = "0x40016C4")]
        [FieldOffset(Offset = "0x48")]
        [InspectorName("Min Speed")]
        [Tooltip("Sets the minimal wind speed in kilometers per hour.")]
        public float MinScrollSpeed;

        [Token(Token = "0x40016C5")]
        [FieldOffset(Offset = "0x4C")]
        [InspectorName("Max Speed")]
        [Tooltip("Sets the maximal wind speed in kilometers per hour.")]
        public float MaxScrollSpeed;

        [NonSerialized]
        [Token(Token = "0x40016C6")]
        [FieldOffset(Offset = "0x50")]
        [HideInInspector]
        public float ScrollSpeed;

        [Token(Token = "0x40016C7")]
        [FieldOffset(Offset = "0x54")]
        [InspectorName("Raymarching")]
        [Tooltip("Simulates cloud self-shadowing using raymarching.")]
        public bool Lighting;

        [NonSerialized]
        [Token(Token = "0x40016C8")]
        [FieldOffset(Offset = "0x58")]
        [Tooltip("Number of raymarching steps.")]
        [Range(2f, 32f)]
        public int Steps;

        [Token(Token = "0x40016C9")]
        [FieldOffset(Offset = "0x5C")]
        [InspectorName("Density")]
        [Tooltip("Density of the cloud layer.")]
        [Range(0f, 1f)]
        public float Thickness;

        [Token(Token = "0x40016CA")]
        [FieldOffset(Offset = "0x60")]
        [Tooltip(
            "Controls the influence of the ambient probe on the cloud layer volume. A lower value will suppress the ambient light  and produce darker clouds overall."
        )]
        [Range(0f, 1f)]
        public float AmbientProbeDimmer;

        [NonSerialized]
        [Token(Token = "0x40016CB")]
        [FieldOffset(Offset = "0x64")]
        [Tooltip(
            "Projects a portion of the clouds around the sun  light to simulate cloud shadows. This will override the cookie of your directional light."
        )]
        public bool CastShadows;

        [Token(Token = "0x17000872")]
        internal int NumSteps
        {
            [Token(Token = "0x60016F9")]
            [Address(RVA = "0xC03330", Offset = "0xC01D30", VA = "0x180C03330")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F9 token=0x60016F9 RVA=0xC03330"); }
        }

        [Token(Token = "0x17000873")]
        internal Vector4 Opacities
        {
            [Token(Token = "0x60016FA")]
            [Address(RVA = "0xC03340", Offset = "0xC01D40", VA = "0x180C03340")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FA token=0x60016FA RVA=0xC03340"); }
        }

        [Token(Token = "0x17000874")]
        internal Color Color
        {
            [Token(Token = "0x60016FB")]
            [Address(RVA = "0x4A57E30", Offset = "0x4A56830", VA = "0x184A57E30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FB token=0x60016FB RVA=0x4A57E30"); }
        }

        [Token(Token = "0x60016FC")]
        [Address(RVA = "0x4A57F50", Offset = "0x4A56950", VA = "0x184A57F50")]
        public void CopyFrom(CloudMap source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FC token=0x60016FC RVA=0x4A57F50");
        }

        [Token(Token = "0x60016FD")]
        [Address(RVA = "0x4A58050", Offset = "0x4A56A50", VA = "0x184A58050")]
        internal Vector4 GetRenderingParameters(float scrollFactor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FD token=0x60016FD RVA=0x4A58050");
        }

        [Token(Token = "0x60016FE")]
        [Address(RVA = "0x4A580F0", Offset = "0x4A56AF0", VA = "0x184A580F0")]
        internal (Vector4, Vector4) GetBakingParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FE token=0x60016FE RVA=0x4A580F0");
        }

        [Token(Token = "0x60016FF")]
        [Address(RVA = "0x4A581A0", Offset = "0x4A56BA0", VA = "0x184A581A0")]
        internal int GetTextureHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016FF token=0x60016FF RVA=0x4A581A0");
        }

        [Token(Token = "0x6001700")]
        [Address(RVA = "0x4A58650", Offset = "0x4A57050", VA = "0x184A58650", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001700 token=0x6001700 RVA=0x4A58650");
        }

        [Token(Token = "0x6001701")]
        [Address(RVA = "0x4A58CE0", Offset = "0x4A576E0", VA = "0x184A58CE0")]
        public CloudMap()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001701 token=0x6001701 RVA=0x4A58CE0");
        }
    }

    [Token(Token = "0x40016AF")]
    public const float DefaultPlanetRadius = 6378100f;

    [Token(Token = "0x40016B0")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Controls the global opacity of the cloud layer.")]
    [Range(0f, 1f)]
    public float Opacity;

    [NonSerialized]
    [Token(Token = "0x40016B1")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Specifies the resolution of the texture HDRP  uses to represent the clouds.")]
    public CloudResolution Resolution;

    [Token(Token = "0x40016B2")]
    [FieldOffset(Offset = "0x20")]
    [Header("Cloud Shadows")]
    [Tooltip("Controls the opacity of the cloud shadows.")]
    public float ShadowMultiplier;

    [Token(Token = "0x40016B3")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Controls the tint of the cloud shadows.")]
    public Color ShadowTint;

    [NonSerialized]
    [Token(Token = "0x40016B4")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Specifies the resolution of the texture HDRP uses to represent the cloud shadows.")]
    public CloudShadowsResolution ShadowResolution;

    [Token(Token = "0x40016B5")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Specifies the size of the projected shadows.")]
    public float ShadowSize;

    [Token(Token = "0x40016B6")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Specifies the position of the planet and its radius")]
    public Vector4 PlanetCenterRadius;

    [Token(Token = "0x40016B7")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 0.5f)]
    public float StretchDistance;

    [Token(Token = "0x40016B8")]
    [FieldOffset(Offset = "0x50")]
    public CloudMap LayerA;

    [Token(Token = "0x17000871")]
    internal bool CastShadows
    {
        [Token(Token = "0x60016EF")]
        [Address(RVA = "0xC02B20", Offset = "0xC01520", VA = "0x180C02B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016EF token=0x60016EF RVA=0xC02B20"); }
    }

    [Token(Token = "0x60016F0")]
    [Address(RVA = "0x4A56A50", Offset = "0x4A55450", VA = "0x184A56A50")]
    public void CopyFrom(CloudLayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F0 token=0x60016F0 RVA=0x4A56A50");
    }

    [Token(Token = "0x60016F1")]
    [Address(RVA = "0x4A56B90", Offset = "0x4A55590", VA = "0x184A56B90")]
    internal int GetResourceHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F1 token=0x60016F1 RVA=0x4A56B90");
    }

    [Token(Token = "0x60016F2")]
    [Address(RVA = "0x4A56D80", Offset = "0x4A55780", VA = "0x184A56D80")]
    internal int GetTextureHashCode(in CloudSunState sun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F2 token=0x60016F2 RVA=0x4A56D80");
    }

    [Token(Token = "0x60016F3")]
    [Address(RVA = "0x4A57020", Offset = "0x4A55A20", VA = "0x184A57020")]
    internal int GetShadowHashCode(in CloudSunState sun, float scrollFactor, int textureHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F3 token=0x60016F3 RVA=0x4A57020");
    }

    [Token(Token = "0x60016F4")]
    [Address(RVA = "0x4A57470", Offset = "0x4A55E70", VA = "0x184A57470")]
    internal int GetMaterialHashCode(in CloudSunState sun, int resourceHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F4 token=0x60016F4 RVA=0x4A57470");
    }

    [Token(Token = "0x60016F5")]
    [Address(RVA = "0x4A57840", Offset = "0x4A56240", VA = "0x184A57840")]
    internal int GetFlowHashCode(float scrollFactor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F5 token=0x60016F5 RVA=0x4A57840");
    }

    [Token(Token = "0x60016F6")]
    [Address(RVA = "0x4A57A10", Offset = "0x4A56410", VA = "0x184A57A10", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F6 token=0x60016F6 RVA=0x4A57A10");
    }

    [Token(Token = "0x60016F7")]
    [Address(RVA = "0x4A57BD0", Offset = "0x4A565D0", VA = "0x184A57BD0")]
    [RuntimeInitializeOnLoadMethod]
    private static void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F7 token=0x60016F7 RVA=0x4A57BD0");
    }

    [Token(Token = "0x60016F8")]
    [Address(RVA = "0x4A57C70", Offset = "0x4A56670", VA = "0x184A57C70")]
    public CloudLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016F8 token=0x60016F8 RVA=0x4A57C70");
    }
}
