// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002649")]
public abstract class RelatedData
{
    [Token(Token = "0x170022B1")]
    [JsonIgnore]
    public abstract bool IsActive
    {
        [Token(Token = "0x600F02C")]
        get;
    }

    [Token(Token = "0x170022B2")]
    [JsonIgnore]
    public abstract EPanelType Type
    {
        [Token(Token = "0x600F02D")]
        get;
    }

    [Token(Token = "0x170022B3")]
    [JsonIgnore]
    public abstract object Value
    {
        [Token(Token = "0x600F02E")]
        get;
    }

    [Token(Token = "0x600F02F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected RelatedData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F02F token=0x600F02F RVA=0x6C2000");
    }
}
