// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x2002995")]
public class OldRotationRecoilProcess : RotationRecoilProcessBase
{
    [Token(Token = "0x400E53E")]
    [FieldOffset(Offset = "0x60")]
    public AnimationCurve ReturnSpeedCurve;

    [Token(Token = "0x400E53F")]
    [FieldOffset(Offset = "0x68")]
    private float[] _originalReturnCurveValues;

    [Token(Token = "0x400E540")]
    [FieldOffset(Offset = "0x70")]
    private float _curveTime;

    [Token(Token = "0x60102B0")]
    [Address(RVA = "0xEE4600", Offset = "0xEE3000", VA = "0x180EE4600", Slot = "4")]
    public override void CalculateRecoil(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B0 token=0x60102B0 RVA=0xEE4600");
    }

    [Token(Token = "0x60102B1")]
    [Address(RVA = "0xEE4860", Offset = "0xEE3260", VA = "0x180EE4860")]
    public void SaveOriginalReturnSpeedCurveValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B1 token=0x60102B1 RVA=0xEE4860");
    }

    [Token(Token = "0x60102B2")]
    [Address(RVA = "0xEE4B70", Offset = "0xEE3570", VA = "0x180EE4B70")]
    public void SetReturnSpeedCurveScale(float mult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B2 token=0x60102B2 RVA=0xEE4B70");
    }

    [Token(Token = "0x60102B3")]
    [Address(RVA = "0xEE4E50", Offset = "0xEE3850", VA = "0x180EE4E50")]
    public OldRotationRecoilProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B3 token=0x60102B3 RVA=0xEE4E50");
    }
}
