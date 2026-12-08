// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x200002A")]
public sealed class Vector3Quantizer
{
    [Token(Token = "0x4000130")]
    [FieldOffset(Offset = "0x10")]
    private readonly FloatQuantizer _xFloatQuantizer;

    [Token(Token = "0x4000131")]
    [FieldOffset(Offset = "0x2C")]
    private readonly FloatQuantizer _yFloatQuantizer;

    [Token(Token = "0x4000132")]
    [FieldOffset(Offset = "0x48")]
    private readonly FloatQuantizer _zFloatQuantizer;

    [Token(Token = "0x600015D")]
    [Address(RVA = "0x2610920", Offset = "0x260F320", VA = "0x182610920")]
    public Vector3Quantizer(
        float xMin,
        float xMax,
        float xResolution,
        float yMin,
        float yMax,
        float yResolution,
        float zMin,
        float zMax,
        float zResolution,
        bool checkBounds = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015D token=0x600015D RVA=0x2610920");
    }

    [Token(Token = "0x600015E")]
    [Address(RVA = "0x2610B00", Offset = "0x260F500", VA = "0x182610B00")]
    public Vector3 Write(IBitWriterStream bitWriterStream, Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015E token=0x600015E RVA=0x2610B00");
    }

    [Token(Token = "0x600015F")]
    [Address(RVA = "0x2610BF0", Offset = "0x260F5F0", VA = "0x182610BF0")]
    public void Read(IBitReaderStream bitReaderStream, out Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015F token=0x600015F RVA=0x2610BF0");
    }

    [Token(Token = "0x6000160")]
    [Address(RVA = "0x2610DB0", Offset = "0x260F7B0", VA = "0x182610DB0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000160 token=0x6000160 RVA=0x2610DB0");
    }

    [Token(Token = "0x6000161")]
    [Address(RVA = "0x26110D0", Offset = "0x260FAD0", VA = "0x1826110D0")]
    public Bounds GetBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000161 token=0x6000161 RVA=0x26110D0");
    }
}
