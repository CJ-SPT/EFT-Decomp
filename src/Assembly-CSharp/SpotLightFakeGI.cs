// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E84")]
public class SpotLightFakeGI : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000E85")]
    public class Circle
    {
        [Token(Token = "0x40059B1")]
        [FieldOffset(Offset = "0x10")]
        [Range(0f, 1f)]
        public float Radius;

        [Token(Token = "0x40059B2")]
        [FieldOffset(Offset = "0x14")]
        public int Count;

        [Token(Token = "0x60062DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Circle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062DA token=0x60062DA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40059AA")]
    [FieldOffset(Offset = "0x20")]
    public float GILightOffsetA;

    [Token(Token = "0x40059AB")]
    [FieldOffset(Offset = "0x24")]
    public float GILightOffsetB;

    [Token(Token = "0x40059AC")]
    [FieldOffset(Offset = "0x28")]
    public float GILightScale;

    [Token(Token = "0x40059AD")]
    [FieldOffset(Offset = "0x2C")]
    public float GILightIntensity;

    [Token(Token = "0x40059AE")]
    [FieldOffset(Offset = "0x30")]
    public LayerMask CheckLayerMask;

    [Token(Token = "0x40059AF")]
    [FieldOffset(Offset = "0x38")]
    public Circle[] CheckCircles;

    [Token(Token = "0x40059B0")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve GIIntensityByDistanceMultyplier;

    [Token(Token = "0x60062D9")]
    [Address(RVA = "0x2059A40", Offset = "0x2058440", VA = "0x182059A40")]
    public SpotLightFakeGI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062D9 token=0x60062D9 RVA=0x2059A40");
    }
}
