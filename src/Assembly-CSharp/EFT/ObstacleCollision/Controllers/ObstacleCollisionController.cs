// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.ObstacleCollision.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ObstacleCollision.Controllers;

[Token(Token = "0x2002986")]
public class ObstacleCollisionController
{
    [Token(Token = "0x400E49E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _playerTransform;

    [Token(Token = "0x400E49F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Func<Vector2> _directionGetter;

    [Token(Token = "0x400E4A0")]
    [FieldOffset(Offset = "0x20")]
    private readonly Func<float> _handsToBodyAngle;

    [Token(Token = "0x400E4A1")]
    [FieldOffset(Offset = "0x28")]
    private readonly Func<float> _actualLinearVelicityGetter;

    [Token(Token = "0x400E4A2")]
    [FieldOffset(Offset = "0x30")]
    private readonly IObstacleCollisionModel _model;

    [Token(Token = "0x400E4A3")]
    [FieldOffset(Offset = "0x38")]
    private readonly KinematicController _kinematicController;

    [Token(Token = "0x400E4A4")]
    [FieldOffset(Offset = "0x40")]
    private readonly CollisionCalculatorController _collisionCalculatorController;

    [Token(Token = "0x17002717")]
    public KinematicController KinematicController
    {
        [Token(Token = "0x6010251")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06010251 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._kinematicController;
        }
    }

    [Token(Token = "0x6010250")]
    [Address(RVA = "0xEDE290", Offset = "0xEDCC90", VA = "0x180EDE290")]
    public ObstacleCollisionController(
        Transform playerTransform,
        Func<Vector2> directionGetter,
        Func<float> handsToBodyAngle,
        Func<float> actualLinearVelicityGetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010250 token=0x6010250 RVA=0xEDE290");
    }

    [Token(Token = "0x6010252")]
    [Address(RVA = "0xEDE6B0", Offset = "0xEDD0B0", VA = "0x180EDE6B0")]
    public void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010252 token=0x6010252 RVA=0xEDE6B0");
    }

    [Token(Token = "0x6010253")]
    [Address(RVA = "0xEDE760", Offset = "0xEDD160", VA = "0x180EDE760")]
    public void RecalculateCollision(float velocityThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010253 token=0x6010253 RVA=0xEDE760");
    }

    [Token(Token = "0x6010254")]
    [Address(RVA = "0xEDE7D0", Offset = "0xEDD1D0", VA = "0x180EDE7D0")]
    public bool CanMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010254 token=0x6010254 RVA=0xEDE7D0");
    }

    [Token(Token = "0x6010255")]
    [Address(RVA = "0xEDE830", Offset = "0xEDD230", VA = "0x180EDE830")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010255 token=0x6010255 RVA=0xEDE830");
    }
}
