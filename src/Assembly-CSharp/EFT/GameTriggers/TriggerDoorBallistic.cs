// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x200338B")]
public class TriggerDoorBallistic : TriggerBallistic
{
    [Token(Token = "0x200338C")]
    [Flags]
    private enum ETriggerCheck
    {
        [Token(Token = "0x401089A")]
        None = 1,

        [Token(Token = "0x401089B")]
        IsBreachAngle = 2,
    }

    [Token(Token = "0x4010896")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Door _door;

    [Token(Token = "0x4010897")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private ETriggerCheck _triggerChecks;

    [Token(Token = "0x4010898")]
    private const float SQR_DIST_FOR_IGNORE_RAYCAST = 4f;

    [Token(Token = "0x60138AB")]
    [Address(RVA = "0x1265FC0", Offset = "0x12649C0", VA = "0x181265FC0", Slot = "9")]
    protected override bool CanProceed(Vector3 hitPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138AB token=0x60138AB RVA=0x1265FC0");
    }

    [Token(Token = "0x60138AC")]
    [Address(RVA = "0x1266150", Offset = "0x1264B50", VA = "0x181266150", Slot = "10")]
    protected override void OnExplosion(Vector3 explosionPos, float maxDist, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138AC token=0x60138AC RVA=0x1266150");
    }

    [Token(Token = "0x60138AD")]
    [Address(RVA = "0x1265D80", Offset = "0x1264780", VA = "0x181265D80")]
    public TriggerDoorBallistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138AD token=0x60138AD RVA=0x1265D80");
    }
}
