// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030F5")]
public sealed class FirstLevelSelectableItemContext : SelectableItemContext
{
    [Token(Token = "0x400FFAC")]
    [FieldOffset(Offset = "0x0")]
    private static new readonly EItemViewComponent[] _viewComponents;

    [Token(Token = "0x17003006")]
    protected override IEnumerable<EItemViewComponent> ViewComponents
    {
        [Token(Token = "0x6012AC3")]
        [Address(RVA = "0x117D060", Offset = "0x117BA60", VA = "0x18117D060", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC3 token=0x6012AC3 RVA=0x117D060"); }
    }

    [Token(Token = "0x6012AC4")]
    [Address(RVA = "0x117D0C0", Offset = "0x117BAC0", VA = "0x18117D0C0")]
    public FirstLevelSelectableItemContext(EItemViewType viewType, ISelectionContext selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC4 token=0x6012AC4 RVA=0x117D0C0");
    }

    [Token(Token = "0x6012AC5")]
    [Address(RVA = "0x117D0E0", Offset = "0x117BAE0", VA = "0x18117D0E0")]
    private FirstLevelSelectableItemContext(Item item, SelectableItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC5 token=0x6012AC5 RVA=0x117D0E0");
    }

    [Token(Token = "0x6012AC6")]
    [Address(RVA = "0x117D110", Offset = "0x117BB10", VA = "0x18117D110", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC6 token=0x6012AC6 RVA=0x117D110");
    }

    [Token(Token = "0x6012AC7")]
    [Address(RVA = "0x117D140", Offset = "0x117BB40", VA = "0x18117D140", Slot = "28")]
    public override SelectableItemContext CreateSelectableChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC7 token=0x6012AC7 RVA=0x117D140");
    }

    [Token(Token = "0x6012AC8")]
    [Address(RVA = "0x117D1C0", Offset = "0x117BBC0", VA = "0x18117D1C0")]
    static FirstLevelSelectableItemContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AC8 token=0x6012AC8 RVA=0x117D1C0");
    }
}
