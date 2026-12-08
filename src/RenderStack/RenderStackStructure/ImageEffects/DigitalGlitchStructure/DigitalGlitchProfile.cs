// NATIVE-BACKED GAME SOURCE. Digital Glitch; prior reviewed leaf bodies retained.
// Evidence: evidence/renderstack-digital-glitch-recovery.json; evidence/renderstack-digital-glitch-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DigitalGlitchStructure;

[Token(Token = "0x200009B")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Digital Glitch")]
public class DigitalGlitchProfile : ImageEffectProfile<DigitalGlitch>
{
    [Token(Token = "0x40004B4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40004B5")]
    [FieldOffset(Offset = "0x30")]
    [Header("Global")]
    [Tooltip("If enabled, Glitch will stop itself and set Effect Enabled to false when playback reaches the end.")]
    [SerializeField]
    private bool _autoDisableOnComplete;

    [Token(Token = "0x40004B6")]
    [FieldOffset(Offset = "0x34")]
    [Header("Blur")]
    [Tooltip("How much the blurred image is blended over the original image.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _blurIntensity = 1f;

    [Token(Token = "0x40004B7")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Delay before blur starts after the whole effect has started, in seconds.")]
    [SerializeField]
    private float _blurStartTime;

    [Token(Token = "0x40004B8")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Total lifetime of the blur stage before the next stage starts, in seconds.")]
    [SerializeField]
    [Min(0.001f)]
    private float _blurDuration = 0.6f;

    [Token(Token = "0x40004B9")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Time inside the blur stage needed to grow from zero to the configured blur values.")]
    [SerializeField]
    [Min(0f)]
    private float _blurFadeInTime = 0.2f;

    [Token(Token = "0x40004BA")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Blur time multiplier. 1 = normal speed, 2 = two times faster.")]
    [SerializeField]
    [Min(0f)]
    private float _blurSpeed = 1f;

    [Token(Token = "0x40004BB")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Maximum Kawase blur offset in screen pixels.")]
    [SerializeField]
    [Range(0f, 100f)]
    private float _blurStrength = 22f;

    [Token(Token = "0x40004BC")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip("Kawase blur iterations. Higher is smoother and wider, but more expensive.")]
    [SerializeField]
    [Range(1f, 4f)]
    private int _blurQuality = 4;

    [Token(Token = "0x40004BD")]
    [FieldOffset(Offset = "0x50")]
    [Header("Pixelation")]
    [Tooltip("How much the pixelated image is blended over the previous blur stage.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _pixelationIntensity = 1f;

    [Token(Token = "0x40004BE")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("Delay before pixelation starts after the blur stage is finished, in seconds.")]
    [SerializeField]
    private float _pixelationStartTime;

    [Token(Token = "0x40004BF")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("Total lifetime of the pixelation stage before the next stage starts, in seconds.")]
    [SerializeField]
    [Min(0.001f)]
    private float _pixelationDuration = 0.25f;

    [Token(Token = "0x40004C0")]
    [FieldOffset(Offset = "0x5C")]
    [Tooltip("Time inside the pixelation stage needed to grow from zero to the configured pixelation values.")]
    [SerializeField]
    [Min(0f)]
    private float _pixelationFadeInTime = 0.1f;

    [Token(Token = "0x40004C1")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Pixelation time multiplier. 1 = normal speed, 2 = two times faster.")]
    [SerializeField]
    [Min(0f)]
    private float _pixelationSpeed = 1f;

    [Token(Token = "0x40004C2")]
    [FieldOffset(Offset = "0x64")]
    [Tooltip("Final size of one pixel block in screen pixels. 64 means very large blocks, like rendering the screen at a tiny resolution.")]
    [SerializeField]
    [Range(1f, 256f)]
    private float _pixelationStrength = 64f;

    [Token(Token = "0x40004C3")]
    [FieldOffset(Offset = "0x68")]
    [Header("Overlay")]
    [Tooltip("How much the overlay stage is blended over the previous stages.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _overlayIntensity = 1f;

    [Token(Token = "0x40004C4")]
    [FieldOffset(Offset = "0x6C")]
    [Tooltip("Delay before overlay starts after the pixelation stage is finished, in seconds.")]
    [SerializeField]
    private float _overlayStartTime;

    [Token(Token = "0x40004C5")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Total lifetime of the overlay stage before the whole effect completes, in seconds.")]
    [SerializeField]
    [Min(0.001f)]
    private float _overlayDuration = 2f;

    [Token(Token = "0x40004C6")]
    [FieldOffset(Offset = "0x74")]
    [Tooltip("Time inside the overlay stage needed to grow from zero to the configured overlay values.")]
    [SerializeField]
    [Min(0f)]
    private float _overlayFadeInTime = 0.2f;

    [Token(Token = "0x40004C7")]
    [FieldOffset(Offset = "0x78")]
    [Tooltip("Overlay stage time multiplier. 1 = normal speed, 2 = two times faster.")]
    [SerializeField]
    [Min(0f)]
    private float _overlaySpeed = 1f;

    [Token(Token = "0x40004C8")]
    [FieldOffset(Offset = "0x7C")]
    [Tooltip("Brightness / visibility strength of the overlay texture.")]
    [SerializeField]
    [Range(0f, 8f)]
    private float _overlayStrength = 1f;

    [Token(Token = "0x40004C9")]
    [FieldOffset(Offset = "0x80")]
    [Tooltip("Alpha of the visible colored overlay texture itself. This does not affect the background color.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _overlayAlpha = 1f;

    [Token(Token = "0x40004CA")]
    [FieldOffset(Offset = "0x84")]
    [Tooltip(
        "Background color that appears behind the overlay textures. Alpha controls how strongly this color covers the underlying image."
    )]
    [SerializeField]
    private Color overlayBackgroundColor = new Color(0f, 0f, 0f, 0.95f);

    [Token(Token = "0x40004CB")]
    [FieldOffset(Offset = "0x98")]
    [Tooltip("Optional 4x4 atlas used as an animated visible overlay. Each cell is one fullscreen overlay frame.")]
    [SerializeField]
    private Texture2D _overlayAtlas;

    [Token(Token = "0x40004CC")]
    [FieldOffset(Offset = "0xA0")]
    [Tooltip("How many atlas cells are switched per second.")]
    [SerializeField]
    [Min(0f)]
    private float _overlayAtlasFrameRate = 12f;

    [Token(Token = "0x40004CD")]
    [FieldOffset(Offset = "0xA4")]
    [Tooltip("Random seed for choosing atlas cells.")]
    [SerializeField]
    private int _overlayAtlasSeed = 12345;

    [Token(Token = "0x40004CE")]
    [FieldOffset(Offset = "0xA8")]
    [Tooltip("If enabled, atlas cells are selected randomly over time. If disabled, cells play sequentially from 0 to 15.")]
    [SerializeField]
    private bool _overlayAtlasRandomize = true;

    [Token(Token = "0x40004CF")]
    [FieldOffset(Offset = "0xAC")]
    [Tooltip("Contrast of the overlay atlas. Higher values make the overlay texture read more clearly.")]
    [SerializeField]
    [Range(0.1f, 8f)]
    private float _overlayAtlasContrast = 0.75f;

    [Token(Token = "0x170001BF")]
    public Shader Shader
    {
        [Token(Token = "0x6000421")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000421 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170001C0")]
    public bool AutoDisableOnComplete
    {
        [Token(Token = "0x6000422")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x06000422 nativeRVA=0x70EAC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._autoDisableOnComplete;
        }
    }

    [Token(Token = "0x170001C1")]
    public float BlurStartTime
    {
        [Token(Token = "0x6000423")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000423 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurStartTime;
        }
    }

    [Token(Token = "0x170001C2")]
    public float BlurDuration
    {
        [Token(Token = "0x6000424")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000424 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurDuration;
        }
    }

    [Token(Token = "0x170001C3")]
    public float BlurFadeInTime
    {
        [Token(Token = "0x6000425")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000425 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurFadeInTime;
        }
    }

    [Token(Token = "0x170001C4")]
    public float BlurIntensity
    {
        [Token(Token = "0x6000426")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000426 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurIntensity;
        }
    }

    [Token(Token = "0x170001C5")]
    public float BlurSpeed
    {
        [Token(Token = "0x6000427")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06000427 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurSpeed;
        }
    }

    [Token(Token = "0x170001C6")]
    public float BlurStrength
    {
        [Token(Token = "0x6000428")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06000428 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurStrength;
        }
    }

    [Token(Token = "0x170001C7")]
    public int BlurQuality
    {
        [Token(Token = "0x6000429")]
        [Address(RVA = "0xC6E450", Offset = "0xC6CE50", VA = "0x180C6E450")]
        get
        {
            // Reimplemented token=0x06000429 nativeRVA=0xC6E450.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurQuality;
        }
    }

    [Token(Token = "0x170001C8")]
    public float PixelationStartTime
    {
        [Token(Token = "0x600042A")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x0600042A nativeRVA=0x927B30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationStartTime;
        }
    }

    [Token(Token = "0x170001C9")]
    public float PixelationDuration
    {
        [Token(Token = "0x600042B")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x0600042B nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationDuration;
        }
    }

    [Token(Token = "0x170001CA")]
    public float PixelationFadeInTime
    {
        [Token(Token = "0x600042C")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x0600042C nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationFadeInTime;
        }
    }

    [Token(Token = "0x170001CB")]
    public float PixelationIntensity
    {
        [Token(Token = "0x600042D")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x0600042D nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationIntensity;
        }
    }

    [Token(Token = "0x170001CC")]
    public float PixelationSpeed
    {
        [Token(Token = "0x600042E")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x0600042E nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationSpeed;
        }
    }

    [Token(Token = "0x170001CD")]
    public float PixelationStrength
    {
        [Token(Token = "0x600042F")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x0600042F nativeRVA=0x78D420.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationStrength;
        }
    }

    [Token(Token = "0x170001CE")]
    public float OverlayStartTime
    {
        [Token(Token = "0x6000430")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x06000430 nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayStartTime;
        }
    }

    [Token(Token = "0x170001CF")]
    public float OverlayDuration
    {
        [Token(Token = "0x6000431")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x06000431 nativeRVA=0xA6F990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayDuration;
        }
    }

    [Token(Token = "0x170001D0")]
    public float OverlayFadeInTime
    {
        [Token(Token = "0x6000432")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x06000432 nativeRVA=0xBE6AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayFadeInTime;
        }
    }

    [Token(Token = "0x170001D1")]
    public float OverlayIntensity
    {
        [Token(Token = "0x6000433")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x06000433 nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayIntensity;
        }
    }

    [Token(Token = "0x170001D2")]
    public float OverlaySpeed
    {
        [Token(Token = "0x6000434")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get
        {
            // Reimplemented token=0x06000434 nativeRVA=0xBE6AE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlaySpeed;
        }
    }

    [Token(Token = "0x170001D3")]
    public float OverlayStrength
    {
        [Token(Token = "0x6000435")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x06000435 nativeRVA=0xBE6AF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayStrength;
        }
    }

    [Token(Token = "0x170001D4")]
    public float OverlayAlpha
    {
        [Token(Token = "0x6000436")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x06000436 nativeRVA=0xBE6B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayAlpha;
        }
    }

    [Token(Token = "0x170001D5")]
    public Color OverlayBackgroundColor
    {
        [Token(Token = "0x6000437")]
        [Address(RVA = "0x4A97830", Offset = "0x4A96230", VA = "0x184A97830")]
        get
        {
            // Reimplemented token=0x06000437; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            return overlayBackgroundColor;
        }
    }

    [Token(Token = "0x170001D6")]
    public Texture2D OverlayAtlas
    {
        [Token(Token = "0x6000438")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x06000438 nativeRVA=0x702D40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayAtlas;
        }
    }

    [Token(Token = "0x170001D7")]
    public float OverlayAtlasFrameRate
    {
        [Token(Token = "0x6000439")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        get
        {
            // Reimplemented token=0x06000439 nativeRVA=0x87D2B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayAtlasFrameRate;
        }
    }

    [Token(Token = "0x170001D8")]
    public int OverlayAtlasSeed
    {
        [Token(Token = "0x600043A")]
        [Address(RVA = "0x7298D0", Offset = "0x7282D0", VA = "0x1807298D0")]
        get
        {
            // Reimplemented token=0x0600043A nativeRVA=0x7298D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayAtlasSeed;
        }
    }

    [Token(Token = "0x170001D9")]
    public bool OverlayAtlasRandomize
    {
        [Token(Token = "0x600043B")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        get
        {
            // Reimplemented token=0x0600043B nativeRVA=0x8C3F10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayAtlasRandomize;
        }
    }

    [Token(Token = "0x170001DA")]
    public float OverlayAtlasContrast
    {
        [Token(Token = "0x600043C")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        get
        {
            // Reimplemented token=0x0600043C nativeRVA=0x71BCE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._overlayAtlasContrast;
        }
    }

    [Token(Token = "0x600043D")]
    [Address(RVA = "0x4A97840", Offset = "0x4A96240", VA = "0x184A97840", Slot = "6")]
    protected override DigitalGlitch CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x0600043D; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        return new DigitalGlitch(this);
    }

    [Token(Token = "0x600043E")]
    [Address(RVA = "0x4A979C0", Offset = "0x4A963C0", VA = "0x184A979C0")]
    public DigitalGlitchProfile()
    {
        // Reimplemented token=0x0600043E; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
    }
}
