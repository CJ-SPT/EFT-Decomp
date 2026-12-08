// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200042C")]
public class MalfunctionLayer : BaseLogicLayer
{
    [Token(Token = "0x4001582")]
    private const float HOLD_FOR_FIX_PERIOD = 25f;

    [Token(Token = "0x4001583")]
    private const float HOLD_FOR_FIX_TIME = 0.25f;

    [Token(Token = "0x4001584")]
    [FieldOffset(Offset = "0x90")]
    private float _holdForFixBeginTime;

    [Token(Token = "0x6001DF6")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public MalfunctionLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF6 token=0x6001DF6 RVA=0xF206C0");
    }

    [Token(Token = "0x6001DF7")]
    [Address(RVA = "0x1577810", Offset = "0x1576210", VA = "0x181577810", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF7 token=0x6001DF7 RVA=0x1577810");
    }

    [Token(Token = "0x6001DF8")]
    [Address(RVA = "0x1577AD0", Offset = "0x15764D0", VA = "0x181577AD0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF8 token=0x6001DF8 RVA=0x1577AD0");
    }

    [Token(Token = "0x6001DF9")]
    [Address(RVA = "0x1577B40", Offset = "0x1576540", VA = "0x181577B40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF9 token=0x6001DF9 RVA=0x1577B40");
    }

    [Token(Token = "0x6001DFA")]
    [Address(RVA = "0x1577C50", Offset = "0x1576650", VA = "0x181577C50", Slot = "8")]
    public override string GetCustomData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DFA token=0x6001DFA RVA=0x1577C50");
    }

    [Token(Token = "0x6001DFB")]
    [Address(RVA = "0x1577C90", Offset = "0x1576690", VA = "0x181577C90", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DFB token=0x6001DFB RVA=0x1577C90");
    }

    [Token(Token = "0x6001DFC")]
    [Address(RVA = "0x1577CD0", Offset = "0x15766D0", VA = "0x181577CD0", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DFC token=0x6001DFC RVA=0x1577CD0");
    }

    [Token(Token = "0x6001DFD")]
    [Address(RVA = "0x1577E10", Offset = "0x1576810", VA = "0x181577E10", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DFD token=0x6001DFD RVA=0x1577E10");
    }

    [Token(Token = "0x6001DFE")]
    [Address(RVA = "0x1577F50", Offset = "0x1576950", VA = "0x181577F50", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DFE token=0x6001DFE RVA=0x1577F50");
    }

    [Token(Token = "0x6001DFF")]
    [Address(RVA = "0x1578090", Offset = "0x1576A90", VA = "0x181578090", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DFF token=0x6001DFF RVA=0x1578090");
    }

    [Token(Token = "0x6001E00")]
    [Address(RVA = "0x15781D0", Offset = "0x1576BD0", VA = "0x1815781D0", Slot = "83")]
    protected override AICoreActionEnd EndShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E00 token=0x6001E00 RVA=0x15781D0");
    }

    [Token(Token = "0x6001E01")]
    [Address(RVA = "0x1578300", Offset = "0x1576D00", VA = "0x181578300", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E01 token=0x6001E01 RVA=0x1578300");
    }

    [Token(Token = "0x6001E02")]
    [Address(RVA = "0x1578440", Offset = "0x1576E40", VA = "0x181578440", Slot = "34")]
    protected override AICoreActionEnd EndRepairMalfunction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E02 token=0x6001E02 RVA=0x1578440");
    }

    [Token(Token = "0x6001E03")]
    [Address(RVA = "0x15785E0", Offset = "0x1576FE0", VA = "0x1815785E0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E03 token=0x6001E03 RVA=0x15785E0");
    }

    [Token(Token = "0x6001E04")]
    [Address(RVA = "0x1578720", Offset = "0x1577120", VA = "0x181578720", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E04 token=0x6001E04 RVA=0x1578720");
    }
}
