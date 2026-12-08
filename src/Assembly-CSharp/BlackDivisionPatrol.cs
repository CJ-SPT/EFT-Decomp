// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003C7")]
public class BlackDivisionPatrol : BlackDivisionAbstract
{
    [Token(Token = "0x40013A5")]
    [FieldOffset(Offset = "0x98")]
    private bool _isInied;

    [Token(Token = "0x40013A6")]
    [FieldOffset(Offset = "0x9C")]
    private float _nextCheckReload;

    [Token(Token = "0x40013A7")]
    [FieldOffset(Offset = "0xA0")]
    private AIPeriodAction _reload;

    [Token(Token = "0x6001A10")]
    [Address(RVA = "0x10A1150", Offset = "0x109FB50", VA = "0x1810A1150")]
    public BlackDivisionPatrol(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A10 token=0x6001A10 RVA=0x10A1150");
    }

    [Token(Token = "0x6001A11")]
    [Address(RVA = "0x10A12C0", Offset = "0x109FCC0", VA = "0x1810A12C0")]
    private void Reload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A11 token=0x6001A11 RVA=0x10A12C0");
    }

    [Token(Token = "0x6001A12")]
    [Address(RVA = "0x10A14D0", Offset = "0x109FED0", VA = "0x1810A14D0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A12 token=0x6001A12 RVA=0x10A14D0");
    }

    [Token(Token = "0x6001A13")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A13 token=0x6001A13 RVA=0xF21D40");
    }

    [Token(Token = "0x6001A14")]
    [Address(RVA = "0x10A16D0", Offset = "0x10A00D0", VA = "0x1810A16D0", Slot = "70")]
    protected override AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A14 token=0x6001A14 RVA=0x10A16D0");
    }

    [Token(Token = "0x6001A15")]
    [Address(RVA = "0x10A17D0", Offset = "0x10A01D0", VA = "0x1810A17D0", Slot = "44")]
    protected override AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A15 token=0x6001A15 RVA=0x10A17D0");
    }

    [Token(Token = "0x6001A16")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001A16 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001A17")]
    [Address(RVA = "0x10A18D0", Offset = "0x10A02D0", VA = "0x1810A18D0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A17 token=0x6001A17 RVA=0x10A18D0");
    }
}
