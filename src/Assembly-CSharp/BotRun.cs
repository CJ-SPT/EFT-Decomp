// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x200035D")]
public class BotRun : BotData
{
    [Token(Token = "0x40011AD")]
    [FieldOffset(Offset = "0x0")]
    private static NavMeshPath _cachePath;

    [Token(Token = "0x40011AE")]
    [FieldOffset(Offset = "0x18")]
    private float _goodCoverRechceckTime;

    [Token(Token = "0x40011AF")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextPosibleRunTime;

    [Token(Token = "0x40011B0")]
    [FieldOffset(Offset = "0x20")]
    private float _tryRunUntil;

    [Token(Token = "0x40011B1")]
    [FieldOffset(Offset = "0x24")]
    private bool _tryRunUntilVal;

    [Token(Token = "0x40011B2")]
    [FieldOffset(Offset = "0x25")]
    private bool _going;

    [Token(Token = "0x40011B3")]
    [FieldOffset(Offset = "0x28")]
    private float _nextTimeHeckRun;

    [Token(Token = "0x40011B4")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextRecalcMove;

    [Token(Token = "0x40011B5")]
    [FieldOffset(Offset = "0x30")]
    private readonly bool _canRunByManyShoots;

    [Token(Token = "0x40011B6")]
    [FieldOffset(Offset = "0x31")]
    private bool _pendingZigZag;

    [Token(Token = "0x40011B7")]
    [FieldOffset(Offset = "0x38")]
    private readonly Action<CustomNavigationPoint> _onCoverFound;

    [Token(Token = "0x60015F7")]
    [Address(RVA = "0xC10660", Offset = "0xC0F060", VA = "0x180C10660")]
    public static bool CalcPathToMoveZigZagAndGo(Vector3 targetPoint1, BotOwner bot, EZigZAgType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F7 token=0x60015F7 RVA=0xC10660");
    }

    [Token(Token = "0x60015F8")]
    [Address(RVA = "0xC10B40", Offset = "0xC0F540", VA = "0x180C10B40")]
    private static void ModifZigZagANdGo(Vector3[] corners, BotOwner bot, EZigZAgType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F8 token=0x60015F8 RVA=0xC10B40");
    }

    [Token(Token = "0x60015F9")]
    [Address(RVA = "0xC10D60", Offset = "0xC0F760", VA = "0x180C10D60")]
    public BotRun(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015F9 token=0x60015F9 RVA=0xC10D60");
    }

    [Token(Token = "0x60015FA")]
    [Address(RVA = "0xC10ED0", Offset = "0xC0F8D0", VA = "0x180C10ED0")]
    private void OnCoverFound(CustomNavigationPoint navigationPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FA token=0x60015FA RVA=0xC10ED0");
    }

    [Token(Token = "0x60015FB")]
    [Address(RVA = "0xC10F30", Offset = "0xC0F930", VA = "0x180C10F30")]
    public void Run(
        CoverShootType shootType,
        ShootToPoint shootPos,
        float deltaCalcTime,
        bool notOpeningDoor,
        bool checkRecalc,
        bool zigZag
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FB token=0x60015FB RVA=0xC10F30");
    }

    [Token(Token = "0x60015FC")]
    [Address(RVA = "0xC10F80", Offset = "0xC0F980", VA = "0x180C10F80")]
    public bool RunAwayGrenade(float reachDist = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FC token=0x60015FC RVA=0xC10F80");
    }

    [Token(Token = "0x60015FD")]
    [Address(RVA = "0xC10F90", Offset = "0xC0F990", VA = "0x180C10F90")]
    public bool Run(Vector3 point, bool notOpeningDoor, float reachDist = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FD token=0x60015FD RVA=0xC10F90");
    }

    [Token(Token = "0x60015FE")]
    [Address(RVA = "0xC11140", Offset = "0xC0FB40", VA = "0x180C11140")]
    public void EndMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FE token=0x60015FE RVA=0xC11140");
    }

    [Token(Token = "0x60015FF")]
    [Address(RVA = "0xC11150", Offset = "0xC0FB50", VA = "0x180C11150")]
    public void CheckRunByShoots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015FF token=0x60015FF RVA=0xC11150");
    }

    [Token(Token = "0x6001600")]
    [Address(RVA = "0xC116E0", Offset = "0xC100E0", VA = "0x180C116E0")]
    public void RunFor(float sec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001600 token=0x6001600 RVA=0xC116E0");
    }

    [Token(Token = "0x6001601")]
    [Address(RVA = "0xC11750", Offset = "0xC10150", VA = "0x180C11750")]
    public void StopRunAnyway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001601 token=0x6001601 RVA=0xC11750");
    }

    [Token(Token = "0x6001602")]
    [Address(RVA = "0xC11760", Offset = "0xC10160", VA = "0x180C11760")]
    public bool ShallRunAnyway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001602 token=0x6001602 RVA=0xC11760");
    }

    [Token(Token = "0x6001603")]
    [Address(RVA = "0xC11870", Offset = "0xC10270", VA = "0x180C11870")]
    protected bool IsCoverGoodForRun(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001603 token=0x6001603 RVA=0xC11870");
    }

    [Token(Token = "0x6001604")]
    [Address(RVA = "0xC118D0", Offset = "0xC102D0", VA = "0x180C118D0")]
    private void CalcToCover(CoverShootType shootType, float deltaCalcTime, bool cantChangeCover, bool zigZag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001604 token=0x6001604 RVA=0xC118D0");
    }

    [Token(Token = "0x6001605")]
    [Address(RVA = "0xC12010", Offset = "0xC10A10", VA = "0x180C12010")]
    private void GoToPoint(CustomNavigationPoint target, bool withZIgZag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001605 token=0x6001605 RVA=0xC12010");
    }

    [Token(Token = "0x6001606")]
    [Address(RVA = "0xC12100", Offset = "0xC10B00", VA = "0x180C12100")]
    private bool RefreshGoToPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001606 token=0x6001606 RVA=0xC12100");
    }

    [Token(Token = "0x6001607")]
    [Address(RVA = "0xC12220", Offset = "0xC10C20", VA = "0x180C12220")]
    private bool ProceedDirection(bool notOpeningDoor, float reachDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001607 token=0x6001607 RVA=0xC12220");
    }

    [Token(Token = "0x6001608")]
    [Address(RVA = "0xC12620", Offset = "0xC11020", VA = "0x180C12620")]
    static BotRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001608 token=0x6001608 RVA=0xC12620");
    }
}
