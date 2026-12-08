// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003F4")]
public class ExfiltrationLayer : BaseLogicLayer
{
    [Token(Token = "0x40014B9")]
    private const float DIST_TO_CHECK_STUCK_SQR = 1f;

    [Token(Token = "0x40014BA")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _cachedPosition;

    [Token(Token = "0x40014BB")]
    [FieldOffset(Offset = "0x9C")]
    private float _stuckTime;

    [Token(Token = "0x6001BD5")]
    [Address(RVA = "0x1254910", Offset = "0x1253310", VA = "0x181254910")]
    public ExfiltrationLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BD5 token=0x6001BD5 RVA=0x1254910");
    }

    [Token(Token = "0x6001BD6")]
    [Address(RVA = "0x1254930", Offset = "0x1253330", VA = "0x181254930", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BD6 token=0x6001BD6 RVA=0x1254930");
    }

    [Token(Token = "0x6001BD7")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BD7 token=0x6001BD7 RVA=0xF21D40");
    }

    [Token(Token = "0x6001BD8")]
    [Address(RVA = "0x1254A40", Offset = "0x1253440", VA = "0x181254A40")]
    private bool GroupLeaderWannaLeave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BD8 token=0x6001BD8 RVA=0x1254A40");
    }

    [Token(Token = "0x6001BD9")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60")]
    private bool HaveActiveFights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BD9 token=0x6001BD9 RVA=0xF29F60");
    }

    [Token(Token = "0x6001BDA")]
    [Address(RVA = "0x1254C90", Offset = "0x1253690", VA = "0x181254C90", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BDA token=0x6001BDA RVA=0x1254C90");
    }

    [Token(Token = "0x6001BDB")]
    [Address(RVA = "0x1254F80", Offset = "0x1253980", VA = "0x181254F80", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BDB token=0x6001BDB RVA=0x1254F80");
    }

    [Token(Token = "0x6001BDC")]
    [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "20")]
    protected override AICoreActionEnd EndGoToExfiltrationPointNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BDC token=0x6001BDC RVA=0x1254FC0");
    }
}
