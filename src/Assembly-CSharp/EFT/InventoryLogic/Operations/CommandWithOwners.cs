// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200311C")]
public abstract class CommandWithOwners : CommandWithOwner
{
    [Token(Token = "0x4010018")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("toOwner", NullValueHandling = NullValueHandling.Ignore)]
    public OwnerInfo ToOwner;

    [Token(Token = "0x6012B92")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected CommandWithOwners()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B92 token=0x6012B92 RVA=0x6C2000");
    }
}
