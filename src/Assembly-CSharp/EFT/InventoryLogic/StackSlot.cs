// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E14")]
public sealed class StackSlot : IContainer, IItemContainer
{
    [Token(Token = "0x2002E15")]
    private sealed class ProtectedStackSlotItemAddress : StackSlotItemAddress
    {
        [Token(Token = "0x6011BE9")]
        [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
        public ProtectedStackSlotItemAddress(StackSlot stackSlot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE9 token=0x6011BE9 RVA=0xC70F40");
        }
    }

    [Token(Token = "0x400F644")]
    [FieldOffset(Offset = "0x10")]
    public readonly int MaxCount;

    [Token(Token = "0x400F645")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<Item> _items;

    [Token(Token = "0x400F646")]
    [FieldOffset(Offset = "0x20")]
    private SortedList<int, Item> _deserializationList;

    [Token(Token = "0x400F647")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string ID__BackingField;

    [Token(Token = "0x400F648")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private ItemFilter[] Filters__BackingField;

    [Token(Token = "0x400F649")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly Item ParentItem__BackingField;

    [Token(Token = "0x17002C20")]
    public string ID
    {
        [Token(Token = "0x6011BCE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011BCE nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
    }

    [Token(Token = "0x17002C21")]
    public ItemFilter[] Filters
    {
        [Token(Token = "0x6011BCF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011BCF nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Filters__BackingField;
        }
        [Token(Token = "0x6011BD0")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD0 token=0x6011BD0 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17002C22")]
    public int Count
    {
        [Token(Token = "0x6011BD1")]
        [Address(RVA = "0x108EC20", Offset = "0x108D620", VA = "0x18108EC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD1 token=0x6011BD1 RVA=0x108EC20"); }
    }

    [Token(Token = "0x17002C23")]
    public IEnumerable<Item> Items
    {
        [Token(Token = "0x6011BD2")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD2 token=0x6011BD2 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17002C24")]
    [CanBeNull]
    public Item Last
    {
        [Token(Token = "0x6011BD4")]
        [Address(RVA = "0x108EEA0", Offset = "0x108D8A0", VA = "0x18108EEA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD4 token=0x6011BD4 RVA=0x108EEA0"); }
    }

    [Token(Token = "0x17002C25")]
    public Item ParentItem
    {
        [Token(Token = "0x6011BD6")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011BD6 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentItem__BackingField;
        }
    }

    [Token(Token = "0x17002C26")]
    public EParentMergeType MergeContainerWithChildren
    {
        [Token(Token = "0x6011BD7")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD7 token=0x6011BD7 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6011BD3")]
    [Address(RVA = "0x108ECE0", Offset = "0x108D6E0", VA = "0x18108ECE0")]
    public bool TryFindItem(Func<Item, bool> predicate, out Item result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD3 token=0x6011BD3 RVA=0x108ECE0");
    }

    [Token(Token = "0x6011BD5")]
    [Address(RVA = "0x108EF40", Offset = "0x108D940", VA = "0x18108EF40", Slot = "13")]
    public bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD5 token=0x6011BD5 RVA=0x108EF40");
    }

    [Token(Token = "0x6011BD8")]
    [Address(RVA = "0x108F200", Offset = "0x108DC00", VA = "0x18108F200")]
    public StackSlot(string id, int maxCount, ItemFilter[] filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD8 token=0x6011BD8 RVA=0x108F200");
    }

    [Token(Token = "0x6011BD9")]
    [Address(RVA = "0x108F390", Offset = "0x108DD90", VA = "0x18108F390")]
    public StackSlot(StackSlot stackSlot, Item parentItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BD9 token=0x6011BD9 RVA=0x108F390");
    }

    [Token(Token = "0x6011BDA")]
    [Address(RVA = "0x108F580", Offset = "0x108DF80", VA = "0x18108F580")]
    public void AddAtPosition(Item item, int position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BDA token=0x6011BDA RVA=0x108F580");
    }

    [Token(Token = "0x6011BDB")]
    [Address(RVA = "0x108F990", Offset = "0x108E390", VA = "0x18108F990")]
    public Option FinalizeDeserialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BDB token=0x6011BDB RVA=0x108F990");
    }

    [Token(Token = "0x6011BDC")]
    [Address(RVA = "0x108FE20", Offset = "0x108E820", VA = "0x18108FE20")]
    public Option<int> GetMaxAddCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BDC token=0x6011BDC RVA=0x108FE20");
    }

    [Token(Token = "0x6011BDD")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "12")]
    public bool TryFindLocationForItem(Item item, out ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BDD token=0x6011BDD RVA=0x90B010");
    }

    [Token(Token = "0x6011BDE")]
    [Address(RVA = "0x10901E0", Offset = "0x108EBE0", VA = "0x1810901E0", Slot = "10")]
    public bool CheckCompatibility(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BDE token=0x6011BDE RVA=0x10901E0");
    }

    [Token(Token = "0x6011BDF")]
    [Address(RVA = "0x10901F0", Offset = "0x108EBF0", VA = "0x1810901F0")]
    public OperationResult<ContainerAddResult> Add(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BDF token=0x6011BDF RVA=0x10901F0");
    }

    [Token(Token = "0x6011BE0")]
    [Address(RVA = "0x1090660", Offset = "0x108F060", VA = "0x181090660")]
    public OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE0 token=0x6011BE0 RVA=0x1090660");
    }

    [Token(Token = "0x6011BE1")]
    [Address(RVA = "0x1090A20", Offset = "0x108F420", VA = "0x181090A20")]
    public OperationResult<IItemOperationResult> PopTo(ItemController itemController, ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE1 token=0x6011BE1 RVA=0x1090A20");
    }

    [Token(Token = "0x6011BE2")]
    [Address(RVA = "0x1090D40", Offset = "0x108F740", VA = "0x181090D40")]
    public OperationResult<IItemOperationResult> PopToNowhere(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE2 token=0x6011BE2 RVA=0x1090D40");
    }

    [Token(Token = "0x6011BE3")]
    [Address(RVA = "0x1091070", Offset = "0x108FA70", VA = "0x181091070")]
    public Item GetItemAtPosition(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE3 token=0x6011BE3 RVA=0x1091070");
    }

    [Token(Token = "0x6011BE4")]
    [Address(RVA = "0x1091290", Offset = "0x108FC90", VA = "0x181091290")]
    public int GetItemPosition(Item testedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE4 token=0x6011BE4 RVA=0x1091290");
    }

    [Token(Token = "0x6011BE5")]
    [Address(RVA = "0x1091380", Offset = "0x108FD80", VA = "0x181091380")]
    public ItemAddress CreateItemAddress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE5 token=0x6011BE5 RVA=0x1091380");
    }

    [Token(Token = "0x6011BE6")]
    [Address(RVA = "0x1091480", Offset = "0x108FE80", VA = "0x181091480", Slot = "9")]
    private ItemAddress EFT_002EInventoryLogic_002EIContainer_002ECreateItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE6 token=0x6011BE6 RVA=0x1091480");
    }

    [Token(Token = "0x6011BE7")]
    [Address(RVA = "0x1091490", Offset = "0x108FE90", VA = "0x181091490", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE7 token=0x6011BE7 RVA=0x1091490");
    }

    [Token(Token = "0x6011BE8")]
    [Address(RVA = "0x1091520", Offset = "0x108FF20", VA = "0x181091520", Slot = "11")]
    public int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BE8 token=0x6011BE8 RVA=0x1091520");
    }
}
