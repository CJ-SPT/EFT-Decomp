// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200311B")]
public abstract class CommandWithOwner : BaseInventoryCommand
{
    [Token(Token = "0x4010017")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("fromOwner", NullValueHandling = NullValueHandling.Ignore)]
    public OwnerInfo FromOwner;

    [Token(Token = "0x6012B91")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected CommandWithOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B91 token=0x6012B91 RVA=0x6C2000");
    }
}
