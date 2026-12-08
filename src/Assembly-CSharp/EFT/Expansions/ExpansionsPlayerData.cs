// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Expansions;

[Token(Token = "0x2002365")]
public sealed class ExpansionsPlayerData
{
    [Token(Token = "0x400CAEF")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("tarcoins")]
    public int tarcoinsCount;

    [Token(Token = "0x400CAF0")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("labels")]
    public Dictionary<string, int> labels;

    [Token(Token = "0x17002011")]
    public int NewOffersCount
    {
        [Token(Token = "0x600E19D")]
        [Address(RVA = "0xC810E0", Offset = "0xC7FAE0", VA = "0x180C810E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E19D token=0x600E19D RVA=0xC810E0"); }
    }

    [Token(Token = "0x17002012")]
    public int FreeOffersCount
    {
        [Token(Token = "0x600E19E")]
        [Address(RVA = "0xC81190", Offset = "0xC7FB90", VA = "0x180C81190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E19E token=0x600E19E RVA=0xC81190"); }
    }

    [Token(Token = "0x17002013")]
    public int SaleOffersCount
    {
        [Token(Token = "0x600E19F")]
        [Address(RVA = "0xC81240", Offset = "0xC7FC40", VA = "0x180C81240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E19F token=0x600E19F RVA=0xC81240"); }
    }

    [Token(Token = "0x600E1A0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExpansionsPlayerData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1A0 token=0x600E1A0 RVA=0x6C2000");
    }
}
