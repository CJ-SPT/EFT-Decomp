// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003144")]
public sealed class ChangeItemsOperationDescriptor : InventoryOperationDescriptor
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003145")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4010072")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IPlayer player;
    }

    [Token(Token = "0x401006D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public List<ItemInfoDescriptor> ChangedItems;

    [Token(Token = "0x401006E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public List<MongoID> RemovedItems;

    [Token(Token = "0x401006F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public Dictionary<MongoID, ItemAddressDescriptor> MovedItems;

    [Token(Token = "0x4010070")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public List<NestedItemDescriptor> NewItems;

    [Token(Token = "0x4010071")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public InventoryOperationDescriptor InternalOperationDescriptor;

    [Token(Token = "0x6012C1B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangeItemsOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C1B token=0x6012C1B RVA=0x6C2000");
    }

    [Token(Token = "0x6012C1C")]
    [Address(RVA = "0x118EAE0", Offset = "0x118D4E0", VA = "0x18118EAE0", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C1C token=0x6012C1C RVA=0x118EAE0");
    }

    [Token(Token = "0x6012C1D")]
    [Address(RVA = "0x118FD30", Offset = "0x118E730", VA = "0x18118FD30")]
    [CompilerGenerated]
    internal static bool _003CToInventoryOperation_003Eg__TryGetItemAddress_007C6_0(
        ItemAddressDescriptor addressDescriptor,
        out ItemAddress address
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C1D token=0x6012C1D RVA=0x118FD30");
    }

    [Token(Token = "0x6012C1E")]
    [Address(RVA = "0x118FF90", Offset = "0x118E990", VA = "0x18118FF90")]
    [CompilerGenerated]
    private static bool _003CToInventoryOperation_003Eg__TryGetItem_007C6_1(
        in MongoID itemId,
        out Item item,
        ref _003C_003Ec__DisplayClass6_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C1E token=0x6012C1E RVA=0x118FF90");
    }
}
