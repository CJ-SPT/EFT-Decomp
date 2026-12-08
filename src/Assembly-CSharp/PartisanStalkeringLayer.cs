// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200043B")]
public class PartisanStalkeringLayer : BaseLogicLayer
{
    [Token(Token = "0x40015C1")]
    [FieldOffset(Offset = "0x90")]
    private bool _isMinesPlanted;

    [Token(Token = "0x40015C2")]
    [FieldOffset(Offset = "0x98")]
    private CustomNavigationPoint _lastChoose;

    [Token(Token = "0x40015C3")]
    [FieldOffset(Offset = "0xA0")]
    private float _provocationHold;

    [Token(Token = "0x40015C4")]
    [FieldOffset(Offset = "0xA4")]
    private float _lastShootToProvocation;

    [Token(Token = "0x40015C5")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastTimeChoose;

    [Token(Token = "0x40015C6")]
    [FieldOffset(Offset = "0xAC")]
    private float _nextProvocationPeriod;

    [Token(Token = "0x40015C7")]
    private const float NO_PROVOCATION_SDIST_CAUSE_FAR_FROM_MINES = 2500f;

    [Token(Token = "0x40015C8")]
    private const float PROVOCATION_DIST = 60f;

    [Token(Token = "0x40015C9")]
    private const float PerfectDist = 50f;

    [Token(Token = "0x40015CA")]
    private const float LARGE_DIST = 70f;

    [Token(Token = "0x40015CB")]
    private const float WAIT_IN_COVER_TO_DO_NEXT_MINES = 90f;

    [Token(Token = "0x6001E75")]
    [Address(RVA = "0x15833F0", Offset = "0x1581DF0", VA = "0x1815833F0")]
    public PartisanStalkeringLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E75 token=0x6001E75 RVA=0x15833F0");
    }

    [Token(Token = "0x6001E76")]
    [Address(RVA = "0x1583510", Offset = "0x1581F10", VA = "0x181583510", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E76 token=0x6001E76 RVA=0x1583510");
    }

    [Token(Token = "0x6001E77")]
    [Address(RVA = "0x1583BC0", Offset = "0x15825C0", VA = "0x181583BC0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E77 token=0x6001E77 RVA=0x1583BC0");
    }

    [Token(Token = "0x6001E78")]
    [Address(RVA = "0x1583D80", Offset = "0x1582780", VA = "0x181583D80")]
    private bool WanProvocationShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E78 token=0x6001E78 RVA=0x1583D80");
    }

    [Token(Token = "0x6001E79")]
    [Address(RVA = "0x1583F10", Offset = "0x1582910", VA = "0x181583F10", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E79 token=0x6001E79 RVA=0x1583F10");
    }

    [Token(Token = "0x6001E7A")]
    [Address(RVA = "0x1583FF0", Offset = "0x15829F0", VA = "0x181583FF0")]
    private void RefreshNewPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E7A token=0x6001E7A RVA=0x1583FF0");
    }

    [Token(Token = "0x6001E7B")]
    [Address(RVA = "0x1584940", Offset = "0x1583340", VA = "0x181584940")]
    private bool FarFromLastMine(Vector3 groupPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E7B token=0x6001E7B RVA=0x1584940");
    }

    [Token(Token = "0x6001E7C")]
    [Address(RVA = "0x1246F70", Offset = "0x1245970", VA = "0x181246F70", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E7C token=0x6001E7C RVA=0x1246F70");
    }

    [Token(Token = "0x6001E7D")]
    [Address(RVA = "0x1584AE0", Offset = "0x15834E0", VA = "0x181584AE0")]
    protected void SayProvocaionPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E7D token=0x6001E7D RVA=0x1584AE0");
    }

    [Token(Token = "0x6001E7E")]
    [Address(RVA = "0x1584C30", Offset = "0x1583630", VA = "0x181584C30", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E7E token=0x6001E7E RVA=0x1584C30");
    }

    [Token(Token = "0x6001E7F")]
    [Address(RVA = "0x1585210", Offset = "0x1583C10", VA = "0x181585210")]
    private bool TryRefreshPoint(out AICoreActionEnd aiCoreActionEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E7F token=0x6001E7F RVA=0x1585210");
    }

    [Token(Token = "0x6001E80")]
    [Address(RVA = "0x15856A0", Offset = "0x15840A0", VA = "0x1815856A0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E80 token=0x6001E80 RVA=0x15856A0");
    }

    [Token(Token = "0x6001E81")]
    [Address(RVA = "0x124BB70", Offset = "0x124A570", VA = "0x18124BB70")]
    private void OnMinesCacheCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E81 token=0x6001E81 RVA=0x124BB70");
    }

    [Token(Token = "0x6001E82")]
    [Address(RVA = "0x1585730", Offset = "0x1584130", VA = "0x181585730")]
    private void OnMinesStartCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E82 token=0x6001E82 RVA=0x1585730");
    }

    [Token(Token = "0x6001E83")]
    [Address(RVA = "0x1585740", Offset = "0x1584140", VA = "0x181585740")]
    private bool IsCloseTooLastChoose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E83 token=0x6001E83 RVA=0x1585740");
    }

    [Token(Token = "0x6001E84")]
    [Address(RVA = "0x1585820", Offset = "0x1584220", VA = "0x181585820", Slot = "36")]
    protected override AICoreActionEnd EndMoveStealthy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E84 token=0x6001E84 RVA=0x1585820");
    }

    [Token(Token = "0x6001E85")]
    [Address(RVA = "0x1247020", Offset = "0x1245A20", VA = "0x181247020", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E85 token=0x6001E85 RVA=0x1247020");
    }

    [Token(Token = "0x6001E86")]
    [Address(RVA = "0x1585A20", Offset = "0x1584420", VA = "0x181585A20", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E86 token=0x6001E86 RVA=0x1585A20");
    }

    [Token(Token = "0x6001E87")]
    [Address(RVA = "0x1585A60", Offset = "0x1584460", VA = "0x181585A60", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E87 token=0x6001E87 RVA=0x1585A60");
    }

    [Token(Token = "0x6001E88")]
    [Address(RVA = "0x1585B70", Offset = "0x1584570", VA = "0x181585B70")]
    [CompilerGenerated]
    private bool _003CRefreshNewPoint_003Eb__16_0(GroupPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E88 token=0x6001E88 RVA=0x1585B70");
    }
}
