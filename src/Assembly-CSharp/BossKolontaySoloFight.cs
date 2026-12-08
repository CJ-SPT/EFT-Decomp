// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200041F")]
public class BossKolontaySoloFight : BossKolontayBaseFightLayer
{
    [Token(Token = "0x4001542")]
    [FieldOffset(Offset = "0xC0")]
    private float _endRushTime;

    [Token(Token = "0x4001543")]
    [FieldOffset(Offset = "0xC4")]
    private bool _rushPeriod;

    [Token(Token = "0x4001544")]
    [FieldOffset(Offset = "0xC8")]
    private float _lastShotFromLongDistTime;

    [Token(Token = "0x4001545")]
    private const float REACT_TO_SHOT_TIME = 1f;

    [Token(Token = "0x6001D69")]
    [Address(RVA = "0x13F9360", Offset = "0x13F7D60", VA = "0x1813F9360")]
    public BossKolontaySoloFight(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D69 token=0x6001D69 RVA=0x13F9360");
    }

    [Token(Token = "0x6001D6A")]
    [Address(RVA = "0x13F9420", Offset = "0x13F7E20", VA = "0x1813F9420")]
    private void OnGoalChange(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D6A token=0x6001D6A RVA=0x13F9420");
    }

    [Token(Token = "0x6001D6B")]
    [Address(RVA = "0x13F9450", Offset = "0x13F7E50", VA = "0x1813F9450", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D6B token=0x6001D6B RVA=0x13F9450");
    }

    [Token(Token = "0x6001D6C")]
    [Address(RVA = "0x13F9840", Offset = "0x13F8240", VA = "0x1813F9840")]
    private bool ShouldRush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D6C token=0x6001D6C RVA=0x13F9840");
    }

    [Token(Token = "0x6001D6D")]
    [Address(RVA = "0x13F9930", Offset = "0x13F8330", VA = "0x1813F9930", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D6D token=0x6001D6D RVA=0x13F9930");
    }

    [Token(Token = "0x6001D6E")]
    [Address(RVA = "0x13F99E0", Offset = "0x13F83E0", VA = "0x1813F99E0")]
    public void UpdateLastFarShotTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D6E token=0x6001D6E RVA=0x13F99E0");
    }

    [Token(Token = "0x6001D6F")]
    [Address(RVA = "0x13F9AC0", Offset = "0x13F84C0", VA = "0x1813F9AC0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D6F token=0x6001D6F RVA=0x13F9AC0");
    }

    [Token(Token = "0x6001D70")]
    [Address(RVA = "0x13F9B50", Offset = "0x13F8550", VA = "0x1813F9B50", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D70 token=0x6001D70 RVA=0x13F9B50");
    }

    [Token(Token = "0x6001D71")]
    [Address(RVA = "0x13F9B90", Offset = "0x13F8590", VA = "0x1813F9B90", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D71 token=0x6001D71 RVA=0x13F9B90");
    }

    [Token(Token = "0x6001D72")]
    [Address(RVA = "0x13F9F30", Offset = "0x13F8930", VA = "0x1813F9F30", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D72 token=0x6001D72 RVA=0x13F9F30");
    }

    [Token(Token = "0x6001D73")]
    [Address(RVA = "0x13FA0C0", Offset = "0x13F8AC0", VA = "0x1813FA0C0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D73 token=0x6001D73 RVA=0x13FA0C0");
    }
}
