// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Serializable]
[Token(Token = "0x200146A")]
public class TraderServerSettings
{
    [Token(Token = "0x4007C65")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("TraderServices")]
    private readonly Dictionary<ETraderServiceType, GlobalConfiguration.ServiceData> _servicesData;

    [Token(Token = "0x1700135A")]
    public IReadOnlyDictionary<ETraderServiceType, GlobalConfiguration.ServiceData> ServicesData
    {
        [Token(Token = "0x6008364")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008364 token=0x6008364 RVA=0x747140"); }
    }

    [Token(Token = "0x6008365")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TraderServerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008365 token=0x6008365 RVA=0x6C2000");
    }
}
