// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BitPacking;

[Token(Token = "0x2000023")]
public class QuaternionQuantizer
{
    [Token(Token = "0x4000125")]
    [FieldOffset(Offset = "0x10")]
    private float _resolution;

    [Token(Token = "0x4000126")]
    [FieldOffset(Offset = "0x14")]
    private readonly BitPackingTag _tag;

    [Token(Token = "0x6000151")]
    [Address(RVA = "0x1B58DD0", Offset = "0x1B577D0", VA = "0x181B58DD0")]
    public QuaternionQuantizer(float resolution, BitPackingTag tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000151 token=0x6000151 RVA=0x1B58DD0");
    }

    [Token(Token = "0x6000152")]
    [Address(RVA = "0x260FEB0", Offset = "0x260E8B0", VA = "0x18260FEB0")]
    public void Write(IBitWriterStream writer, Quaternion quaternion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000152 token=0x6000152 RVA=0x260FEB0");
    }

    [Token(Token = "0x6000153")]
    [Address(RVA = "0x26100B0", Offset = "0x260EAB0", VA = "0x1826100B0")]
    public void Read(IBitReaderStream reader, out Quaternion quaternion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000153 token=0x6000153 RVA=0x26100B0");
    }
}
