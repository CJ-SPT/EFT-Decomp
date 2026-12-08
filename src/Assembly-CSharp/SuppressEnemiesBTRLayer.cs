// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003BE")]
public class SuppressEnemiesBTRLayer : BaseLogicLayer
{
    [Token(Token = "0x60019CB")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public SuppressEnemiesBTRLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CB token=0x60019CB RVA=0xF206C0");
    }

    [Token(Token = "0x60019CC")]
    [Address(RVA = "0xF33D70", Offset = "0xF32770", VA = "0x180F33D70", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CC token=0x60019CC RVA=0xF33D70");
    }

    [Token(Token = "0x60019CD")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x060019CD nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x60019CE")]
    [Address(RVA = "0xF33DB0", Offset = "0xF327B0", VA = "0x180F33DB0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CE token=0x60019CE RVA=0xF33DB0");
    }

    [Token(Token = "0x60019CF")]
    [Address(RVA = "0xF33E90", Offset = "0xF32890", VA = "0x180F33E90", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CF token=0x60019CF RVA=0xF33E90");
    }

    [Token(Token = "0x60019D0")]
    [Address(RVA = "0xF33F90", Offset = "0xF32990", VA = "0x180F33F90", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D0 token=0x60019D0 RVA=0xF33F90");
    }
}
