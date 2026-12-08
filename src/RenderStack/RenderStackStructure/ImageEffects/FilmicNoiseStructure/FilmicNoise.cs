// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FilmicNoiseStructure;

[Token(Token = "0x2000088")]
public class FilmicNoise : IImageEffect
{
    [Token(Token = "0x2000089")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000427")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<FilmicNoiseSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000421")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int GrainIntensityId;

    [Token(Token = "0x4000422")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int GrainTexId;

    [Token(Token = "0x4000423")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int RandomIntsId;

    [Token(Token = "0x4000424")]
    [FieldOffset(Offset = "0x10")]
    private readonly FilmicNoiseProfile _profile;

    [Token(Token = "0x4000425")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000426")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<FilmicNoiseSettings> _value;

    [Token(Token = "0x17000186")]
    public VolumeValue<FilmicNoiseSettings> VolumeValue
    {
        [Token(Token = "0x600038A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600038A nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000187")]
    public bool IsEnabled
    {
        [Token(Token = "0x600038B")]
        [Address(RVA = "0x4A212C0", Offset = "0x4A1FCC0", VA = "0x184A212C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038B token=0x600038B RVA=0x4A212C0"); }
        [Token(Token = "0x600038C")]
        [Address(RVA = "0x4A21310", Offset = "0x4A1FD10", VA = "0x184A21310", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038C token=0x600038C RVA=0x4A21310"); }
    }

    [Token(Token = "0x600038D")]
    [Address(RVA = "0x4A21480", Offset = "0x4A1FE80", VA = "0x184A21480")]
    public FilmicNoise(ImageEffectContext context, FilmicNoiseProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038D token=0x600038D RVA=0x4A21480");
    }

    [Token(Token = "0x600038E")]
    [Address(RVA = "0x4A21940", Offset = "0x4A20340", VA = "0x184A21940", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038E token=0x600038E RVA=0x4A21940");
    }

    [Token(Token = "0x600038F")]
    [Address(RVA = "0x4A21A70", Offset = "0x4A20470", VA = "0x184A21A70", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038F token=0x600038F RVA=0x4A21A70");
    }

    [Token(Token = "0x6000390")]
    [Address(RVA = "0x4A21D50", Offset = "0x4A20750", VA = "0x184A21D50")]
    static FilmicNoise()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000390 token=0x6000390 RVA=0x4A21D50");
    }
}
