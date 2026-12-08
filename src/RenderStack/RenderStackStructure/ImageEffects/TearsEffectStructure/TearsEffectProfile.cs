// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TearsEffectStructure;

[Token(Token = "0x2000051")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Tears Effect")]
public class TearsEffectProfile : ImageEffectProfile<TearsEffect>
{
    [Token(Token = "0x4000233")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000234")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _strength;

    [Token(Token = "0x4000235")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 10f)]
    private float _strengthChangeSpeed;

    [Token(Token = "0x4000236")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private Texture2D _distortionTexture;

    [Token(Token = "0x4000237")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector2 _distortionSpeedR;

    [Token(Token = "0x4000238")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Vector2 _distortionSpeedG;

    [Token(Token = "0x4000239")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 0.3f)]
    private float _distortionPowerR;

    [Token(Token = "0x400023A")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [Range(0f, 0.3f)]
    private float _distortionPowerG;

    [Token(Token = "0x400023B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _centerOfView;

    [Token(Token = "0x400023C")]
    [FieldOffset(Offset = "0x5C")]
    [Space]
    [SerializeField]
    private bool _enableVignette;

    [Token(Token = "0x400023D")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Texture2D _vignetteNoiseTexture;

    [Token(Token = "0x400023E")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Vector2 _vignetteNoiseTextureTilling;

    [Token(Token = "0x400023F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Vector2 _vignetteNoiseTextureOffset;

    [Token(Token = "0x4000240")]
    [FieldOffset(Offset = "0x78")]
    [Space]
    [SerializeField]
    private Color _vignetteColorFrom;

    [Token(Token = "0x4000241")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _vignetteColorTo;

    [Token(Token = "0x4000242")]
    [FieldOffset(Offset = "0x98")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _vignetteRadius;

    [Token(Token = "0x4000243")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private Vector2 _vignetteFalloff;

    [Token(Token = "0x4000244")]
    [FieldOffset(Offset = "0xA4")]
    [Space]
    [SerializeField]
    [Range(0f, 12f)]
    private float _vignetteBlinkingSpeed;

    [Token(Token = "0x4000245")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    [Range(0.2f, 12f)]
    private float _vignetteBlinkingContrast;

    [Token(Token = "0x170000AC")]
    public Shader Shader
    {
        [Token(Token = "0x60001B9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060001B9 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170000AD")]
    public float Strength
    {
        [Token(Token = "0x60001BA")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060001BA nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strength;
        }
    }

    [Token(Token = "0x170000AE")]
    public float StrengthChangeSpeed
    {
        [Token(Token = "0x60001BB")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060001BB nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strengthChangeSpeed;
        }
    }

    [Token(Token = "0x170000AF")]
    public Texture2D DistortionTexture
    {
        [Token(Token = "0x60001BC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060001BC nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortionTexture;
        }
    }

    [Token(Token = "0x170000B0")]
    public Vector2 DistortionSpeedR
    {
        [Token(Token = "0x60001BD")]
        [Address(RVA = "0xE83440", Offset = "0xE81E40", VA = "0x180E83440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BD token=0x60001BD RVA=0xE83440"); }
    }

    [Token(Token = "0x170000B1")]
    public Vector2 DistortionSpeedG
    {
        [Token(Token = "0x60001BE")]
        [Address(RVA = "0xE83470", Offset = "0xE81E70", VA = "0x180E83470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001BE token=0x60001BE RVA=0xE83470"); }
    }

    [Token(Token = "0x170000B2")]
    public float DistortionPowerR
    {
        [Token(Token = "0x60001BF")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060001BF nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortionPowerR;
        }
    }

    [Token(Token = "0x170000B3")]
    public float DistortionPowerG
    {
        [Token(Token = "0x60001C0")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x060001C0 nativeRVA=0x927B30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortionPowerG;
        }
    }

    [Token(Token = "0x170000B4")]
    public float CenterOfView
    {
        [Token(Token = "0x60001C1")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x060001C1 nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._centerOfView;
        }
    }

    [Token(Token = "0x170000B5")]
    public bool EnableVignette
    {
        [Token(Token = "0x60001C2")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        get
        {
            // Reimplemented token=0x060001C2 nativeRVA=0x72A890.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enableVignette;
        }
    }

    [Token(Token = "0x170000B6")]
    public Texture2D VignetteNoiseTexture
    {
        [Token(Token = "0x60001C3")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060001C3 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._vignetteNoiseTexture;
        }
    }

    [Token(Token = "0x170000B7")]
    public Vector2 VignetteNoiseTextureTilling
    {
        [Token(Token = "0x60001C4")]
        [Address(RVA = "0xF03D50", Offset = "0xF02750", VA = "0x180F03D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C4 token=0x60001C4 RVA=0xF03D50"); }
    }

    [Token(Token = "0x170000B8")]
    public Vector2 VignetteNoiseTextureOffset
    {
        [Token(Token = "0x60001C5")]
        [Address(RVA = "0x1D3CFA0", Offset = "0x1D3B9A0", VA = "0x181D3CFA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C5 token=0x60001C5 RVA=0x1D3CFA0"); }
    }

    [Token(Token = "0x170000B9")]
    public Color VignetteColorFrom
    {
        [Token(Token = "0x60001C6")]
        [Address(RVA = "0x2057BE0", Offset = "0x20565E0", VA = "0x182057BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C6 token=0x60001C6 RVA=0x2057BE0"); }
    }

    [Token(Token = "0x170000BA")]
    public Color VignetteColorTo
    {
        [Token(Token = "0x60001C7")]
        [Address(RVA = "0x2057C00", Offset = "0x2056600", VA = "0x182057C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C7 token=0x60001C7 RVA=0x2057C00"); }
    }

    [Token(Token = "0x170000BB")]
    public float VignetteRadius
    {
        [Token(Token = "0x60001C8")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        get
        {
            // Reimplemented token=0x060001C8 nativeRVA=0x14A1320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._vignetteRadius;
        }
    }

    [Token(Token = "0x170000BC")]
    public Vector2 VignetteFalloff
    {
        [Token(Token = "0x60001C9")]
        [Address(RVA = "0x4A0CF10", Offset = "0x4A0B910", VA = "0x184A0CF10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001C9 token=0x60001C9 RVA=0x4A0CF10"); }
    }

    [Token(Token = "0x170000BD")]
    public float VignetteBlinkingSpeed
    {
        [Token(Token = "0x60001CA")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get
        {
            // Reimplemented token=0x060001CA nativeRVA=0x87D260.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._vignetteBlinkingSpeed;
        }
    }

    [Token(Token = "0x170000BE")]
    public float VignetteBlinkingContrast
    {
        [Token(Token = "0x60001CB")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        get
        {
            // Reimplemented token=0x060001CB nativeRVA=0x72C2D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._vignetteBlinkingContrast;
        }
    }

    [Token(Token = "0x60001CC")]
    [Address(RVA = "0x4A0CF30", Offset = "0x4A0B930", VA = "0x184A0CF30", Slot = "6")]
    protected override TearsEffect CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CC token=0x60001CC RVA=0x4A0CF30");
    }

    [Token(Token = "0x60001CD")]
    [Address(RVA = "0x4A0D0A0", Offset = "0x4A0BAA0", VA = "0x184A0D0A0")]
    public TearsEffectProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CD token=0x60001CD RVA=0x4A0D0A0");
    }
}
