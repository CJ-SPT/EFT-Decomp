// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000539")]
public class BlackDivisionSeasonPatrollingData : PatrollingData
{
    [Token(Token = "0x4001CCA")]
    [FieldOffset(Offset = "0xC8")]
    public int BlackDivPatrollingPointIndex;

    [Token(Token = "0x4001CCB")]
    [FieldOffset(Offset = "0xCC")]
    public float DistanceToNextPoint;

    [Token(Token = "0x4001CCC")]
    [FieldOffset(Offset = "0xD0")]
    public float WayForAllPreviousParts;

    [Token(Token = "0x4001CCD")]
    [FieldOffset(Offset = "0xD4")]
    public float WayFromLastPointToCurrentPosition;

    [Token(Token = "0x4001CCE")]
    [FieldOffset(Offset = "0xD8")]
    private PatrolPointContainer _curPatrolPoint;

    [Token(Token = "0x1700063F")]
    public override PatrolPointContainer CurPatrolPoint
    {
        [Token(Token = "0x600271E")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600271E nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._curPatrolPoint;
        }
    }

    [Token(Token = "0x600271F")]
    [Address(RVA = "0x1AE66A0", Offset = "0x1AE50A0", VA = "0x181AE66A0")]
    public BlackDivisionSeasonPatrollingData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600271F token=0x600271F RVA=0x1AE66A0");
    }

    [Token(Token = "0x6002720")]
    [Address(RVA = "0x1AE66B0", Offset = "0x1AE50B0", VA = "0x181AE66B0")]
    public void SetPatrolPoint(BlackDivisionSeasonPatrolPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002720 token=0x6002720 RVA=0x1AE66B0");
    }
}
