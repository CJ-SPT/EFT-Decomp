// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000412")]
internal class InfectedTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x400150D")]
    private const float LOOK_TO_HEAL_PERIOD = 3f;

    [Token(Token = "0x400150E")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _cachedTargetPoint;

    [Token(Token = "0x400150F")]
    [FieldOffset(Offset = "0x9C")]
    private float _goalTargetChangeTime;

    [Token(Token = "0x4001510")]
    [FieldOffset(Offset = "0xA0")]
    private BotHalloweenEventPursuit _activePursuit;

    [Token(Token = "0x6001CD8")]
    [Address(RVA = "0x13EC280", Offset = "0x13EAC80", VA = "0x1813EC280")]
    public InfectedTargetLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CD8 token=0x6001CD8 RVA=0x13EC280");
    }

    [Token(Token = "0x6001CD9")]
    [Address(RVA = "0xF30810", Offset = "0xF2F210", VA = "0x180F30810")]
    private void OnZeroGoalSetted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CD9 token=0x6001CD9 RVA=0xF30810");
    }

    [Token(Token = "0x6001CDA")]
    [Address(RVA = "0x13EC400", Offset = "0x13EAE00", VA = "0x1813EC400")]
    private void OnGoalTargetChange(PlaceForCheck prev, PlaceForCheck next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CDA token=0x6001CDA RVA=0x13EC400");
    }

    [Token(Token = "0x6001CDB")]
    [Address(RVA = "0x13EC640", Offset = "0x13EB040", VA = "0x1813EC640", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CDB token=0x6001CDB RVA=0x13EC640");
    }

    [Token(Token = "0x6001CDC")]
    [Address(RVA = "0x13EC680", Offset = "0x13EB080", VA = "0x1813EC680", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CDC token=0x6001CDC RVA=0x13EC680");
    }

    [Token(Token = "0x6001CDD")]
    [Address(RVA = "0xF30D80", Offset = "0xF2F780", VA = "0x180F30D80")]
    private bool PlaceCreatRecently()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CDD token=0x6001CDD RVA=0xF30D80");
    }

    [Token(Token = "0x6001CDE")]
    [Address(RVA = "0x13EC880", Offset = "0x13EB280", VA = "0x1813EC880", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CDE token=0x6001CDE RVA=0x13EC880");
    }

    [Token(Token = "0x6001CDF")]
    [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CDF token=0x6001CDF RVA=0x1254FC0");
    }

    [Token(Token = "0x6001CE0")]
    [Address(RVA = "0x13ECB60", Offset = "0x13EB560", VA = "0x1813ECB60", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE0 token=0x6001CE0 RVA=0x13ECB60");
    }

    [Token(Token = "0x6001CE1")]
    [Address(RVA = "0x13ECDC0", Offset = "0x13EB7C0", VA = "0x1813ECDC0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE1 token=0x6001CE1 RVA=0x13ECDC0");
    }

    [Token(Token = "0x6001CE2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE2 token=0x6001CE2 RVA=0xF21D40");
    }

    [Token(Token = "0x6001CE3")]
    [Address(RVA = "0x13ED2B0", Offset = "0x13EBCB0", VA = "0x1813ED2B0")]
    public void SetActivePursuit(BotHalloweenEventPursuit activePursuit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE3 token=0x6001CE3 RVA=0x13ED2B0");
    }

    [Token(Token = "0x6001CE4")]
    [Address(RVA = "0x13ED3B0", Offset = "0x13EBDB0", VA = "0x1813ED3B0")]
    private bool ShallSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE4 token=0x6001CE4 RVA=0x13ED3B0");
    }

    [Token(Token = "0x6001CE5")]
    [Address(RVA = "0x13ED450", Offset = "0x13EBE50", VA = "0x1813ED450", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE5 token=0x6001CE5 RVA=0x13ED450");
    }
}
