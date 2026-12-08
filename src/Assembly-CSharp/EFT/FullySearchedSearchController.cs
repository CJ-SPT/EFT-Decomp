// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C95")]
public sealed class FullySearchedSearchController : FakeSearchController
{
    [Token(Token = "0x400A722")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly FullySearchedSearchController Instance;

    [Token(Token = "0x600BD1C")]
    [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40")]
    private FullySearchedSearchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD1C token=0x600BD1C RVA=0x8D1B40");
    }

    [Token(Token = "0x600BD1D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
    public override bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD1D token=0x600BD1D RVA=0x746A10");
    }

    [Token(Token = "0x600BD1E")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "23")]
    public override bool TryFindChangedContainer(ItemAddress address, out ItemInfo changedContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD1E token=0x600BD1E RVA=0x90B010");
    }

    [Token(Token = "0x600BD1F")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "22")]
    public override EObserverItemState GetObserverItemState(Item item, ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD1F token=0x600BD1F RVA=0x90B070");
    }

    [Token(Token = "0x600BD20")]
    [Address(RVA = "0x90B080", Offset = "0x909A80", VA = "0x18090B080")]
    static FullySearchedSearchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD20 token=0x600BD20 RVA=0x90B080");
    }
}
