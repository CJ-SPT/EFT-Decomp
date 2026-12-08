// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E1F")]
public sealed class VirtualContainer : IContainer, IItemContainer
{
    [Token(Token = "0x2002E20")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400F66B")]
        [FieldOffset(Offset = "0x10")]
        public IContainer comparedContainer;

        [Token(Token = "0x6011C0F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C0F token=0x6011C0F RVA=0x6C2000");
        }

        [Token(Token = "0x6011C10")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CEquals_003Eb__0(IContainer resultingContainer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C10 token=0x6011C10 RVA=0xB01860");
        }
    }

    [Token(Token = "0x400F665")]
    [FieldOffset(Offset = "0x10")]
    private readonly IEnumerable<IContainer> _resultingContainers;

    [Token(Token = "0x400F666")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly string ID__BackingField;

    [Token(Token = "0x400F667")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly IEnumerable<Item> Items__BackingField;

    [Token(Token = "0x400F668")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ItemFilter[] Filters__BackingField;

    [Token(Token = "0x400F669")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Item ParentItem__BackingField;

    [Token(Token = "0x400F66A")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly EParentMergeType MergeContainerWithChildren__BackingField;

    [Token(Token = "0x17002C27")]
    public string ID
    {
        [Token(Token = "0x6011C02")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011C02 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
    }

    [Token(Token = "0x17002C28")]
    public IEnumerable<Item> Items
    {
        [Token(Token = "0x6011C03")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011C03 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Items__BackingField;
        }
    }

    [Token(Token = "0x17002C29")]
    public ItemFilter[] Filters
    {
        [Token(Token = "0x6011C04")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011C04 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Filters__BackingField;
        }
        [Token(Token = "0x6011C05")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C05 token=0x6011C05 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002C2A")]
    public Item ParentItem
    {
        [Token(Token = "0x6011C06")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011C06 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentItem__BackingField;
        }
    }

    [Token(Token = "0x17002C2B")]
    public EParentMergeType MergeContainerWithChildren
    {
        [Token(Token = "0x6011C07")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011C07 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MergeContainerWithChildren__BackingField;
        }
    }

    [Token(Token = "0x6011C08")]
    [Address(RVA = "0x1092F90", Offset = "0x1091990", VA = "0x181092F90")]
    public VirtualContainer(Item parent, IEnumerable<IContainer> resultingContainers, string id = "virtual container")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C08 token=0x6011C08 RVA=0x1092F90");
    }

    [Token(Token = "0x6011C09")]
    [Address(RVA = "0x10934D0", Offset = "0x1091ED0", VA = "0x1810934D0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C09 token=0x6011C09 RVA=0x10934D0");
    }

    [Token(Token = "0x6011C0A")]
    [Address(RVA = "0x1093640", Offset = "0x1092040", VA = "0x181093640", Slot = "13")]
    public bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C0A token=0x6011C0A RVA=0x1093640");
    }

    [Token(Token = "0x6011C0B")]
    [Address(RVA = "0x1093680", Offset = "0x1092080", VA = "0x181093680", Slot = "11")]
    public int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C0B token=0x6011C0B RVA=0x1093680");
    }

    [Token(Token = "0x6011C0C")]
    [Address(RVA = "0x10936C0", Offset = "0x10920C0", VA = "0x1810936C0", Slot = "9")]
    public ItemAddress CreateItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C0C token=0x6011C0C RVA=0x10936C0");
    }

    [Token(Token = "0x6011C0D")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "12")]
    public bool TryFindLocationForItem(Item item, out ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C0D token=0x6011C0D RVA=0x90B010");
    }

    [Token(Token = "0x6011C0E")]
    [Address(RVA = "0x1093700", Offset = "0x1092100", VA = "0x181093700", Slot = "10")]
    public bool CheckCompatibility(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C0E token=0x6011C0E RVA=0x1093700");
    }
}
