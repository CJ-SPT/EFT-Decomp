// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000450")]
public class SanitarTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x400167F")]
    [FieldOffset(Offset = "0x90")]
    protected IBossSanitar _sanitarBoss;

    [Token(Token = "0x4001680")]
    [FieldOffset(Offset = "0x98")]
    private float _nextPOsibleStimulatorPeace;

    [Token(Token = "0x4001681")]
    [FieldOffset(Offset = "0x9C")]
    private readonly float STIMULATOR_PEACE_PERIOD;

    [Token(Token = "0x6001FCD")]
    [Address(RVA = "0x188DCE0", Offset = "0x188C6E0", VA = "0x18188DCE0")]
    public SanitarTargetLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FCD token=0x6001FCD RVA=0x188DCE0");
    }

    [Token(Token = "0x6001FCE")]
    [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
    public void SetBossData(IBossSanitar bossData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FCE token=0x6001FCE RVA=0x722A40");
    }

    [Token(Token = "0x6001FCF")]
    [Address(RVA = "0x188DD00", Offset = "0x188C700", VA = "0x18188DD00", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FCF token=0x6001FCF RVA=0x188DD00");
    }

    [Token(Token = "0x6001FD0")]
    [Address(RVA = "0x188DDC0", Offset = "0x188C7C0", VA = "0x18188DDC0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD0 token=0x6001FD0 RVA=0x188DDC0");
    }

    [Token(Token = "0x6001FD1")]
    [Address(RVA = "0x188E0A0", Offset = "0x188CAA0", VA = "0x18188E0A0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD1 token=0x6001FD1 RVA=0x188E0A0");
    }

    [Token(Token = "0x6001FD2")]
    [Address(RVA = "0x188E100", Offset = "0x188CB00", VA = "0x18188E100", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD2 token=0x6001FD2 RVA=0x188E100");
    }

    [Token(Token = "0x6001FD3")]
    [Address(RVA = "0x188E140", Offset = "0x188CB40", VA = "0x18188E140", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FD3 token=0x6001FD3 RVA=0x188E140");
    }
}
