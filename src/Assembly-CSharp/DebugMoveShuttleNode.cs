// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001ED")]
public class DebugMoveShuttleNode : MoveNode<CoreActionResultParams>
{
    [Token(Token = "0x4000965")]
    [FieldOffset(Offset = "0x28")]
    public bool NoSprint;

    [Token(Token = "0x4000966")]
    [FieldOffset(Offset = "0x2C")]
    private float _updatePointTimer;

    [Token(Token = "0x4000967")]
    [FieldOffset(Offset = "0x30")]
    private float _distance;

    [Token(Token = "0x4000968")]
    [FieldOffset(Offset = "0x34")]
    private bool _moving;

    [Token(Token = "0x4000969")]
    [FieldOffset(Offset = "0x35")]
    private bool _sitWhenStop;

    [Token(Token = "0x400096A")]
    [FieldOffset(Offset = "0x36")]
    private readonly bool _haveLookAt;

    [Token(Token = "0x400096B")]
    [FieldOffset(Offset = "0x37")]
    private readonly bool _haveDataToExecute;

    [Token(Token = "0x400096C")]
    [FieldOffset(Offset = "0x38")]
    private readonly Transform Target1;

    [Token(Token = "0x400096D")]
    [FieldOffset(Offset = "0x40")]
    private readonly Transform Target2;

    [Token(Token = "0x400096E")]
    [FieldOffset(Offset = "0x48")]
    private Transform CurTarget;

    [Token(Token = "0x400096F")]
    [FieldOffset(Offset = "0x50")]
    private readonly GameObject _lookAt;

    [Token(Token = "0x4000970")]
    [FieldOffset(Offset = "0x58")]
    private bool _doShoot;

    [Token(Token = "0x4000971")]
    [FieldOffset(Offset = "0x60")]
    private readonly Aiming _aiming;

    [Token(Token = "0x4000972")]
    [FieldOffset(Offset = "0x68")]
    private float _periodRefresh;

    [Token(Token = "0x4000973")]
    [FieldOffset(Offset = "0x6C")]
    private Vector3 _rndDir;

    [Token(Token = "0x6000AF5")]
    [Address(RVA = "0x1E70990", Offset = "0x1E6F390", VA = "0x181E70990")]
    public DebugMoveShuttleNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AF5 token=0x6000AF5 RVA=0x1E70990");
    }

    [Token(Token = "0x6000AF6")]
    [Address(RVA = "0x1E70F00", Offset = "0x1E6F900", VA = "0x181E70F00", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AF6 token=0x6000AF6 RVA=0x1E70F00");
    }

    [Token(Token = "0x6000AF7")]
    [Address(RVA = "0x1E71500", Offset = "0x1E6FF00", VA = "0x181E71500")]
    private void RefreshGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AF7 token=0x6000AF7 RVA=0x1E71500");
    }

    [Token(Token = "0x6000AF8")]
    [Address(RVA = "0x1E71750", Offset = "0x1E70150", VA = "0x181E71750")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AF8 token=0x6000AF8 RVA=0x1E71750");
    }
}
