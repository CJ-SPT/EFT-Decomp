// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003A3")]
public abstract class BaseBrain : AICoreStrategy<BotLogicDecision>
{
    [Token(Token = "0x40012F3")]
    public const int DEBUG_LOGIC = 1000;

    [Token(Token = "0x40012F4")]
    [FieldOffset(Offset = "0x40")]
    protected BotOwner _owner;

    [Token(Token = "0x40012F5")]
    [FieldOffset(Offset = "0x48")]
    private readonly DebugLogicLayer _debug;

    [Token(Token = "0x40012F6")]
    public const int WAIT = 24;

    [Token(Token = "0x40012F7")]
    [FieldOffset(Offset = "0x50")]
    private WaitLayer _waitLayer;

    [Token(Token = "0x1700054C")]
    public AICoreLayer<BotLogicDecision> CurLayerInfo
    {
        [Token(Token = "0x600181B")]
        [Address(RVA = "0xF1EFF0", Offset = "0xF1D9F0", VA = "0x180F1EFF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600181B token=0x600181B RVA=0xF1EFF0"); }
    }

    [Token(Token = "0x6001819")]
    [Address(RVA = "0xF1EAB0", Offset = "0xF1D4B0", VA = "0x180F1EAB0")]
    protected BaseBrain(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001819 token=0x6001819 RVA=0xF1EAB0");
    }

    [Token(Token = "0x600181A")]
    [Address(RVA = "0xF1EDD0", Offset = "0xF1D7D0", VA = "0x180F1EDD0")]
    protected void InitAddWaitLayer(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600181A token=0x600181A RVA=0xF1EDD0");
    }

    [Token(Token = "0x600181C")]
    [Address(RVA = "0xF1F030", Offset = "0xF1DA30", VA = "0x180F1F030")]
    public void ActivateDebug(DebugBotDesition logic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600181C token=0x600181C RVA=0xF1F030");
    }

    [Token(Token = "0x600181D")]
    [Address(RVA = "0xF1F1A0", Offset = "0xF1DBA0", VA = "0x180F1F1A0")]
    public void DeactivateDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600181D token=0x600181D RVA=0xF1F1A0");
    }

    [Token(Token = "0x600181E")]
    [Address(RVA = "0xF1F2D0", Offset = "0xF1DCD0", VA = "0x180F1F2D0")]
    public CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> getCoverPointMain2,
        bool checkCurrent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600181E token=0x600181E RVA=0xF1F2D0");
    }

    [Token(Token = "0x600181F")]
    [Address(RVA = "0xF1F400", Offset = "0xF1DE00", VA = "0x180F1F400")]
    public void ActivateLayers(List<int> layers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600181F token=0x600181F RVA=0xF1F400");
    }

    [Token(Token = "0x6001820")]
    [Address(RVA = "0xF1F5F0", Offset = "0xF1DFF0", VA = "0x180F1F5F0")]
    public void CalcActionNextFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001820 token=0x6001820 RVA=0xF1F5F0");
    }

    [Token(Token = "0x6001821")]
    [Address(RVA = "0xF1F680", Offset = "0xF1E080", VA = "0x180F1F680")]
    public string DebugHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001821 token=0x6001821 RVA=0xF1F680");
    }

    [Token(Token = "0x6001822")]
    public abstract string ShortName();

    [Token(Token = "0x6001823")]
    protected abstract BotEventsPriority EventsPriority();

    [Token(Token = "0x6001824")]
    [Address(RVA = "0xF1F6A0", Offset = "0xF1E0A0", VA = "0x180F1F6A0")]
    private void AddEventsLayers(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001824 token=0x6001824 RVA=0xF1F6A0");
    }
}
