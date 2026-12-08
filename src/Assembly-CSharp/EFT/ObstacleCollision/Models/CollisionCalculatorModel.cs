// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ObstacleCollision.Models;

[Token(Token = "0x2002980")]
public class CollisionCalculatorModel : ICollisionCalculatorModel
{
    [Token(Token = "0x400E48B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Func<Vector2> _directionGetter;

    [Token(Token = "0x400E48C")]
    [FieldOffset(Offset = "0x18")]
    private readonly Func<Vector3> _velocityGetter;

    [Token(Token = "0x400E48D")]
    [FieldOffset(Offset = "0x20")]
    private readonly Func<float> _handsToBodyAngleGetter;

    [Token(Token = "0x400E48E")]
    [FieldOffset(Offset = "0x28")]
    private readonly Func<float> _actualLinearVelicityGetter;

    [Token(Token = "0x400E48F")]
    [FieldOffset(Offset = "0x30")]
    private bool _canMove;

    [Token(Token = "0x400E490")]
    [FieldOffset(Offset = "0x34")]
    private float _directThreshold;

    [Token(Token = "0x400E491")]
    [FieldOffset(Offset = "0x38")]
    private float _angleDirectionThreshold;

    [Token(Token = "0x400E492")]
    [FieldOffset(Offset = "0x3C")]
    private float _handsToBodyAngleThreshold;

    [Token(Token = "0x400E493")]
    [FieldOffset(Offset = "0x40")]
    private Vector2 _cachedDirection;

    [Token(Token = "0x400E494")]
    [FieldOffset(Offset = "0x48")]
    private float _velocityConditionTimer;

    [Token(Token = "0x400E495")]
    [FieldOffset(Offset = "0x4C")]
    private float _velocityConditionTimeThreshold;

    [Token(Token = "0x1700270F")]
    public bool CanMove
    {
        [Token(Token = "0x6010235")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06010235 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canMove;
        }
    }

    [Token(Token = "0x6010236")]
    [Address(RVA = "0xEDD410", Offset = "0xEDBE10", VA = "0x180EDD410")]
    public CollisionCalculatorModel(
        Func<Vector2> directionGetter,
        Func<Vector3> velocityGetter,
        Func<float> handsToBodyAngleGetter,
        Func<float> actualLinearVelicityGetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010236 token=0x6010236 RVA=0xEDD410");
    }

    [Token(Token = "0x6010237")]
    [Address(RVA = "0xEDD5A0", Offset = "0xEDBFA0", VA = "0x180EDD5A0", Slot = "5")]
    public void Recalculate(float velocityThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010237 token=0x6010237 RVA=0xEDD5A0");
    }

    [Token(Token = "0x6010238")]
    [Address(RVA = "0xEDD600", Offset = "0xEDC000", VA = "0x180EDD600", Slot = "6")]
    public void TryUnlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010238 token=0x6010238 RVA=0xEDD600");
    }

    [Token(Token = "0x6010239")]
    [Address(RVA = "0x7C5DA0", Offset = "0x7C47A0", VA = "0x1807C5DA0", Slot = "7")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010239 token=0x6010239 RVA=0x7C5DA0");
    }

    [Token(Token = "0x601023A")]
    [Address(RVA = "0xEDD6C0", Offset = "0xEDC0C0", VA = "0x180EDD6C0")]
    private bool CanLockMove(float velocityThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601023A token=0x601023A RVA=0xEDD6C0");
    }

    [Token(Token = "0x601023B")]
    [Address(RVA = "0xEDD910", Offset = "0xEDC310", VA = "0x180EDD910")]
    private bool CanUnlockMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601023B token=0x601023B RVA=0xEDD910");
    }

    [Token(Token = "0x601023C")]
    [Address(RVA = "0xEDD9B0", Offset = "0xEDC3B0", VA = "0x180EDD9B0")]
    private void ResetTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601023C token=0x601023C RVA=0xEDD9B0");
    }
}
