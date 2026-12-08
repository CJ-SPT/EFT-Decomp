// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200402D")]
public class RagfairContextInteractions : BaseItemContextInteractions
{
    [Token(Token = "0x4014D49")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _interactions;

    [Token(Token = "0x4014D4A")]
    [FieldOffset(Offset = "0x60")]
    private readonly RagFair _ragfair;

    [Token(Token = "0x17003D24")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6018796")]
        [Address(RVA = "0x1934440", Offset = "0x1932E40", VA = "0x181934440", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018796 token=0x6018796 RVA=0x1934440"); }
    }

    [Token(Token = "0x17003D25")]
    protected override IEnumerable<EItemInfoButton> SubInteractions
    {
        [Token(Token = "0x6018797")]
        [Address(RVA = "0x19344A0", Offset = "0x1932EA0", VA = "0x1819344A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018797 token=0x6018797 RVA=0x19344A0"); }
    }

    [Token(Token = "0x6018798")]
    [Address(RVA = "0x19344F0", Offset = "0x1932EF0", VA = "0x1819344F0")]
    public RagfairContextInteractions(RagFair ragfair, ItemContext itemContext, ItemUiContext itemUiContext, Action onClose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018798 token=0x6018798 RVA=0x19344F0");
    }

    [Token(Token = "0x6018799")]
    [Address(RVA = "0x1934570", Offset = "0x1932F70", VA = "0x181934570", Slot = "21")]
    protected override void Search(RagfairSearch ragfairSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018799 token=0x6018799 RVA=0x1934570");
    }

    [Token(Token = "0x601879A")]
    [Address(RVA = "0x19345A0", Offset = "0x1932FA0", VA = "0x1819345A0", Slot = "16")]
    public override void CreateSubInteractions(EItemInfoButton parentInteraction, ISubInteractionsWrapper subInteractionsWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601879A token=0x601879A RVA=0x19345A0");
    }

    [Token(Token = "0x601879B")]
    [Address(RVA = "0x1934660", Offset = "0x1933060", VA = "0x181934660")]
    static RagfairContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601879B token=0x601879B RVA=0x1934660");
    }
}
