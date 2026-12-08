// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20006A2")]
public class AIPlaceLogicAgroTagilla : AIPlaceInfoLogic
{
    [Token(Token = "0x400283A")]
    [FieldOffset(Offset = "0x20")]
    private AIPlaceInfo _aiPlaceInfo;

    [Token(Token = "0x400283B")]
    [FieldOffset(Offset = "0x28")]
    public HashSet<IPlayer> IdsOfVisitedPlayers;

    [Token(Token = "0x400283C")]
    [FieldOffset(Offset = "0x30")]
    private float _nextCheckTime;

    [Token(Token = "0x400283D")]
    [FieldOffset(Offset = "0x34")]
    public bool IsEnableTimeTest;

    [Token(Token = "0x400283E")]
    [FieldOffset(Offset = "0x35")]
    public bool _isEventStopped;

    [Token(Token = "0x400283F")]
    [FieldOffset(Offset = "0x38")]
    private AIPeriodAction _periodInfo;

    [Token(Token = "0x4002840")]
    private const string alarm_stop = "alarm_stop";

    [Token(Token = "0x4002841")]
    private const string alarm = "alarm";

    [Token(Token = "0x4002842")]
    [FieldOffset(Offset = "0x40")]
    private bool _isAlarmLaunched;

    [Token(Token = "0x60031CC")]
    [Address(RVA = "0x1BD9490", Offset = "0x1BD7E90", VA = "0x181BD9490", Slot = "4")]
    public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031CC token=0x60031CC RVA=0x1BD9490");
    }

    [Token(Token = "0x60031CD")]
    [Address(RVA = "0x1BD97B0", Offset = "0x1BD81B0", VA = "0x181BD97B0")]
    private void StopEvent(string obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031CD token=0x60031CD RVA=0x1BD97B0");
    }

    [Token(Token = "0x60031CE")]
    [Address(RVA = "0x1BD9A20", Offset = "0x1BD8420", VA = "0x181BD9A20")]
    private void SendInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031CE token=0x60031CE RVA=0x1BD9A20");
    }

    [Token(Token = "0x60031CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnPlayerExit(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031CF token=0x60031CF RVA=0x6C2000");
    }

    [Token(Token = "0x60031D0")]
    [Address(RVA = "0x1BD9E40", Offset = "0x1BD8840", VA = "0x181BD9E40")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031D0 token=0x60031D0 RVA=0x1BD9E40");
    }

    [Token(Token = "0x60031D1")]
    [Address(RVA = "0x1BD9E60", Offset = "0x1BD8860", VA = "0x181BD9E60")]
    private void OnPlayerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031D1 token=0x60031D1 RVA=0x1BD9E60");
    }

    [Token(Token = "0x60031D2")]
    [Address(RVA = "0x1BD9F20", Offset = "0x1BD8920", VA = "0x181BD9F20", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031D2 token=0x60031D2 RVA=0x1BD9F20");
    }

    [Token(Token = "0x60031D3")]
    [Address(RVA = "0x1BDA150", Offset = "0x1BD8B50", VA = "0x181BDA150")]
    public AIPlaceLogicAgroTagilla()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031D3 token=0x60031D3 RVA=0x1BDA150");
    }
}
