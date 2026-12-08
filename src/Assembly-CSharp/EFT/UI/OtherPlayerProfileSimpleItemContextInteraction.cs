// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038C9")]
public sealed class OtherPlayerProfileSimpleItemContextInteraction : BaseItemContextInteractions
{
    [Token(Token = "0x4012425")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyList<EItemInfoButton> _interactions;

    [Token(Token = "0x17003872")]
    public override bool ExaminationRequired
    {
        [Token(Token = "0x6015BAB")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x06015BAB nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003873")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6015BAC")]
        [Address(RVA = "0x153EAB0", Offset = "0x153D4B0", VA = "0x18153EAB0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BAC token=0x6015BAC RVA=0x153EAB0"); }
    }

    [Token(Token = "0x6015BAD")]
    [Address(RVA = "0x1534740", Offset = "0x1533140", VA = "0x181534740")]
    public OtherPlayerProfileSimpleItemContextInteraction(
        ItemContext itemContext,
        ItemUiContext itemUiContext,
        [Optional] Action closeAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BAD token=0x6015BAD RVA=0x1534740");
    }

    [Token(Token = "0x6015BAE")]
    [Address(RVA = "0x153EB10", Offset = "0x153D510", VA = "0x18153EB10")]
    static OtherPlayerProfileSimpleItemContextInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BAE token=0x6015BAE RVA=0x153EB10");
    }
}
