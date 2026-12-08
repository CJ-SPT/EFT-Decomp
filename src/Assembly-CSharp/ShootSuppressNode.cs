// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001CC")]
public class ShootSuppressNode : BaseNode<AimingResultParams>
{
    [Token(Token = "0x40008F2")]
    [FieldOffset(Offset = "0x18")]
    private float _nextGoTime;

    [Token(Token = "0x40008F3")]
    [FieldOffset(Offset = "0x1C")]
    private float WAIT_FOR_TILT;

    [Token(Token = "0x40008F4")]
    [FieldOffset(Offset = "0x20")]
    private bool _lastFreeCast;

    [Token(Token = "0x40008F5")]
    [FieldOffset(Offset = "0x24")]
    private float _nextLineCastCheck;

    [Token(Token = "0x40008F6")]
    [FieldOffset(Offset = "0x28")]
    private float startOffset;

    [Token(Token = "0x40008F7")]
    [FieldOffset(Offset = "0x30")]
    private readonly AimingToSuppressionPoint _aiming;

    [Token(Token = "0x40008F8")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _lastShootResult;

    [Token(Token = "0x1700029F")]
    private CustomNavigationPoint CovPoint
    {
        [Token(Token = "0x6000A7C")]
        [Address(RVA = "0x8BEA00", Offset = "0x8BD400", VA = "0x1808BEA00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A7C token=0x6000A7C RVA=0x8BEA00"); }
    }

    [Token(Token = "0x6000A7D")]
    [Address(RVA = "0x1E633E0", Offset = "0x1E61DE0", VA = "0x181E633E0")]
    public ShootSuppressNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A7D token=0x6000A7D RVA=0x1E633E0");
    }

    [Token(Token = "0x6000A7E")]
    [Address(RVA = "0x1E63510", Offset = "0x1E61F10", VA = "0x181E63510")]
    public Vector3? GetPoint(AimingResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A7E token=0x6000A7E RVA=0x1E63510");
    }

    [Token(Token = "0x6000A7F")]
    [Address(RVA = "0x1E63620", Offset = "0x1E62020", VA = "0x181E63620", Slot = "7")]
    public override void UpdateNodeByBrain(AimingResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A7F token=0x6000A7F RVA=0x1E63620");
    }

    [Token(Token = "0x6000A80")]
    [Address(RVA = "0x1E63CB0", Offset = "0x1E626B0", VA = "0x181E63CB0")]
    protected void LookOutOfCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A80 token=0x6000A80 RVA=0x1E63CB0");
    }

    [Token(Token = "0x6000A81")]
    [Address(RVA = "0x1E62C40", Offset = "0x1E61640", VA = "0x181E62C40")]
    protected bool ShouldChangePose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A81 token=0x6000A81 RVA=0x1E62C40");
    }

    [Token(Token = "0x6000A82")]
    [Address(RVA = "0x1E64470", Offset = "0x1E62E70", VA = "0x181E64470")]
    private bool IsLineFree(Vector3 toShoot, out Vector3 shootResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A82 token=0x6000A82 RVA=0x1E64470");
    }
}
