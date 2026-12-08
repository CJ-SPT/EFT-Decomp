// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200266C")]
public sealed class ResourceRequirement : Requirement
{
    [Token(Token = "0x400D753")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("templateId")]
    public string TemplateId;

    [Token(Token = "0x400D754")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("resource")]
    public int Resource;

    [Token(Token = "0x170022F4")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0D2")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D2 token=0x600F0D2 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x600F0D3")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public ResourceRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D3 token=0x600F0D3 RVA=0xDBE1E0");
    }
}
