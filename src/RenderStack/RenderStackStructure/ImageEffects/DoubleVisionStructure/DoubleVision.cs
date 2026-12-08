// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DoubleVisionStructure;

[Token(Token = "0x2000097")]
public class DoubleVision : IImageEffect
{
    [Token(Token = "0x4000483")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DisplaceId;

    [Token(Token = "0x4000484")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AmountId;

    [Token(Token = "0x4000485")]
    [FieldOffset(Offset = "0x10")]
    private readonly DoubleVisionProfile _profile;

    [Token(Token = "0x4000486")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000487")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000488")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Amount__BackingField;

    [Token(Token = "0x170001B9")]
    public bool IsEnabled
    {
        [Token(Token = "0x60003FC")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FC token=0x60003FC RVA=0x6C3750"); }
        [Token(Token = "0x60003FD")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FD token=0x60003FD RVA=0x6C3760"); }
    }

    [Token(Token = "0x170001BA")]
    public float Amount
    {
        [Token(Token = "0x60003FE")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FE token=0x60003FE RVA=0x8CD1E0"); }
        [Token(Token = "0x60003FF")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FF token=0x60003FF RVA=0x8CD380"); }
    }

    [Token(Token = "0x6000400")]
    [Address(RVA = "0x4A26E50", Offset = "0x4A25850", VA = "0x184A26E50")]
    public DoubleVision(DoubleVisionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000400 token=0x6000400 RVA=0x4A26E50");
    }

    [Token(Token = "0x6000401")]
    [Address(RVA = "0x4A26FB0", Offset = "0x4A259B0", VA = "0x184A26FB0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000401 token=0x6000401 RVA=0x4A26FB0");
    }

    [Token(Token = "0x6000402")]
    [Address(RVA = "0x4A27010", Offset = "0x4A25A10", VA = "0x184A27010", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000402 token=0x6000402 RVA=0x4A27010");
    }

    [Token(Token = "0x6000403")]
    [Address(RVA = "0x4A27240", Offset = "0x4A25C40", VA = "0x184A27240")]
    static DoubleVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000403 token=0x6000403 RVA=0x4A27240");
    }
}
