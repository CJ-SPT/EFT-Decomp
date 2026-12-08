// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001F7")]
public class DebugShootNode : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x400099B")]
    protected const float UPDATE_TIME = 1f;

    [Token(Token = "0x400099C")]
    [FieldOffset(Offset = "0x18")]
    protected Vector3 targetAimingPoint;

    [Token(Token = "0x400099D")]
    [FieldOffset(Offset = "0x24")]
    protected Vector3 placeForShoot;

    [Token(Token = "0x400099E")]
    [FieldOffset(Offset = "0x30")]
    private bool isObjectsFind;

    [Token(Token = "0x400099F")]
    [FieldOffset(Offset = "0x34")]
    private float _updatePointTimer;

    [Token(Token = "0x40009A0")]
    [FieldOffset(Offset = "0x38")]
    private readonly AimingDebugShoot _aimingDebug;

    [Token(Token = "0x6000B15")]
    [Address(RVA = "0x1E75DD0", Offset = "0x1E747D0", VA = "0x181E75DD0")]
    public DebugShootNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B15 token=0x6000B15 RVA=0x1E75DD0");
    }

    [Token(Token = "0x6000B16")]
    [Address(RVA = "0x1E75F00", Offset = "0x1E74900", VA = "0x181E75F00", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B16 token=0x6000B16 RVA=0x1E75F00");
    }

    [Token(Token = "0x6000B17")]
    [Address(RVA = "0x1E76580", Offset = "0x1E74F80", VA = "0x181E76580")]
    private void FindTrg()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B17 token=0x6000B17 RVA=0x1E76580");
    }

    [Token(Token = "0x6000B18")]
    [Address(RVA = "0x1E76BA0", Offset = "0x1E755A0", VA = "0x181E76BA0")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B18 token=0x6000B18 RVA=0x1E76BA0");
    }
}
