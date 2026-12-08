// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E46")]
public class TearsEffect : MonoBehaviour
{
    [Token(Token = "0x4005748")]
    private const string SHADER_NAME = "Hidden/TearsEffect";

    [Token(Token = "0x4005749")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _strengthId;

    [Token(Token = "0x400574A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _distortionTexId;

    [Token(Token = "0x400574B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _distortionSpeedId;

    [Token(Token = "0x400574C")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _distortionPowerId;

    [Token(Token = "0x400574D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _centerOfViewId;

    [Token(Token = "0x400574E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _enableVignetteId;

    [Token(Token = "0x400574F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _vignetteNoiseTexId;

    [Token(Token = "0x4005750")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _vignetteNoiseTexTillingOffsetId;

    [Token(Token = "0x4005751")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _vignetteColorFromId;

    [Token(Token = "0x4005752")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _vignetteColorToId;

    [Token(Token = "0x4005753")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _vignetteFalloffId;

    [Token(Token = "0x4005754")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _vignetteRadiusId;

    [Token(Token = "0x4005755")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _vignetteBlinkingId;

    [Token(Token = "0x4005756")]
    [FieldOffset(Offset = "0x20")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4005757")]
    [FieldOffset(Offset = "0x28")]
    private Material _material;

    [Token(Token = "0x4005758")]
    [FieldOffset(Offset = "0x30")]
    private Shader _shader;

    [Token(Token = "0x4005759")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _strength;

    [Token(Token = "0x400575A")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 10f)]
    private float _strengthChangeSpeed;

    [Token(Token = "0x400575B")]
    [FieldOffset(Offset = "0x40")]
    [Space]
    [SerializeField]
    private Texture2D _distortionTexture;

    [Token(Token = "0x400575C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Vector2 _distortionSpeedR;

    [Token(Token = "0x400575D")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector2 _distortionSpeedG;

    [Token(Token = "0x400575E")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 0.3f)]
    private float _distortionPowerR;

    [Token(Token = "0x400575F")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(0f, 0.3f)]
    private float _distortionPowerG;

    [Token(Token = "0x4005760")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _centerOfView;

    [Token(Token = "0x4005761")]
    [FieldOffset(Offset = "0x64")]
    [Space]
    [SerializeField]
    private bool _enableVignette;

    [Token(Token = "0x4005762")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Texture2D _vignetteNoiseTexture;

    [Token(Token = "0x4005763")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Vector2 _vignetteNoiseTextureTilling;

    [Token(Token = "0x4005764")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Vector2 _vignetteNoiseTextureOffset;

    [Token(Token = "0x4005765")]
    [FieldOffset(Offset = "0x80")]
    [Space]
    [SerializeField]
    private Color _vignetteColorFrom;

    [Token(Token = "0x4005766")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _vignetteColorTo;

    [Token(Token = "0x4005767")]
    [FieldOffset(Offset = "0xA0")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _vignetteRadius;

    [Token(Token = "0x4005768")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    private Vector2 _vignetteFalloff;

    [Token(Token = "0x4005769")]
    [FieldOffset(Offset = "0xAC")]
    [Space]
    [SerializeField]
    [Range(0f, 12f)]
    private float _vignetteBlinkingSpeed;

    [Token(Token = "0x400576A")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    [Range(0.2f, 12f)]
    private float _vignetteBlinkingContrast;

    [Token(Token = "0x17000EF7")]
    private Material Material
    {
        [Token(Token = "0x600610E")]
        [Address(RVA = "0x2029010", Offset = "0x2027A10", VA = "0x182029010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600610E token=0x600610E RVA=0x2029010"); }
    }

    [Token(Token = "0x17000EF8")]
    public float Strength
    {
        [Token(Token = "0x600610F")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600610F nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._strength;
        }
        [Token(Token = "0x6006110")]
        [Address(RVA = "0x20292B0", Offset = "0x2027CB0", VA = "0x1820292B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006110 token=0x6006110 RVA=0x20292B0"); }
    }

    [Token(Token = "0x17000EF9")]
    public float StrengthChangeSpeed
    {
        [Token(Token = "0x6006111")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06006111 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._strengthChangeSpeed;
        }
    }

    [Token(Token = "0x6006112")]
    [Address(RVA = "0x20292D0", Offset = "0x2027CD0", VA = "0x1820292D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006112 token=0x6006112 RVA=0x20292D0");
    }

    [Token(Token = "0x6006113")]
    [Address(RVA = "0x2029360", Offset = "0x2027D60", VA = "0x182029360")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006113 token=0x6006113 RVA=0x2029360");
    }

    [Token(Token = "0x6006114")]
    [Address(RVA = "0x2029BB0", Offset = "0x20285B0", VA = "0x182029BB0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006114 token=0x6006114 RVA=0x2029BB0");
    }

    [Token(Token = "0x6006115")]
    [Address(RVA = "0x2029D30", Offset = "0x2028730", VA = "0x182029D30")]
    public TearsEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006115 token=0x6006115 RVA=0x2029D30");
    }

    [Token(Token = "0x6006116")]
    [Address(RVA = "0x2029EB0", Offset = "0x20288B0", VA = "0x182029EB0")]
    static TearsEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006116 token=0x6006116 RVA=0x2029EB0");
    }
}
