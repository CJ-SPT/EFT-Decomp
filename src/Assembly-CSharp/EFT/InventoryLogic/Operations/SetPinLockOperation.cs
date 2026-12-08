// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200318D")]
public sealed class SetPinLockOperation : AbstractAsyncOperation<SetPinLockResult>
{
    [Token(Token = "0x200318E")]
    private sealed class SetPinLockCommand : CommandWithOwner
    {
        [Token(Token = "0x4010140")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Item")]
        public readonly MongoID ItemId;

        [Token(Token = "0x4010141")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("State")]
        public readonly EItemPinLockState State;

        [Token(Token = "0x17003072")]
        [JsonProperty("Action")]
        public string Action
        {
            [Token(Token = "0x6012D3E")]
            [Address(RVA = "0x11A3190", Offset = "0x11A1B90", VA = "0x1811A3190")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D3E token=0x6012D3E RVA=0x11A3190"); }
        }

        [Token(Token = "0x6012D3F")]
        [Address(RVA = "0x11A31D0", Offset = "0x11A1BD0", VA = "0x1811A31D0")]
        public SetPinLockCommand(Item item, EItemPinLockState state, string ownerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D3F token=0x6012D3F RVA=0x11A31D0");
        }
    }

    [Token(Token = "0x401013E")]
    [FieldOffset(Offset = "0x68")]
    private readonly Item _item;

    [Token(Token = "0x401013F")]
    [FieldOffset(Offset = "0x70")]
    private readonly EItemPinLockState _state;

    [Token(Token = "0x6012D3A")]
    [Address(RVA = "0x11A2EE0", Offset = "0x11A18E0", VA = "0x1811A2EE0")]
    public SetPinLockOperation(ushort id, ItemController controller, SetPinLockResult pinLockResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D3A token=0x6012D3A RVA=0x11A2EE0");
    }

    [Token(Token = "0x6012D3B")]
    [Address(RVA = "0x11A2FC0", Offset = "0x11A19C0", VA = "0x1811A2FC0", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D3B token=0x6012D3B RVA=0x11A2FC0");
    }

    [Token(Token = "0x6012D3C")]
    [Address(RVA = "0x11A30B0", Offset = "0x11A1AB0", VA = "0x1811A30B0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D3C token=0x6012D3C RVA=0x11A30B0");
    }

    [Token(Token = "0x6012D3D")]
    [Address(RVA = "0x11A3100", Offset = "0x11A1B00", VA = "0x1811A3100", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D3D token=0x6012D3D RVA=0x11A3100");
    }
}
