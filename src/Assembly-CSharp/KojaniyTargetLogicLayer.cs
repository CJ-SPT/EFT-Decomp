// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200041C")]
public class KojaniyTargetLogicLayer : BaseAbstractKojaniyLayer
{
    [Token(Token = "0x6001D47")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public KojaniyTargetLogicLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D47 token=0x6001D47 RVA=0xF206C0");
    }

    [Token(Token = "0x6001D48")]
    [Address(RVA = "0x13F4B70", Offset = "0x13F3570", VA = "0x1813F4B70", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D48 token=0x6001D48 RVA=0x13F4B70");
    }

    [Token(Token = "0x6001D49")]
    [Address(RVA = "0x10AABF0", Offset = "0x10A95F0", VA = "0x1810AABF0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D49 token=0x6001D49 RVA=0x10AABF0");
    }

    [Token(Token = "0x6001D4A")]
    [Address(RVA = "0x13F4C90", Offset = "0x13F3690", VA = "0x1813F4C90", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D4A token=0x6001D4A RVA=0x13F4C90");
    }

    [Token(Token = "0x6001D4B")]
    [Address(RVA = "0x13F4CD0", Offset = "0x13F36D0", VA = "0x1813F4CD0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D4B token=0x6001D4B RVA=0x13F4CD0");
    }

    [Token(Token = "0x6001D4C")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "117")]
    protected override bool ShallAttack()
    {
        // Reimplemented token=0x06001D4C nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }
}
