// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D61")]
[CreateAssetMenu(menuName = "Effects/Digital Glitch")]
public class DigitalGlitchProfile : ScriptableObject
{
    [Token(Token = "0x4004FF0")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4004FF1")]
    [FieldOffset(Offset = "0x20")]
    [Header("Global")]
    [Tooltip("Initial on/off switch for the whole composite glitch effect. Runtime playback is controlled by Glitch.Play / Glitch.Stop.")]
    [SerializeField]
    private bool _activate;

    [Token(Token = "0x4004FF2")]
    [FieldOffset(Offset = "0x21")]
    [Tooltip("If enabled, Glitch will stop itself and set Effect Enabled to false when playback reaches the end.")]
    [SerializeField]
    private bool _autoDisableOnComplete;

    [Token(Token = "0x4004FF3")]
    [FieldOffset(Offset = "0x24")]
    [Header("Blur")]
    [Tooltip("How much the blurred image is blended over the original image.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _blurIntensity;

    [Token(Token = "0x4004FF4")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Delay before blur starts after the whole effect has started, in seconds.")]
    [SerializeField]
    private float _blurStartTime;

    [Token(Token = "0x4004FF5")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Total lifetime of the blur stage before the next stage starts, in seconds.")]
    [SerializeField]
    [Min(0.001f)]
    private float _blurDuration;

    [Token(Token = "0x4004FF6")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Time inside the blur stage needed to grow from zero to the configured blur values.")]
    [SerializeField]
    [Min(0f)]
    private float _blurFadeInTime;

    [Token(Token = "0x4004FF7")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Blur time multiplier. 1 = normal speed, 2 = two times faster.")]
    [SerializeField]
    [Min(0f)]
    private float _blurSpeed;

    [Token(Token = "0x4004FF8")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Maximum Kawase blur offset in screen pixels.")]
    [SerializeField]
    [Range(0f, 100f)]
    private float _blurStrength;

    [Token(Token = "0x4004FF9")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Kawase blur iterations. Higher is smoother and wider, but more expensive.")]
    [SerializeField]
    [Range(1f, 4f)]
    private int _blurQuality;

    [Token(Token = "0x4004FFA")]
    [FieldOffset(Offset = "0x40")]
    [Header("Pixelation")]
    [Tooltip("How much the pixelated image is blended over the previous blur stage.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _pixelationIntensity;

    [Token(Token = "0x4004FFB")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Delay before pixelation starts after the blur stage is finished, in seconds.")]
    [SerializeField]
    private float _pixelationStartTime;

    [Token(Token = "0x4004FFC")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Total lifetime of the pixelation stage before the next stage starts, in seconds.")]
    [SerializeField]
    [Min(0.001f)]
    private float _pixelationDuration;

    [Token(Token = "0x4004FFD")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip("Time inside the pixelation stage needed to grow from zero to the configured pixelation values.")]
    [SerializeField]
    [Min(0f)]
    private float _pixelationFadeInTime;

    [Token(Token = "0x4004FFE")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Pixelation time multiplier. 1 = normal speed, 2 = two times faster.")]
    [SerializeField]
    [Min(0f)]
    private float _pixelationSpeed;

    [Token(Token = "0x4004FFF")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("Final size of one pixel block in screen pixels. 64 means very large blocks, like rendering the screen at a tiny resolution.")]
    [SerializeField]
    [Range(1f, 256f)]
    private float _pixelationStrength;

    [Token(Token = "0x4005000")]
    [FieldOffset(Offset = "0x58")]
    [Header("Overlay")]
    [Tooltip("How much the overlay stage is blended over the previous stages.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _overlayIntensity;

    [Token(Token = "0x4005001")]
    [FieldOffset(Offset = "0x5C")]
    [Tooltip("Delay before overlay starts after the pixelation stage is finished, in seconds.")]
    [SerializeField]
    private float _overlayStartTime;

    [Token(Token = "0x4005002")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Total lifetime of the overlay stage before the whole effect completes, in seconds.")]
    [SerializeField]
    [Min(0.001f)]
    private float _overlayDuration;

    [Token(Token = "0x4005003")]
    [FieldOffset(Offset = "0x64")]
    [Tooltip("Time inside the overlay stage needed to grow from zero to the configured overlay values.")]
    [SerializeField]
    [Min(0f)]
    private float _overlayFadeInTime;

    [Token(Token = "0x4005004")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("Overlay stage time multiplier. 1 = normal speed, 2 = two times faster.")]
    [SerializeField]
    [Min(0f)]
    private float _overlaySpeed;

    [Token(Token = "0x4005005")]
    [FieldOffset(Offset = "0x6C")]
    [Tooltip("Brightness / visibility strength of the overlay texture.")]
    [SerializeField]
    [Range(0f, 8f)]
    private float _overlayStrength;

    [Token(Token = "0x4005006")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Alpha of the visible colored overlay texture itself. This does not affect the background color.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _overlayAlpha;

    [Token(Token = "0x4005007")]
    [FieldOffset(Offset = "0x74")]
    [Tooltip(
        "Background color that appears behind the overlay textures. Alpha controls how strongly this color covers the underlying image."
    )]
    [SerializeField]
    private Color overlayBackgroundColor;

    [Token(Token = "0x4005008")]
    [FieldOffset(Offset = "0x88")]
    [Tooltip("Optional 4x4 atlas used as an animated visible overlay. Each cell is one fullscreen overlay frame.")]
    [SerializeField]
    private Texture2D _overlayAtlas;

    [Token(Token = "0x4005009")]
    [FieldOffset(Offset = "0x90")]
    [Tooltip("How many atlas cells are switched per second.")]
    [SerializeField]
    [Min(0f)]
    private float _overlayAtlasFrameRate;

    [Token(Token = "0x400500A")]
    [FieldOffset(Offset = "0x94")]
    [Tooltip("Random seed for choosing atlas cells.")]
    [SerializeField]
    private int _overlayAtlasSeed;

    [Token(Token = "0x400500B")]
    [FieldOffset(Offset = "0x98")]
    [Tooltip("If enabled, atlas cells are selected randomly over time. If disabled, cells play sequentially from 0 to 15.")]
    [SerializeField]
    private bool _overlayAtlasRandomize;

    [Token(Token = "0x400500C")]
    [FieldOffset(Offset = "0x9C")]
    [Tooltip("Contrast of the overlay atlas. Higher values make the overlay texture read more clearly.")]
    [SerializeField]
    [Range(0.1f, 8f)]
    private float _overlayAtlasContrast;

    [Token(Token = "0x17000DC4")]
    public Shader Shader
    {
        [Token(Token = "0x6005BA8")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06005BA8 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000DC5")]
    public bool Activate
    {
        [Token(Token = "0x6005BA9")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06005BA9 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._activate;
        }
        [Token(Token = "0x6005BAA")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        set
        {
            // Reimplemented token=0x06005BAA nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._activate = value;
        }
    }

    [Token(Token = "0x17000DC6")]
    public bool AutoDisableOnComplete
    {
        [Token(Token = "0x6005BAB")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        get
        {
            // Reimplemented token=0x06005BAB nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._autoDisableOnComplete;
        }
    }

    [Token(Token = "0x17000DC7")]
    public float BlurStartTime
    {
        [Token(Token = "0x6005BAC")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06005BAC nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurStartTime;
        }
    }

    [Token(Token = "0x17000DC8")]
    public float BlurDuration
    {
        [Token(Token = "0x6005BAD")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x06005BAD nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurDuration;
        }
    }

    [Token(Token = "0x17000DC9")]
    public float BlurFadeInTime
    {
        [Token(Token = "0x6005BAE")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06005BAE nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurFadeInTime;
        }
    }

    [Token(Token = "0x17000DCA")]
    public float BlurIntensity
    {
        [Token(Token = "0x6005BAF")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06005BAF nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurIntensity;
        }
    }

    [Token(Token = "0x17000DCB")]
    public float BlurSpeed
    {
        [Token(Token = "0x6005BB0")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06005BB0 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurSpeed;
        }
    }

    [Token(Token = "0x17000DCC")]
    public float BlurStrength
    {
        [Token(Token = "0x6005BB1")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06005BB1 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurStrength;
        }
    }

    [Token(Token = "0x17000DCD")]
    public int BlurQuality
    {
        [Token(Token = "0x6005BB2")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x06005BB2 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurQuality;
        }
    }

    [Token(Token = "0x17000DCE")]
    public float PixelationStartTime
    {
        [Token(Token = "0x6005BB3")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06005BB3 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pixelationStartTime;
        }
    }

    [Token(Token = "0x17000DCF")]
    public float PixelationDuration
    {
        [Token(Token = "0x6005BB4")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06005BB4 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pixelationDuration;
        }
    }

    [Token(Token = "0x17000DD0")]
    public float PixelationFadeInTime
    {
        [Token(Token = "0x6005BB5")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06005BB5 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pixelationFadeInTime;
        }
    }

    [Token(Token = "0x17000DD1")]
    public float PixelationIntensity
    {
        [Token(Token = "0x6005BB6")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06005BB6 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pixelationIntensity;
        }
    }

    [Token(Token = "0x17000DD2")]
    public float PixelationSpeed
    {
        [Token(Token = "0x6005BB7")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06005BB7 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pixelationSpeed;
        }
    }

    [Token(Token = "0x17000DD3")]
    public float PixelationStrength
    {
        [Token(Token = "0x6005BB8")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x06005BB8 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pixelationStrength;
        }
    }

    [Token(Token = "0x17000DD4")]
    public float OverlayStartTime
    {
        [Token(Token = "0x6005BB9")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06005BB9 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayStartTime;
        }
    }

    [Token(Token = "0x17000DD5")]
    public float OverlayDuration
    {
        [Token(Token = "0x6005BBA")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06005BBA nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayDuration;
        }
    }

    [Token(Token = "0x17000DD6")]
    public float OverlayFadeInTime
    {
        [Token(Token = "0x6005BBB")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x06005BBB nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayFadeInTime;
        }
    }

    [Token(Token = "0x17000DD7")]
    public float OverlayIntensity
    {
        [Token(Token = "0x6005BBC")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06005BBC nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayIntensity;
        }
    }

    [Token(Token = "0x17000DD8")]
    public float OverlaySpeed
    {
        [Token(Token = "0x6005BBD")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x06005BBD nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlaySpeed;
        }
    }

    [Token(Token = "0x17000DD9")]
    public float OverlayStrength
    {
        [Token(Token = "0x6005BBE")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x06005BBE nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayStrength;
        }
    }

    [Token(Token = "0x17000DDA")]
    public float OverlayAlpha
    {
        [Token(Token = "0x6005BBF")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x06005BBF nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayAlpha;
        }
    }

    [Token(Token = "0x17000DDB")]
    public Color OverlayBackgroundColor
    {
        [Token(Token = "0x6005BC0")]
        [Address(RVA = "0x1F7E370", Offset = "0x1F7CD70", VA = "0x181F7E370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BC0 token=0x6005BC0 RVA=0x1F7E370"); }
    }

    [Token(Token = "0x17000DDC")]
    public Texture2D OverlayAtlas
    {
        [Token(Token = "0x6005BC1")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06005BC1 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayAtlas;
        }
    }

    [Token(Token = "0x17000DDD")]
    public float OverlayAtlasFrameRate
    {
        [Token(Token = "0x6005BC2")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get
        {
            // Reimplemented token=0x06005BC2 nativeRVA=0x87D750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayAtlasFrameRate;
        }
    }

    [Token(Token = "0x17000DDE")]
    public int OverlayAtlasSeed
    {
        [Token(Token = "0x6005BC3")]
        [Address(RVA = "0x13E9B80", Offset = "0x13E8580", VA = "0x1813E9B80")]
        get
        {
            // Reimplemented token=0x06005BC3 nativeRVA=0x13E9B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayAtlasSeed;
        }
    }

    [Token(Token = "0x17000DDF")]
    public bool OverlayAtlasRandomize
    {
        [Token(Token = "0x6005BC4")]
        [Address(RVA = "0x72C1C0", Offset = "0x72ABC0", VA = "0x18072C1C0")]
        get
        {
            // Reimplemented token=0x06005BC4 nativeRVA=0x72C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayAtlasRandomize;
        }
    }

    [Token(Token = "0x17000DE0")]
    public float OverlayAtlasContrast
    {
        [Token(Token = "0x6005BC5")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x06005BC5 nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overlayAtlasContrast;
        }
    }

    [Token(Token = "0x6005BC6")]
    [Address(RVA = "0x1F7E380", Offset = "0x1F7CD80", VA = "0x181F7E380")]
    public DigitalGlitchProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BC6 token=0x6005BC6 RVA=0x1F7E380");
    }
}
