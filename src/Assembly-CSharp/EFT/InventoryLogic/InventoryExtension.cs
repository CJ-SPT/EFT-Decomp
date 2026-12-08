// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FFB")]
public static class InventoryExtension
{
    [Token(Token = "0x2002FFC")]
    public sealed class NotSuitableRarityError : InventoryError
    {
        [Token(Token = "0x400FBC4")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x6012515")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public NotSuitableRarityError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012515 token=0x6012515 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012516")]
        [Address(RVA = "0x111B860", Offset = "0x111A260", VA = "0x18111B860", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012516 token=0x6012516 RVA=0x111B860");
        }

        [Token(Token = "0x6012517")]
        [Address(RVA = "0x111B8F0", Offset = "0x111A2F0", VA = "0x18111B8F0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012517 token=0x6012517 RVA=0x111B8F0");
        }
    }

    [Token(Token = "0x2002FFD")]
    public sealed class NotSuitablePriceError : InventoryError
    {
        [Token(Token = "0x400FBC5")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x6012518")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public NotSuitablePriceError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012518 token=0x6012518 RVA=0xCC7F00");
        }

        [Token(Token = "0x6012519")]
        [Address(RVA = "0x111B990", Offset = "0x111A390", VA = "0x18111B990", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012519 token=0x6012519 RVA=0x111B990");
        }

        [Token(Token = "0x601251A")]
        [Address(RVA = "0x111BA20", Offset = "0x111A420", VA = "0x18111BA20", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601251A token=0x601251A RVA=0x111BA20");
        }
    }

    [Token(Token = "0x2002FFE")]
    public sealed class NoSpecialSlotsError : InventoryError
    {
        [Token(Token = "0x601251B")]
        [Address(RVA = "0x111BAC0", Offset = "0x111A4C0", VA = "0x18111BAC0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601251B token=0x601251B RVA=0x111BAC0");
        }

        [Token(Token = "0x601251C")]
        [Address(RVA = "0x111BB00", Offset = "0x111A500", VA = "0x18111BB00", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601251C token=0x601251C RVA=0x111BB00");
        }

        [Token(Token = "0x601251D")]
        [Address(RVA = "0x10848C0", Offset = "0x10832C0", VA = "0x1810848C0")]
        public NoSpecialSlotsError()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601251D token=0x601251D RVA=0x10848C0");
        }
    }

    [Token(Token = "0x2002FFF")]
    public sealed class NoSuitableSlotsToEquipItemError : InventoryError
    {
        [Token(Token = "0x400FBC6")]
        [FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x601251E")]
        [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
        public NoSuitableSlotsToEquipItemError(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601251E token=0x601251E RVA=0xCC7F00");
        }

        [Token(Token = "0x601251F")]
        [Address(RVA = "0x111BBA0", Offset = "0x111A5A0", VA = "0x18111BBA0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601251F token=0x601251F RVA=0x111BBA0");
        }

        [Token(Token = "0x6012520")]
        [Address(RVA = "0x111BC10", Offset = "0x111A610", VA = "0x18111BC10", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012520 token=0x6012520 RVA=0x111BC10");
        }
    }

    [Serializable]
    [Token(Token = "0x2003000")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FBC7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FBC8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ECurrencyType, ECurrencyType> _003C_003E9__18_0;

        [Token(Token = "0x400FBC9")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ECurrencyType, int> _003C_003E9__18_1;

        [Token(Token = "0x400FBCA")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Item, double> _003C_003E9__25_0;

        [Token(Token = "0x400FBCB")]
        [FieldOffset(Offset = "0x20")]
        public static Func<Item, int> _003C_003E9__26_0;

        [Token(Token = "0x400FBCC")]
        [FieldOffset(Offset = "0x28")]
        public static Func<GridItemAddress, bool> _003C_003E9__27_1;

        [Token(Token = "0x400FBCD")]
        [FieldOffset(Offset = "0x30")]
        public static Comparison<ThrowWeap> _003C_003E9__29_0;

        [Token(Token = "0x6012521")]
        [Address(RVA = "0x111BCB0", Offset = "0x111A6B0", VA = "0x18111BCB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012521 token=0x6012521 RVA=0x111BCB0");
        }

        [Token(Token = "0x6012522")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012522 token=0x6012522 RVA=0x6C2000");
        }

        [Token(Token = "0x6012523")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal ECurrencyType _003CGetMoneySums_003Eb__18_0(ECurrencyType x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012523 token=0x6012523 RVA=0x947D40");
        }

        [Token(Token = "0x6012524")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        internal int _003CGetMoneySums_003Eb__18_1(ECurrencyType x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012524 token=0x6012524 RVA=0x6C36F0");
        }

        [Token(Token = "0x6012525")]
        [Address(RVA = "0x111BD50", Offset = "0x111A750", VA = "0x18111BD50")]
        internal double _003CGetItemPriceWithItemsInside_003Eb__25_0(Item notMergedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012525 token=0x6012525 RVA=0x111BD50");
        }

        [Token(Token = "0x6012526")]
        [Address(RVA = "0x111BE10", Offset = "0x111A810", VA = "0x18111BE10")]
        internal int _003CGetItemRarityWithItemsInside_003Eb__26_0(Item notMergedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012526 token=0x6012526 RVA=0x111BE10");
        }

        [Token(Token = "0x6012527")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CFindGridToPickUp_003Eb__27_1(GridItemAddress x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012527 token=0x6012527 RVA=0x76A2A0");
        }

        [Token(Token = "0x6012528")]
        [Address(RVA = "0x111BE50", Offset = "0x111A850", VA = "0x18111BE50")]
        internal int _003CGetThrowablePriorityGrenadesList_003Eb__29_0(ThrowWeap x, ThrowWeap y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012528 token=0x6012528 RVA=0x111BE50");
        }
    }

    [Token(Token = "0x2003001")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400FBCE")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x6012529")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012529 token=0x6012529 RVA=0x6C2000");
        }

        [Token(Token = "0x601252A")]
        [Address(RVA = "0x1117A80", Offset = "0x1116480", VA = "0x181117A80")]
        internal bool _003CIsItemEquipped_003Eb__0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601252A token=0x601252A RVA=0x1117A80");
        }
    }

    [Token(Token = "0x2003002")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x400FBCF")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x400FBD0")]
        [FieldOffset(Offset = "0x18")]
        public InventoryController inventoryController;

        [Token(Token = "0x601252B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601252B token=0x601252B RVA=0x6C2000");
        }

        [Token(Token = "0x601252C")]
        [Address(RVA = "0x111BF60", Offset = "0x111A960", VA = "0x18111BF60")]
        internal GridItemAddress _003CFindGridToPickUp_003Eb__0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601252C token=0x601252C RVA=0x111BF60");
        }
    }

    [Token(Token = "0x2003003")]
    [CompilerGenerated]
    private sealed class _003CGetTopLevelItems_003Ed__28 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400FBD1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FBD2")]
        [FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FBD3")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FBD4")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerable<CompoundItem> collections;

        [Token(Token = "0x400FBD5")]
        [FieldOffset(Offset = "0x30")]
        public IEnumerable<CompoundItem> _003C_003E3__collections;

        [Token(Token = "0x400FBD6")]
        [FieldOffset(Offset = "0x38")]
        private IEnumerator<CompoundItem> _003C_003E7__wrap1;

        [Token(Token = "0x400FBD7")]
        [FieldOffset(Offset = "0x40")]
        private CompoundItem _003Ccollection_003E5__3;

        [Token(Token = "0x400FBD8")]
        [FieldOffset(Offset = "0x48")]
        private Slot[] _003C_003E7__wrap3;

        [Token(Token = "0x400FBD9")]
        [FieldOffset(Offset = "0x50")]
        private int _003C_003E7__wrap4;

        [Token(Token = "0x400FBDA")]
        [FieldOffset(Offset = "0x58")]
        private Grid[] _003C_003E7__wrap5;

        [Token(Token = "0x400FBDB")]
        [FieldOffset(Offset = "0x60")]
        private Dictionary<Item, LocationInGrid>.KeyCollection.Enumerator _003C_003E7__wrap6;

        [Token(Token = "0x17002F14")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012532")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012532 token=0x6012532 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F15")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012534")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012534 token=0x6012534 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601252D")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetTopLevelItems_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601252D token=0x601252D RVA=0x76B320");
        }

        [Token(Token = "0x601252E")]
        [Address(RVA = "0x111C030", Offset = "0x111AA30", VA = "0x18111C030", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601252E token=0x601252E RVA=0x111C030");
        }

        [Token(Token = "0x601252F")]
        [Address(RVA = "0x111C1D0", Offset = "0x111ABD0", VA = "0x18111C1D0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601252F token=0x601252F RVA=0x111C1D0");
        }

        [Token(Token = "0x6012530")]
        [Address(RVA = "0x111CA00", Offset = "0x111B400", VA = "0x18111CA00")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012530 token=0x6012530 RVA=0x111CA00");
        }

        [Token(Token = "0x6012531")]
        [Address(RVA = "0x111CA60", Offset = "0x111B460", VA = "0x18111CA60")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012531 token=0x6012531 RVA=0x111CA60");
        }

        [Token(Token = "0x6012533")]
        [Address(RVA = "0x111CAB0", Offset = "0x111B4B0", VA = "0x18111CAB0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012533 token=0x6012533 RVA=0x111CAB0");
        }

        [Token(Token = "0x6012535")]
        [Address(RVA = "0x111CAF0", Offset = "0x111B4F0", VA = "0x18111CAF0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012535 token=0x6012535 RVA=0x111CAF0");
        }

        [Token(Token = "0x6012536")]
        [Address(RVA = "0x111CAF0", Offset = "0x111B4F0", VA = "0x18111CAF0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012536 token=0x6012536 RVA=0x111CAF0");
        }
    }

    [Token(Token = "0x400FBB7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly EquipmentSlot[] _armorSlots;

    [Token(Token = "0x400FBB8")]
    [FieldOffset(Offset = "0x8")]
    private static readonly EquipmentSlot[] _eyeSlots;

    [Token(Token = "0x400FBB9")]
    [FieldOffset(Offset = "0x10")]
    private static readonly EquipmentSlot[] _headSlots;

    [Token(Token = "0x400FBBA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly EquipmentSlot[] _faceSlots;

    [Token(Token = "0x400FBBB")]
    [FieldOffset(Offset = "0x20")]
    private static readonly EquipmentSlot[] _earSlots;

    [Token(Token = "0x400FBBC")]
    [FieldOffset(Offset = "0x28")]
    private static readonly EquipmentSlot[] _backpackSlots;

    [Token(Token = "0x400FBBD")]
    [FieldOffset(Offset = "0x30")]
    private static readonly EquipmentSlot[] _vestSlots;

    [Token(Token = "0x400FBBE")]
    [FieldOffset(Offset = "0x38")]
    private static readonly EquipmentSlot[] _scabbardSlots;

    [Token(Token = "0x400FBBF")]
    [FieldOffset(Offset = "0x40")]
    private static readonly EquipmentSlot[] _armBandSlots;

    [Token(Token = "0x400FBC0")]
    [FieldOffset(Offset = "0x48")]
    private static readonly EquipmentSlot[] _pistolSlots;

    [Token(Token = "0x400FBC1")]
    [FieldOffset(Offset = "0x50")]
    private static readonly EquipmentSlot[] _weaponSlots;

    [Token(Token = "0x400FBC2")]
    [FieldOffset(Offset = "0x58")]
    private static readonly EquipmentSlot[] _weaponSlotsWithoutPrimary;

    [Token(Token = "0x400FBC3")]
    [FieldOffset(Offset = "0x60")]
    private static readonly EquipmentSlot[] _containerSlots;

    [Token(Token = "0x6012504")]
    [Address(RVA = "0x1117AC0", Offset = "0x11164C0", VA = "0x181117AC0")]
    public static bool AffectsDiscardLimits(this IItemOwner itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012504 token=0x6012504 RVA=0x1117AC0");
    }

    [Token(Token = "0x6012505")]
    [Address(RVA = "0x1117B20", Offset = "0x1116520", VA = "0x181117B20")]
    public static Dictionary<ECurrencyType, int> GetMoneySums(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012505 token=0x6012505 RVA=0x1117B20");
    }

    [Token(Token = "0x6012506")]
    [Address(RVA = "0x1118160", Offset = "0x1116B60", VA = "0x181118160")]
    public static bool HasDiscardLimits(this Item item, [CanBeNull] ItemAddress to, out int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012506 token=0x6012506 RVA=0x1118160");
    }

    [Token(Token = "0x6012507")]
    [Address(RVA = "0x1118300", Offset = "0x1116D00", VA = "0x181118300")]
    public static bool IsItemEquipped(this InventoryController inventoryController, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012507 token=0x6012507 RVA=0x1118300");
    }

    [Token(Token = "0x6012508")]
    [Address(RVA = "0x1118440", Offset = "0x1116E40", VA = "0x181118440")]
    [CanBeNull]
    public static ItemAddress FindSlotToPickUp(this InventoryController inventoryController, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012508 token=0x6012508 RVA=0x1118440");
    }

    [Token(Token = "0x6012509")]
    [Address(RVA = "0x11184C0", Offset = "0x1116EC0", VA = "0x1811184C0")]
    [CanBeNull]
    public static ItemAddress FindSlotToPickUp(this InventoryEquipment equipment, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012509 token=0x6012509 RVA=0x11184C0");
    }

    [Token(Token = "0x601250A")]
    [Address(RVA = "0x1118E10", Offset = "0x1117810", VA = "0x181118E10")]
    public static Option<ItemAddress> FindEquipmentSlotToReplaceWithBetterItem(
        this InventoryController itemController,
        EBotLootSource lootSource,
        Item item,
        bool canEquipPistol,
        bool withoutPrimaryWeaponSlot,
        int playerId,
        out Item itemToThrow
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601250A token=0x601250A RVA=0x1118E10");
    }

    [Token(Token = "0x601250B")]
    [Address(RVA = "0x1119BF0", Offset = "0x11185F0", VA = "0x181119BF0")]
    private static Option<ItemAddress> FindLocationToReplaceBetterItem(Item newItem, Slot slot, out Item itemToThrow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601250B token=0x601250B RVA=0x1119BF0");
    }

    [Token(Token = "0x601250C")]
    [Address(RVA = "0x1119E70", Offset = "0x1118870", VA = "0x181119E70")]
    public static double GetItemPriceWithItemsInside(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601250C token=0x601250C RVA=0x1119E70");
    }

    [Token(Token = "0x601250D")]
    [Address(RVA = "0x111A010", Offset = "0x1118A10", VA = "0x18111A010")]
    public static int GetItemRarityWithItemsInside(this Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601250D token=0x601250D RVA=0x111A010");
    }

    [Token(Token = "0x601250E")]
    [Address(RVA = "0x111A1B0", Offset = "0x1118BB0", VA = "0x18111A1B0")]
    [CanBeNull]
    public static GridItemAddress FindGridToPickUp(this InventoryController inventoryController, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601250E token=0x601250E RVA=0x111A1B0");
    }

    [Token(Token = "0x601250F")]
    [Address(RVA = "0x111A500", Offset = "0x1118F00", VA = "0x18111A500")]
    [IteratorStateMachine(typeof(_003CGetTopLevelItems_003Ed__28))]
    public static IEnumerable<Item> GetTopLevelItems(this IEnumerable<CompoundItem> collections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601250F token=0x601250F RVA=0x111A500");
    }

    [Token(Token = "0x6012510")]
    [Address(RVA = "0x111A5B0", Offset = "0x1118FB0", VA = "0x18111A5B0")]
    public static List<ThrowWeap> GetThrowablePriorityGrenadesList(this InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012510 token=0x6012510 RVA=0x111A5B0");
    }

    [Token(Token = "0x6012511")]
    [Address(RVA = "0x111AA00", Offset = "0x1119400", VA = "0x18111AA00")]
    public static void GetThrowableGrenadesNonAlloc(
        this InventoryController inventoryController,
        List<CompoundItem> containersCache,
        SortedDictionary<string, List<ThrowWeap>> grenadesDictionary
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012511 token=0x6012511 RVA=0x111AA00");
    }

    [Token(Token = "0x6012512")]
    public static bool TryFindItem<TCollection>(this TCollection[] containers, string itemId, out Item item)
        where TCollection : IItemContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012512 token=0x6012512 RVA=unavailable");
    }

    [Token(Token = "0x6012513")]
    public static bool TryFindItem<TCollection>(this IEnumerable<TCollection> containers, string itemId, out Item item)
        where TCollection : IItemContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012513 token=0x6012513 RVA=unavailable");
    }

    [Token(Token = "0x6012514")]
    [Address(RVA = "0x111B020", Offset = "0x1119A20", VA = "0x18111B020")]
    static InventoryExtension()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012514 token=0x6012514 RVA=0x111B020");
    }
}
