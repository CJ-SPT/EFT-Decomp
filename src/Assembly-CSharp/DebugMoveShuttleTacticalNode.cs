// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001EE")]
public class DebugMoveShuttleTacticalNode : GoToPointTacticalNode
{
    [Token(Token = "0x4000974")]
    [FieldOffset(Offset = "0xB0")]
    public bool NoSprint;

    [Token(Token = "0x4000975")]
    [FieldOffset(Offset = "0xB4")]
    private float _updatePointTimer;

    [Token(Token = "0x4000976")]
    [FieldOffset(Offset = "0xB8")]
    private float _distance;

    [Token(Token = "0x4000977")]
    [FieldOffset(Offset = "0xBC")]
    private bool _moving;

    [Token(Token = "0x4000978")]
    [FieldOffset(Offset = "0xBD")]
    private bool _sitWhenStop;

    [Token(Token = "0x4000979")]
    [FieldOffset(Offset = "0xBE")]
    private bool _haveLookAt;

    [Token(Token = "0x400097A")]
    [FieldOffset(Offset = "0xBF")]
    private bool _haveDataToExecute;

    [Token(Token = "0x400097B")]
    [FieldOffset(Offset = "0xC0")]
    private Transform Target1;

    [Token(Token = "0x400097C")]
    [FieldOffset(Offset = "0xC8")]
    private Transform Target2;

    [Token(Token = "0x400097D")]
    [FieldOffset(Offset = "0xD0")]
    private Transform CurTarget;

    [Token(Token = "0x400097E")]
    [FieldOffset(Offset = "0xD8")]
    private GameObject _lookAt;

    [Token(Token = "0x400097F")]
    [FieldOffset(Offset = "0xE0")]
    private float _periodRefresh;

    [Token(Token = "0x4000980")]
    [FieldOffset(Offset = "0xE4")]
    private float _periodRefresh2;

    [Token(Token = "0x6000AF9")]
    [Address(RVA = "0x1E71AA0", Offset = "0x1E704A0", VA = "0x181E71AA0")]
    public DebugMoveShuttleTacticalNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AF9 token=0x6000AF9 RVA=0x1E71AA0");
    }

    [Token(Token = "0x6000AFA")]
    [Address(RVA = "0x1E71AE0", Offset = "0x1E704E0", VA = "0x181E71AE0")]
    private void RefreshSuttleMoveTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AFA token=0x6000AFA RVA=0x1E71AE0");
    }

    [Token(Token = "0x6000AFB")]
    [Address(RVA = "0x1E72180", Offset = "0x1E70B80", VA = "0x181E72180", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AFB token=0x6000AFB RVA=0x1E72180");
    }

    [Token(Token = "0x6000AFC")]
    [Address(RVA = "0x1E726E0", Offset = "0x1E710E0", VA = "0x181E726E0")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AFC token=0x6000AFC RVA=0x1E726E0");
    }
}
