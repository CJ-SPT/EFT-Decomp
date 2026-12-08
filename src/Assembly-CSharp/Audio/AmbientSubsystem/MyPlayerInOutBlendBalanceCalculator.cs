// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001276")]
public class MyPlayerInOutBlendBalanceCalculator
{
    [Token(Token = "0x400707B")]
    [FieldOffset(Offset = "0x10")]
    private float _blendSpeed;

    [Token(Token = "0x400707C")]
    [FieldOffset(Offset = "0x14")]
    private float _currentOutdoorFilterValue;

    [Token(Token = "0x60078E1")]
    [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
    public void SetBlendSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E1 token=0x60078E1 RVA=0x7262C0");
    }

    [Token(Token = "0x60078E2")]
    [Address(RVA = "0x224FB90", Offset = "0x224E590", VA = "0x18224FB90")]
    public float CalculateNormalizedScore(
        in PortalCalculatedData calculatedData,
        float dt,
        Vector3 listenerPosition,
        float minValue,
        float depthCalculationMult,
        float listenerHeightWeight
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E2 token=0x60078E2 RVA=0x224FB90");
    }

    [Token(Token = "0x60078E3")]
    [Address(RVA = "0x224FD00", Offset = "0x224E700", VA = "0x18224FD00")]
    private float CalculateOutdoorFilterValue(float portalDepth, float currentDistance, float minValue, float depthMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E3 token=0x60078E3 RVA=0x224FD00");
    }

    [Token(Token = "0x60078E4")]
    [Address(RVA = "0x224FD40", Offset = "0x224E740", VA = "0x18224FD40")]
    public MyPlayerInOutBlendBalanceCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078E4 token=0x60078E4 RVA=0x224FD40");
    }
}
