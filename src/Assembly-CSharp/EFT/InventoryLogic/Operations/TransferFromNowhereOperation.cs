// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031CD")]
public sealed class TransferFromNowhereOperation : AbstractOperation
{
    [Token(Token = "0x401020B")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x401020C")]
    [FieldOffset(Offset = "0x48")]
    private readonly uint _count;

    [Token(Token = "0x401020D")]
    [FieldOffset(Offset = "0x4C")]
    private readonly bool _spawnedInSession;

    [Token(Token = "0x6012E31")]
    [Address(RVA = "0x11B7500", Offset = "0x11B5F00", VA = "0x1811B7500")]
    public TransferFromNowhereOperation(ushort id, Item item, uint count, bool spawnedInSession, ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E31 token=0x6012E31 RVA=0x11B7500");
    }

    [Token(Token = "0x6012E32")]
    [Address(RVA = "0x11B75D0", Offset = "0x11B5FD0", VA = "0x1811B75D0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E32 token=0x6012E32 RVA=0x11B75D0");
    }

    [Token(Token = "0x6012E33")]
    [Address(RVA = "0x11B7680", Offset = "0x11B6080", VA = "0x1811B7680", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E33 token=0x6012E33 RVA=0x11B7680");
    }

    [Token(Token = "0x6012E34")]
    [Address(RVA = "0x11B76D0", Offset = "0x11B60D0", VA = "0x1811B76D0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E34 token=0x6012E34 RVA=0x11B76D0");
    }

    [Token(Token = "0x6012E35")]
    [Address(RVA = "0x11B7460", Offset = "0x11B5E60", VA = "0x1811B7460")]
    private void RaiseEvents(EOperationStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E35 token=0x6012E35 RVA=0x11B7460");
    }

    [Token(Token = "0x6012E36")]
    [Address(RVA = "0x11B74F0", Offset = "0x11B5EF0", VA = "0x1811B74F0", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E36 token=0x6012E36 RVA=0x11B74F0");
    }
}
