// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.Insurance;

[Token(Token = "0x2004098")]
public sealed class InsuranceContextInteractions : BaseItemContextInteractions
{
    [Token(Token = "0x401501B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _interactions;

    [Token(Token = "0x401501C")]
    [FieldOffset(Offset = "0x60")]
    private readonly InsuranceCompany _insurance;

    [Token(Token = "0x401501D")]
    [FieldOffset(Offset = "0x68")]
    private readonly InsuredItem _item;

    [Token(Token = "0x401501E")]
    [FieldOffset(Offset = "0x70")]
    private readonly ItemUiContext _itemUiContext;

    [Token(Token = "0x17003D88")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6018A3A")]
        [Address(RVA = "0x1975010", Offset = "0x1973A10", VA = "0x181975010", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A3A token=0x6018A3A RVA=0x1975010"); }
    }

    [Token(Token = "0x6018A3B")]
    [Address(RVA = "0x1975070", Offset = "0x1973A70", VA = "0x181975070")]
    public InsuranceContextInteractions(
        InsuranceCompany insurance,
        InsuranceItemContext itemContext,
        ItemUiContext itemUiContext,
        Action onClose
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A3B token=0x6018A3B RVA=0x1975070");
    }

    [Token(Token = "0x6018A3C")]
    [Address(RVA = "0x19751D0", Offset = "0x1973BD0", VA = "0x1819751D0", Slot = "10")]
    protected override void ExecuteInteractionInternal(EItemInfoButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A3C token=0x6018A3C RVA=0x19751D0");
    }

    [Token(Token = "0x6018A3D")]
    [Address(RVA = "0x1975240", Offset = "0x1973C40", VA = "0x181975240", Slot = "11")]
    public override bool IsActive(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A3D token=0x6018A3D RVA=0x1975240");
    }

    [Token(Token = "0x6018A3E")]
    [Address(RVA = "0x1975400", Offset = "0x1973E00", VA = "0x181975400", Slot = "18")]
    protected override void RequestRedrawForItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A3E token=0x6018A3E RVA=0x1975400");
    }

    [Token(Token = "0x6018A3F")]
    [Address(RVA = "0x1975530", Offset = "0x1973F30", VA = "0x181975530", Slot = "19")]
    protected override void Insure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A3F token=0x6018A3F RVA=0x1975530");
    }

    [Token(Token = "0x6018A40")]
    [Address(RVA = "0x1975590", Offset = "0x1973F90", VA = "0x181975590")]
    private void Uncover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A40 token=0x6018A40 RVA=0x1975590");
    }

    [Token(Token = "0x6018A41")]
    [Address(RVA = "0x19755E0", Offset = "0x1973FE0", VA = "0x1819755E0")]
    static InsuranceContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A41 token=0x6018A41 RVA=0x19755E0");
    }
}
