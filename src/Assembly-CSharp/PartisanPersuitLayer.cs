// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000436")]
public class PartisanPersuitLayer : BaseLogicLayer
{
    [Token(Token = "0x40015A9")]
    [FieldOffset(Offset = "0x90")]
    private Action _subscribed;

    [Token(Token = "0x40015AA")]
    [FieldOffset(Offset = "0x98")]
    private bool _enemyAtTriggerZone;

    [Token(Token = "0x40015AB")]
    [FieldOffset(Offset = "0x9C")]
    private int _idEnemyAtTrigger;

    [Token(Token = "0x40015AC")]
    [FieldOffset(Offset = "0xA0")]
    private float _lastTimeChoose;

    [Token(Token = "0x40015AD")]
    [FieldOffset(Offset = "0xA8")]
    private CustomNavigationPoint _lastChoose;

    [Token(Token = "0x6001E4E")]
    [Address(RVA = "0x157EBB0", Offset = "0x157D5B0", VA = "0x18157EBB0")]
    public PartisanPersuitLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E4E token=0x6001E4E RVA=0x157EBB0");
    }

    [Token(Token = "0x6001E4F")]
    [Address(RVA = "0x157EC70", Offset = "0x157D670", VA = "0x18157EC70", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E4F token=0x6001E4F RVA=0x157EC70");
    }

    [Token(Token = "0x6001E50")]
    [Address(RVA = "0x157ED50", Offset = "0x157D750", VA = "0x18157ED50")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E50 token=0x6001E50 RVA=0x157ED50");
    }

    [Token(Token = "0x6001E51")]
    [Address(RVA = "0x157EFE0", Offset = "0x157D9E0", VA = "0x18157EFE0", Slot = "65")]
    protected override AICoreActionEnd EndRunToCoverZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E51 token=0x6001E51 RVA=0x157EFE0");
    }

    [Token(Token = "0x6001E52")]
    [Address(RVA = "0x157F120", Offset = "0x157DB20", VA = "0x18157F120", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E52 token=0x6001E52 RVA=0x157F120");
    }

    [Token(Token = "0x6001E53")]
    [Address(RVA = "0x157F260", Offset = "0x157DC60", VA = "0x18157F260")]
    private void OnExitTriggerVisited()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E53 token=0x6001E53 RVA=0x157F260");
    }

    [Token(Token = "0x6001E54")]
    [Address(RVA = "0x157F2E0", Offset = "0x157DCE0", VA = "0x18157F2E0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E54 token=0x6001E54 RVA=0x157F2E0");
    }

    [Token(Token = "0x6001E55")]
    [Address(RVA = "0x157F590", Offset = "0x157DF90", VA = "0x18157F590", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E55 token=0x6001E55 RVA=0x157F590");
    }

    [Token(Token = "0x6001E56")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E56 token=0x6001E56 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E57")]
    [Address(RVA = "0x157F680", Offset = "0x157E080", VA = "0x18157F680")]
    private void RefreshNewPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E57 token=0x6001E57 RVA=0x157F680");
    }

    [Token(Token = "0x6001E58")]
    [Address(RVA = "0x157FDB0", Offset = "0x157E7B0", VA = "0x18157FDB0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E58 token=0x6001E58 RVA=0x157FDB0");
    }

    [Token(Token = "0x6001E59")]
    [Address(RVA = "0x157FE50", Offset = "0x157E850", VA = "0x18157FE50", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E59 token=0x6001E59 RVA=0x157FE50");
    }

    [Token(Token = "0x6001E5A")]
    [Address(RVA = "0x15801F0", Offset = "0x157EBF0", VA = "0x1815801F0")]
    private bool TryRefreshPoint(out AICoreActionEnd aiCoreActionEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E5A token=0x6001E5A RVA=0x15801F0");
    }

    [Token(Token = "0x6001E5B")]
    [Address(RVA = "0x1580670", Offset = "0x157F070", VA = "0x181580670")]
    private void TryUnsubscribeEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E5B token=0x6001E5B RVA=0x1580670");
    }

    [Token(Token = "0x6001E5C")]
    [Address(RVA = "0x15806C0", Offset = "0x157F0C0", VA = "0x1815806C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E5C token=0x6001E5C RVA=0x15806C0");
    }

    [Token(Token = "0x6001E5D")]
    [Address(RVA = "0x12485A0", Offset = "0x1246FA0", VA = "0x1812485A0")]
    [CompilerGenerated]
    private bool _003CRefreshNewPoint_003Eb__14_0(GroupPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E5D token=0x6001E5D RVA=0x12485A0");
    }
}
