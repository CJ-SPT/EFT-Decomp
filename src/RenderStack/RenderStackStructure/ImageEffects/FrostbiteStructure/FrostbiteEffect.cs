// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FrostbiteStructure;

[Token(Token = "0x2000082")]
public class FrostbiteEffect : IImageEffect
{
    [Token(Token = "0x40003FF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BaseColorId;

    [Token(Token = "0x4000400")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BaseColorMapId;

    [Token(Token = "0x4000401")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int NormalMapId;

    [Token(Token = "0x4000402")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int TilingId;

    [Token(Token = "0x4000403")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int OrdfId;

    [Token(Token = "0x4000404")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int ShapeRadiusId;

    [Token(Token = "0x4000405")]
    [FieldOffset(Offset = "0x10")]
    private readonly FrostbiteProfile _profile;

    [Token(Token = "0x4000406")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000407")]
    [FieldOffset(Offset = "0x20")]
    private float _radius;

    [Token(Token = "0x4000408")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x1700016F")]
    public bool IsEnabled
    {
        [Token(Token = "0x600035F")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600035F nativeRVA=0x6C3560.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000360")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000360 nativeRVA=0x6C3570.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000170")]
    public float Radius
    {
        [Token(Token = "0x6000361")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x06000361 nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
        [Token(Token = "0x6000362")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        set
        {
            // Reimplemented token=0x06000362 nativeRVA=0x7D5CB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this._radius = value;
        }
    }

    [Token(Token = "0x17000171")]
    public float Speed
    {
        [Token(Token = "0x6000363")]
        [Address(RVA = "0x4A1FC80", Offset = "0x4A1E680", VA = "0x184A1FC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000363 token=0x6000363 RVA=0x4A1FC80"); }
    }

    [Token(Token = "0x6000364")]
    [Address(RVA = "0x4A1FCA0", Offset = "0x4A1E6A0", VA = "0x184A1FCA0")]
    public FrostbiteEffect(FrostbiteProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000364 token=0x6000364 RVA=0x4A1FCA0");
    }

    [Token(Token = "0x6000365")]
    [Address(RVA = "0x4A1FDF0", Offset = "0x4A1E7F0", VA = "0x184A1FDF0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000365 token=0x6000365 RVA=0x4A1FDF0");
    }

    [Token(Token = "0x6000366")]
    [Address(RVA = "0x4A1FE50", Offset = "0x4A1E850", VA = "0x184A1FE50", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000366 token=0x6000366 RVA=0x4A1FE50");
    }

    [Token(Token = "0x6000367")]
    [Address(RVA = "0x4A20170", Offset = "0x4A1EB70", VA = "0x184A20170")]
    static FrostbiteEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000367 token=0x6000367 RVA=0x4A20170");
    }
}
