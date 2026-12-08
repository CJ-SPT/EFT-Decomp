// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace Comfort.Net.Dispatching;

[Token(Token = "0x2000041")]
public struct SessionResponse
{
    [Token(Token = "0x400009B")]
    [FieldOffset(Offset = "0x0")]
    public readonly long SessionId;

    [Token(Token = "0x400009C")]
    [FieldOffset(Offset = "0x8")]
    public readonly byte[] Data;

    [Token(Token = "0x6000136")]
    [Address(RVA = "0x2780C40", Offset = "0x277F640", VA = "0x182780C40")]
    public SessionResponse(long sessionId, byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000136 token=0x6000136 RVA=0x2780C40");
    }

    [Token(Token = "0x6000137")]
    [Address(RVA = "0x2780CA0", Offset = "0x277F6A0", VA = "0x182780CA0")]
    public void Save(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000137 token=0x6000137 RVA=0x2780CA0");
    }

    [Token(Token = "0x6000138")]
    [Address(RVA = "0x2780D50", Offset = "0x277F750", VA = "0x182780D50")]
    public static SessionResponse Load(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000138 token=0x6000138 RVA=0x2780D50");
    }
}
