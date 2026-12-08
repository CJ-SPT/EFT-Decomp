// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Serializable]
[Token(Token = "0x20000B9")]
public struct RgbCurves : IEquatable<RgbCurves>
{
    [Token(Token = "0x40005D1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private AnimationCurve _red;

    [Token(Token = "0x40005D2")]
    [FieldOffset(Offset = "0x8")]
    [SerializeField]
    private AnimationCurve _green;

    [Token(Token = "0x40005D3")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private AnimationCurve _blue;

    [Token(Token = "0x1700022E")]
    public AnimationCurve Red
    {
        [Token(Token = "0x600050D")]
        [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050D token=0x600050D RVA=0x9B4CF0"); }
    }

    [Token(Token = "0x1700022F")]
    public AnimationCurve Green
    {
        [Token(Token = "0x600050E")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050E token=0x600050E RVA=0x911A20"); }
    }

    [Token(Token = "0x17000230")]
    public AnimationCurve Blue
    {
        [Token(Token = "0x600050F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050F token=0x600050F RVA=0x747140"); }
    }

    [Token(Token = "0x17000231")]
    public static RgbCurves Linear
    {
        [Token(Token = "0x6000512")]
        [Address(RVA = "0x4AA6B70", Offset = "0x4AA5570", VA = "0x184AA6B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000512 token=0x6000512 RVA=0x4AA6B70"); }
    }

    [Token(Token = "0x6000510")]
    [Address(RVA = "0x9B4D00", Offset = "0x9B3700", VA = "0x1809B4D00")]
    public RgbCurves(AnimationCurve red, AnimationCurve green, AnimationCurve blue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000510 token=0x6000510 RVA=0x9B4D00");
    }

    [Token(Token = "0x6000511")]
    [Address(RVA = "0x232BBC0", Offset = "0x232A5C0", VA = "0x18232BBC0", Slot = "4")]
    public bool Equals(RgbCurves other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000511 token=0x6000511 RVA=0x232BBC0");
    }
}
