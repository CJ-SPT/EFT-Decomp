// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003EF")]
public class BirdEyePatrolLayer : BaseLogicLayer
{
    [Token(Token = "0x20003F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4001460")]
        [FieldOffset(Offset = "0x10")]
        public BirdEyePatrolLayer _003C_003E4__this;

        [Token(Token = "0x4001461")]
        [FieldOffset(Offset = "0x18")]
        public int maxFarDist;

        [Token(Token = "0x6001B7C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B7C token=0x6001B7C RVA=0x6C2000");
        }

        [Token(Token = "0x6001B7D")]
        [Address(RVA = "0x1248620", Offset = "0x1247020", VA = "0x181248620")]
        internal bool _003CChoosePointsToPatrol_003Eb__0(GroupPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B7D token=0x6001B7D RVA=0x1248620");
        }
    }

    [Token(Token = "0x4001452")]
    private const int MIN_COUNT_TO_RND = 2;

    [Token(Token = "0x4001453")]
    [FieldOffset(Offset = "0x90")]
    private List<GroupPoint> _listToRefresh;

    [Token(Token = "0x4001454")]
    [FieldOffset(Offset = "0x98")]
    private CustomNavigationPoint _lastChoose;

    [Token(Token = "0x4001455")]
    [FieldOffset(Offset = "0xA0")]
    private float _lastTimeChoose;

    [Token(Token = "0x4001456")]
    [FieldOffset(Offset = "0xA4")]
    private readonly float _maxSDist;

    [Token(Token = "0x4001457")]
    [FieldOffset(Offset = "0xA8")]
    private readonly float _minSDist;

    [Token(Token = "0x4001458")]
    [FieldOffset(Offset = "0xAC")]
    private float _startHoldTime;

    [Token(Token = "0x4001459")]
    [FieldOffset(Offset = "0xB0")]
    private float _nextCheckReload;

    [Token(Token = "0x400145A")]
    [FieldOffset(Offset = "0xB4")]
    private float _nextEndHoldCheck;

    [Token(Token = "0x400145B")]
    [FieldOffset(Offset = "0xB8")]
    private readonly bool _controlY;

    [Token(Token = "0x400145C")]
    [FieldOffset(Offset = "0xB9")]
    private readonly bool _controlDist;

    [Token(Token = "0x400145D")]
    [FieldOffset(Offset = "0xBC")]
    private readonly ECoverPointSpecial _specialsToEvade;

    [Token(Token = "0x400145E")]
    [FieldOffset(Offset = "0xC0")]
    private readonly bool _noChecks;

    [Token(Token = "0x400145F")]
    [FieldOffset(Offset = "0xC1")]
    private readonly bool _haveSpecials;

    [Token(Token = "0x1700055B")]
    private bool WannaMeds
    {
        [Token(Token = "0x6001B6B")]
        [Address(RVA = "0x12467F0", Offset = "0x12451F0", VA = "0x1812467F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B6B token=0x6001B6B RVA=0x12467F0"); }
    }

    [Token(Token = "0x6001B6C")]
    [Address(RVA = "0x1246890", Offset = "0x1245290", VA = "0x181246890")]
    public BirdEyePatrolLayer(
        BotOwner bot,
        int priority,
        ECoverPatrolControls controls,
        float minDist,
        float maxDist,
        ECoverPointSpecial specialsToEvade
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B6C token=0x6001B6C RVA=0x1246890");
    }

    [Token(Token = "0x6001B6D")]
    [Address(RVA = "0x1246A10", Offset = "0x1245410", VA = "0x181246A10", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B6D token=0x6001B6D RVA=0x1246A10");
    }

    [Token(Token = "0x6001B6E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001B6E nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001B6F")]
    [Address(RVA = "0x1246F30", Offset = "0x1245930", VA = "0x181246F30", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B6F token=0x6001B6F RVA=0x1246F30");
    }

    [Token(Token = "0x6001B70")]
    [Address(RVA = "0x1246F70", Offset = "0x1245970", VA = "0x181246F70", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B70 token=0x6001B70 RVA=0x1246F70");
    }

    [Token(Token = "0x6001B71")]
    [Address(RVA = "0x1247020", Offset = "0x1245A20", VA = "0x181247020", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B71 token=0x6001B71 RVA=0x1247020");
    }

    [Token(Token = "0x6001B72")]
    [Address(RVA = "0x1247050", Offset = "0x1245A50", VA = "0x181247050", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B72 token=0x6001B72 RVA=0x1247050");
    }

    [Token(Token = "0x6001B73")]
    [Address(RVA = "0x1247540", Offset = "0x1245F40", VA = "0x181247540")]
    private void ChoosePointsToPatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B73 token=0x6001B73 RVA=0x1247540");
    }

    [Token(Token = "0x6001B74")]
    [Address(RVA = "0x1247990", Offset = "0x1246390", VA = "0x181247990")]
    private void RefreshNewPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B74 token=0x6001B74 RVA=0x1247990");
    }

    [Token(Token = "0x6001B75")]
    [Address(RVA = "0x12480E0", Offset = "0x1246AE0", VA = "0x1812480E0")]
    private bool IsGoodSpecial(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B75 token=0x6001B75 RVA=0x12480E0");
    }

    [Token(Token = "0x6001B76")]
    [Address(RVA = "0x1248120", Offset = "0x1246B20", VA = "0x181248120")]
    private bool IsGoodForBoss(Vector3 point, float minDist, float maxDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B76 token=0x6001B76 RVA=0x1248120");
    }

    [Token(Token = "0x6001B77")]
    [Address(RVA = "0x1248390", Offset = "0x1246D90", VA = "0x181248390")]
    private int SortByYPos(GroupPoint pointA, GroupPoint pointB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B77 token=0x6001B77 RVA=0x1248390");
    }

    [Token(Token = "0x6001B78")]
    [Address(RVA = "0x1248440", Offset = "0x1246E40", VA = "0x181248440")]
    private bool LongTimeAtPoint(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B78 token=0x6001B78 RVA=0x1248440");
    }

    [Token(Token = "0x6001B79")]
    [Address(RVA = "0x12484B0", Offset = "0x1246EB0", VA = "0x1812484B0")]
    [CompilerGenerated]
    private bool _003CRefreshNewPoint_003Eb__24_1(GroupPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B79 token=0x6001B79 RVA=0x12484B0");
    }

    [Token(Token = "0x6001B7A")]
    [Address(RVA = "0x12485A0", Offset = "0x1246FA0", VA = "0x1812485A0")]
    [CompilerGenerated]
    private bool _003CRefreshNewPoint_003Eb__24_2(GroupPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B7A token=0x6001B7A RVA=0x12485A0");
    }

    [Token(Token = "0x6001B7B")]
    [Address(RVA = "0x12485A0", Offset = "0x1246FA0", VA = "0x1812485A0")]
    [CompilerGenerated]
    private bool _003CRefreshNewPoint_003Eb__24_0(GroupPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B7B token=0x6001B7B RVA=0x12485A0");
    }
}
