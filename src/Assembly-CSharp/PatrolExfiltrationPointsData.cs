// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000568")]
public class PatrolExfiltrationPointsData : BotData
{
    [Token(Token = "0x4001DB0")]
    private const float MAX_FAR_SDIST = 90000f;

    [Token(Token = "0x4001DB1")]
    [FieldOffset(Offset = "0x18")]
    private float _nextCheck;

    [Token(Token = "0x4001DB2")]
    [FieldOffset(Offset = "0x1C")]
    private float _dropPointTime;

    [Token(Token = "0x4001DB3")]
    [FieldOffset(Offset = "0x20")]
    private float _lastTimeToPoint;

    [Token(Token = "0x4001DB4")]
    [FieldOffset(Offset = "0x24")]
    private float _timeDropVisited;

    [Token(Token = "0x4001DB5")]
    [FieldOffset(Offset = "0x28")]
    private float _stayAtPointPeriod;

    [Token(Token = "0x4001DB6")]
    [FieldOffset(Offset = "0x30")]
    private AIExfiltrationPoint _cachedExfiltrationPoint;

    [Token(Token = "0x4001DB7")]
    [FieldOffset(Offset = "0x38")]
    private bool _atPointNow;

    [Token(Token = "0x1700065E")]
    public AIExfiltrationPoint CachedExfiltrationPoint
    {
        [Token(Token = "0x600285D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600285D nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cachedExfiltrationPoint;
        }
    }

    [Token(Token = "0x600285E")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public PatrolExfiltrationPointsData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600285E token=0x600285E RVA=0x700780");
    }

    [Token(Token = "0x600285F")]
    [Address(RVA = "0x1B06FD0", Offset = "0x1B059D0", VA = "0x181B06FD0")]
    public bool HaveActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600285F token=0x600285F RVA=0x1B06FD0");
    }

    [Token(Token = "0x6002860")]
    [Address(RVA = "0x1B07000", Offset = "0x1B05A00", VA = "0x181B07000")]
    public void UpdateFindNextExfiltrationPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002860 token=0x6002860 RVA=0x1B07000");
    }

    [Token(Token = "0x6002861")]
    [Address(RVA = "0x1B077E0", Offset = "0x1B061E0", VA = "0x181B077E0")]
    public void ComeToExfiltrationPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002861 token=0x6002861 RVA=0x1B077E0");
    }
}
