// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001FB")]
public class DebugStationaryNode : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x40009A8")]
    [FieldOffset(Offset = "0x18")]
    private float _nextCanTake;

    [Token(Token = "0x40009A9")]
    [FieldOffset(Offset = "0x1C")]
    private bool _sprint;

    [Token(Token = "0x40009AA")]
    [FieldOffset(Offset = "0x20")]
    private Vector3? StartPoint;

    [Token(Token = "0x40009AB")]
    [FieldOffset(Offset = "0x30")]
    private bool _isTriggerPress;

    [Token(Token = "0x40009AC")]
    [FieldOffset(Offset = "0x34")]
    private float _triggerPress;

    [Token(Token = "0x40009AD")]
    [FieldOffset(Offset = "0x38")]
    private float _endStayTime;

    [Token(Token = "0x40009AE")]
    [FieldOffset(Offset = "0x40")]
    private Aiming _aiming;

    [Token(Token = "0x40009AF")]
    [FieldOffset(Offset = "0x0")]
    public static bool CycleTakeDrop;

    [Token(Token = "0x40009B0")]
    [FieldOffset(Offset = "0x4")]
    public static float CycleSitTime;

    [Token(Token = "0x40009B1")]
    [FieldOffset(Offset = "0x8")]
    public static float CycleStandTime;

    [Token(Token = "0x40009B2")]
    [FieldOffset(Offset = "0xC")]
    public static float TeleportToStationaryDist;

    [Token(Token = "0x40009B3")]
    [FieldOffset(Offset = "0x48")]
    private bool _cycleWantSit;

    [Token(Token = "0x40009B4")]
    [FieldOffset(Offset = "0x4C")]
    private float _cyclePhaseEndTime;

    [Token(Token = "0x40009B5")]
    private const string LOG_PREFIX = "[DebugStationary]";

    [Token(Token = "0x40009B6")]
    private const float LOG_REPEAT_PERIOD = 2f;

    [Token(Token = "0x40009B7")]
    [FieldOffset(Offset = "0x50")]
    private bool _lastTaken;

    [Token(Token = "0x40009B8")]
    [FieldOffset(Offset = "0x51")]
    private bool _lastCycleMode;

    [Token(Token = "0x40009B9")]
    [FieldOffset(Offset = "0x58")]
    private StationaryWeaponLink _lastLink;

    [Token(Token = "0x40009BA")]
    [FieldOffset(Offset = "0x60")]
    private object _lastHandsController;

    [Token(Token = "0x40009BB")]
    [FieldOffset(Offset = "0x68")]
    private float _nextNotFoundLogTime;

    [Token(Token = "0x40009BC")]
    [FieldOffset(Offset = "0x6C")]
    private float _nextDropPendingLogTime;

    [Token(Token = "0x40009BD")]
    [FieldOffset(Offset = "0x70")]
    private float _nextTakeLogTime;

    [Token(Token = "0x40009BE")]
    [FieldOffset(Offset = "0x74")]
    private bool _cycleStoodUp;

    [Token(Token = "0x6000B1C")]
    [Address(RVA = "0x1E76F40", Offset = "0x1E75940", VA = "0x181E76F40")]
    public DebugStationaryNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B1C token=0x6000B1C RVA=0x1E76F40");
    }

    [Token(Token = "0x6000B1D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B1D token=0x6000B1D RVA=0x6C2000");
    }

    [Token(Token = "0x6000B1E")]
    [Address(RVA = "0x1E77070", Offset = "0x1E75A70", VA = "0x181E77070", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B1E token=0x6000B1E RVA=0x1E77070");
    }

    [Token(Token = "0x6000B1F")]
    [Address(RVA = "0x1E774D0", Offset = "0x1E75ED0", VA = "0x181E774D0")]
    private void UpdateCycle(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B1F token=0x6000B1F RVA=0x1E774D0");
    }

    [Token(Token = "0x6000B20")]
    [Address(RVA = "0x1E77B20", Offset = "0x1E76520", VA = "0x181E77B20")]
    private bool TryTeleportToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B20 token=0x6000B20 RVA=0x1E77B20");
    }

    [Token(Token = "0x6000B21")]
    [Address(RVA = "0x1E77F40", Offset = "0x1E76940", VA = "0x181E77F40")]
    private void RefreshFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B21 token=0x6000B21 RVA=0x1E77F40");
    }

    [Token(Token = "0x6000B22")]
    [Address(RVA = "0x1E783C0", Offset = "0x1E76DC0", VA = "0x181E783C0")]
    private void Log(string msg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B22 token=0x6000B22 RVA=0x1E783C0");
    }

    [Token(Token = "0x6000B23")]
    [Address(RVA = "0x1E786C0", Offset = "0x1E770C0", VA = "0x181E786C0")]
    protected void LogTake(string msg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B23 token=0x6000B23 RVA=0x1E786C0");
    }

    [Token(Token = "0x6000B24")]
    [Address(RVA = "0x1E78790", Offset = "0x1E77190", VA = "0x181E78790")]
    private void LogStateChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B24 token=0x6000B24 RVA=0x1E78790");
    }

    [Token(Token = "0x6000B25")]
    [Address(RVA = "0x1E78D30", Offset = "0x1E77730", VA = "0x181E78D30")]
    private void TryPressTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B25 token=0x6000B25 RVA=0x1E78D30");
    }

    [Token(Token = "0x6000B26")]
    [Address(RVA = "0x1E78E80", Offset = "0x1E77880", VA = "0x181E78E80")]
    private void GoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B26 token=0x6000B26 RVA=0x1E78E80");
    }

    [Token(Token = "0x6000B27")]
    [Address(RVA = "0x1E79550", Offset = "0x1E77F50", VA = "0x181E79550")]
    private void OutOfStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B27 token=0x6000B27 RVA=0x1E79550");
    }

    [Token(Token = "0x6000B28")]
    [Address(RVA = "0x1E79890", Offset = "0x1E78290", VA = "0x181E79890")]
    private void ShootFrom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B28 token=0x6000B28 RVA=0x1E79890");
    }

    [Token(Token = "0x6000B29")]
    [Address(RVA = "0x1E79C70", Offset = "0x1E78670", VA = "0x181E79C70", Slot = "8")]
    protected virtual void GoToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B29 token=0x6000B29 RVA=0x1E79C70");
    }

    [Token(Token = "0x6000B2A")]
    [Address(RVA = "0x1E7A2A0", Offset = "0x1E78CA0", VA = "0x181E7A2A0")]
    static DebugStationaryNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B2A token=0x6000B2A RVA=0x1E7A2A0");
    }
}
