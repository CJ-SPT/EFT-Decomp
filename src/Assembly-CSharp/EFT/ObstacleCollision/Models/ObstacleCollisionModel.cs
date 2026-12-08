// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ObstacleCollision.Models;

[Token(Token = "0x2002982")]
public class ObstacleCollisionModel : IObstacleCollisionModel
{
    [Token(Token = "0x400E496")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _playerTransform;

    [Token(Token = "0x400E497")]
    [FieldOffset(Offset = "0x18")]
    private readonly Func<Vector2> _directionGetter;

    [Token(Token = "0x400E498")]
    [FieldOffset(Offset = "0x20")]
    private readonly Func<float> _handsToBodyAngleGetter;

    [Token(Token = "0x400E499")]
    [FieldOffset(Offset = "0x28")]
    private readonly Func<float> _actualLinearVelicityGetter;

    [Token(Token = "0x400E49A")]
    [FieldOffset(Offset = "0x30")]
    private readonly IKinematicModel _kinematicModel;

    [Token(Token = "0x400E49B")]
    [FieldOffset(Offset = "0x38")]
    private readonly ICollisionCalculatorModel _collisionCalculatorModel;

    [Token(Token = "0x17002711")]
    public IKinematicModel KinematicModel
    {
        [Token(Token = "0x6010241")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        get
        {
            // Reimplemented token=0x06010241 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._kinematicModel;
        }
    }

    [Token(Token = "0x17002712")]
    public ICollisionCalculatorModel CollisionCalculatorModel
    {
        [Token(Token = "0x6010242")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "5")]
        get
        {
            // Reimplemented token=0x06010242 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collisionCalculatorModel;
        }
    }

    [Token(Token = "0x6010243")]
    [Address(RVA = "0xEDD9C0", Offset = "0xEDC3C0", VA = "0x180EDD9C0")]
    public ObstacleCollisionModel(
        Transform playerTransform,
        Func<Vector2> directionGetter,
        Func<float> handsToBodyAngleGetter,
        Func<float> actualLinearVelocity
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010243 token=0x6010243 RVA=0xEDD9C0");
    }

    [Token(Token = "0x6010244")]
    [Address(RVA = "0xEDDF90", Offset = "0xEDC990", VA = "0x180EDDF90")]
    [CompilerGenerated]
    private Vector3 _003C_002Ector_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010244 token=0x6010244 RVA=0xEDDF90");
    }
}
