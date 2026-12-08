// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x2001904")]
public sealed class ItemFactory
{
    [Token(Token = "0x2001905")]
    private readonly struct ItemCachedName
    {
        [Token(Token = "0x4009424")]
        private const int SUBSTRING_COUNT = 30;

        [Token(Token = "0x4009425")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly int Version;

        [Token(Token = "0x4009426")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly string WeaponName;

        [Token(Token = "0x4009427")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly string FoundName;

        [Token(Token = "0x17001848")]
        public string BriefName
        {
            [Token(Token = "0x6009F28")]
            [Address(RVA = "0x25A1A70", Offset = "0x25A0470", VA = "0x1825A1A70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F28 token=0x6009F28 RVA=0x25A1A70"); }
        }

        [Token(Token = "0x6009F29")]
        [Address(RVA = "0x25A1BC0", Offset = "0x25A05C0", VA = "0x1825A1BC0")]
        public ItemCachedName(int version, string weaponName, string foundName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F29 token=0x6009F29 RVA=0x25A1BC0");
        }
    }

    [Token(Token = "0x2001906")]
    private sealed class ItemNamedPreset
    {
        [Token(Token = "0x4009428")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x4009429")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly MongoID[] Children;

        [Token(Token = "0x400942A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly string Name;

        [Token(Token = "0x6009F2A")]
        [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
        public ItemNamedPreset(Item item, MongoID[] children, string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F2A token=0x6009F2A RVA=0x8E6B80");
        }
    }

    [Token(Token = "0x2001907")]
    public struct FlatItemsToTreeResult
    {
        [Token(Token = "0x400942B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Dictionary<string, Item> Items;

        [Token(Token = "0x400942C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public List<Error> DeserializationErrors;
    }

    [Token(Token = "0x2001908")]
    public sealed class NoParentWithIdError : Error
    {
        [Token(Token = "0x400942D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly FlatItem _flatItem;

        [Token(Token = "0x6009F2B")]
        [Address(RVA = "0x25A1C70", Offset = "0x25A0670", VA = "0x1825A1C70")]
        public NoParentWithIdError(FlatItem flatItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F2B token=0x6009F2B RVA=0x25A1C70");
        }

        [Token(Token = "0x6009F2C")]
        [Address(RVA = "0x25A1D10", Offset = "0x25A0710", VA = "0x1825A1D10", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F2C token=0x6009F2C RVA=0x25A1D10");
        }
    }

    [Token(Token = "0x2001909")]
    public sealed class NoContainerWithIdError : Error
    {
        [Token(Token = "0x400942E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly FlatItem _flatItem;

        [Token(Token = "0x400942F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly Item _parentItem;

        [Token(Token = "0x4009430")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly string _availableContainers;

        [Token(Token = "0x6009F2D")]
        [Address(RVA = "0x25A1F80", Offset = "0x25A0980", VA = "0x1825A1F80")]
        public NoContainerWithIdError(FlatItem flatItem, Item parentItem, IEnumerable<string> availableContainers)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F2D token=0x6009F2D RVA=0x25A1F80");
        }

        [Token(Token = "0x6009F2E")]
        [Address(RVA = "0x25A2120", Offset = "0x25A0B20", VA = "0x1825A2120", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F2E token=0x6009F2E RVA=0x25A2120");
        }
    }

    [Serializable]
    [Token(Token = "0x200190A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009431")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009432")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, int>, MongoID> _003C_003E9__23_0;

        [Token(Token = "0x4009433")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__23_1;

        [Token(Token = "0x4009434")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Slot, bool> _003C_003E9__32_0;

        [Token(Token = "0x4009435")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Slot, MongoID> _003C_003E9__32_1;

        [Token(Token = "0x4009436")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> _003C_003E9__37_0;

        [Token(Token = "0x4009437")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<ItemFilter, bool> _003C_003E9__38_0;

        [Token(Token = "0x4009438")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<ItemFilter, bool> _003C_003E9__38_1;

        [Token(Token = "0x4009439")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> _003C_003E9__39_0;

        [Token(Token = "0x400943A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> _003C_003E9__39_1;

        [Token(Token = "0x400943B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__43_3;

        [Token(Token = "0x400943C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<ContainerCollection, IEnumerable<ContainerCollection>> _003C_003E9__43_1;

        [Token(Token = "0x400943D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<Item, bool> _003C_003E9__43_5;

        [Token(Token = "0x6009F2F")]
        [Address(RVA = "0x25A2680", Offset = "0x25A1080", VA = "0x1825A2680")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F2F token=0x6009F2F RVA=0x25A2680");
        }

        [Token(Token = "0x6009F30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F30 token=0x6009F30 RVA=0x6C2000");
        }

        [Token(Token = "0x6009F31")]
        [Address(RVA = "0x25A2720", Offset = "0x25A1120", VA = "0x1825A2720")]
        internal MongoID _003CGetDiscardLimits_003Eb__23_0(KeyValuePair<MongoID, int> limits)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F31 token=0x6009F31 RVA=0x25A2720");
        }

        [Token(Token = "0x6009F32")]
        [Address(RVA = "0x25A2770", Offset = "0x25A1170", VA = "0x1825A2770")]
        internal int _003CGetDiscardLimits_003Eb__23_1(KeyValuePair<MongoID, int> limits)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F32 token=0x6009F32 RVA=0x25A2770");
        }

        [Token(Token = "0x6009F33")]
        [Address(RVA = "0x7E4910", Offset = "0x7E3310", VA = "0x1807E4910")]
        internal bool _003CBriefWeaponPresetName_003Eb__32_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F33 token=0x6009F33 RVA=0x7E4910");
        }

        [Token(Token = "0x6009F34")]
        [Address(RVA = "0x110A540", Offset = "0x1108F40", VA = "0x18110A540")]
        internal MongoID _003CBriefWeaponPresetName_003Eb__32_1(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F34 token=0x6009F34 RVA=0x110A540");
        }

        [Token(Token = "0x6009F35")]
        [Address(RVA = "0x25A27B0", Offset = "0x25A11B0", VA = "0x1825A27B0")]
        internal bool _003CCreateAllItemsEver_003Eb__37_0(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F35 token=0x6009F35 RVA=0x25A27B0");
        }

        [Token(Token = "0x6009F36")]
        [Address(RVA = "0x25A2800", Offset = "0x25A1200", VA = "0x1825A2800")]
        internal bool _003CCreateAndFillItem_003Eb__38_0(ItemFilter filter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F36 token=0x6009F36 RVA=0x25A2800");
        }

        [Token(Token = "0x6009F37")]
        [Address(RVA = "0x25A2820", Offset = "0x25A1220", VA = "0x1825A2820")]
        internal bool _003CCreateAndFillItem_003Eb__38_1(ItemFilter filter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F37 token=0x6009F37 RVA=0x25A2820");
        }

        [Token(Token = "0x6009F38")]
        [Address(RVA = "0x25A2860", Offset = "0x25A1260", VA = "0x1825A2860")]
        internal bool _003CCreateAllModsEver_003Eb__39_0(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F38 token=0x6009F38 RVA=0x25A2860");
        }

        [Token(Token = "0x6009F39")]
        [Address(RVA = "0x25A28F0", Offset = "0x25A12F0", VA = "0x1825A28F0")]
        internal bool _003CCreateAllModsEver_003Eb__39_1(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F39 token=0x6009F39 RVA=0x25A28F0");
        }

        [Token(Token = "0x6009F3A")]
        [Address(RVA = "0x25A2940", Offset = "0x25A1340", VA = "0x1825A2940")]
        internal IEnumerable<ContainerCollection> _003CTreeToFlatItems_003Eb__43_1(ContainerCollection collection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F3A token=0x6009F3A RVA=0x25A2940");
        }

        [Token(Token = "0x6009F3B")]
        [Address(RVA = "0x25A2B00", Offset = "0x25A1500", VA = "0x1825A2B00")]
        internal IEnumerable<Item> _003CTreeToFlatItems_003Eb__43_3(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F3B token=0x6009F3B RVA=0x25A2B00");
        }

        [Token(Token = "0x6009F3C")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CTreeToFlatItems_003Eb__43_5(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F3C token=0x6009F3C RVA=0x76A2A0");
        }
    }

    [Token(Token = "0x200190B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x400943E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<MongoID> itemNamesSet;

        [Token(Token = "0x400943F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<MongoID, bool> _003C_003E9__2;

        [Token(Token = "0x6009F3D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F3D token=0x6009F3D RVA=0x6C2000");
        }

        [Token(Token = "0x6009F3E")]
        [Address(RVA = "0x25A2B50", Offset = "0x25A1550", VA = "0x1825A2B50")]
        internal bool _003CBriefWeaponPresetName_003Eb__2(MongoID key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F3E token=0x6009F3E RVA=0x25A2B50");
        }
    }

    [Token(Token = "0x200190C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0
    {
        [Token(Token = "0x4009440")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ContainerCollection collection;

        [Token(Token = "0x4009441")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemFactory _003C_003E4__this;

        [Token(Token = "0x6009F3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F3F token=0x6009F3F RVA=0x6C2000");
        }

        [Token(Token = "0x6009F40")]
        [Address(RVA = "0x25A2BF0", Offset = "0x25A15F0", VA = "0x1825A2BF0")]
        internal IEnumerable<FlatItem> _003CTreeToFlatItems_003Eb__4(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F40 token=0x6009F40 RVA=0x25A2BF0");
        }
    }

    [Token(Token = "0x200190D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_1
    {
        [Token(Token = "0x4009442")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IContainer container;

        [Token(Token = "0x4009443")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass43_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6009F41")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F41 token=0x6009F41 RVA=0x6C2000");
        }

        [Token(Token = "0x6009F42")]
        [Address(RVA = "0x25A2F00", Offset = "0x25A1900", VA = "0x1825A2F00")]
        internal FlatItem _003CTreeToFlatItems_003Eb__6(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F42 token=0x6009F42 RVA=0x25A2F00");
        }
    }

    [Token(Token = "0x200190E")]
    [CompilerGenerated]
    private sealed class _003CCreateManyItems_003Ed__24 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009444")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009445")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x4009446")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4009447")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private FlatItem[] flatItems;

        [Token(Token = "0x4009448")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public FlatItem[] _003C_003E3__flatItems;

        [Token(Token = "0x4009449")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ItemFactory _003C_003E4__this;

        [Token(Token = "0x400944A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private FlatItem[] _003C_003E7__wrap1;

        [Token(Token = "0x400944B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17001849")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6009F46")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F46 token=0x6009F46 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700184A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6009F48")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F48 token=0x6009F48 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6009F43")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CCreateManyItems_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F43 token=0x6009F43 RVA=0x76B320");
        }

        [Token(Token = "0x6009F44")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F44 token=0x6009F44 RVA=0x6C2000");
        }

        [Token(Token = "0x6009F45")]
        [Address(RVA = "0x25A3460", Offset = "0x25A1E60", VA = "0x1825A3460", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F45 token=0x6009F45 RVA=0x25A3460");
        }

        [Token(Token = "0x6009F47")]
        [Address(RVA = "0x25A3880", Offset = "0x25A2280", VA = "0x1825A3880", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F47 token=0x6009F47 RVA=0x25A3880");
        }

        [Token(Token = "0x6009F49")]
        [Address(RVA = "0x25A38C0", Offset = "0x25A22C0", VA = "0x1825A38C0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F49 token=0x6009F49 RVA=0x25A38C0");
        }

        [Token(Token = "0x6009F4A")]
        [Address(RVA = "0x25A38C0", Offset = "0x25A22C0", VA = "0x1825A38C0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F4A token=0x6009F4A RVA=0x25A38C0");
        }
    }

    [Token(Token = "0x4009419")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly MongoID UNKNOWN_TEMPLATE_ID;

    [Token(Token = "0x400941A")]
    public const string OBSERVED_PLAYER_TEMP_CONTAINER_NAME = "TempObservedContainer";

    [Token(Token = "0x400941B")]
    private const string SORTING_TABLE_TEMPLATE_ID = "6050cac987d3f925bf016837";

    [Token(Token = "0x400941C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly ItemTemplates ItemTemplates;

    [Token(Token = "0x400941D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ItemPreset[] SavedPresets__BackingField;

    [Token(Token = "0x400941E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Dictionary<MongoID, Item> _itemPresets;

    [Token(Token = "0x400941F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private List<ItemNamedPreset> _itemNamedPresets;

    [Token(Token = "0x4009420")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<MongoID, int> _discardLimitsCache;

    [Token(Token = "0x4009421")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<string, ItemCachedName> _cachedItemNames;

    [Token(Token = "0x4009422")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private WeaponBuildsStorage WeaponBuildsStorage__BackingField;

    [Token(Token = "0x4009423")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private MongoID _fakeItemsId;

    [Token(Token = "0x17001845")]
    public ItemPreset[] SavedPresets
    {
        [Token(Token = "0x6009F03")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009F03 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SavedPresets__BackingField;
        }
        [Token(Token = "0x6009F04")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F04 token=0x6009F04 RVA=0x759C30"); }
    }

    [Token(Token = "0x17001846")]
    public WeaponBuildsStorage WeaponBuildsStorage
    {
        [Token(Token = "0x6009F05")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009F05 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponBuildsStorage__BackingField;
        }
        [Token(Token = "0x6009F06")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F06 token=0x6009F06 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17001847")]
    private MongoID NextId
    {
        [Token(Token = "0x6009F07")]
        [Address(RVA = "0x259AA20", Offset = "0x2599420", VA = "0x18259AA20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F07 token=0x6009F07 RVA=0x259AA20"); }
    }

    [Token(Token = "0x6009F08")]
    [Address(RVA = "0x259AB30", Offset = "0x2599530", VA = "0x18259AB30")]
    public ItemFactory(ItemTemplates itemTemplates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F08 token=0x6009F08 RVA=0x259AB30");
    }

    [Token(Token = "0x6009F09")]
    [Address(RVA = "0x259B310", Offset = "0x2599D10", VA = "0x18259B310")]
    public IEnumerable<Type> GetFilterTypes(MongoID[] filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F09 token=0x6009F09 RVA=0x259B310");
    }

    [Token(Token = "0x6009F0A")]
    [Address(RVA = "0x259B3B0", Offset = "0x2599DB0", VA = "0x18259B3B0")]
    public Dictionary<MongoID, int> GetDiscardLimits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F0A token=0x6009F0A RVA=0x259B3B0");
    }

    [Token(Token = "0x6009F0B")]
    [Address(RVA = "0x259B6E0", Offset = "0x259A0E0", VA = "0x18259B6E0")]
    [IteratorStateMachine(typeof(_003CCreateManyItems_003Ed__24))]
    private IEnumerable<Item> CreateManyItems(FlatItem[] flatItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F0B token=0x6009F0B RVA=0x259B6E0");
    }

    [Token(Token = "0x6009F0C")]
    [Address(RVA = "0x259B7F0", Offset = "0x259A1F0", VA = "0x18259B7F0")]
    public Item CreateItem(string itemId, string templateId, [CanBeNull] UnparsedData itemDiff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F0C token=0x6009F0C RVA=0x259B7F0");
    }

    [Token(Token = "0x6009F0D")]
    [Address(RVA = "0x259BCA0", Offset = "0x259A6A0", VA = "0x18259BCA0")]
    public Stash CreateFakeStash([Optional] MongoID? stashId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F0D token=0x6009F0D RVA=0x259BCA0");
    }

    [Token(Token = "0x6009F0E")]
    [Address(RVA = "0x259BE30", Offset = "0x259A830", VA = "0x18259BE30")]
    [CanBeNull]
    public UnparsedData GetDiff(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F0E token=0x6009F0E RVA=0x259BE30");
    }

    [Token(Token = "0x6009F0F")]
    [Address(RVA = "0x259BF30", Offset = "0x259A930", VA = "0x18259BF30")]
    public void SetItemPresets(ItemPreset[] itemPresets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F0F token=0x6009F0F RVA=0x259BF30");
    }

    [Token(Token = "0x6009F10")]
    [Address(RVA = "0x259C3B0", Offset = "0x259ADB0", VA = "0x18259C3B0")]
    public string BriefItemName(Item item, string defaultName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F10 token=0x6009F10 RVA=0x259C3B0");
    }

    [Token(Token = "0x6009F11")]
    [Address(RVA = "0x259C790", Offset = "0x259B190", VA = "0x18259C790")]
    public void RemoveCachedItemName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F11 token=0x6009F11 RVA=0x259C790");
    }

    [Token(Token = "0x6009F12")]
    [Address(RVA = "0x259CBE0", Offset = "0x259B5E0", VA = "0x18259CBE0")]
    private string BriefWeaponBuildName(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F12 token=0x6009F12 RVA=0x259CBE0");
    }

    [Token(Token = "0x6009F13")]
    [Address(RVA = "0x259CC20", Offset = "0x259B620", VA = "0x18259CC20")]
    private string BriefWeaponPresetName(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F13 token=0x6009F13 RVA=0x259CC20");
    }

    [Token(Token = "0x6009F14")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void SetWeaponBuildsStorage(WeaponBuildsStorage storage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F14 token=0x6009F14 RVA=0x7397B0");
    }

    [Token(Token = "0x6009F15")]
    [Address(RVA = "0x259D390", Offset = "0x259BD90", VA = "0x18259D390")]
    public Item GetHideoutSchemeItem(MongoID templateId, string id, EOwnerType ownerType, bool spawnedInSession)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F15 token=0x6009F15 RVA=0x259D390");
    }

    [Token(Token = "0x6009F16")]
    [Address(RVA = "0x259D560", Offset = "0x259BF60", VA = "0x18259D560")]
    public Item GetPresetItem(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F16 token=0x6009F16 RVA=0x259D560");
    }

    [Token(Token = "0x6009F17")]
    [Address(RVA = "0x259D7C0", Offset = "0x259C1C0", VA = "0x18259D7C0")]
    public Item GetPresetItemByName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F17 token=0x6009F17 RVA=0x259D7C0");
    }

    [Token(Token = "0x6009F18")]
    [Address(RVA = "0x259D960", Offset = "0x259C360", VA = "0x18259D960")]
    public IEnumerable<Item> CreateAllItemsEver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F18 token=0x6009F18 RVA=0x259D960");
    }

    [Token(Token = "0x6009F19")]
    [Address(RVA = "0x259DB40", Offset = "0x259C540", VA = "0x18259DB40")]
    private Item CreateAndFillItem(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F19 token=0x6009F19 RVA=0x259DB40");
    }

    [Token(Token = "0x6009F1A")]
    [Address(RVA = "0x259E170", Offset = "0x259CB70", VA = "0x18259E170")]
    public Item[] CreateAllModsEver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F1A token=0x6009F1A RVA=0x259E170");
    }

    [Token(Token = "0x6009F1B")]
    [Address(RVA = "0x259E510", Offset = "0x259CF10", VA = "0x18259E510")]
    public Stash FlatItemsToStash(FlatItem[] flatItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F1B token=0x6009F1B RVA=0x259E510");
    }

    [Token(Token = "0x6009F1C")]
    [Address(RVA = "0x259E850", Offset = "0x259D250", VA = "0x18259E850")]
    public FlatItemsToTreeResult FlatItemsToTree(
        FlatItem[] flatItems,
        [Optional] [DefaultParameterValue(false)] bool silentMode,
        [Optional] Dictionary<string, Item> preexistingItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F1C token=0x6009F1C RVA=0x259E850");
    }

    [Token(Token = "0x6009F1D")]
    [Address(RVA = "0x25A0880", Offset = "0x259F280", VA = "0x1825A0880")]
    public FlatItem[] TreeToFlatItems(IEnumerable<Item> rootItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F1D token=0x6009F1D RVA=0x25A0880");
    }

    [Token(Token = "0x6009F1E")]
    [Address(RVA = "0x25A0C50", Offset = "0x259F650", VA = "0x1825A0C50")]
    public FlatItem[] TreeToFlatItems(params Item[] rootItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F1E token=0x6009F1E RVA=0x25A0C50");
    }

    [Token(Token = "0x6009F1F")]
    [Address(RVA = "0x25A0C60", Offset = "0x259F660", VA = "0x1825A0C60")]
    public static void LogErrors(List<Error> errors, string caption)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F1F token=0x6009F1F RVA=0x25A0C60");
    }

    [Token(Token = "0x6009F20")]
    [Address(RVA = "0x25A0EB0", Offset = "0x259F8B0", VA = "0x1825A0EB0")]
    static ItemFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F20 token=0x6009F20 RVA=0x25A0EB0");
    }

    [Token(Token = "0x6009F21")]
    [Address(RVA = "0x25A0F90", Offset = "0x259F990", VA = "0x1825A0F90")]
    [CompilerGenerated]
    private Type _003CGetFilterTypes_003Eb__22_0(MongoID node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F21 token=0x6009F21 RVA=0x25A0F90");
    }

    [Token(Token = "0x6009F22")]
    [Address(RVA = "0x25A12C0", Offset = "0x259FCC0", VA = "0x1825A12C0")]
    [CompilerGenerated]
    private Item _003CCreateAllItemsEver_003Eb__37_1(KeyValuePair<MongoID, ItemTemplate> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F22 token=0x6009F22 RVA=0x25A12C0");
    }

    [Token(Token = "0x6009F23")]
    [Address(RVA = "0x25A1320", Offset = "0x259FD20", VA = "0x1825A1320")]
    [CompilerGenerated]
    private Item _003CCreateAllModsEver_003Eb__39_2(KeyValuePair<MongoID, ItemTemplate> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F23 token=0x6009F23 RVA=0x25A1320");
    }

    [Token(Token = "0x6009F24")]
    [Address(RVA = "0x25A1480", Offset = "0x259FE80", VA = "0x1825A1480")]
    [CompilerGenerated]
    private bool _003CFlatItemsToTree_003Eb__42_0(FlatItem x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F24 token=0x6009F24 RVA=0x25A1480");
    }

    [Token(Token = "0x6009F25")]
    [Address(RVA = "0x25A15E0", Offset = "0x259FFE0", VA = "0x1825A15E0")]
    [CompilerGenerated]
    private bool _003CFlatItemsToTree_003Eb__42_1(FlatItem x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F25 token=0x6009F25 RVA=0x25A15E0");
    }

    [Token(Token = "0x6009F26")]
    [Address(RVA = "0x25A16C0", Offset = "0x25A00C0", VA = "0x1825A16C0")]
    [CompilerGenerated]
    private FlatItem _003CTreeToFlatItems_003Eb__43_0(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F26 token=0x6009F26 RVA=0x25A16C0");
    }

    [Token(Token = "0x6009F27")]
    [Address(RVA = "0x25A18D0", Offset = "0x25A02D0", VA = "0x1825A18D0")]
    [CompilerGenerated]
    private IEnumerable<FlatItem> _003CTreeToFlatItems_003Eb__43_2(ContainerCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F27 token=0x6009F27 RVA=0x25A18D0");
    }
}
