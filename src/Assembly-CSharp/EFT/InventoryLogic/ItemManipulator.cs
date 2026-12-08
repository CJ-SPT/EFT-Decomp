// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003056")]
public static class ItemManipulator
{
    [Token(Token = "0x2003057")]
    public sealed class MalfunctionError : InventoryError
    {
        [Token(Token = "0x400FDC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400FDC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Weapon Weapon;

        [Token(Token = "0x601280D")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public MalfunctionError(Item item, Weapon weapon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601280D token=0x601280D RVA=0x106FBB0");
        }

        [Token(Token = "0x601280E")]
        [Address(RVA = "0x115EAA0", Offset = "0x115D4A0", VA = "0x18115EAA0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601280E token=0x601280E RVA=0x115EAA0");
        }

        [Token(Token = "0x601280F")]
        [Address(RVA = "0x115EB30", Offset = "0x115D530", VA = "0x18115EB30", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601280F token=0x601280F RVA=0x115EB30");
        }
    }

    [Token(Token = "0x2003058")]
    public sealed class ItemAlreadyThereError : InventoryError
    {
        [Token(Token = "0x400FDC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x6012810")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public ItemAlreadyThereError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012810 token=0x6012810 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012811")]
        [Address(RVA = "0x115EBD0", Offset = "0x115D5D0", VA = "0x18115EBD0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012811 token=0x6012811 RVA=0x115EBD0");
        }

        [Token(Token = "0x6012812")]
        [Address(RVA = "0x115EC70", Offset = "0x115D670", VA = "0x18115EC70", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012812 token=0x6012812 RVA=0x115EC70");
        }
    }

    [Token(Token = "0x2003059")]
    public sealed class ContainerLockedError : InventoryError
    {
        [Token(Token = "0x400FDC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly ItemComponent _itemComponent;

        [Token(Token = "0x6012813")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public ContainerLockedError(ItemComponent itemComponent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012813 token=0x6012813 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012814")]
        [Address(RVA = "0x115ED10", Offset = "0x115D710", VA = "0x18115ED10", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012814 token=0x6012814 RVA=0x115ED10");
        }
    }

    [Token(Token = "0x200305A")]
    public sealed class MovingToTraderError : InventoryError
    {
        [Token(Token = "0x400FDC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly ItemAddress Address;

        [Token(Token = "0x6012815")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public MovingToTraderError(ItemAddress address)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012815 token=0x6012815 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012816")]
        [Address(RVA = "0x115EE20", Offset = "0x115D820", VA = "0x18115EE20", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012816 token=0x6012816 RVA=0x115EE20");
        }

        [Token(Token = "0x6012817")]
        [Address(RVA = "0x115EEB0", Offset = "0x115D8B0", VA = "0x18115EEB0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012817 token=0x6012817 RVA=0x115EEB0");
        }
    }

    [Token(Token = "0x200305B")]
    public sealed class MovingToScavError : InventoryError
    {
        [Token(Token = "0x400FDC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly ItemAddress Address;

        [Token(Token = "0x6012818")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public MovingToScavError(ItemAddress address)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012818 token=0x6012818 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012819")]
        [Address(RVA = "0x115EF50", Offset = "0x115D950", VA = "0x18115EF50", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012819 token=0x6012819 RVA=0x115EF50");
        }

        [Token(Token = "0x601281A")]
        [Address(RVA = "0x115EFE0", Offset = "0x115D9E0", VA = "0x18115EFE0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601281A token=0x601281A RVA=0x115EFE0");
        }
    }

    [Token(Token = "0x200305C")]
    public sealed class DeepMoveError : InventoryError
    {
        [Token(Token = "0x400FDC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly ItemAddress Address;

        [Token(Token = "0x400FDC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly int Max;

        [Token(Token = "0x601281B")]
        [Address(RVA = "0x1085B60", Offset = "0x1084560", VA = "0x181085B60")]
        public DeepMoveError(ItemAddress address, int max)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601281B token=0x601281B RVA=0x1085B60");
        }

        [Token(Token = "0x601281C")]
        [Address(RVA = "0x115F080", Offset = "0x115DA80", VA = "0x18115F080", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601281C token=0x601281C RVA=0x115F080");
        }

        [Token(Token = "0x601281D")]
        [Address(RVA = "0x115F130", Offset = "0x115DB30", VA = "0x18115F130", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601281D token=0x601281D RVA=0x115F130");
        }
    }

    [Token(Token = "0x200305D")]
    public sealed class TakeFromRagfairError : InventoryError
    {
        [Token(Token = "0x400FDC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly ItemAddress Address;

        [Token(Token = "0x601281E")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public TakeFromRagfairError(ItemAddress address)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601281E token=0x601281E RVA=0xCC7F00");
        }

        [Token(Token = "0x601281F")]
        [Address(RVA = "0x115F200", Offset = "0x115DC00", VA = "0x18115F200", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601281F token=0x601281F RVA=0x115F200");
        }

        [Token(Token = "0x6012820")]
        [Address(RVA = "0x115F290", Offset = "0x115DC90", VA = "0x18115F290", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012820 token=0x6012820 RVA=0x115F290");
        }
    }

    [Token(Token = "0x200305E")]
    public sealed class CannotLootUnlootableError : InventoryError
    {
        [Token(Token = "0x400FDC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly UnlootableComponent Unlootable;

        [Token(Token = "0x6012821")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public CannotLootUnlootableError(UnlootableComponent unlootable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012821 token=0x6012821 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012822")]
        [Address(RVA = "0x115F330", Offset = "0x115DD30", VA = "0x18115F330", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012822 token=0x6012822 RVA=0x115F330");
        }

        [Token(Token = "0x6012823")]
        [Address(RVA = "0x115F3C0", Offset = "0x115DDC0", VA = "0x18115F3C0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012823 token=0x6012823 RVA=0x115F3C0");
        }
    }

    [Token(Token = "0x200305F")]
    public sealed class NotRaidMovableToSafeContainer : InventoryError
    {
        [Token(Token = "0x6012824")]
        [Address(RVA = "0x115F460", Offset = "0x115DE60", VA = "0x18115F460", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012824 token=0x6012824 RVA=0x115F460");
        }

        [Token(Token = "0x6012825")]
        [Address(RVA = "0x115F4A0", Offset = "0x115DEA0", VA = "0x18115F4A0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012825 token=0x6012825 RVA=0x115F4A0");
        }

        [Token(Token = "0x6012826")]
        [Address(RVA = "0x10848C0", Offset = "0x10832C0", VA = "0x1810848C0")]
        public NotRaidMovableToSafeContainer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012826 token=0x6012826 RVA=0x10848C0");
        }
    }

    [Token(Token = "0x2003060")]
    public sealed class CantRemoveFromEquipmentSlotDuringRaid : InventoryError
    {
        [Token(Token = "0x400FDCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400FDCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly string _containerId;

        [Token(Token = "0x6012827")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public CantRemoveFromEquipmentSlotDuringRaid(Item item, string containerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012827 token=0x6012827 RVA=0x106FBB0");
        }

        [Token(Token = "0x6012828")]
        [Address(RVA = "0x115F540", Offset = "0x115DF40", VA = "0x18115F540", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012828 token=0x6012828 RVA=0x115F540");
        }

        [Token(Token = "0x6012829")]
        [Address(RVA = "0x115F5D0", Offset = "0x115DFD0", VA = "0x18115F5D0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012829 token=0x6012829 RVA=0x115F5D0");
        }
    }

    [Token(Token = "0x2003061")]
    public sealed class CannotPutUnlootableError : InventoryError
    {
        [Token(Token = "0x400FDCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly UnlootableComponent Unlootable;

        [Token(Token = "0x601282A")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public CannotPutUnlootableError(UnlootableComponent unlootable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601282A token=0x601282A RVA=0xCC7F00");
        }

        [Token(Token = "0x601282B")]
        [Address(RVA = "0x115F670", Offset = "0x115E070", VA = "0x18115F670", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601282B token=0x601282B RVA=0x115F670");
        }

        [Token(Token = "0x601282C")]
        [Address(RVA = "0x115F700", Offset = "0x115E100", VA = "0x18115F700", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601282C token=0x601282C RVA=0x115F700");
        }
    }

    [Token(Token = "0x2003062")]
    public sealed class NonQuestItemInQuestStashError : InventoryError
    {
        [Token(Token = "0x400FDCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x601282D")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public NonQuestItemInQuestStashError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601282D token=0x601282D RVA=0xCC7F00");
        }

        [Token(Token = "0x601282E")]
        [Address(RVA = "0x115F7A0", Offset = "0x115E1A0", VA = "0x18115F7A0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601282E token=0x601282E RVA=0x115F7A0");
        }

        [Token(Token = "0x601282F")]
        [Address(RVA = "0xF1F680", Offset = "0xF1E080", VA = "0x180F1F680", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601282F token=0x601282F RVA=0xF1F680");
        }
    }

    [Token(Token = "0x2003063")]
    public sealed class QuestItemInNonQuestStashError : InventoryError
    {
        [Token(Token = "0x400FDCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x6012830")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public QuestItemInNonQuestStashError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012830 token=0x6012830 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012831")]
        [Address(RVA = "0x115F830", Offset = "0x115E230", VA = "0x18115F830", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012831 token=0x6012831 RVA=0x115F830");
        }

        [Token(Token = "0x6012832")]
        [Address(RVA = "0xF1F680", Offset = "0xF1E080", VA = "0x180F1F680", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012832 token=0x6012832 RVA=0xF1F680");
        }
    }

    [Token(Token = "0x2003064")]
    public sealed class AddCountError : InventoryError
    {
        [Token(Token = "0x400FDCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400FDD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly ItemAddress Location;

        [Token(Token = "0x400FDD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly int MaxAllowedCount;

        [Token(Token = "0x6012833")]
        [Address(RVA = "0x108BDD0", Offset = "0x108A7D0", VA = "0x18108BDD0")]
        public AddCountError(Item item, ItemAddress location, int maxAllowedCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012833 token=0x6012833 RVA=0x108BDD0");
        }

        [Token(Token = "0x6012834")]
        [Address(RVA = "0x115F8C0", Offset = "0x115E2C0", VA = "0x18115F8C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012834 token=0x6012834 RVA=0x115F8C0");
        }
    }

    [Token(Token = "0x2003065")]
    public sealed class ResizeError : InventoryError
    {
        [Token(Token = "0x400FDD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400FDD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Item ConflictingItem;

        [Token(Token = "0x400FDD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly ItemAddress To;

        [Token(Token = "0x400FDD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public readonly IntVec2 NewSize;

        [Token(Token = "0x6012835")]
        [Address(RVA = "0x115FAC0", Offset = "0x115E4C0", VA = "0x18115FAC0")]
        public ResizeError(Item item, Item conflictingItem, ItemAddress to, IntVec2 newSize)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012835 token=0x6012835 RVA=0x115FAC0");
        }

        [Token(Token = "0x6012836")]
        [Address(RVA = "0x115FC30", Offset = "0x115E630", VA = "0x18115FC30", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012836 token=0x6012836 RVA=0x115FC30");
        }

        [Token(Token = "0x6012837")]
        [Address(RVA = "0x115FCC0", Offset = "0x115E6C0", VA = "0x18115FCC0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012837 token=0x6012837 RVA=0x115FCC0");
        }
    }

    [Token(Token = "0x2003066")]
    private sealed class ItemLockSameStateError : InventoryError
    {
        [Token(Token = "0x400FDD6")]
        private const string ITEM_ALREADY_UNLOCKED_ERROR = "InventoryErrors/PinLock/ItemAlreadyUnlocked{0}";

        [Token(Token = "0x400FDD7")]
        private const string ITEM_ALREADY_PINNED_ERROR = "InventoryErrors/PinLock/ItemAlreadyPinned{0}";

        [Token(Token = "0x400FDD8")]
        private const string ITEM_ALREADY_LOCKED_ERROR = "InventoryErrors/PinLock/ItemAlreadyLocked{0}";

        [Token(Token = "0x400FDD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400FDDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly EItemPinLockState _state;

        [Token(Token = "0x6012838")]
        [Address(RVA = "0x1085B60", Offset = "0x1084560", VA = "0x181085B60")]
        public ItemLockSameStateError(Item item, EItemPinLockState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012838 token=0x6012838 RVA=0x1085B60");
        }

        [Token(Token = "0x6012839")]
        [Address(RVA = "0x115FE00", Offset = "0x115E800", VA = "0x18115FE00", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012839 token=0x6012839 RVA=0x115FE00");
        }
    }

    [Token(Token = "0x2003067")]
    private sealed class ItemLockWrongContainerError : InventoryError
    {
        [Token(Token = "0x400FDDB")]
        private const string ITEM_IN_WRONG_CONTAINER_LOCK_ERROR = "InventoryErrors/PinLock/ItemLockInWrongContainer";

        [Token(Token = "0x400FDDC")]
        private const string ITEM_IN_WRONG_CONTAINER_PIN_ERROR = "InventoryErrors/PinLock/ItemPinInWrongContainer";

        [Token(Token = "0x400FDDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly EItemPinLockState _state;

        [Token(Token = "0x601283A")]
        [Address(RVA = "0x1082AB0", Offset = "0x10814B0", VA = "0x181082AB0")]
        public ItemLockWrongContainerError(EItemPinLockState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601283A token=0x601283A RVA=0x1082AB0");
        }

        [Token(Token = "0x601283B")]
        [Address(RVA = "0x115FFC0", Offset = "0x115E9C0", VA = "0x18115FFC0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601283B token=0x601283B RVA=0x115FFC0");
        }
    }

    [Token(Token = "0x2003068")]
    public sealed class ItemManuallyLockedError : InventoryError
    {
        [Token(Token = "0x400FDDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x601283C")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public ItemManuallyLockedError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601283C token=0x601283C RVA=0xCC7F00");
        }

        [Token(Token = "0x601283D")]
        [Address(RVA = "0x1160110", Offset = "0x115EB10", VA = "0x181160110", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601283D token=0x601283D RVA=0x1160110");
        }

        [Token(Token = "0x601283E")]
        [Address(RVA = "0x11601A0", Offset = "0x115EBA0", VA = "0x1811601A0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601283E token=0x601283E RVA=0x11601A0");
        }
    }

    [Token(Token = "0x2003069")]
    public sealed class ContainerWithLockedItemError : InventoryError
    {
        [Token(Token = "0x400FDDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly CompoundItem _container;

        [Token(Token = "0x400FDE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly Item _lockedItem;

        [Token(Token = "0x601283F")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public ContainerWithLockedItemError(CompoundItem container, Item lockedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601283F token=0x601283F RVA=0x106FBB0");
        }

        [Token(Token = "0x6012840")]
        [Address(RVA = "0x1160240", Offset = "0x115EC40", VA = "0x181160240", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012840 token=0x6012840 RVA=0x1160240");
        }

        [Token(Token = "0x6012841")]
        [Address(RVA = "0x11602D0", Offset = "0x115ECD0", VA = "0x1811602D0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012841 token=0x6012841 RVA=0x11602D0");
        }
    }

    [Token(Token = "0x200306A")]
    public sealed class ItemCycleError : InventoryError
    {
        [Token(Token = "0x400FDE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400FDE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly ItemAddress To;

        [Token(Token = "0x6012842")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public ItemCycleError(Item item, ItemAddress to)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012842 token=0x6012842 RVA=0x106FBB0");
        }

        [Token(Token = "0x6012843")]
        [Address(RVA = "0x11603C0", Offset = "0x115EDC0", VA = "0x1811603C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012843 token=0x6012843 RVA=0x11603C0");
        }

        [Token(Token = "0x6012844")]
        [Address(RVA = "0x1160450", Offset = "0x115EE50", VA = "0x181160450", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012844 token=0x6012844 RVA=0x1160450");
        }
    }

    [Token(Token = "0x200306B")]
    public sealed class SecureContainerPerkRestrictionError : InventoryError
    {
        [Token(Token = "0x400FDE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Item _item;

        [Token(Token = "0x400FDE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly ItemAddress _to;

        [Token(Token = "0x400FDE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly string _localizationKey;

        [Token(Token = "0x6012845")]
        [Address(RVA = "0x1081490", Offset = "0x107FE90", VA = "0x181081490")]
        public SecureContainerPerkRestrictionError(Item item, ItemAddress to, string localizationKey)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012845 token=0x6012845 RVA=0x1081490");
        }

        [Token(Token = "0x6012846")]
        [Address(RVA = "0x11604F0", Offset = "0x115EEF0", VA = "0x1811604F0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012846 token=0x6012846 RVA=0x11604F0");
        }

        [Token(Token = "0x6012847")]
        [Address(RVA = "0x1160580", Offset = "0x115EF80", VA = "0x181160580", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012847 token=0x6012847 RVA=0x1160580");
        }
    }

    [Token(Token = "0x200306C")]
    public sealed class CountLimitError : InventoryError
    {
        [Token(Token = "0x400FDE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x400FDE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly int Limit;

        [Token(Token = "0x400FDE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public readonly int AvailableCount;

        [Token(Token = "0x6012848")]
        [Address(RVA = "0x1091900", Offset = "0x1090300", VA = "0x181091900")]
        public CountLimitError(Item item, int limit, int availableCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012848 token=0x6012848 RVA=0x1091900");
        }

        [Token(Token = "0x6012849")]
        [Address(RVA = "0x1160600", Offset = "0x115F000", VA = "0x181160600", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012849 token=0x6012849 RVA=0x1160600");
        }

        [Token(Token = "0x601284A")]
        [Address(RVA = "0x1160720", Offset = "0x115F120", VA = "0x181160720", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601284A token=0x601284A RVA=0x1160720");
        }
    }

    [Token(Token = "0x200306D")]
    public sealed class InstallToFoldedError : InventoryError
    {
        [Token(Token = "0x400FDE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x601284B")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public InstallToFoldedError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601284B token=0x601284B RVA=0xCC7F00");
        }

        [Token(Token = "0x601284C")]
        [Address(RVA = "0x1160840", Offset = "0x115F240", VA = "0x181160840", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601284C token=0x601284C RVA=0x1160840");
        }

        [Token(Token = "0x601284D")]
        [Address(RVA = "0x11608D0", Offset = "0x115F2D0", VA = "0x1811608D0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601284D token=0x601284D RVA=0x11608D0");
        }
    }

    [Token(Token = "0x200306E")]
    public sealed class TryLootUnmovableError : InventoryError
    {
        [Token(Token = "0x400FDEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x601284E")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public TryLootUnmovableError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601284E token=0x601284E RVA=0xCC7F00");
        }

        [Token(Token = "0x601284F")]
        [Address(RVA = "0x11609C0", Offset = "0x115F3C0", VA = "0x1811609C0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601284F token=0x601284F RVA=0x11609C0");
        }

        [Token(Token = "0x6012850")]
        [Address(RVA = "0x1160A70", Offset = "0x115F470", VA = "0x181160A70", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012850 token=0x6012850 RVA=0x1160A70");
        }
    }

    [Token(Token = "0x200306F")]
    [Flags]
    public enum EMoveItemOrder
    {
        [Token(Token = "0x400FDEC")]
        TryMerge = 1,

        [Token(Token = "0x400FDED")]
        TryTransfer = 3,

        [Token(Token = "0x400FDEE")]
        PrioritizeParent = 4,

        [Token(Token = "0x400FDEF")]
        PrioritizeTargetsOrder = 8,

        [Token(Token = "0x400FDF0")]
        IgnoreItemParent = 0x10,

        [Token(Token = "0x400FDF1")]
        TryEquip = 0x20,

        [Token(Token = "0x400FDF2")]
        MoveToAnotherSide = TryTransfer | PrioritizeTargetsOrder,

        [Token(Token = "0x400FDF3")]
        UnloadAmmo = MoveToAnotherSide | PrioritizeParent,

        [Token(Token = "0x400FDF4")]
        Apply = TryTransfer | IgnoreItemParent,

        [Token(Token = "0x400FDF5")]
        PickUp = Apply | TryEquip,

        [Token(Token = "0x400FDF6")]
        UnloadWeapon = 0xC,

        [Token(Token = "0x400FDF7")]
        ForcePush = TryMerge | PrioritizeTargetsOrder | IgnoreItemParent,
    }

    [Token(Token = "0x2003070")]
    public enum EPinLockPermission
    {
        [Token(Token = "0x400FDF9")]
        ProhibitedAll,

        [Token(Token = "0x400FDFA")]
        ChildrenAllowed,

        [Token(Token = "0x400FDFB")]
        AllowedAll,
    }

    [Token(Token = "0x2003071")]
    public enum EResizeAction
    {
        [Token(Token = "0x400FDFD")]
        Addition,

        [Token(Token = "0x400FDFE")]
        Removal,

        [Token(Token = "0x400FDFF")]
        Fold,

        [Token(Token = "0x400FE00")]
        Unfold,
    }

    [Serializable]
    [Token(Token = "0x2003072")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FE01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FE02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<IContainer, bool> _003C_003E9__27_2;

        [Token(Token = "0x400FE03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__28_0;

        [Token(Token = "0x400FE04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<StackableItem, bool> _003C_003E9__28_4;

        [Token(Token = "0x400FE05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__42_0;

        [Token(Token = "0x400FE06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Mod, bool> _003C_003E9__57_0;

        [Token(Token = "0x400FE07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Slot, bool> _003C_003E9__87_1;

        [Token(Token = "0x400FE08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Slot, IEnumerable<Item>> _003C_003E9__87_2;

        [Token(Token = "0x400FE09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Item, bool> _003C_003E9__87_3;

        [Token(Token = "0x400FE0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<Grid, IEnumerable<Item>> _003C_003E9__89_0;

        [Token(Token = "0x400FE0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<Item, bool> _003C_003E9__89_1;

        [Token(Token = "0x400FE0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<Item, bool> _003C_003E9__93_1;

        [Token(Token = "0x400FE0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<Item, MongoID> _003C_003E9__93_2;

        [Token(Token = "0x400FE0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<Item, int> _003C_003E9__96_1;

        [Token(Token = "0x400FE0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<Item, bool> _003C_003E9__97_0;

        [Token(Token = "0x400FE10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Func<Item, float> _003C_003E9__97_1;

        [Token(Token = "0x400FE11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Func<Item, bool> _003C_003E9__97_2;

        [Token(Token = "0x400FE12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Func<Item, int> _003C_003E9__97_4;

        [Token(Token = "0x400FE13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<Item, int> _003C_003E9__97_5;

        [Token(Token = "0x400FE14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public static Func<Item, bool> _003C_003E9__97_6;

        [Token(Token = "0x400FE15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public static Func<Item, bool> _003C_003E9__97_7;

        [Token(Token = "0x400FE16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public static Func<Item, int> _003C_003E9__97_8;

        [Token(Token = "0x400FE17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public static Func<Item, bool> _003C_003E9__97_10;

        [Token(Token = "0x400FE18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public static Func<IItemComponent, bool> _003C_003E9__102_1;

        [Token(Token = "0x400FE19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public static Func<Item, bool> _003C_003E9__102_0;

        [Token(Token = "0x400FE1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public static Func<Item, bool> _003C_003E9__103_1;

        [Token(Token = "0x400FE1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public static Func<Item, Item> _003C_003E9__104_1;

        [Token(Token = "0x400FE1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        public static Func<Item, ItemAddress> _003C_003E9__104_2;

        [Token(Token = "0x400FE1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        public static Func<Item, Item> _003C_003E9__104_4;

        [Token(Token = "0x400FE1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        public static Func<Item, ItemAddress> _003C_003E9__104_5;

        [Token(Token = "0x6012851")]
        [Address(RVA = "0x1160B90", Offset = "0x115F590", VA = "0x181160B90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012851 token=0x6012851 RVA=0x1160B90");
        }

        [Token(Token = "0x6012852")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012852 token=0x6012852 RVA=0x6C2000");
        }

        [Token(Token = "0x6012853")]
        [Address(RVA = "0x1160C30", Offset = "0x115F630", VA = "0x181160C30")]
        internal bool _003CQuickFindAppropriatePlace_003Eb__27_2(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012853 token=0x6012853 RVA=0x1160C30");
        }

        [Token(Token = "0x6012854")]
        [Address(RVA = "0x1160CE0", Offset = "0x115F6E0", VA = "0x181160CE0")]
        internal IEnumerable<Item> _003CTryFindMergeableItem_003Eb__28_0(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012854 token=0x6012854 RVA=0x1160CE0");
        }

        [Token(Token = "0x6012855")]
        [Address(RVA = "0x1160D30", Offset = "0x115F730", VA = "0x181160D30")]
        internal bool _003CTryFindMergeableItem_003Eb__28_4(StackableItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012855 token=0x6012855 RVA=0x1160D30");
        }

        [Token(Token = "0x6012856")]
        [Address(RVA = "0x1160D70", Offset = "0x115F770", VA = "0x181160D70")]
        internal IEnumerable<Item> _003CUnbindItems_003Eb__42_0(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012856 token=0x6012856 RVA=0x1160D70");
        }

        [Token(Token = "0x6012857")]
        [Address(RVA = "0x1160DC0", Offset = "0x115F7C0", VA = "0x181160DC0")]
        internal bool _003CAdd_003Eb__57_0(Mod x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012857 token=0x6012857 RVA=0x1160DC0");
        }

        [Token(Token = "0x6012858")]
        [Address(RVA = "0x7E4910", Offset = "0x7E3310", VA = "0x1807E4910")]
        internal bool _003CPurchaseTraderService_003Eb__87_1(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012858 token=0x6012858 RVA=0x7E4910");
        }

        [Token(Token = "0x6012859")]
        [Address(RVA = "0x7E4950", Offset = "0x7E3350", VA = "0x1807E4950")]
        internal IEnumerable<Item> _003CPurchaseTraderService_003Eb__87_2(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012859 token=0x6012859 RVA=0x7E4950");
        }

        [Token(Token = "0x601285A")]
        [Address(RVA = "0x1160E20", Offset = "0x115F820", VA = "0x181160E20")]
        internal bool _003CPurchaseTraderService_003Eb__87_3(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601285A token=0x601285A RVA=0x1160E20");
        }

        [Token(Token = "0x601285B")]
        [Address(RVA = "0x1160EA0", Offset = "0x115F8A0", VA = "0x181160EA0")]
        internal IEnumerable<Item> _003CSort_003Eb__89_0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601285B token=0x601285B RVA=0x1160EA0");
        }

        [Token(Token = "0x601285C")]
        [Address(RVA = "0x1160F10", Offset = "0x115F910", VA = "0x181160F10")]
        internal bool _003CSort_003Eb__89_1(Item gridItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601285C token=0x601285C RVA=0x1160F10");
        }

        [Token(Token = "0x601285D")]
        [Address(RVA = "0x1160F30", Offset = "0x115F930", VA = "0x181160F30")]
        internal bool _003CGetItemsForAddress_003Eb__93_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601285D token=0x601285D RVA=0x1160F30");
        }

        [Token(Token = "0x601285E")]
        [Address(RVA = "0x1113480", Offset = "0x1111E80", VA = "0x181113480")]
        internal MongoID _003CGetItemsForAddress_003Eb__93_2(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601285E token=0x601285E RVA=0x1113480");
        }

        [Token(Token = "0x601285F")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CTransferContent_003Eb__96_1(Item stackItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601285F token=0x601285F RVA=0x768970");
        }

        [Token(Token = "0x6012860")]
        [Address(RVA = "0x1160FD0", Offset = "0x115F9D0", VA = "0x181160FD0")]
        internal bool _003CSortUserItems_003Eb__97_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012860 token=0x6012860 RVA=0x1160FD0");
        }

        [Token(Token = "0x6012861")]
        [Address(RVA = "0x1161030", Offset = "0x115FA30", VA = "0x181161030")]
        internal float _003CSortUserItems_003Eb__97_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012861 token=0x6012861 RVA=0x1161030");
        }

        [Token(Token = "0x6012862")]
        [Address(RVA = "0x11610A0", Offset = "0x115FAA0", VA = "0x1811610A0")]
        internal bool _003CSortUserItems_003Eb__97_2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012862 token=0x6012862 RVA=0x11610A0");
        }

        [Token(Token = "0x6012863")]
        [Address(RVA = "0x11610D0", Offset = "0x115FAD0", VA = "0x1811610D0")]
        internal int _003CSortUserItems_003Eb__97_4(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012863 token=0x6012863 RVA=0x11610D0");
        }

        [Token(Token = "0x6012864")]
        [Address(RVA = "0x1161150", Offset = "0x115FB50", VA = "0x181161150")]
        internal int _003CSortUserItems_003Eb__97_5(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012864 token=0x6012864 RVA=0x1161150");
        }

        [Token(Token = "0x6012865")]
        [Address(RVA = "0x11610A0", Offset = "0x115FAA0", VA = "0x1811610A0")]
        internal bool _003CSortUserItems_003Eb__97_6(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012865 token=0x6012865 RVA=0x11610A0");
        }

        [Token(Token = "0x6012866")]
        [Address(RVA = "0x11610A0", Offset = "0x115FAA0", VA = "0x1811610A0")]
        internal bool _003CSortUserItems_003Eb__97_7(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012866 token=0x6012866 RVA=0x11610A0");
        }

        [Token(Token = "0x6012867")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CSortUserItems_003Eb__97_8(Item itemStack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012867 token=0x6012867 RVA=0x768970");
        }

        [Token(Token = "0x6012868")]
        [Address(RVA = "0x11610A0", Offset = "0x115FAA0", VA = "0x1811610A0")]
        internal bool _003CSortUserItems_003Eb__97_10(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012868 token=0x6012868 RVA=0x11610A0");
        }

        [Token(Token = "0x6012869")]
        [Address(RVA = "0x11611A0", Offset = "0x115FBA0", VA = "0x1811611A0")]
        internal bool _003CTransferItemsFromPreset_003Eb__102_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012869 token=0x6012869 RVA=0x11611A0");
        }

        [Token(Token = "0x601286A")]
        [Address(RVA = "0x1161320", Offset = "0x115FD20", VA = "0x181161320")]
        internal bool _003CTransferItemsFromPreset_003Eb__102_1(IItemComponent component)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601286A token=0x601286A RVA=0x1161320");
        }

        [Token(Token = "0x601286B")]
        [Address(RVA = "0x1161370", Offset = "0x115FD70", VA = "0x181161370")]
        internal bool _003CFindUserItems_003Eb__103_1(Item availableItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601286B token=0x601286B RVA=0x1161370");
        }

        [Token(Token = "0x601286C")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal Item _003CSwapEquipment_003Eb__104_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601286C token=0x601286C RVA=0x7BF0C0");
        }

        [Token(Token = "0x601286D")]
        [Address(RVA = "0x1161390", Offset = "0x115FD90", VA = "0x181161390")]
        internal ItemAddress _003CSwapEquipment_003Eb__104_2(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601286D token=0x601286D RVA=0x1161390");
        }

        [Token(Token = "0x601286E")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal Item _003CSwapEquipment_003Eb__104_4(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601286E token=0x601286E RVA=0x7BF0C0");
        }

        [Token(Token = "0x601286F")]
        [Address(RVA = "0x1161390", Offset = "0x115FD90", VA = "0x181161390")]
        internal ItemAddress _003CSwapEquipment_003Eb__104_5(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601286F token=0x601286F RVA=0x1161390");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003073")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass100_0
    {
        [Token(Token = "0x400FE1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Dictionary<string, int> parts;
    }

    [Token(Token = "0x2003074")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass103_0
    {
        [Token(Token = "0x400FE20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item presetItem;

        [Token(Token = "0x6012870")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass103_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012870 token=0x6012870 RVA=0x6C2000");
        }

        [Token(Token = "0x6012871")]
        [Address(RVA = "0x11613B0", Offset = "0x115FDB0", VA = "0x1811613B0")]
        internal bool _003CFindUserItems_003Eb__0(Item availableItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012871 token=0x6012871 RVA=0x11613B0");
        }
    }

    [Token(Token = "0x2003075")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass104_0
    {
        [Token(Token = "0x400FE21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IEnumerable<string> ignoreSlotsList;

        [Token(Token = "0x6012872")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass104_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012872 token=0x6012872 RVA=0x6C2000");
        }

        [Token(Token = "0x6012873")]
        [Address(RVA = "0x11614F0", Offset = "0x115FEF0", VA = "0x1811614F0")]
        internal bool _003CSwapEquipment_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012873 token=0x6012873 RVA=0x11614F0");
        }

        [Token(Token = "0x6012874")]
        [Address(RVA = "0x11615C0", Offset = "0x115FFC0", VA = "0x1811615C0")]
        internal bool _003CSwapEquipment_003Eb__3(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012874 token=0x6012874 RVA=0x11615C0");
        }
    }

    [Token(Token = "0x2003076")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass104_1
    {
        [Token(Token = "0x400FE22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string containerId;

        [Token(Token = "0x6012875")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass104_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012875 token=0x6012875 RVA=0x6C2000");
        }

        [Token(Token = "0x6012876")]
        [Address(RVA = "0x1161690", Offset = "0x1160090", VA = "0x181161690")]
        internal bool _003CSwapEquipment_003Eb__6(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012876 token=0x6012876 RVA=0x1161690");
        }
    }

    [Token(Token = "0x2003077")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x400FE23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x400FE24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemController controller;

        [Token(Token = "0x400FE25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Error noActionsError;

        [Token(Token = "0x400FE26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Error noSpaceError;

        [Token(Token = "0x400FE27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EMoveItemOrder order;

        [Token(Token = "0x400FE28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public bool simulate;

        [Token(Token = "0x6012877")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012877 token=0x6012877 RVA=0x6C2000");
        }

        [Token(Token = "0x6012878")]
        [Address(RVA = "0x1161740", Offset = "0x1160140", VA = "0x181161740")]
        internal IEnumerable<IContainer> _003CQuickFindAppropriatePlace_003Eg__GetTargetContainers_007C0(CompoundItem compoundItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012878 token=0x6012878 RVA=0x1161740");
        }

        [Token(Token = "0x6012879")]
        [Address(RVA = "0x1161940", Offset = "0x1160340", VA = "0x181161940")]
        internal OperationResult<IItemOperationResult> _003CQuickFindAppropriatePlace_003Eg__CheckContainers_007C1(
            IEnumerable<IContainer> containersToPut
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012879 token=0x6012879 RVA=0x1161940");
        }
    }

    [Token(Token = "0x2003078")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x400FE29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item itemToMerge;

        [Token(Token = "0x400FE2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int overrideCount;

        [Token(Token = "0x601287A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601287A token=0x601287A RVA=0x6C2000");
        }

        [Token(Token = "0x601287B")]
        [Address(RVA = "0x11620C0", Offset = "0x1160AC0", VA = "0x1811620C0")]
        internal bool _003CTryFindMergeableItem_003Eb__1(StackableItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601287B token=0x601287B RVA=0x11620C0");
        }

        [Token(Token = "0x601287C")]
        [Address(RVA = "0x11620D0", Offset = "0x1160AD0", VA = "0x1811620D0")]
        internal bool _003CTryFindMergeableItem_003Eb__2(StackableItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601287C token=0x601287C RVA=0x11620D0");
        }

        [Token(Token = "0x601287D")]
        [Address(RVA = "0x1162210", Offset = "0x1160C10", VA = "0x181162210")]
        internal bool _003CTryFindMergeableItem_003Eb__3(StackableItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601287D token=0x601287D RVA=0x1162210");
        }

        [Token(Token = "0x601287E")]
        [Address(RVA = "0x1162280", Offset = "0x1160C80", VA = "0x181162280")]
        internal bool _003CTryFindMergeableItem_003Eb__5(StackableItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601287E token=0x601287E RVA=0x1162280");
        }
    }

    [Token(Token = "0x2003079")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x400FE2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x601287F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601287F token=0x601287F RVA=0x6C2000");
        }

        [Token(Token = "0x6012880")]
        [Address(RVA = "0x11622D0", Offset = "0x1160CD0", VA = "0x1811622D0")]
        internal bool _003CTryUnbindOneItem_003Eb__0(KeyValuePair<EBoundItem, Item> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012880 token=0x6012880 RVA=0x11622D0");
        }
    }

    [Token(Token = "0x200307A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass87_0
    {
        [Token(Token = "0x400FE2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string subServiceId;

        [Token(Token = "0x6012881")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass87_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012881 token=0x6012881 RVA=0x6C2000");
        }

        [Token(Token = "0x6012882")]
        [Address(RVA = "0x1162320", Offset = "0x1160D20", VA = "0x181162320")]
        internal bool _003CPurchaseTraderService_003Eb__0(SubService subService)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012882 token=0x6012882 RVA=0x1162320");
        }
    }

    [Token(Token = "0x200307B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass92_0
    {
        [Token(Token = "0x400FE2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CompoundItem oldStash;

        [Token(Token = "0x6012883")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass92_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012883 token=0x6012883 RVA=0x6C2000");
        }

        [Token(Token = "0x6012884")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CMoveExistingItemsToNewStash_003Eb__0(ContainerCollection containerCollection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012884 token=0x6012884 RVA=0xB01860");
        }
    }

    [Token(Token = "0x200307C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass92_1
    {
        [Token(Token = "0x400FE2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GridItemAddress _003ColdGridAddress_003E5__2;

        [Token(Token = "0x400FE2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SlotItemAddress _003ColdSlotAddress_003E5__3;

        [Token(Token = "0x6012885")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass92_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012885 token=0x6012885 RVA=0x6C2000");
        }

        [Token(Token = "0x6012886")]
        [Address(RVA = "0x1162390", Offset = "0x1160D90", VA = "0x181162390")]
        internal bool _003CMoveExistingItemsToNewStash_003Eb__1(Grid newGrid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012886 token=0x6012886 RVA=0x1162390");
        }

        [Token(Token = "0x6012887")]
        [Address(RVA = "0x1162400", Offset = "0x1160E00", VA = "0x181162400")]
        internal bool _003CMoveExistingItemsToNewStash_003Eb__2(Slot newSlot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012887 token=0x6012887 RVA=0x1162400");
        }
    }

    [Token(Token = "0x200307D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass93_0
    {
        [Token(Token = "0x400FE30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemAddress itemAddress;

        [Token(Token = "0x6012888")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass93_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012888 token=0x6012888 RVA=0x6C2000");
        }

        [Token(Token = "0x6012889")]
        [Address(RVA = "0x1162470", Offset = "0x1160E70", VA = "0x181162470")]
        internal bool _003CGetItemsForAddress_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012889 token=0x6012889 RVA=0x1162470");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200307E")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass96_0
    {
        [Token(Token = "0x400FE31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CompoundItem transferSource;

        [Token(Token = "0x400FE32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public InventoryController inventoryController;

        [Token(Token = "0x400FE33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool createFakeItems;

        [Token(Token = "0x400FE34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<Item> preAllocatedNotFoundItems;

        [Token(Token = "0x400FE35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<IOperationResult> operationResults;

        [Token(Token = "0x400FE36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<CompoundItem> transferContainers;

        [Token(Token = "0x400FE37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEnumerable<string> transferIgnoreSlotsList;
    }

    [Token(Token = "0x200307F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass96_1
    {
        [Token(Token = "0x400FE38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IAmmoContainer ammoContainer;

        [Token(Token = "0x400FE39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<IContainer, bool> _003C_003E9__2;

        [Token(Token = "0x601288A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass96_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601288A token=0x601288A RVA=0x6C2000");
        }

        [Token(Token = "0x601288B")]
        [Address(RVA = "0x11624E0", Offset = "0x1160EE0", VA = "0x1811624E0")]
        internal bool _003CTransferContent_003Eb__2(IContainer foundGrid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601288B token=0x601288B RVA=0x11624E0");
        }
    }

    [Token(Token = "0x2003080")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass96_2
    {
        [Token(Token = "0x400FE3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Slot presetSlot;

        [Token(Token = "0x601288C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass96_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601288C token=0x601288C RVA=0x6C2000");
        }

        [Token(Token = "0x601288D")]
        [Address(RVA = "0xB7C140", Offset = "0xB7AB40", VA = "0x180B7C140")]
        internal bool _003CTransferContent_003Eb__3(Slot foundSlot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601288D token=0x601288D RVA=0xB7C140");
        }
    }

    [Token(Token = "0x2003081")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass96_3
    {
        [Token(Token = "0x400FE3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Grid presetGrid;

        [Token(Token = "0x400FE3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<Grid, bool> _003C_003E9__4;

        [Token(Token = "0x601288E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass96_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601288E token=0x601288E RVA=0x6C2000");
        }

        [Token(Token = "0x601288F")]
        [Address(RVA = "0x11625B0", Offset = "0x1160FB0", VA = "0x1811625B0")]
        internal bool _003CTransferContent_003Eb__4(Grid foundGrid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601288F token=0x601288F RVA=0x11625B0");
        }
    }

    [Token(Token = "0x2003082")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass97_0
    {
        [Token(Token = "0x400FE3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item presetItem;

        [Token(Token = "0x6012890")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass97_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012890 token=0x6012890 RVA=0x6C2000");
        }

        [Token(Token = "0x6012891")]
        [Address(RVA = "0x1162620", Offset = "0x1161020", VA = "0x181162620")]
        internal bool _003CSortUserItems_003Eb__3(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012891 token=0x6012891 RVA=0x1162620");
        }

        [Token(Token = "0x6012892")]
        [Address(RVA = "0xD16690", Offset = "0xD15090", VA = "0x180D16690")]
        internal bool _003CSortUserItems_003Eb__9(Item itemStack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012892 token=0x6012892 RVA=0xD16690");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003083")]
    [CompilerGenerated]
    private struct _003CQuickEmptyContainer_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x400FE3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FE3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Option> _003C_003Et__builder;

        [Token(Token = "0x400FE40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ContainerCollection container;

        [Token(Token = "0x400FE41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryController controller;

        [Token(Token = "0x400FE42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEnumerable<CompoundItem> targetItems;

        [Token(Token = "0x400FE43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EMoveItemOrder order;

        [Token(Token = "0x400FE44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<IContainer> _003C_003E7__wrap1;

        [Token(Token = "0x400FE45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private IContainer _003CsubContainer_003E5__3;

        [Token(Token = "0x400FE46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6012893")]
        [Address(RVA = "0x1162660", Offset = "0x1161060", VA = "0x181162660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012893 token=0x6012893 RVA=0x1162660");
        }

        [Token(Token = "0x6012894")]
        [Address(RVA = "0x1162F20", Offset = "0x1161920", VA = "0x181162F20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012894 token=0x6012894 RVA=0x1162F20");
        }
    }

    [Token(Token = "0x400FDBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly List<FoldableComponent> CanFoldBuffer;

    [Token(Token = "0x60127B7")]
    [Address(RVA = "0x113F440", Offset = "0x113DE40", VA = "0x18113F440")]
    [AsyncStateMachine(typeof(_003CQuickEmptyContainer_003Ed__26))]
    public static Task<Option> QuickEmptyContainer(
        ContainerCollection container,
        IEnumerable<CompoundItem> targetItems,
        EMoveItemOrder order,
        InventoryController controller
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127B7 token=0x60127B7 RVA=0x113F440");
    }

    [Token(Token = "0x60127B8")]
    [Address(RVA = "0x113F6B0", Offset = "0x113E0B0", VA = "0x18113F6B0")]
    public static OperationResult<IItemOperationResult> QuickFindAppropriatePlace(
        Item item,
        ItemController controller,
        IEnumerable<CompoundItem> targets,
        EMoveItemOrder order,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127B8 token=0x60127B8 RVA=0x113F6B0");
    }

    [Token(Token = "0x60127B9")]
    [Address(RVA = "0x11401E0", Offset = "0x113EBE0", VA = "0x1811401E0")]
    private static bool TryFindMergeableItem(
        IEnumerable<IContainer> containersToPut,
        Item itemToMerge,
        out StackableItem mergeableItem,
        int overrideCount = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127B9 token=0x60127B9 RVA=0x11401E0");
    }

    [Token(Token = "0x60127BA")]
    [Address(RVA = "0x1140780", Offset = "0x113F180", VA = "0x181140780")]
    public static Option<bool> DestinationCheck(ItemAddress fromAddress, ItemAddress to, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127BA token=0x60127BA RVA=0x1140780");
    }

    [Token(Token = "0x60127BB")]
    [Address(RVA = "0x1140DA0", Offset = "0x113F7A0", VA = "0x181140DA0")]
    private static bool GetBackpacksDeep(Item item, ItemAddress toAddress, out int deep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127BB token=0x60127BB RVA=0x1140DA0");
    }

    [Token(Token = "0x60127BC")]
    [Address(RVA = "0x1141090", Offset = "0x113FA90", VA = "0x181141090")]
    private static int GetBackpackChildDeepRecursive(Backpack backpack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127BC token=0x60127BC RVA=0x1141090");
    }

    [Token(Token = "0x60127BD")]
    [Address(RVA = "0x1141420", Offset = "0x113FE20", VA = "0x181141420")]
    public static Option<bool> CheckMoveIgnoringTargetItem(Item item, Slot toSlot, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127BD token=0x60127BD RVA=0x1141420");
    }

    [Token(Token = "0x60127BE")]
    [Address(RVA = "0x11417E0", Offset = "0x11401E0", VA = "0x1811417E0")]
    private static Option<None> MovePathCheck(Item item, ItemAddress to, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127BE token=0x60127BE RVA=0x11417E0");
    }

    [Token(Token = "0x60127BF")]
    [Address(RVA = "0x1142120", Offset = "0x1140B20", VA = "0x181142120")]
    private static IContainer TryGetCanPutIntoDuringTheRaidComponent(ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127BF token=0x60127BF RVA=0x1142120");
    }

    [Token(Token = "0x60127C0")]
    [Address(RVA = "0x1142230", Offset = "0x1140C30", VA = "0x181142230")]
    private static bool CheckContains(IContainer parent, IContainer child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C0 token=0x60127C0 RVA=0x1142230");
    }

    [Token(Token = "0x60127C1")]
    [Address(RVA = "0x11422F0", Offset = "0x1140CF0", VA = "0x1811422F0")]
    public static OperationResult<MoveResult> Move(Item item, ItemAddress to, ItemController itemController, bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C1 token=0x60127C1 RVA=0x11422F0");
    }

    [Token(Token = "0x60127C2")]
    [Address(RVA = "0x11437E0", Offset = "0x11421E0", VA = "0x1811437E0")]
    public static OperationResult<QuestAcceptResult> AcceptQuest(Quest quest, QuestController questController, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C2 token=0x60127C2 RVA=0x11437E0");
    }

    [Token(Token = "0x60127C3")]
    public static OperationResult<ConditionalFinishResult<TConditional>> FinishConditional<TConditional>(
        TConditional conditional,
        ItemController itemController,
        ConditionalController<TConditional> conditionalController,
        bool simulate
    )
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C3 token=0x60127C3 RVA=unavailable");
    }

    [Token(Token = "0x60127C4")]
    private static void ValidateQuestRewardSlotId<TConditional>(TConditional quest)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C4 token=0x60127C4 RVA=unavailable");
    }

    [Token(Token = "0x60127C5")]
    [Address(RVA = "0x1143AC0", Offset = "0x11424C0", VA = "0x181143AC0")]
    private static void TryUnbindOneItem(
        InventoryController controller,
        Item item,
        [NotNull] in List<UnbindResult> unbindResults,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C5 token=0x60127C5 RVA=0x1143AC0");
    }

    [Token(Token = "0x60127C6")]
    [Address(RVA = "0x1143D70", Offset = "0x1142770", VA = "0x181143D70")]
    public static void TryUnbindItems(
        ItemController itemController,
        Item item,
        [NotNull] in List<UnbindResult> unbindResults,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C6 token=0x60127C6 RVA=0x1143D70");
    }

    [Token(Token = "0x60127C7")]
    [Address(RVA = "0x1143E40", Offset = "0x1142840", VA = "0x181143E40")]
    private static void UnbindItems(InventoryController controller, Item item, [NotNull] in List<UnbindResult> unbindResults, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C7 token=0x60127C7 RVA=0x1143E40");
    }

    [Token(Token = "0x60127C8")]
    [Address(RVA = "0x1144230", Offset = "0x1142C30", VA = "0x181144230")]
    private static void ResetTags(Item item, [NotNull] in List<SetTagResult> setTagResults, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C8 token=0x60127C8 RVA=0x1144230");
    }

    [Token(Token = "0x60127C9")]
    [Address(RVA = "0x11445F0", Offset = "0x1142FF0", VA = "0x1811445F0")]
    private static void ResetSingleTag(TagComponent tag, [NotNull] in List<SetTagResult> setTagResults, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127C9 token=0x60127C9 RVA=0x11445F0");
    }

    [Token(Token = "0x60127CA")]
    [Address(RVA = "0x1144740", Offset = "0x1143140", VA = "0x181144740")]
    private static Option<None> CheckCycle(Item item, ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127CA token=0x60127CA RVA=0x1144740");
    }

    [Token(Token = "0x60127CB")]
    [Address(RVA = "0x11449C0", Offset = "0x11433C0", VA = "0x1811449C0")]
    public static Option CheckItemForLocked(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127CB token=0x60127CB RVA=0x11449C0");
    }

    [Token(Token = "0x60127CC")]
    [Address(RVA = "0x1144BD0", Offset = "0x11435D0", VA = "0x181144BD0")]
    private static Option CheckItemAddressForLocked(ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127CC token=0x60127CC RVA=0x1144BD0");
    }

    [Token(Token = "0x60127CD")]
    [Address(RVA = "0x1144DE0", Offset = "0x11437E0", VA = "0x181144DE0")]
    private static bool IsItemLocked(Item item, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127CD token=0x60127CD RVA=0x1144DE0");
    }

    [Token(Token = "0x60127CE")]
    [Address(RVA = "0x1145110", Offset = "0x1143B10", VA = "0x181145110")]
    private static bool CheckItemCountLimit(Item item, ItemAddress to, ItemController itemController, out CountLimitError limitError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127CE token=0x60127CE RVA=0x1145110");
    }

    [Token(Token = "0x60127CF")]
    [Address(RVA = "0x1145260", Offset = "0x1143C60", VA = "0x181145260")]
    public static OperationResult<AddResult> Add(Item item, ItemAddress to, ItemController itemController, bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127CF token=0x60127CF RVA=0x1145260");
    }

    [Token(Token = "0x60127D0")]
    [Address(RVA = "0x1145310", Offset = "0x1143D10", VA = "0x181145310")]
    public static OperationResult<AddResult> AddWithoutRestrictions(Item item, ItemAddress to, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D0 token=0x60127D0 RVA=0x1145310");
    }

    [Token(Token = "0x60127D1")]
    [Address(RVA = "0x11453B0", Offset = "0x1143DB0", VA = "0x1811453B0")]
    public static bool CheckMissingParts(Item item, ItemAddress to, ItemController itemController, out Slot.MissingVitalPartsError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D1 token=0x60127D1 RVA=0x11453B0");
    }

    [Token(Token = "0x60127D2")]
    [Address(RVA = "0x1145730", Offset = "0x1144130", VA = "0x181145730")]
    private static OperationResult<IDestroyResult> ChangeLimitsWithoutDestroy(
        Item item,
        int count,
        ItemAddress to,
        ItemController controller
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D2 token=0x60127D2 RVA=0x1145730");
    }

    [Token(Token = "0x60127D3")]
    [Address(RVA = "0x1145A80", Offset = "0x1144480", VA = "0x181145A80")]
    private static OperationResult<IDestroyResult> DestroyOverLimitAndChangeLimits(
        Item item,
        int count,
        [CanBeNull] ItemAddress to,
        ItemController itemController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D3 token=0x60127D3 RVA=0x1145A80");
    }

    [Token(Token = "0x60127D4")]
    [Address(RVA = "0x1145DF0", Offset = "0x11447F0", VA = "0x181145DF0")]
    public static IEnumerable<ItemsCount> DestroyOverLimit(Item item, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D4 token=0x60127D4 RVA=0x1145DF0");
    }

    [Token(Token = "0x60127D5")]
    [Address(RVA = "0x1146020", Offset = "0x1144A20", VA = "0x181146020")]
    private static OperationResult<IDestroyResult> DestroyOverLimit(
        Item item,
        int count,
        IAntiRMTItemController from,
        [CanBeNull] ItemAddress to,
        ItemController itemController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D5 token=0x60127D5 RVA=0x1146020");
    }

    [Token(Token = "0x60127D6")]
    [Address(RVA = "0x11466A0", Offset = "0x11450A0", VA = "0x1811466A0")]
    private static OperationResult<AddResult> Add(
        Item item,
        ItemAddress to,
        ItemController itemController,
        bool simulate,
        bool ignoreRestrictions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D6 token=0x60127D6 RVA=0x11466A0");
    }

    [Token(Token = "0x60127D7")]
    [Address(RVA = "0x1147AF0", Offset = "0x11464F0", VA = "0x181147AF0")]
    private static Option CheckOnMove(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D7 token=0x60127D7 RVA=0x1147AF0");
    }

    [Token(Token = "0x60127D8")]
    [Address(RVA = "0x1147C80", Offset = "0x1146680", VA = "0x181147C80")]
    public static OperationResult<ResizeResult> Resize_Helper(
        Item item,
        ItemAddress location,
        EResizeAction resizeAction,
        bool backwards,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D8 token=0x60127D8 RVA=0x1147C80");
    }

    [Token(Token = "0x60127D9")]
    [Address(RVA = "0x1148A90", Offset = "0x1147490", VA = "0x181148A90")]
    private static OperationResult<IContainerResizeResult> Resize(Item item, IntVec2 oldSize, IntVec2 newSize, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127D9 token=0x60127D9 RVA=0x1148A90");
    }

    [Token(Token = "0x60127DA")]
    [Address(RVA = "0x1148C00", Offset = "0x1147600", VA = "0x181148C00")]
    public static OperationResult<ThrowResult> Throw(Item item, ItemController itemController, bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127DA token=0x60127DA RVA=0x1148C00");
    }

    [Token(Token = "0x60127DB")]
    [Address(RVA = "0x1149330", Offset = "0x1147D30", VA = "0x181149330")]
    public static OperationResult<DiscardResult> DiscardWithoutRestrictions(Item item, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127DB token=0x60127DB RVA=0x1149330");
    }

    [Token(Token = "0x60127DC")]
    [Address(RVA = "0x11493C0", Offset = "0x1147DC0", VA = "0x1811493C0")]
    public static OperationResult<DiscardResult> Discard(Item item, ItemController itemController, bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127DC token=0x60127DC RVA=0x11493C0");
    }

    [Token(Token = "0x60127DD")]
    [Address(RVA = "0x1149460", Offset = "0x1147E60", VA = "0x181149460")]
    private static OperationResult<DiscardResult> Discard(Item item, ItemController itemController, bool ignoreRestrictions, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127DD token=0x60127DD RVA=0x1149460");
    }

    [Token(Token = "0x60127DE")]
    [Address(RVA = "0x11499F0", Offset = "0x11483F0", VA = "0x1811499F0")]
    public static ChangeVersionResult ChangeVersion(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127DE token=0x60127DE RVA=0x11499F0");
    }

    [Token(Token = "0x60127DF")]
    [Address(RVA = "0x1149AB0", Offset = "0x11484B0", VA = "0x181149AB0")]
    public static OperationResult<RemoveResult> Remove(Item item, ItemController itemController, bool simulate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127DF token=0x60127DF RVA=0x1149AB0");
    }

    [Token(Token = "0x60127E0")]
    [Address(RVA = "0x1149B50", Offset = "0x1148550", VA = "0x181149B50")]
    public static OperationResult<RemoveResult> RemoveWithoutRestrictions(Item item, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E0 token=0x60127E0 RVA=0x1149B50");
    }

    [Token(Token = "0x60127E1")]
    [Address(RVA = "0x1149BE0", Offset = "0x11485E0", VA = "0x181149BE0")]
    private static OperationResult<RemoveResult> Remove(Item item, ItemController itemController, bool simulate, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E1 token=0x60127E1 RVA=0x1149BE0");
    }

    [Token(Token = "0x60127E2")]
    [Address(RVA = "0x114A7E0", Offset = "0x11491E0", VA = "0x18114A7E0")]
    public static bool CanModifyItem(Item item, ItemAddress from, ItemController controller, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E2 token=0x60127E2 RVA=0x114A7E0");
    }

    [Token(Token = "0x60127E3")]
    [Address(RVA = "0x114ACB0", Offset = "0x11496B0", VA = "0x18114ACB0")]
    private static bool CanTransferTo(ItemAddress to, ItemController controller, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E3 token=0x60127E3 RVA=0x114ACB0");
    }

    [Token(Token = "0x60127E4")]
    [Address(RVA = "0x114B140", Offset = "0x1149B40", VA = "0x18114B140")]
    internal static bool TryGetSecureContainerPerkRestriction(Item item, ItemAddress to, out string errorKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E4 token=0x60127E4 RVA=0x114B140");
    }

    [Token(Token = "0x60127E5")]
    [Address(RVA = "0x114B510", Offset = "0x1149F10", VA = "0x18114B510")]
    public static OperationResult<SplitResult> SplitMax(
        Item item,
        int count,
        ItemAddress to,
        ItemController itemController,
        IDatabaseIdGenerator idGenerator,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E5 token=0x60127E5 RVA=0x114B510");
    }

    [Token(Token = "0x60127E6")]
    [Address(RVA = "0x114B970", Offset = "0x114A370", VA = "0x18114B970")]
    public static OperationResult<SplitResult> SplitExact(
        Item item,
        int count,
        ItemAddress to,
        ItemController itemController,
        IDatabaseIdGenerator idGenerator,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E6 token=0x60127E6 RVA=0x114B970");
    }

    [Token(Token = "0x60127E7")]
    [Address(RVA = "0x114C4D0", Offset = "0x114AED0", VA = "0x18114C4D0")]
    public static OperationResult<MergeResult> Merge(Item item, Item targetItem, ItemController itemController, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E7 token=0x60127E7 RVA=0x114C4D0");
    }

    [Token(Token = "0x60127E8")]
    [Address(RVA = "0x114CDA0", Offset = "0x114B7A0", VA = "0x18114CDA0")]
    public static OperationResult<TransferResult> TransferMax(
        Item item,
        Item targetItem,
        int count,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E8 token=0x60127E8 RVA=0x114CDA0");
    }

    [Token(Token = "0x60127E9")]
    [Address(RVA = "0x114CFE0", Offset = "0x114B9E0", VA = "0x18114CFE0")]
    public static OperationResult<TransferResult> TransferExact(
        Item item,
        int count,
        Item targetItem,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127E9 token=0x60127E9 RVA=0x114CFE0");
    }

    [Token(Token = "0x60127EA")]
    [Address(RVA = "0x114D270", Offset = "0x114BC70", VA = "0x18114D270")]
    public static OperationResult<SwapResult> Swap(
        Item item,
        ItemAddress toLocation,
        Item item1,
        ItemAddress toLocation1,
        ItemController itemController,
        bool simulate = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127EA token=0x60127EA RVA=0x114D270");
    }

    [Token(Token = "0x60127EB")]
    [Address(RVA = "0x114E8D0", Offset = "0x114D2D0", VA = "0x18114E8D0")]
    public static OperationResult<TransferResult> TransferMaxStackCount(
        Item source,
        Item target,
        int count,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127EB token=0x60127EB RVA=0x114E8D0");
    }

    [Token(Token = "0x60127EC")]
    private static Option<InternalSplitResult> Split<T>(T item, int count, IDatabaseIdGenerator idGenerator, ItemController itemController)
        where T : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127EC token=0x60127EC RVA=unavailable");
    }

    [Token(Token = "0x60127ED")]
    [Address(RVA = "0x114F860", Offset = "0x114E260", VA = "0x18114F860")]
    public static OperationResult<SplitToNowhereResult> SplitToNowhere(Item item, int count, ItemController itemController, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127ED token=0x60127ED RVA=0x114F860");
    }

    [Token(Token = "0x60127EE")]
    [Address(RVA = "0x114FC80", Offset = "0x114E680", VA = "0x18114FC80")]
    private static int GetMaxSplitCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127EE token=0x60127EE RVA=0x114FC80");
    }

    [Token(Token = "0x60127EF")]
    [Address(RVA = "0x114FCD0", Offset = "0x114E6D0", VA = "0x18114FCD0")]
    public static bool CanFold(Item item, out FoldableComponent foldable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127EF token=0x60127EF RVA=0x114FCD0");
    }

    [Token(Token = "0x60127F0")]
    [Address(RVA = "0x114FFD0", Offset = "0x114E9D0", VA = "0x18114FFD0")]
    public static OperationResult<FoldResult> Fold(FoldableComponent foldable, bool folded, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F0 token=0x60127F0 RVA=0x114FFD0");
    }

    [Token(Token = "0x60127F1")]
    [Address(RVA = "0x1150330", Offset = "0x114ED30", VA = "0x181150330")]
    public static OperationResult<RecodeResult> Recode(RecodableComponent recodable, bool encoded, string visitorId, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F1 token=0x60127F1 RVA=0x1150330");
    }

    [Token(Token = "0x60127F2")]
    [Address(RVA = "0x1150500", Offset = "0x114EF00", VA = "0x181150500")]
    public static OperationResult<PurchaseTraderServiceOperationResult> PurchaseTraderService(
        ETraderServiceType serviceType,
        string subServiceId,
        QuestController questController,
        InventoryController inventoryController,
        bool simulate,
        bool checkAvailability = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F2 token=0x60127F2 RVA=0x1150500");
    }

    [Token(Token = "0x60127F3")]
    [Address(RVA = "0x1153730", Offset = "0x1152130", VA = "0x181153730")]
    public static OperationResult<IItemOperationResult> ApplySingleItemToAddress(
        Item item,
        IDatabaseIdGenerator idGenerator,
        ItemController itemController,
        ItemAddress to
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F3 token=0x60127F3 RVA=0x1153730");
    }

    [Token(Token = "0x60127F4")]
    [Address(RVA = "0x1153AE0", Offset = "0x11524E0", VA = "0x181153AE0")]
    public static OperationResult<ApplySortItemsPositionResult> Sort(CompoundItem sortedItem, InventoryController controller, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F4 token=0x60127F4 RVA=0x1153AE0");
    }

    [Token(Token = "0x60127F5")]
    [Address(RVA = "0x1154AD0", Offset = "0x11534D0", VA = "0x181154AD0")]
    public static OperationResult<ITransferOrMergeResult> TransferOrMerge(
        Item item,
        Item targetItem,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F5 token=0x60127F5 RVA=0x1154AD0");
    }

    [Token(Token = "0x60127F6")]
    [Address(RVA = "0x1154D40", Offset = "0x1153740", VA = "0x181154D40")]
    public static void UpdateAreaStashes(
        Dictionary<EAreaType, HideoutAreaStashInfo> addedHideoutAreaStashes,
        InventoryController inventoryController,
        ItemFactory itemFactory
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F6 token=0x60127F6 RVA=0x1154D40");
    }

    [Token(Token = "0x60127F7")]
    [Address(RVA = "0x1155240", Offset = "0x1153C40", VA = "0x181155240")]
    private static void MoveExistingItemsToNewStash(ItemController inventoryController, CompoundItem oldStash, CompoundItem newStash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F7 token=0x60127F7 RVA=0x1155240");
    }

    [Token(Token = "0x60127F8")]
    [Address(RVA = "0x1155A30", Offset = "0x1154430", VA = "0x181155A30")]
    public static IEnumerable<Item> GetItemsForAddress(ItemAddress itemAddress, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F8 token=0x60127F8 RVA=0x1155A30");
    }

    [Token(Token = "0x60127F9")]
    [Address(RVA = "0x1155E80", Offset = "0x1154880", VA = "0x181155E80")]
    public static OperationResult<IOperationResult> EquipItemInSlot(
        Slot slot,
        Item item,
        InventoryController inventoryController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127F9 token=0x60127F9 RVA=0x1155E80");
    }

    [Token(Token = "0x60127FA")]
    [Address(RVA = "0x1156220", Offset = "0x1154C20", VA = "0x181156220")]
    private static Option<IEnumerable<IItemOperationResult>> EmptyContainer(
        Item item,
        IEnumerable<CompoundItem> to,
        ItemController inventoryController,
        [Optional] IEnumerable<string> ignoreSlotsList,
        EMoveItemOrder moveItemOrder = EMoveItemOrder.ForcePush,
        bool simulate = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127FA token=0x60127FA RVA=0x1156220");
    }

    [Token(Token = "0x60127FB")]
    [Address(RVA = "0x11568D0", Offset = "0x11552D0", VA = "0x1811568D0")]
    public static Option<IEnumerable<IOperationResult>> TransferContent(
        CompoundItem presetItem,
        CompoundItem toItem,
        IEnumerable<CompoundItem> transferContainers,
        CompoundItem transferSource,
        InventoryController inventoryController,
        [CanBeNull] List<Item> preAllocatedNotFoundItems,
        IEnumerable<string> transferIgnoreSlotsList,
        bool createFakeItems,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127FB token=0x60127FB RVA=0x11568D0");
    }

    [Token(Token = "0x60127FC")]
    [Address(RVA = "0x1157F00", Offset = "0x1156900", VA = "0x181157F00")]
    private static IEnumerable<Item> SortUserItems(Item presetItem, IEnumerable<Item> foundItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127FC token=0x60127FC RVA=0x1157F00");
    }

    [Token(Token = "0x60127FD")]
    [Address(RVA = "0x1158D50", Offset = "0x1157750", VA = "0x181158D50")]
    private static Dictionary<string, int> BuildSlotAttachmentCounts(CompoundItem rootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127FD token=0x60127FD RVA=0x1158D50");
    }

    [Token(Token = "0x60127FE")]
    [Address(RVA = "0x1159110", Offset = "0x1157B10", VA = "0x181159110")]
    private static bool AttachmentCountsEqual(IReadOnlyDictionary<string, int> left, IReadOnlyDictionary<string, int> right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127FE token=0x60127FE RVA=0x1159110");
    }

    [Token(Token = "0x60127FF")]
    [Address(RVA = "0x11594B0", Offset = "0x1157EB0", VA = "0x1811594B0")]
    private static Dictionary<string, int> BuildLooseItemCounts(CompoundItem transferSource, SortingTable sortingTable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127FF token=0x60127FF RVA=0x11594B0");
    }

    [Token(Token = "0x6012800")]
    [Address(RVA = "0x1159600", Offset = "0x1158000", VA = "0x181159600")]
    private static Item SelectBestWeaponSource(
        IEnumerable<Item> foundItems,
        IReadOnlyDictionary<string, int> requiredAttachments,
        IReadOnlyDictionary<string, int> looseAttachments
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012800 token=0x6012800 RVA=0x1159600");
    }

    [Token(Token = "0x6012801")]
    [Address(RVA = "0x1159E00", Offset = "0x1158800", VA = "0x181159E00")]
    private static Option<IEnumerable<IOperationResult>> TransferItemsFromPreset(
        Item presetItem,
        IEnumerable<Item> foundItems,
        ItemAddress toAddress,
        IEnumerable<CompoundItem> transferContainers,
        CompoundItem transferSource,
        InventoryController inventoryController,
        [CanBeNull] List<Item> preAllocatedNotFoundItems,
        IEnumerable<string> transferIgnoreSlotsList,
        bool createFakeItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012801 token=0x6012801 RVA=0x1159E00");
    }

    [Token(Token = "0x6012802")]
    [Address(RVA = "0x115B5F0", Offset = "0x1159FF0", VA = "0x18115B5F0")]
    private static IEnumerable<Item> FindUserItems(Item presetItem, CompoundItem stashItem, SortingTable sortingTable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012802 token=0x6012802 RVA=0x115B5F0");
    }

    [Token(Token = "0x6012803")]
    [Address(RVA = "0x115B8D0", Offset = "0x115A2D0", VA = "0x18115B8D0")]
    public static Option<IEnumerable<IOperationResult>> SwapEquipment(
        InventoryController inventoryController,
        InventoryEquipment equipment2,
        [Optional] [CanBeNull] IEnumerable<string> ignoreSlotsList
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012803 token=0x6012803 RVA=0x115B8D0");
    }

    [Token(Token = "0x6012804")]
    [Address(RVA = "0x115CBE0", Offset = "0x115B5E0", VA = "0x18115CBE0")]
    public static OperationResult<PlantTripwireResult> SimulatePlantTripwire(
        InventoryController controller,
        ThrowWeap tripwire,
        [CanBeNull] PlantingKit plantingKit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012804 token=0x6012804 RVA=0x115CBE0");
    }

    [Token(Token = "0x6012805")]
    [Address(RVA = "0x115D130", Offset = "0x115BB30", VA = "0x18115D130")]
    public static OperationResult<DiscardResult> SimulateRechamberWeapon(InventoryController inventoryController, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012805 token=0x6012805 RVA=0x115D130");
    }

    [Token(Token = "0x6012806")]
    [Address(RVA = "0x115D2A0", Offset = "0x115BCA0", VA = "0x18115D2A0")]
    public static OperationResult<SetPinLockResult> SetPinLockState(
        InventoryController controller,
        Item item,
        EItemPinLockState state,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012806 token=0x6012806 RVA=0x115D2A0");
    }

    [Token(Token = "0x6012807")]
    [Address(RVA = "0x115D710", Offset = "0x115C110", VA = "0x18115D710")]
    public static EPinLockPermission IsPinLockStateAllowed(EItemPinLockState state, ItemAddress address, InventoryController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012807 token=0x6012807 RVA=0x115D710");
    }

    [Token(Token = "0x6012808")]
    [Address(RVA = "0x115D990", Offset = "0x115C390", VA = "0x18115D990")]
    public static bool HasLockedContent(Item item, out LocalizedError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012808 token=0x6012808 RVA=0x115D990");
    }

    [Token(Token = "0x6012809")]
    [Address(RVA = "0x115DC40", Offset = "0x115C640", VA = "0x18115DC40")]
    static ItemManipulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012809 token=0x6012809 RVA=0x115DC40");
    }

    [Token(Token = "0x601280A")]
    [Address(RVA = "0x115DD80", Offset = "0x115C780", VA = "0x18115DD80")]
    [CompilerGenerated]
    private static Option<IEnumerable<IOperationResult>> _003CTransferContent_003Eg__MoveUserItem_007C96_0(
        Item itemToFind,
        ItemAddress toAddress,
        ref _003C_003Ec__DisplayClass96_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601280A token=0x601280A RVA=0x115DD80");
    }

    [Token(Token = "0x601280B")]
    [Address(RVA = "0x115E5D0", Offset = "0x115CFD0", VA = "0x18115E5D0")]
    [CompilerGenerated]
    internal static float _003CSortUserItems_003Eg__GetRepairPercent_007C97_11(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601280B token=0x601280B RVA=0x115E5D0");
    }

    [Token(Token = "0x601280C")]
    [Address(RVA = "0x115E740", Offset = "0x115D140", VA = "0x18115E740")]
    [CompilerGenerated]
    private static void _003CBuildLooseItemCounts_003Eg__AddIfLoose_007C100_0(
        IEnumerable<Item> items,
        ref _003C_003Ec__DisplayClass100_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601280C token=0x601280C RVA=0x115E740");
    }
}
