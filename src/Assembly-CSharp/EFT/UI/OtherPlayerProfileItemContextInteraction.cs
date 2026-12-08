// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038C8")]
public sealed class OtherPlayerProfileItemContextInteraction : BaseItemContextInteractions
{
    [Token(Token = "0x4012424")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyList<EItemInfoButton> _interactions;

    [Token(Token = "0x17003870")]
    public override bool ExaminationRequired
    {
        [Token(Token = "0x6015BA7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x06015BA7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003871")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6015BA8")]
        [Address(RVA = "0x153E750", Offset = "0x153D150", VA = "0x18153E750", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA8 token=0x6015BA8 RVA=0x153E750"); }
    }

    [Token(Token = "0x6015BA9")]
    [Address(RVA = "0x1534740", Offset = "0x1533140", VA = "0x181534740")]
    public OtherPlayerProfileItemContextInteraction(ItemContext itemContext, ItemUiContext itemUiContext, [Optional] Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BA9 token=0x6015BA9 RVA=0x1534740");
    }

    [Token(Token = "0x6015BAA")]
    [Address(RVA = "0x153E7B0", Offset = "0x153D1B0", VA = "0x18153E7B0")]
    static OtherPlayerProfileItemContextInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BAA token=0x6015BAA RVA=0x153E7B0");
    }
}
