// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006FE")]
public class ZoneShellingProcess
{
    [Token(Token = "0x40029E1")]
    [FieldOffset(Offset = "0x10")]
    public int roundsCountTarget;

    [Token(Token = "0x40029E2")]
    [FieldOffset(Offset = "0x14")]
    public int roundsCountCurrent;

    [Token(Token = "0x40029E3")]
    [FieldOffset(Offset = "0x18")]
    public int shotsCountTarget;

    [Token(Token = "0x40029E4")]
    [FieldOffset(Offset = "0x1C")]
    public int shotsCountCurrent;

    [Token(Token = "0x40029E5")]
    [FieldOffset(Offset = "0x20")]
    public float pauseBetweenShotsTime;

    [Token(Token = "0x40029E6")]
    [FieldOffset(Offset = "0x24")]
    public float pauseBetweenShotsTimeElapsed;

    [Token(Token = "0x40029E7")]
    [FieldOffset(Offset = "0x28")]
    public float pauseBetweenRoundsTime;

    [Token(Token = "0x40029E8")]
    [FieldOffset(Offset = "0x2C")]
    public float pauseBetweenRoundsTimeElapsed;

    [Token(Token = "0x40029E9")]
    [FieldOffset(Offset = "0x30")]
    public float remainingTime;

    [Token(Token = "0x40029EA")]
    [FieldOffset(Offset = "0x34")]
    public bool pauseBetweenShotOn;

    [Token(Token = "0x40029EB")]
    [FieldOffset(Offset = "0x35")]
    public bool pauseBetweenRoundOn;

    [Token(Token = "0x40029EC")]
    [FieldOffset(Offset = "0x36")]
    public bool shellingNotifySended;

    [Token(Token = "0x40029ED")]
    [FieldOffset(Offset = "0x38")]
    public int shellingBrigadeID;

    [Token(Token = "0x40029EE")]
    [FieldOffset(Offset = "0x40")]
    public List<Vector3> ShellingPoints;

    [Token(Token = "0x40029EF")]
    [FieldOffset(Offset = "0x48")]
    public List<Vector2> BoundsPoints;

    [Token(Token = "0x40029F0")]
    [FieldOffset(Offset = "0x50")]
    public Dictionary<int, PlayerAlertState> PlayersInAlertZone;

    [Token(Token = "0x60033EE")]
    [Address(RVA = "0x1C18EB0", Offset = "0x1C178B0", VA = "0x181C18EB0")]
    public void InitRoundsPause(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033EE token=0x60033EE RVA=0x1C18EB0");
    }

    [Token(Token = "0x60033EF")]
    [Address(RVA = "0x1C18ED0", Offset = "0x1C178D0", VA = "0x181C18ED0")]
    public void CalculateRoundsPause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033EF token=0x60033EF RVA=0x1C18ED0");
    }

    [Token(Token = "0x60033F0")]
    [Address(RVA = "0x1C18F70", Offset = "0x1C17970", VA = "0x181C18F70")]
    public void InitShotPause(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033F0 token=0x60033F0 RVA=0x1C18F70");
    }

    [Token(Token = "0x60033F1")]
    [Address(RVA = "0x1C18F90", Offset = "0x1C17990", VA = "0x181C18F90")]
    public void CalculateShotsPause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033F1 token=0x60033F1 RVA=0x1C18F90");
    }

    [Token(Token = "0x60033F2")]
    [Address(RVA = "0x1C19010", Offset = "0x1C17A10", VA = "0x181C19010")]
    public void RefreshProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033F2 token=0x60033F2 RVA=0x1C19010");
    }

    [Token(Token = "0x60033F3")]
    [Address(RVA = "0x1C19080", Offset = "0x1C17A80", VA = "0x181C19080")]
    public ZoneShellingProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060033F3 token=0x60033F3 RVA=0x1C19080");
    }
}
