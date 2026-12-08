// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000443")]
public class PatrolStayAtPositionSelectedLayer : BaseLogicLayer
{
    [Token(Token = "0x40015F6")]
    [FieldOffset(Offset = "0x90")]
    protected Vector3 _corePosition;

    [Token(Token = "0x40015F7")]
    [FieldOffset(Offset = "0xA0")]
    private PeriodicCheck _isTargetPointFar;

    [Token(Token = "0x40015F8")]
    [FieldOffset(Offset = "0xA8")]
    private AIPeriodAction _checkWay;

    [Token(Token = "0x6001EE4")]
    [Address(RVA = "0x1719AF0", Offset = "0x17184F0", VA = "0x181719AF0")]
    public PatrolStayAtPositionSelectedLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE4 token=0x6001EE4 RVA=0x1719AF0");
    }

    [Token(Token = "0x6001EE5")]
    [Address(RVA = "0x1719D70", Offset = "0x1718770", VA = "0x181719D70")]
    private void WayCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE5 token=0x6001EE5 RVA=0x1719D70");
    }

    [Token(Token = "0x6001EE6")]
    [Address(RVA = "0x1719FD0", Offset = "0x17189D0", VA = "0x181719FD0")]
    private bool CheckIsFar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE6 token=0x6001EE6 RVA=0x1719FD0");
    }

    [Token(Token = "0x6001EE7")]
    [Address(RVA = "0x171A0A0", Offset = "0x1718AA0", VA = "0x18171A0A0", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE7 token=0x6001EE7 RVA=0x171A0A0");
    }

    [Token(Token = "0x6001EE8")]
    [Address(RVA = "0x171A100", Offset = "0x1718B00", VA = "0x18171A100")]
    private PatrolPoint GetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE8 token=0x6001EE8 RVA=0x171A100");
    }

    [Token(Token = "0x6001EE9")]
    [Address(RVA = "0x171A290", Offset = "0x1718C90", VA = "0x18171A290", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EE9 token=0x6001EE9 RVA=0x171A290");
    }

    [Token(Token = "0x6001EEA")]
    [Address(RVA = "0x171A450", Offset = "0x1718E50", VA = "0x18171A450", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EEA token=0x6001EEA RVA=0x171A450");
    }

    [Token(Token = "0x6001EEB")]
    [Address(RVA = "0x171A500", Offset = "0x1718F00", VA = "0x18171A500", Slot = "11")]
    public override void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EEB token=0x6001EEB RVA=0x171A500");
    }

    [Token(Token = "0x6001EEC")]
    [Address(RVA = "0x171A910", Offset = "0x1719310", VA = "0x18171A910", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EEC token=0x6001EEC RVA=0x171A910");
    }

    [Token(Token = "0x6001EED")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EED token=0x6001EED RVA=0xF21D40");
    }

    [Token(Token = "0x6001EEE")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "71")]
    protected override AICoreActionEnd EndAlternativePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EEE token=0x6001EEE RVA=0xF21D40");
    }

    [Token(Token = "0x6001EEF")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "44")]
    protected override AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EEF token=0x6001EEF RVA=0xF21D40");
    }

    [Token(Token = "0x6001EF0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "70")]
    protected override AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EF0 token=0x6001EF0 RVA=0xF21D40");
    }

    [Token(Token = "0x6001EF1")]
    [Address(RVA = "0x171A950", Offset = "0x1719350", VA = "0x18171A950", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EF1 token=0x6001EF1 RVA=0x171A950");
    }
}
