// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastBlurStructure;

[Token(Token = "0x2000090")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Fast Blur")]
public class FastBlurProfile : ImageEffectProfile<FastBlur>
{
    [Token(Token = "0x4000450")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _value;

    [Token(Token = "0x4000451")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000452")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Dimensions _upsampleTexDimension;

    [Token(Token = "0x4000453")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Dimensions _downsampleTexDimension;

    [Token(Token = "0x4000454")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _blurCount;

    [Token(Token = "0x4000455")]
    [FieldOffset(Offset = "0x44")]
    [Header("Hit")]
    [SerializeField]
    private float _hitTime;

    [Token(Token = "0x4000456")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _hitCurve;

    [Token(Token = "0x4000457")]
    [FieldOffset(Offset = "0x50")]
    [Header("Death")]
    [SerializeField]
    private float _deathTime;

    [Token(Token = "0x4000458")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private AnimationCurve _deathCurve;

    [Token(Token = "0x17000198")]
    public float Value
    {
        [Token(Token = "0x60003BB")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BB token=0x60003BB RVA=0x8BCB50"); }
    }

    [Token(Token = "0x17000199")]
    public Material Material
    {
        [Token(Token = "0x60003BC")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BC token=0x60003BC RVA=0x78C440"); }
    }

    [Token(Token = "0x1700019A")]
    public Dimensions UpsampleTexDimension
    {
        [Token(Token = "0x60003BD")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BD token=0x60003BD RVA=0x871A70"); }
    }

    [Token(Token = "0x1700019B")]
    public Dimensions DownsampleTexDimension
    {
        [Token(Token = "0x60003BE")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BE token=0x60003BE RVA=0x871A80"); }
    }

    [Token(Token = "0x1700019C")]
    public int BlurCount
    {
        [Token(Token = "0x60003BF")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BF token=0x60003BF RVA=0x759E00"); }
    }

    [Token(Token = "0x1700019D")]
    public float HitTime
    {
        [Token(Token = "0x60003C0")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C0 token=0x60003C0 RVA=0xE16DA0"); }
    }

    [Token(Token = "0x1700019E")]
    public AnimationCurve HitCurve
    {
        [Token(Token = "0x60003C1")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C1 token=0x60003C1 RVA=0x718780"); }
    }

    [Token(Token = "0x1700019F")]
    public float DeathTime
    {
        [Token(Token = "0x60003C2")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C2 token=0x60003C2 RVA=0x8613C0"); }
    }

    [Token(Token = "0x170001A0")]
    public AnimationCurve DeathCurve
    {
        [Token(Token = "0x60003C3")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C3 token=0x60003C3 RVA=0x722750"); }
    }

    [Token(Token = "0x60003C4")]
    [Address(RVA = "0x4A23590", Offset = "0x4A21F90", VA = "0x184A23590", Slot = "6")]
    protected override FastBlur CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C4 token=0x60003C4 RVA=0x4A23590");
    }

    [Token(Token = "0x60003C5")]
    [Address(RVA = "0x4A23720", Offset = "0x4A22120", VA = "0x184A23720")]
    public FastBlurProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C5 token=0x60003C5 RVA=0x4A23720");
    }
}
