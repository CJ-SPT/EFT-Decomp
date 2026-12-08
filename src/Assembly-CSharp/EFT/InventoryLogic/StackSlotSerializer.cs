// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E16")]
public sealed class StackSlotSerializer : ISerializer<StackSlot>
{
    [Serializable]
    [Token(Token = "0x2002E17")]
    public sealed class StackSlotProps
    {
        [Token(Token = "0x400F64D")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("filters")]
        public ItemFilter[] Filters;

        [Token(Token = "0x6011BED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StackSlotProps()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BED token=0x6011BED RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400F64A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_name")]
    public string Name;

    [Token(Token = "0x400F64B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("_max_count")]
    public int MaxCount;

    [Token(Token = "0x400F64C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("_props")]
    public StackSlotProps Props;

    [Token(Token = "0x6011BEA")]
    [Address(RVA = "0x1091720", Offset = "0x1090120", VA = "0x181091720", Slot = "4")]
    public StackSlot Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BEA token=0x6011BEA RVA=0x1091720");
    }

    [Token(Token = "0x6011BEB")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "5")]
    public object Serialize(StackSlot t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BEB token=0x6011BEB RVA=0xCE87D0");
    }

    [Token(Token = "0x6011BEC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StackSlotSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BEC token=0x6011BEC RVA=0x6C2000");
    }
}
