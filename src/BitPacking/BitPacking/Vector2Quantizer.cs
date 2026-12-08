// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x2000027")]
public sealed class Vector2Quantizer
{
    [Token(Token = "0x400012E")]
    [FieldOffset(Offset = "0x10")]
    private readonly FloatQuantizer _xFloatQuantizer;

    [Token(Token = "0x400012F")]
    [FieldOffset(Offset = "0x2C")]
    private readonly FloatQuantizer _yFloatQuantizer;

    [Token(Token = "0x6000158")]
    [Address(RVA = "0x2610370", Offset = "0x260ED70", VA = "0x182610370")]
    public Vector2Quantizer(float xMin, float xMax, float xResolution, float yMin, float yMax, float yResolution, bool checkBounds = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000158 token=0x6000158 RVA=0x2610370");
    }

    [Token(Token = "0x6000159")]
    [Address(RVA = "0x26104D0", Offset = "0x260EED0", VA = "0x1826104D0")]
    public Vector2 Write(IBitWriterStream bitWriterStream, Vector2 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000159 token=0x6000159 RVA=0x26104D0");
    }

    [Token(Token = "0x600015A")]
    [Address(RVA = "0x2610570", Offset = "0x260EF70", VA = "0x182610570")]
    public void Read(IBitReaderStream bitReaderStream, out Vector2 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015A token=0x600015A RVA=0x2610570");
    }
}
