// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003BD")]
public class BaseBTRLayer : BaseLogicLayer
{
    [Token(Token = "0x60019C5")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public BaseBTRLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C5 token=0x60019C5 RVA=0xF206C0");
    }

    [Token(Token = "0x60019C6")]
    [Address(RVA = "0xF33A30", Offset = "0xF32430", VA = "0x180F33A30", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C6 token=0x60019C6 RVA=0xF33A30");
    }

    [Token(Token = "0x60019C7")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x060019C7 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x60019C8")]
    [Address(RVA = "0xF33A70", Offset = "0xF32470", VA = "0x180F33A70", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C8 token=0x60019C8 RVA=0xF33A70");
    }

    [Token(Token = "0x60019C9")]
    [Address(RVA = "0xF33B70", Offset = "0xF32570", VA = "0x180F33B70", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C9 token=0x60019C9 RVA=0xF33B70");
    }

    [Token(Token = "0x60019CA")]
    [Address(RVA = "0xF33C70", Offset = "0xF32670", VA = "0x180F33C70", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CA token=0x60019CA RVA=0xF33C70");
    }
}
