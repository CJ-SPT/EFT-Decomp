// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003CA")]
public class BlackDivisionSeasonsPatrolLayer : BaseLogicLayer
{
    [Token(Token = "0x40013AB")]
    [FieldOffset(Offset = "0x90")]
    private float _nextCheckReload;

    [Token(Token = "0x6001A1F")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public BlackDivisionSeasonsPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1F token=0x6001A1F RVA=0xF206C0");
    }

    [Token(Token = "0x6001A20")]
    [Address(RVA = "0x10A2710", Offset = "0x10A1110", VA = "0x1810A2710", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A20 token=0x6001A20 RVA=0x10A2710");
    }

    [Token(Token = "0x6001A21")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001A21 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001A22")]
    [Address(RVA = "0x10A2870", Offset = "0x10A1270", VA = "0x1810A2870", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A22 token=0x6001A22 RVA=0x10A2870");
    }

    [Token(Token = "0x6001A23")]
    [Address(RVA = "0x10A28B0", Offset = "0x10A12B0", VA = "0x1810A28B0", Slot = "70")]
    protected override AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A23 token=0x6001A23 RVA=0x10A28B0");
    }

    [Token(Token = "0x6001A24")]
    [Address(RVA = "0x10A2990", Offset = "0x10A1390", VA = "0x1810A2990", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A24 token=0x6001A24 RVA=0x10A2990");
    }
}
