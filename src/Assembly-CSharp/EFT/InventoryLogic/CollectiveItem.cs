// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030DD")]
public sealed class CollectiveItem : Item
{
    [Token(Token = "0x20030DE")]
    private sealed class CollectiveItemAddress : ItemAddress
    {
        [Token(Token = "0x20030DF")]
        private sealed class CollectiveContainerAddResult : ContainerAddResult
        {
            [Token(Token = "0x400FF65")]
            [FieldOffset(Offset = "0x30")]
            private readonly ContainerAddResult _realResult;

            [Token(Token = "0x6012A67")]
            [Address(RVA = "0x117A2F0", Offset = "0x1178CF0", VA = "0x18117A2F0")]
            public CollectiveContainerAddResult(
                CollectiveItem item,
                CollectiveItemAddress to,
                ContainerAddResult realResult,
                bool simulated
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A67 token=0x6012A67 RVA=0x117A2F0");
            }

            [Token(Token = "0x6012A68")]
            [Address(RVA = "0x117A370", Offset = "0x1178D70", VA = "0x18117A370", Slot = "7")]
            protected override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A68 token=0x6012A68 RVA=0x117A370");
            }

            [Token(Token = "0x6012A69")]
            [Address(RVA = "0x117A3A0", Offset = "0x1178DA0", VA = "0x18117A3A0", Slot = "8")]
            protected override void RollBackInternal()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A69 token=0x6012A69 RVA=0x117A3A0");
            }
        }

        [Token(Token = "0x20030E0")]
        private sealed class CollectiveContainerRemoveResult : ContainerRemoveResult
        {
            [Token(Token = "0x400FF66")]
            [FieldOffset(Offset = "0x28")]
            private readonly ContainerRemoveResult _realResult;

            [Token(Token = "0x6012A6A")]
            [Address(RVA = "0x117A420", Offset = "0x1178E20", VA = "0x18117A420")]
            public CollectiveContainerRemoveResult(
                CollectiveItem item,
                CollectiveItemAddress from,
                ContainerRemoveResult realResult,
                bool simulated
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A6A token=0x6012A6A RVA=0x117A420");
            }

            [Token(Token = "0x6012A6B")]
            [Address(RVA = "0x117A4A0", Offset = "0x1178EA0", VA = "0x18117A4A0", Slot = "7")]
            protected override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A6B token=0x6012A6B RVA=0x117A4A0");
            }

            [Token(Token = "0x6012A6C")]
            [Address(RVA = "0x117A4D0", Offset = "0x1178ED0", VA = "0x18117A4D0", Slot = "8")]
            protected override void RollBackInternal()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A6C token=0x6012A6C RVA=0x117A4D0");
            }
        }

        [Token(Token = "0x400FF64")]
        [FieldOffset(Offset = "0x18")]
        private readonly ItemAddress _realItemAddress;

        [Token(Token = "0x17002FE8")]
        public override string ContainerName
        {
            [Token(Token = "0x6012A60")]
            [Address(RVA = "0x756AE0", Offset = "0x7554E0", VA = "0x180756AE0", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A60 token=0x6012A60 RVA=0x756AE0"); }
        }

        [Token(Token = "0x6012A5F")]
        [Address(RVA = "0x1179940", Offset = "0x1178340", VA = "0x181179940")]
        public CollectiveItemAddress(ItemAddress realItemAddress)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A5F token=0x6012A5F RVA=0x1179940");
        }

        [Token(Token = "0x6012A61")]
        [Address(RVA = "0x1179A10", Offset = "0x1178410", VA = "0x181179A10", Slot = "5")]
        public override Option<int> GetMaxAddCount(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A61 token=0x6012A61 RVA=0x1179A10");
        }

        [Token(Token = "0x6012A62")]
        [Address(RVA = "0x1179AD0", Offset = "0x11784D0", VA = "0x181179AD0", Slot = "6")]
        public override OperationResult<ContainerAddResult> Add(Item item, bool simulate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A62 token=0x6012A62 RVA=0x1179AD0");
        }

        [Token(Token = "0x6012A63")]
        [Address(RVA = "0x1179CD0", Offset = "0x11786D0", VA = "0x181179CD0", Slot = "7")]
        public override OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A63 token=0x6012A63 RVA=0x1179CD0");
        }

        [Token(Token = "0x6012A64")]
        [Address(RVA = "0x1179F00", Offset = "0x1178900", VA = "0x181179F00", Slot = "8")]
        public override OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A64 token=0x6012A64 RVA=0x1179F00");
        }

        [Token(Token = "0x6012A65")]
        [Address(RVA = "0x117A0D0", Offset = "0x1178AD0", VA = "0x18117A0D0", Slot = "9")]
        public override OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A65 token=0x6012A65 RVA=0x117A0D0");
        }

        [Token(Token = "0x6012A66")]
        [Address(RVA = "0x117A2C0", Offset = "0x1178CC0", VA = "0x18117A2C0", Slot = "10")]
        public override ItemAddressDescriptor ToDescriptor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A66 token=0x6012A66 RVA=0x117A2C0");
        }
    }

    [Token(Token = "0x400FF5F")]
    [FieldOffset(Offset = "0x78")]
    public readonly IReadOnlyCollection<Item> Items;

    [Token(Token = "0x400FF60")]
    [FieldOffset(Offset = "0x80")]
    public readonly Item MainItem;

    [Token(Token = "0x400FF61")]
    [FieldOffset(Offset = "0x88")]
    private readonly float _weight;

    [Token(Token = "0x400FF62")]
    [FieldOffset(Offset = "0x8C")]
    private readonly bool _spawnedInSession;

    [Token(Token = "0x400FF63")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<EItemInfoButton> _itemInteractions;

    [Token(Token = "0x17002FE5")]
    public override float TotalWeight
    {
        [Token(Token = "0x6012A52")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06012A52 nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weight;
        }
    }

    [Token(Token = "0x17002FE6")]
    public override bool SpawnedInSession
    {
        [Token(Token = "0x6012A53")]
        [Address(RVA = "0x8958C0", Offset = "0x8942C0", VA = "0x1808958C0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012A53 nativeRVA=0x8958C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._spawnedInSession;
        }
    }

    [Token(Token = "0x17002FE7")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6012A54")]
        [Address(RVA = "0x1178C70", Offset = "0x1177670", VA = "0x181178C70", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A54 token=0x6012A54 RVA=0x1178C70"); }
    }

    [Token(Token = "0x6012A55")]
    [Address(RVA = "0x1178CD0", Offset = "0x11776D0", VA = "0x181178CD0")]
    public CollectiveItem(ItemTemplate template, IReadOnlyCollection<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A55 token=0x6012A55 RVA=0x1178CD0");
    }

    [Token(Token = "0x6012A56")]
    [Address(RVA = "0x1179250", Offset = "0x1177C50", VA = "0x181179250", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A56 token=0x6012A56 RVA=0x1179250");
    }

    [Token(Token = "0x6012A57")]
    [Address(RVA = "0x1179280", Offset = "0x1177C80", VA = "0x181179280", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A57 token=0x6012A57 RVA=0x1179280");
    }

    [Token(Token = "0x6012A58")]
    [Address(RVA = "0x1179320", Offset = "0x1177D20", VA = "0x181179320")]
    private bool Equals(Item obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A58 token=0x6012A58 RVA=0x1179320");
    }

    [Token(Token = "0x6012A59")]
    [Address(RVA = "0x1179340", Offset = "0x1177D40", VA = "0x181179340")]
    private static bool Equal(CollectiveItem a, Item b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A59 token=0x6012A59 RVA=0x1179340");
    }

    [Token(Token = "0x6012A5A")]
    [Address(RVA = "0x1179360", Offset = "0x1177D60", VA = "0x181179360")]
    public static bool operator ==(CollectiveItem a, Item b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A5A token=0x6012A5A RVA=0x1179360");
    }

    [Token(Token = "0x6012A5B")]
    [Address(RVA = "0x11793F0", Offset = "0x1177DF0", VA = "0x1811793F0")]
    public static bool operator !=(CollectiveItem a, Item b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A5B token=0x6012A5B RVA=0x11793F0");
    }

    [Token(Token = "0x6012A5C")]
    [Address(RVA = "0x1179480", Offset = "0x1177E80", VA = "0x181179480")]
    public static bool operator ==(Item b, CollectiveItem a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A5C token=0x6012A5C RVA=0x1179480");
    }

    [Token(Token = "0x6012A5D")]
    [Address(RVA = "0x1179510", Offset = "0x1177F10", VA = "0x181179510")]
    public static bool operator !=(Item b, CollectiveItem a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A5D token=0x6012A5D RVA=0x1179510");
    }

    [Token(Token = "0x6012A5E")]
    [Address(RVA = "0x11795A0", Offset = "0x1177FA0", VA = "0x1811795A0")]
    static CollectiveItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A5E token=0x6012A5E RVA=0x11795A0");
    }
}
