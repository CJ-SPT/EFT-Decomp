// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DesaturateStructure;

[Token(Token = "0x200009D")]
public class Desaturate : IImageEffect
{
    [Token(Token = "0x200009E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40004DB")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<DesaturateSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40004D0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int NightVisionRatioId;

    [Token(Token = "0x40004D1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int RampTexId;

    [Token(Token = "0x40004D2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DesatWeatherId;

    [Token(Token = "0x40004D3")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int DesatHealthId;

    [Token(Token = "0x40004D4")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int DesatMaskId;

    [Token(Token = "0x40004D5")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int RampOffsetId;

    [Token(Token = "0x40004D6")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int RadiusId;

    [Token(Token = "0x40004D7")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int RadiusFalloffId;

    [Token(Token = "0x40004D8")]
    [FieldOffset(Offset = "0x10")]
    private readonly DesaturateProfile _profile;

    [Token(Token = "0x40004D9")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40004DA")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<DesaturateSettings> _value;

    [Token(Token = "0x170001DB")]
    public VolumeValue<DesaturateSettings> VolumeValue
    {
        [Token(Token = "0x6000446")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000446 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x170001DC")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000447")]
        [Address(RVA = "0x4A97B60", Offset = "0x4A96560", VA = "0x184A97B60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000447 token=0x6000447 RVA=0x4A97B60"); }
        [Token(Token = "0x6000448")]
        [Address(RVA = "0x4A97BB0", Offset = "0x4A965B0", VA = "0x184A97BB0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000448 token=0x6000448 RVA=0x4A97BB0"); }
    }

    [Token(Token = "0x170001DD")]
    public float WeatherDesaturate
    {
        [Token(Token = "0x6000449")]
        [Address(RVA = "0x4A97C50", Offset = "0x4A96650", VA = "0x184A97C50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000449 token=0x6000449 RVA=0x4A97C50"); }
        [Token(Token = "0x600044A")]
        [Address(RVA = "0x4A97CA0", Offset = "0x4A966A0", VA = "0x184A97CA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044A token=0x600044A RVA=0x4A97CA0"); }
    }

    [Token(Token = "0x170001DE")]
    public float HealthDesaturate
    {
        [Token(Token = "0x600044B")]
        [Address(RVA = "0x4A97D40", Offset = "0x4A96740", VA = "0x184A97D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044B token=0x600044B RVA=0x4A97D40"); }
        [Token(Token = "0x600044C")]
        [Address(RVA = "0x4A97D90", Offset = "0x4A96790", VA = "0x184A97D90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044C token=0x600044C RVA=0x4A97D90"); }
    }

    [Token(Token = "0x170001DF")]
    public float Radius
    {
        [Token(Token = "0x600044D")]
        [Address(RVA = "0x4A97E30", Offset = "0x4A96830", VA = "0x184A97E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044D token=0x600044D RVA=0x4A97E30"); }
        [Token(Token = "0x600044E")]
        [Address(RVA = "0x4A97E80", Offset = "0x4A96880", VA = "0x184A97E80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044E token=0x600044E RVA=0x4A97E80"); }
    }

    [Token(Token = "0x170001E0")]
    public float MaskDesaturate
    {
        [Token(Token = "0x600044F")]
        [Address(RVA = "0x4A97F30", Offset = "0x4A96930", VA = "0x184A97F30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044F token=0x600044F RVA=0x4A97F30"); }
        [Token(Token = "0x6000450")]
        [Address(RVA = "0x4A97F80", Offset = "0x4A96980", VA = "0x184A97F80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000450 token=0x6000450 RVA=0x4A97F80"); }
    }

    [Token(Token = "0x170001E1")]
    public float NvRatio
    {
        [Token(Token = "0x6000451")]
        [Address(RVA = "0x4A98020", Offset = "0x4A96A20", VA = "0x184A98020")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000451 token=0x6000451 RVA=0x4A98020"); }
        [Token(Token = "0x6000452")]
        [Address(RVA = "0x4A98070", Offset = "0x4A96A70", VA = "0x184A98070")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000452 token=0x6000452 RVA=0x4A98070"); }
    }

    [Token(Token = "0x170001E2")]
    public Vector2 MinMaxRadius
    {
        [Token(Token = "0x6000453")]
        [Address(RVA = "0x4A98120", Offset = "0x4A96B20", VA = "0x184A98120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000453 token=0x6000453 RVA=0x4A98120"); }
        [Token(Token = "0x6000454")]
        [Address(RVA = "0x4A98180", Offset = "0x4A96B80", VA = "0x184A98180")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000454 token=0x6000454 RVA=0x4A98180"); }
    }

    [Token(Token = "0x6000455")]
    [Address(RVA = "0x4A98230", Offset = "0x4A96C30", VA = "0x184A98230")]
    public Desaturate(ImageEffectContext context, DesaturateProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000455 token=0x6000455 RVA=0x4A98230");
    }

    [Token(Token = "0x6000456")]
    [Address(RVA = "0x4A98740", Offset = "0x4A97140", VA = "0x184A98740", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000456 token=0x6000456 RVA=0x4A98740");
    }

    [Token(Token = "0x6000457")]
    [Address(RVA = "0x4A98870", Offset = "0x4A97270", VA = "0x184A98870", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000457 token=0x6000457 RVA=0x4A98870");
    }

    [Token(Token = "0x6000458")]
    [Address(RVA = "0x4A98B30", Offset = "0x4A97530", VA = "0x184A98B30")]
    static Desaturate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000458 token=0x6000458 RVA=0x4A98B30");
    }
}
