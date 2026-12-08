// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x200180B")]
public sealed class Version
{
    [Token(Token = "0x4009096")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("major")]
    public string Major;

    [Token(Token = "0x4009097")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("minor")]
    public string Minor;

    [Token(Token = "0x4009098")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("game")]
    public string Game;

    [Token(Token = "0x4009099")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("backend")]
    public string Backend;

    [Token(Token = "0x400909A")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("taxonomy")]
    public string Taxonomy;

    [Token(Token = "0x17001773")]
    public static Version Current
    {
        [Token(Token = "0x6009A0B")]
        [Address(RVA = "0x253B9B0", Offset = "0x253A3B0", VA = "0x18253B9B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A0B token=0x6009A0B RVA=0x253B9B0"); }
    }

    [Token(Token = "0x6009A0C")]
    [Address(RVA = "0x253BA40", Offset = "0x253A440", VA = "0x18253BA40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A0C token=0x6009A0C RVA=0x253BA40");
    }

    [Token(Token = "0x6009A0D")]
    [Address(RVA = "0x253BBB0", Offset = "0x253A5B0", VA = "0x18253BBB0")]
    public static Version Create(string major = "1.3.5.1.48982", string minor = "", string backend = "6", string taxonomy = "341")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A0D token=0x6009A0D RVA=0x253BBB0");
    }

    [Token(Token = "0x6009A0E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Version()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009A0E token=0x6009A0E RVA=0x6C2000");
    }
}
