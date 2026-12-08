// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BloodOnScreenStructure;

[Token(Token = "0x20000C9")]
public class BloodDropPlacer
{
    [Token(Token = "0x4000616")]
    [FieldOffset(Offset = "0x10")]
    private Vector2 _startScaleDimension;

    [Token(Token = "0x4000617")]
    [FieldOffset(Offset = "0x18")]
    private Vector2 _endScaleDimension;

    [Token(Token = "0x4000618")]
    [FieldOffset(Offset = "0x20")]
    private Vector2 _dropCountRange;

    [Token(Token = "0x4000619")]
    [FieldOffset(Offset = "0x28")]
    private Vector2 _maxRayLength;

    [Token(Token = "0x400061A")]
    [FieldOffset(Offset = "0x30")]
    private Vector2 _startXdistribution;

    [Token(Token = "0x400061B")]
    [FieldOffset(Offset = "0x38")]
    private Vector2 _startYdistribution;

    [Token(Token = "0x400061C")]
    [FieldOffset(Offset = "0x40")]
    private Vector2 _endXdistribution;

    [Token(Token = "0x400061D")]
    [FieldOffset(Offset = "0x48")]
    private Vector2 _endYdistribution;

    [Token(Token = "0x400061E")]
    [FieldOffset(Offset = "0x50")]
    private readonly float _cos45;

    [Token(Token = "0x400061F")]
    [FieldOffset(Offset = "0x54")]
    private readonly float _cathetus;

    [Token(Token = "0x4000620")]
    [FieldOffset(Offset = "0x58")]
    private float _offGlassScaleMultiplier;

    [Token(Token = "0x4000621")]
    [FieldOffset(Offset = "0x5C")]
    private float _currentScaleMultiplier;

    [Token(Token = "0x4000622")]
    private const float ARTERIAL_BLEEDING_FACTOR = 2f;

    [Token(Token = "0x600055C")]
    [Address(RVA = "0x1F51AF0", Offset = "0x1F504F0", VA = "0x181F51AF0")]
    public BloodDropPlacer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055C token=0x600055C RVA=0x1F51AF0");
    }

    [Token(Token = "0x600055D")]
    [Address(RVA = "0x1F51C00", Offset = "0x1F50600", VA = "0x181F51C00")]
    public void Setup(
        Vector2 startScaleDimension,
        Vector2 endScaleDimension,
        Vector2 dropCountRange,
        Vector2 maxRayLength,
        Vector2 startXdistribution,
        Vector2 startYdistribution,
        Vector2 endXdistribution,
        Vector2 endYdistribution,
        float offGlassScaleMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055D token=0x600055D RVA=0x1F51C00");
    }

    [Token(Token = "0x600055E")]
    [Address(RVA = "0x4AAA3C0", Offset = "0x4AA8DC0", VA = "0x184AAA3C0")]
    public Queue<BloodDrop> GetDropsPositions(Vector3 direction, Queue<BloodDrop> freeDrops)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055E token=0x600055E RVA=0x4AAA3C0");
    }

    [Token(Token = "0x600055F")]
    [Address(RVA = "0x4AAA7B0", Offset = "0x4AA91B0", VA = "0x184AAA7B0")]
    public Queue<BloodDrop> GetDropsPositionsBleeding(Vector3 direction, Queue<BloodDrop> freeDrops, bool isArterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055F token=0x600055F RVA=0x4AAA7B0");
    }

    [Token(Token = "0x6000560")]
    [Address(RVA = "0x1F52510", Offset = "0x1F50F10", VA = "0x181F52510")]
    private float GetRandomValue(Vector2 startDistribution, Vector2 endDistribution, float percent, bool signed = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000560 token=0x6000560 RVA=0x1F52510");
    }

    [Token(Token = "0x6000561")]
    [Address(RVA = "0x1F52600", Offset = "0x1F51000", VA = "0x181F52600")]
    private Vector2 GetViewportIntersectionPoint(Vector3 direction, out float hypotenuse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000561 token=0x6000561 RVA=0x1F52600");
    }

    [Token(Token = "0x6000562")]
    [Address(RVA = "0x1F52740", Offset = "0x1F51140", VA = "0x181F52740")]
    public void ChangeGlassState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000562 token=0x6000562 RVA=0x1F52740");
    }
}
