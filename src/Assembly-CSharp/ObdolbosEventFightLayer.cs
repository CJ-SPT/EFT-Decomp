// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003E5")]
internal class ObdolbosEventFightLayer : BaseLogicLayer
{
    [Token(Token = "0x400141B")]
    [FieldOffset(Offset = "0x90")]
    private readonly float _nextRnd;

    [Token(Token = "0x400141C")]
    [FieldOffset(Offset = "0x94")]
    private float _lastSetOperatoin;

    [Token(Token = "0x400141D")]
    [FieldOffset(Offset = "0x98")]
    private BotTiltType _lastTilt;

    [Token(Token = "0x400141E")]
    [FieldOffset(Offset = "0x9C")]
    private float _nextTilt;

    [Token(Token = "0x6001AFB")]
    [Address(RVA = "0x10B73F0", Offset = "0x10B5DF0", VA = "0x1810B73F0")]
    public ObdolbosEventFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AFB token=0x6001AFB RVA=0x10B73F0");
    }

    [Token(Token = "0x6001AFC")]
    [Address(RVA = "0x10B7410", Offset = "0x10B5E10", VA = "0x1810B7410", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AFC token=0x6001AFC RVA=0x10B7410");
    }

    [Token(Token = "0x6001AFD")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AFD token=0x6001AFD RVA=0xF29F60");
    }

    [Token(Token = "0x6001AFE")]
    [Address(RVA = "0x10B79F0", Offset = "0x10B63F0", VA = "0x1810B79F0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AFE token=0x6001AFE RVA=0x10B79F0");
    }

    [Token(Token = "0x6001AFF")]
    [Address(RVA = "0x10B7A30", Offset = "0x10B6430", VA = "0x1810B7A30", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AFF token=0x6001AFF RVA=0x10B7A30");
    }

    [Token(Token = "0x6001B00")]
    [Address(RVA = "0x10B7BB0", Offset = "0x10B65B0", VA = "0x1810B7BB0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B00 token=0x6001B00 RVA=0x10B7BB0");
    }

    [Token(Token = "0x6001B01")]
    [Address(RVA = "0x10B7CD0", Offset = "0x10B66D0", VA = "0x1810B7CD0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B01 token=0x6001B01 RVA=0x10B7CD0");
    }

    [Token(Token = "0x6001B02")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B02 token=0x6001B02 RVA=0x10B7E40");
    }

    [Token(Token = "0x6001B03")]
    [Address(RVA = "0x10B7E70", Offset = "0x10B6870", VA = "0x1810B7E70", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B03 token=0x6001B03 RVA=0x10B7E70");
    }

    [Token(Token = "0x6001B04")]
    [Address(RVA = "0x10B8070", Offset = "0x10B6A70", VA = "0x1810B8070")]
    private void TiltManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B04 token=0x6001B04 RVA=0x10B8070");
    }

    [Token(Token = "0x6001B05")]
    [Address(RVA = "0x10B81D0", Offset = "0x10B6BD0", VA = "0x1810B81D0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DecisionWithTime(BotLogicDecision d, string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B05 token=0x6001B05 RVA=0x10B81D0");
    }

    [Token(Token = "0x6001B06")]
    [Address(RVA = "0x10B82A0", Offset = "0x10B6CA0", VA = "0x1810B82A0")]
    private bool ShouldEndShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B06 token=0x6001B06 RVA=0x10B82A0");
    }
}
