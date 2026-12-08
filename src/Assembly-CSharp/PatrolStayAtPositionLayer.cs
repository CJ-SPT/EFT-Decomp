// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000440")]
public class PatrolStayAtPositionLayer : BaseLogicLayer
{
    [Token(Token = "0x40015E0")]
    public const float SDIST_TREE_CLOSE = 900f;

    [Token(Token = "0x40015E1")]
    [FieldOffset(Offset = "0x90")]
    protected Vector3 _corePosition;

    [Token(Token = "0x40015E2")]
    [FieldOffset(Offset = "0xA0")]
    protected CustomNavigationPoint _cachedPoint;

    [Token(Token = "0x40015E3")]
    [FieldOffset(Offset = "0xA8")]
    private readonly float GOOD_SDIST;

    [Token(Token = "0x40015E4")]
    [FieldOffset(Offset = "0xAC")]
    protected bool _shallRecheck;

    [Token(Token = "0x40015E5")]
    [FieldOffset(Offset = "0xAD")]
    private bool _usePeriodForceReched;

    [Token(Token = "0x40015E6")]
    [FieldOffset(Offset = "0xB0")]
    private float _nextCheckPoint;

    [Token(Token = "0x40015E7")]
    [FieldOffset(Offset = "0xB4")]
    private float _nextCheckForcePoint;

    [Token(Token = "0x40015E8")]
    [FieldOffset(Offset = "0xB8")]
    protected bool _tryFinGreenFirst;

    [Token(Token = "0x40015E9")]
    [FieldOffset(Offset = "0xC0")]
    private AIPeriodAction _tryReloadUnderballer;

    [Token(Token = "0x40015EA")]
    [FieldOffset(Offset = "0xC8")]
    private CoverLevel _minGreenPointCoverLevel;

    [Token(Token = "0x6001EBF")]
    [Address(RVA = "0x1715CB0", Offset = "0x17146B0", VA = "0x181715CB0")]
    public PatrolStayAtPositionLayer(
        BotOwner bot,
        int priority,
        bool tryFinGreenFirst,
        CoverLevel minGreenPointCoverLevel = CoverLevel.Lay,
        bool usePeriodForceReched = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EBF token=0x6001EBF RVA=0x1715CB0");
    }

    [Token(Token = "0x6001EC0")]
    [Address(RVA = "0x1715E50", Offset = "0x1714850", VA = "0x181715E50")]
    public void SetCorePosition(Vector3 corePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC0 token=0x6001EC0 RVA=0x1715E50");
    }

    [Token(Token = "0x6001EC1")]
    [Address(RVA = "0x1716210", Offset = "0x1714C10", VA = "0x181716210", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC1 token=0x6001EC1 RVA=0x1716210");
    }

    [Token(Token = "0x6001EC2")]
    [Address(RVA = "0x1716280", Offset = "0x1714C80", VA = "0x181716280")]
    private void TryReloadUnderballer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC2 token=0x6001EC2 RVA=0x1716280");
    }

    [Token(Token = "0x6001EC3")]
    [Address(RVA = "0x1716350", Offset = "0x1714D50", VA = "0x181716350", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC3 token=0x6001EC3 RVA=0x1716350");
    }

    [Token(Token = "0x6001EC4")]
    [Address(RVA = "0x17163E0", Offset = "0x1714DE0", VA = "0x1817163E0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC4 token=0x6001EC4 RVA=0x17163E0");
    }

    [Token(Token = "0x6001EC5")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001EC5 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001EC6")]
    [Address(RVA = "0x17166A0", Offset = "0x17150A0", VA = "0x1817166A0", Slot = "11")]
    public override void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC6 token=0x6001EC6 RVA=0x17166A0");
    }

    [Token(Token = "0x6001EC7")]
    [Address(RVA = "0x1716C30", Offset = "0x1715630", VA = "0x181716C30", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC7 token=0x6001EC7 RVA=0x1716C30");
    }

    [Token(Token = "0x6001EC8")]
    [Address(RVA = "0x1716C70", Offset = "0x1715670", VA = "0x181716C70", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC8 token=0x6001EC8 RVA=0x1716C70");
    }

    [Token(Token = "0x6001EC9")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "71")]
    protected override AICoreActionEnd EndAlternativePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EC9 token=0x6001EC9 RVA=0xF21D40");
    }

    [Token(Token = "0x6001ECA")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "44")]
    protected override AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ECA token=0x6001ECA RVA=0xF21D40");
    }

    [Token(Token = "0x6001ECB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "70")]
    protected override AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ECB token=0x6001ECB RVA=0xF21D40");
    }

    [Token(Token = "0x6001ECC")]
    [Address(RVA = "0x1716F40", Offset = "0x1715940", VA = "0x181716F40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ECC token=0x6001ECC RVA=0x1716F40");
    }

    [Token(Token = "0x6001ECD")]
    [Address(RVA = "0x1717150", Offset = "0x1715B50", VA = "0x181717150", Slot = "117")]
    protected virtual bool IsPointGood(CustomNavigationPoint cachedPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ECD token=0x6001ECD RVA=0x1717150");
    }

    [Token(Token = "0x6001ECE")]
    [Address(RVA = "0x17171D0", Offset = "0x1715BD0", VA = "0x1817171D0", Slot = "118")]
    protected virtual CustomNavigationPoint PointBetter(CustomNavigationPoint b, CustomNavigationPoint a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ECE token=0x6001ECE RVA=0x17171D0");
    }

    [Token(Token = "0x6001ECF")]
    [Address(RVA = "0x17172A0", Offset = "0x1715CA0", VA = "0x1817172A0", Slot = "119")]
    protected virtual CustomNavigationPoint GetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ECF token=0x6001ECF RVA=0x17172A0");
    }

    [Token(Token = "0x6001ED0")]
    [Address(RVA = "0x1717340", Offset = "0x1715D40", VA = "0x181717340")]
    private CustomNavigationPoint FindNextPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED0 token=0x6001ED0 RVA=0x1717340");
    }

    [Token(Token = "0x6001ED1")]
    [Address(RVA = "0x17177C0", Offset = "0x17161C0", VA = "0x1817177C0")]
    protected bool TryFindSimplePoint(out CustomNavigationPoint cachedPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED1 token=0x6001ED1 RVA=0x17177C0");
    }

    [Token(Token = "0x6001ED2")]
    [Address(RVA = "0x1717E00", Offset = "0x1716800", VA = "0x181717E00")]
    protected bool TryFindGreenPoint(CoverPointMaster.FriendCloseCoverData? friendClose, out CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED2 token=0x6001ED2 RVA=0x1717E00");
    }

    [Token(Token = "0x6001ED3")]
    [Address(RVA = "0x1717F70", Offset = "0x1716970", VA = "0x181717F70")]
    protected void RecheckPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ED3 token=0x6001ED3 RVA=0x1717F70");
    }
}
