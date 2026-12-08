// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C3E")]
[GenerateBinarySerialization]
public sealed class EndingInfo
{
    [Token(Token = "0x2001C3F")]
    [GenerateBinarySerialization]
    public sealed class AvailableEndings
    {
        [Token(Token = "0x400A51A")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("regular")]
        public MongoID[] Regular;

        [Token(Token = "0x400A51B")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("pve")]
        public MongoID[] Pve;

        [Token(Token = "0x600BB3E")]
        [Address(RVA = "0x8E8640", Offset = "0x8E7040", VA = "0x1808E8640")]
        public AvailableEndings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB3E token=0x600BB3E RVA=0x8E8640");
        }
    }

    [Token(Token = "0x400A516")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("current")]
    public MongoID? Current;

    [Token(Token = "0x400A517")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("achieved")]
    public MongoID[] Achieved;

    [Token(Token = "0x400A518")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("available")]
    public AvailableEndings Available;

    [Token(Token = "0x400A519")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("display")]
    public MongoID? Display;

    [Token(Token = "0x600BB3D")]
    [Address(RVA = "0x8E84E0", Offset = "0x8E6EE0", VA = "0x1808E84E0")]
    public EndingInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB3D token=0x600BB3D RVA=0x8E84E0");
    }
}
