// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031D5")]
public sealed class EatOperation : AbstractOperation
{
    [Serializable]
    [Token(Token = "0x20031D6")]
    public sealed class EatCommand : CommandWithOwners
    {
        [Token(Token = "0x4010222")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010223")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010224")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("count")]
        public int Count;

        [Token(Token = "0x4010225")]
        [FieldOffset(Offset = "0x34")]
        [JsonProperty("time")]
        public int Time;

        [Token(Token = "0x6012E56")]
        [Address(RVA = "0x11BA330", Offset = "0x11B8D30", VA = "0x1811BA330")]
        public EatCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E56 token=0x6012E56 RVA=0x11BA330");
        }
    }

    [Token(Token = "0x4010220")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x4010221")]
    [FieldOffset(Offset = "0x48")]
    private readonly int _count;

    [Token(Token = "0x6012E51")]
    [Address(RVA = "0x11B9F90", Offset = "0x11B8990", VA = "0x1811B9F90")]
    internal EatOperation(ushort id, ItemController controller, Item item, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E51 token=0x6012E51 RVA=0x11B9F90");
    }

    [Token(Token = "0x6012E52")]
    [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E52 token=0x6012E52 RVA=0xA8F420");
    }

    [Token(Token = "0x6012E53")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E53 token=0x6012E53 RVA=0x6C2000");
    }

    [Token(Token = "0x6012E54")]
    [Address(RVA = "0x11BA010", Offset = "0x11B8A10", VA = "0x1811BA010", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E54 token=0x6012E54 RVA=0x11BA010");
    }

    [Token(Token = "0x6012E55")]
    [Address(RVA = "0x11BA060", Offset = "0x11B8A60", VA = "0x1811BA060", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E55 token=0x6012E55 RVA=0x11BA060");
    }
}
