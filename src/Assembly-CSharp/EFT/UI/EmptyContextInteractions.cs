// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038B2")]
public sealed class EmptyContextInteractions : ContextInteractions<EItemInfoButton>
{
    [Token(Token = "0x1700384B")]
    public override bool HasInteractions
    {
        [Token(Token = "0x6015B38")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
        get
        {
            // Reimplemented token=0x06015B38 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6015B39")]
    [Address(RVA = "0x1534530", Offset = "0x1532F30", VA = "0x181534530")]
    public EmptyContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B39 token=0x6015B39 RVA=0x1534530");
    }

    [Token(Token = "0x6015B3A")]
    [Address(RVA = "0x15345A0", Offset = "0x1532FA0", VA = "0x1815345A0", Slot = "10")]
    protected override void ExecuteInteractionInternal(EItemInfoButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B3A token=0x6015B3A RVA=0x15345A0");
    }

    [Token(Token = "0x6015B3B")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
    public override bool IsActive(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B3B token=0x6015B3B RVA=0x6C3680");
    }

    [Token(Token = "0x6015B3C")]
    [Address(RVA = "0x1534620", Offset = "0x1533020", VA = "0x181534620", Slot = "12")]
    public override IResult IsInteractive(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B3C token=0x6015B3C RVA=0x1534620");
    }
}
