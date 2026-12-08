// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D34")]
public class BloodDropPlacer
{
    [Token(Token = "0x4004DF3")]
    [FieldOffset(Offset = "0x10")]
    private Vector2 _startScaleDimension;

    [Token(Token = "0x4004DF4")]
    [FieldOffset(Offset = "0x18")]
    private Vector2 _endScaleDimension;

    [Token(Token = "0x4004DF5")]
    [FieldOffset(Offset = "0x20")]
    private Vector2 _dropCountRange;

    [Token(Token = "0x4004DF6")]
    [FieldOffset(Offset = "0x28")]
    private Vector2 _maxRayLength;

    [Token(Token = "0x4004DF7")]
    [FieldOffset(Offset = "0x30")]
    private Vector2 _startXdistribution;

    [Token(Token = "0x4004DF8")]
    [FieldOffset(Offset = "0x38")]
    private Vector2 _startYdistribution;

    [Token(Token = "0x4004DF9")]
    [FieldOffset(Offset = "0x40")]
    private Vector2 _endXdistribution;

    [Token(Token = "0x4004DFA")]
    [FieldOffset(Offset = "0x48")]
    private Vector2 _endYdistribution;

    [Token(Token = "0x4004DFB")]
    [FieldOffset(Offset = "0x50")]
    private readonly float _cos45;

    [Token(Token = "0x4004DFC")]
    [FieldOffset(Offset = "0x54")]
    private readonly float _cathetus;

    [Token(Token = "0x4004DFD")]
    [FieldOffset(Offset = "0x58")]
    private float _offGlassScaleMultiplier;

    [Token(Token = "0x4004DFE")]
    [FieldOffset(Offset = "0x5C")]
    private float _currentScaleMultiplier;

    [Token(Token = "0x4004DFF")]
    private const float ARTERIAL_BLEEDING_FACTOR = 2f;

    [Token(Token = "0x6005A32")]
    [Address(RVA = "0x1F51AF0", Offset = "0x1F504F0", VA = "0x181F51AF0")]
    public BloodDropPlacer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A32 token=0x6005A32 RVA=0x1F51AF0");
    }

    [Token(Token = "0x6005A33")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A33 token=0x6005A33 RVA=0x1F51C00");
    }

    [Token(Token = "0x6005A34")]
    [Address(RVA = "0x1F51C50", Offset = "0x1F50650", VA = "0x181F51C50")]
    public Queue<BloodDrop> GetDropsPositions(Vector3 direction, Queue<BloodDrop> freeDrops)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A34 token=0x6005A34 RVA=0x1F51C50");
    }

    [Token(Token = "0x6005A35")]
    [Address(RVA = "0x1F52040", Offset = "0x1F50A40", VA = "0x181F52040")]
    public Queue<BloodDrop> GetDropsPositionsBleeding(Vector3 direction, Queue<BloodDrop> freeDrops, bool isArterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A35 token=0x6005A35 RVA=0x1F52040");
    }

    [Token(Token = "0x6005A36")]
    [Address(RVA = "0x1F52510", Offset = "0x1F50F10", VA = "0x181F52510")]
    private float GetRandomValue(Vector2 startDistribution, Vector2 endDistribution, float percent, bool signed = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A36 token=0x6005A36 RVA=0x1F52510");
    }

    [Token(Token = "0x6005A37")]
    [Address(RVA = "0x1F52600", Offset = "0x1F51000", VA = "0x181F52600")]
    private Vector2 GetViewportIntersectionPoint(Vector3 direction, out float hypotenuse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A37 token=0x6005A37 RVA=0x1F52600");
    }

    [Token(Token = "0x6005A38")]
    [Address(RVA = "0x1F52740", Offset = "0x1F51140", VA = "0x181F52740")]
    public void ChangeGlassState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A38 token=0x6005A38 RVA=0x1F52740");
    }
}
