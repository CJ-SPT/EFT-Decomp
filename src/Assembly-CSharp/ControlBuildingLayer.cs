// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003B7")]
public class ControlBuildingLayer : BaseLogicLayer
{
    [Token(Token = "0x400137C")]
    public const float PERIOD_NO_VISION = 1f;

    [Token(Token = "0x400137D")]
    public const float WAIT_PERIOD_SEC = 900f;

    [Token(Token = "0x400137E")]
    private const bool ENTRANCE_CLOSE_TO_TARGET = true;

    [Token(Token = "0x400137F")]
    [FieldOffset(Offset = "0x90")]
    private float _nextCheckBetter;

    [Token(Token = "0x4001380")]
    [FieldOffset(Offset = "0x94")]
    private float _nextTryThrowGrenade;

    [Token(Token = "0x4001381")]
    [FieldOffset(Offset = "0x98")]
    protected float _nextClosestsError;

    [Token(Token = "0x4001382")]
    [FieldOffset(Offset = "0x9C")]
    private float _periodRecheck;

    [Token(Token = "0x17000555")]
    protected virtual Vector3? TargetPosition
    {
        [Token(Token = "0x600192C")]
        [Address(RVA = "0xF2A790", Offset = "0xF29190", VA = "0x180F2A790", Slot = "117")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600192C token=0x600192C RVA=0xF2A790"); }
    }

    [Token(Token = "0x17000556")]
    protected virtual int TargetEnvironmentId
    {
        [Token(Token = "0x600192D")]
        [Address(RVA = "0xF2A870", Offset = "0xF29270", VA = "0x180F2A870", Slot = "118")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600192D token=0x600192D RVA=0xF2A870"); }
    }

    [Token(Token = "0x600192E")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public ControlBuildingLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600192E token=0x600192E RVA=0xF206C0");
    }

    [Token(Token = "0x600192F")]
    [Address(RVA = "0xF2A930", Offset = "0xF29330", VA = "0x180F2A930", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600192F token=0x600192F RVA=0xF2A930");
    }

    [Token(Token = "0x6001930")]
    [Address(RVA = "0xF2AB90", Offset = "0xF29590", VA = "0x180F2AB90", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001930 token=0x6001930 RVA=0xF2AB90");
    }

    [Token(Token = "0x6001931")]
    [Address(RVA = "0xF2AEC0", Offset = "0xF298C0", VA = "0x180F2AEC0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001931 token=0x6001931 RVA=0xF2AEC0");
    }

    [Token(Token = "0x6001932")]
    [Address(RVA = "0xF2B100", Offset = "0xF29B00", VA = "0x180F2B100", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001932 token=0x6001932 RVA=0xF2B100");
    }

    [Token(Token = "0x6001933")]
    [Address(RVA = "0xF2B140", Offset = "0xF29B40", VA = "0x180F2B140", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001933 token=0x6001933 RVA=0xF2B140");
    }

    [Token(Token = "0x6001934")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001934 token=0x6001934 RVA=0xF21D40");
    }

    [Token(Token = "0x6001935")]
    [Address(RVA = "0xF2B260", Offset = "0xF29C60", VA = "0x180F2B260", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001935 token=0x6001935 RVA=0xF2B260");
    }

    [Token(Token = "0x6001936")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001936 token=0x6001936 RVA=0xF21D40");
    }

    [Token(Token = "0x6001937")]
    [Address(RVA = "0xF2B2C0", Offset = "0xF29CC0", VA = "0x180F2B2C0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001937 token=0x6001937 RVA=0xF2B2C0");
    }

    [Token(Token = "0x6001938")]
    [Address(RVA = "0xF2B6A0", Offset = "0xF2A0A0", VA = "0x180F2B6A0", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001938 token=0x6001938 RVA=0xF2B6A0");
    }

    [Token(Token = "0x6001939")]
    [Address(RVA = "0xF2B730", Offset = "0xF2A130", VA = "0x180F2B730", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001939 token=0x6001939 RVA=0xF2B730");
    }

    [Token(Token = "0x600193A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600193A token=0x600193A RVA=0xF21D40");
    }

    [Token(Token = "0x600193B")]
    [Address(RVA = "0xF2B7C0", Offset = "0xF2A1C0", VA = "0x180F2B7C0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600193B token=0x600193B RVA=0xF2B7C0");
    }

    [Token(Token = "0x600193C")]
    [Address(RVA = "0xF2B9E0", Offset = "0xF2A3E0", VA = "0x180F2B9E0", Slot = "28")]
    protected override AICoreActionEnd EndRunToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600193C token=0x600193C RVA=0xF2B9E0");
    }

    [Token(Token = "0x600193D")]
    [Address(RVA = "0xF2BA70", Offset = "0xF2A470", VA = "0x180F2BA70")]
    private void PeriodicCheckWantThrowGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600193D token=0x600193D RVA=0xF2BA70");
    }

    [Token(Token = "0x600193E")]
    [Address(RVA = "0xF2BED0", Offset = "0xF2A8D0", VA = "0x180F2BED0")]
    protected CoverSearchData GetSearchData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600193E token=0x600193E RVA=0xF2BED0");
    }

    [Token(Token = "0x600193F")]
    [Address(RVA = "0xF2C8D0", Offset = "0xF2B2D0", VA = "0x180F2C8D0")]
    protected bool IsGoodPoint(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600193F token=0x600193F RVA=0xF2C8D0");
    }

    [Token(Token = "0x6001940")]
    [Address(RVA = "0xF2C8F0", Offset = "0xF2B2F0", VA = "0x180F2C8F0")]
    private bool RefreshTryFindBetter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001940 token=0x6001940 RVA=0xF2C8F0");
    }

    [Token(Token = "0x6001941")]
    [Address(RVA = "0xF2CA70", Offset = "0xF2B470", VA = "0x180F2CA70")]
    private bool IsCurCoverGood()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001941 token=0x6001941 RVA=0xF2CA70");
    }
}
