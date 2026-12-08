// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031D7")]
public sealed class HealOperation : AbstractOperation
{
    [Serializable]
    [Token(Token = "0x20031D8")]
    public sealed class HealCommand : CommandWithOwners
    {
        [Token(Token = "0x4010229")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x401022A")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x401022B")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("part")]
        public EBodyPart Part;

        [Token(Token = "0x401022C")]
        [FieldOffset(Offset = "0x34")]
        [JsonProperty("count")]
        public int Count;

        [Token(Token = "0x401022D")]
        [FieldOffset(Offset = "0x38")]
        [JsonProperty("time")]
        public int Time;

        [Token(Token = "0x6012E5C")]
        [Address(RVA = "0x11BA760", Offset = "0x11B9160", VA = "0x1811BA760")]
        public HealCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E5C token=0x6012E5C RVA=0x11BA760");
        }
    }

    [Token(Token = "0x4010226")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x4010227")]
    [FieldOffset(Offset = "0x48")]
    private readonly EBodyPart _bodyPart;

    [Token(Token = "0x4010228")]
    [FieldOffset(Offset = "0x4C")]
    private readonly int _count;

    [Token(Token = "0x6012E57")]
    [Address(RVA = "0x11BA3C0", Offset = "0x11B8DC0", VA = "0x1811BA3C0")]
    internal HealOperation(ushort id, ItemController controller, Item item, EBodyPart bodyPart, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E57 token=0x6012E57 RVA=0x11BA3C0");
    }

    [Token(Token = "0x6012E58")]
    [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E58 token=0x6012E58 RVA=0xA8F420");
    }

    [Token(Token = "0x6012E59")]
    [Address(RVA = "0x11BA440", Offset = "0x11B8E40", VA = "0x1811BA440", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E59 token=0x6012E59 RVA=0x11BA440");
    }

    [Token(Token = "0x6012E5A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E5A token=0x6012E5A RVA=0x6C2000");
    }

    [Token(Token = "0x6012E5B")]
    [Address(RVA = "0x11BA490", Offset = "0x11B8E90", VA = "0x1811BA490", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E5B token=0x6012E5B RVA=0x11BA490");
    }
}
