// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000091")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Sharpen")]
public class CC_Sharpen : CC_Base
{
    [Token(Token = "0x400027A")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 5f)]
    public float strength;

    [Token(Token = "0x400027B")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 1f)]
    public float clamp;

    [Token(Token = "0x400027C")]
    [FieldOffset(Offset = "0x40")]
    public bool DoDesaturate;

    [Token(Token = "0x400027D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _px;

    [Token(Token = "0x400027E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _py;

    [Token(Token = "0x400027F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _strength;

    [Token(Token = "0x4000280")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _clamp;

    [Token(Token = "0x4000281")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private DesaturateEffect DesaturateEffectSettingsProvider__BackingField;

    [Token(Token = "0x4000282")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool FailedToGetDesaturate__BackingField;

    [Token(Token = "0x4000283")]
    [FieldOffset(Offset = "0x58")]
    public Texture textureRamp;

    [Token(Token = "0x4000284")]
    [FieldOffset(Offset = "0x60")]
    public float rampOffsetR;

    [Token(Token = "0x4000285")]
    [FieldOffset(Offset = "0x64")]
    public float rampOffsetG;

    [Token(Token = "0x4000286")]
    [FieldOffset(Offset = "0x68")]
    public float rampOffsetB;

    [Token(Token = "0x4000287")]
    [FieldOffset(Offset = "0x6C")]
    public float WeatherDesaturate;

    [Token(Token = "0x4000288")]
    [FieldOffset(Offset = "0x70")]
    public float HealthDesaturate;

    [Token(Token = "0x4000289")]
    [FieldOffset(Offset = "0x74")]
    public float MaskDesaturate;

    [Token(Token = "0x400028A")]
    [FieldOffset(Offset = "0x78")]
    public Vector2 MinMaxRadius;

    [Token(Token = "0x400028B")]
    [FieldOffset(Offset = "0x80")]
    [Range(0f, 1f)]
    public float Radius;

    [Token(Token = "0x400028C")]
    [FieldOffset(Offset = "0x84")]
    [Range(0f, 1f)]
    public float RadiusFalloff;

    [Token(Token = "0x400028D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _nightVisionRatio;

    [Token(Token = "0x400028E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _rampTex;

    [Token(Token = "0x400028F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _desatWeather;

    [Token(Token = "0x4000290")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _desatHealth;

    [Token(Token = "0x4000291")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _desatMask;

    [Token(Token = "0x4000292")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _rampOffset;

    [Token(Token = "0x4000293")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _radius;

    [Token(Token = "0x4000294")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _radiusFalloff;

    [Token(Token = "0x4000295")]
    [FieldOffset(Offset = "0x88")]
    private readonly string _desaturateKeyword;

    [Token(Token = "0x1700012D")]
    public DesaturateEffect DesaturateEffectSettingsProvider
    {
        [Token(Token = "0x600038D")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600038D nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DesaturateEffectSettingsProvider__BackingField;
        }
        [Token(Token = "0x600038E")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038E token=0x600038E RVA=0x718790"); }
    }

    [Token(Token = "0x1700012E")]
    public bool FailedToGetDesaturate
    {
        [Token(Token = "0x600038F")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600038F nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FailedToGetDesaturate__BackingField;
        }
        [Token(Token = "0x6000390")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000390 nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FailedToGetDesaturate__BackingField = value;
        }
    }

    [Token(Token = "0x6000391")]
    [Address(RVA = "0x718810", Offset = "0x717210", VA = "0x180718810", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000391 token=0x6000391 RVA=0x718810");
    }

    [Token(Token = "0x6000392")]
    [Address(RVA = "0x719450", Offset = "0x717E50", VA = "0x180719450")]
    public CC_Sharpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000392 token=0x6000392 RVA=0x719450");
    }

    [Token(Token = "0x6000393")]
    [Address(RVA = "0x719550", Offset = "0x717F50", VA = "0x180719550")]
    static CC_Sharpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000393 token=0x6000393 RVA=0x719550");
    }
}
