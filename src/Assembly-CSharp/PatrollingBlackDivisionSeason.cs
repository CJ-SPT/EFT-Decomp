// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001BB")]
public class PatrollingBlackDivisionSeason : MoveNode<CoreActionResultParams>
{
    [Token(Token = "0x40008C9")]
    private const float PANIC_SPRINT_DURATION = 10f;

    [Token(Token = "0x40008CA")]
    private const int LAST_PATROL_POINTS_COUNT = 12;

    [Token(Token = "0x40008CB")]
    [FieldOffset(Offset = "0x28")]
    public bool CanLookAround;

    [Token(Token = "0x40008CC")]
    [FieldOffset(Offset = "0x30")]
    private readonly StayNode Stay;

    [Token(Token = "0x40008CD")]
    [FieldOffset(Offset = "0x38")]
    private readonly GoToResrevPlace Move;

    [Token(Token = "0x40008CE")]
    [FieldOffset(Offset = "0x40")]
    private readonly AimingToReservWay ShootToTarget;

    [Token(Token = "0x40008CF")]
    [FieldOffset(Offset = "0x48")]
    private readonly PatrolTakeItemsNode Looting;

    [Token(Token = "0x40008D0")]
    [FieldOffset(Offset = "0x50")]
    private readonly PatrolDropItemsNode Drop;

    [Token(Token = "0x40008D1")]
    [FieldOffset(Offset = "0x58")]
    private List<PatrolWay> PatrolWays;

    [Token(Token = "0x40008D2")]
    [FieldOffset(Offset = "0x60")]
    private BlackDivisionSeasonPatrolPoint _currentPatrolPoint;

    [Token(Token = "0x40008D3")]
    [FieldOffset(Offset = "0x68")]
    private BlackDivisionSeasonPatrolPoint _prevPatrolPoint;

    [Token(Token = "0x40008D4")]
    [FieldOffset(Offset = "0x70")]
    private List<BlackDivisionSeasonPatrolPoint> _lastPatrolPoints;

    [Token(Token = "0x40008D5")]
    [FieldOffset(Offset = "0x78")]
    private float _updatePathTime;

    [Token(Token = "0x40008D6")]
    [FieldOffset(Offset = "0x80")]
    private BlackDivisionSeasonPatrollingData _ownerPatrollingData;

    [Token(Token = "0x40008D7")]
    [FieldOffset(Offset = "0x88")]
    private float _lastNonPanicTime;

    [Token(Token = "0x40008D8")]
    [FieldOffset(Offset = "0x8C")]
    private int idx;

    [Token(Token = "0x6000A40")]
    [Address(RVA = "0x1CEEBE0", Offset = "0x1CED5E0", VA = "0x181CEEBE0")]
    public PatrollingBlackDivisionSeason(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A40 token=0x6000A40 RVA=0x1CEEBE0");
    }

    [Token(Token = "0x6000A41")]
    [Address(RVA = "0x1CEF460", Offset = "0x1CEDE60", VA = "0x181CEF460")]
    private void SetCurrentPatrolPoint(BlackDivisionSeasonPatrolPoint patrolPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A41 token=0x6000A41 RVA=0x1CEF460");
    }

    [Token(Token = "0x6000A42")]
    [Address(RVA = "0x1CEF6D0", Offset = "0x1CEE0D0", VA = "0x181CEF6D0")]
    private BlackDivisionSeasonPatrolPoint GetNearestBlackDivisionPatrolPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A42 token=0x6000A42 RVA=0x1CEF6D0");
    }

    [Token(Token = "0x6000A43")]
    [Address(RVA = "0x1CEF9E0", Offset = "0x1CEE3E0", VA = "0x181CEF9E0")]
    private bool IsCome(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A43 token=0x6000A43 RVA=0x1CEF9E0");
    }

    [Token(Token = "0x6000A44")]
    [Address(RVA = "0x1CEFAF0", Offset = "0x1CEE4F0", VA = "0x181CEFAF0", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A44 token=0x6000A44 RVA=0x1CEFAF0");
    }

    [Token(Token = "0x6000A45")]
    [Address(RVA = "0x1CF0860", Offset = "0x1CEF260", VA = "0x181CF0860")]
    private void CheckSprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A45 token=0x6000A45 RVA=0x1CF0860");
    }

    [Token(Token = "0x6000A46")]
    [Address(RVA = "0x1CF0B90", Offset = "0x1CEF590", VA = "0x181CF0B90")]
    public BlackDivisionSeasonPatrollingData GetFirstBotPatrollingInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A46 token=0x6000A46 RVA=0x1CF0B90");
    }

    [Token(Token = "0x6000A47")]
    [Address(RVA = "0x1CF0E10", Offset = "0x1CEF810", VA = "0x181CF0E10")]
    private void GoToNextPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A47 token=0x6000A47 RVA=0x1CF0E10");
    }

    [Token(Token = "0x6000A48")]
    [Address(RVA = "0x1CF0F50", Offset = "0x1CEF950", VA = "0x181CF0F50")]
    private Vector3 GetPrevPointPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A48 token=0x6000A48 RVA=0x1CF0F50");
    }

    [Token(Token = "0x6000A49")]
    [Address(RVA = "0x1CF1090", Offset = "0x1CEFA90", VA = "0x181CF1090")]
    private Vector3 GetNextPointPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A49 token=0x6000A49 RVA=0x1CF1090");
    }
}
