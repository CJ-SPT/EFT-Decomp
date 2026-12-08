// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B3F")]
public struct FramePositionDebug
{
    [Token(Token = "0x4009EB6")]
    [FieldOffset(Offset = "0x0")]
    public bool HasData;

    [Token(Token = "0x4009EB7")]
    [FieldOffset(Offset = "0x4")]
    public int Id;

    [Token(Token = "0x4009EB8")]
    [FieldOffset(Offset = "0x8")]
    public KeyValuePair<int, Vector3>[] fp;

    [Token(Token = "0x600B270")]
    [Address(RVA = "0x82EF80", Offset = "0x82D980", VA = "0x18082EF80", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B270 token=0x600B270 RVA=0x82EF80");
    }

    [Token(Token = "0x600B271")]
    [Address(RVA = "0x82F090", Offset = "0x82DA90", VA = "0x18082F090")]
    public static void Serialize(FramePositionDebug info, IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B271 token=0x600B271 RVA=0x82F090");
    }

    [Token(Token = "0x600B272")]
    [Address(RVA = "0x82F300", Offset = "0x82DD00", VA = "0x18082F300")]
    public static FramePositionDebug Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B272 token=0x600B272 RVA=0x82F300");
    }
}
