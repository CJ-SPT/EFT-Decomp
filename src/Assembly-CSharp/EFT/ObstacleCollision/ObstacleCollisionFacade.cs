// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.ObstacleCollision.Controllers;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ObstacleCollision;

[Token(Token = "0x200297E")]
public class ObstacleCollisionFacade : IObstacleCollisionFacade
{
    [Token(Token = "0x400E486")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _playerTransform;

    [Token(Token = "0x400E487")]
    [FieldOffset(Offset = "0x18")]
    private readonly Func<float> _actualLinearVelicityGetter;

    [Token(Token = "0x400E488")]
    [FieldOffset(Offset = "0x20")]
    private readonly Func<Vector2> _directionGetter;

    [Token(Token = "0x400E489")]
    [FieldOffset(Offset = "0x28")]
    private readonly Func<float> _handsToBodyAngleGetter;

    [Token(Token = "0x400E48A")]
    [FieldOffset(Offset = "0x30")]
    private readonly ObstacleCollisionController _controller;

    [Token(Token = "0x601022A")]
    [Address(RVA = "0xEDCFB0", Offset = "0xEDB9B0", VA = "0x180EDCFB0")]
    public ObstacleCollisionFacade(
        Transform playerTransform,
        Func<float> actualLinearVelicityGetter,
        Func<Vector2> directionGetter,
        Func<float> handsToBodyAngleGetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601022A token=0x601022A RVA=0xEDCFB0");
    }

    [Token(Token = "0x601022B")]
    [Address(RVA = "0xEDD200", Offset = "0xEDBC00", VA = "0x180EDD200", Slot = "4")]
    public bool CanMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601022B token=0x601022B RVA=0xEDD200");
    }

    [Token(Token = "0x601022C")]
    [Address(RVA = "0xEDD260", Offset = "0xEDBC60", VA = "0x180EDD260", Slot = "5")]
    public void RecalculateCollision(float velocityThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601022C token=0x601022C RVA=0xEDD260");
    }

    [Token(Token = "0x601022D")]
    [Address(RVA = "0xEDD2D0", Offset = "0xEDBCD0", VA = "0x180EDD2D0", Slot = "6")]
    public void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601022D token=0x601022D RVA=0xEDD2D0");
    }

    [Token(Token = "0x601022E")]
    [Address(RVA = "0xEDD3B0", Offset = "0xEDBDB0", VA = "0x180EDD3B0", Slot = "7")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601022E token=0x601022E RVA=0xEDD3B0");
    }

    [Token(Token = "0x601022F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601022F token=0x601022F RVA=0x6C2000");
    }
}
