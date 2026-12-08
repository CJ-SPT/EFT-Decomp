// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038D1")]
public sealed class TradingContextInteractions : BaseItemContextInteractions
{
    [Token(Token = "0x4012438")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _interactions;

    [Token(Token = "0x17003878")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6015BCB")]
        [Address(RVA = "0x1540350", Offset = "0x153ED50", VA = "0x181540350", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BCB token=0x6015BCB RVA=0x1540350"); }
    }

    [Token(Token = "0x17003879")]
    protected override IEnumerable<EItemInfoButton> SubInteractions
    {
        [Token(Token = "0x6015BCC")]
        [Address(RVA = "0x15403B0", Offset = "0x153EDB0", VA = "0x1815403B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BCC token=0x6015BCC RVA=0x15403B0"); }
    }

    [Token(Token = "0x6015BCD")]
    [Address(RVA = "0x1534740", Offset = "0x1533140", VA = "0x181534740")]
    public TradingContextInteractions(ItemContext itemContext, ItemUiContext itemUiContext, Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BCD token=0x6015BCD RVA=0x1534740");
    }

    [Token(Token = "0x6015BCE")]
    [Address(RVA = "0x1540400", Offset = "0x153EE00", VA = "0x181540400", Slot = "16")]
    public override void CreateSubInteractions(EItemInfoButton parentInteraction, ISubInteractionsWrapper subInteractionsWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BCE token=0x6015BCE RVA=0x1540400");
    }

    [Token(Token = "0x6015BCF")]
    [Address(RVA = "0x15404C0", Offset = "0x153EEC0", VA = "0x1815404C0")]
    static TradingContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BCF token=0x6015BCF RVA=0x15404C0");
    }
}
