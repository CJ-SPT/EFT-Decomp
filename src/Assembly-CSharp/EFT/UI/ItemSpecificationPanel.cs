// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20038E5")]
[UsedImplicitly]
public sealed class ItemSpecificationPanel : UIElement
{
    [Token(Token = "0x20038E6")]
    private sealed class FakeSlot : Slot
    {
        [Token(Token = "0x40124C0")]
        [FieldOffset(Offset = "0x88")]
        private readonly Item _containedItem;

        [Token(Token = "0x1700388A")]
        public override Item ParentItem
        {
            [Token(Token = "0x6015C63")]
            [Address(RVA = "0x1553F30", Offset = "0x1552930", VA = "0x181553F30", Slot = "15")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C63 token=0x6015C63 RVA=0x1553F30"); }
        }

        [Token(Token = "0x1700388B")]
        public override Item ContainedItem
        {
            [Token(Token = "0x6015C64")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "14")]
            get
            {
                // Reimplemented token=0x06015C64 nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._containedItem;
            }
        }

        [Token(Token = "0x6015C65")]
        [Address(RVA = "0x1553FA0", Offset = "0x15529A0", VA = "0x181553FA0")]
        public FakeSlot(Item containedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C65 token=0x6015C65 RVA=0x1553FA0");
        }
    }

    [Serializable]
    [Token(Token = "0x20038E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40124C1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40124C2")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__55_0;

        [Token(Token = "0x40124C3")]
        [FieldOffset(Offset = "0x10")]
        public static Func<float> _003C_003E9__55_2;

        [Token(Token = "0x40124C4")]
        [FieldOffset(Offset = "0x18")]
        public static Predicate<ItemAttribute> _003C_003E9__55_3;

        [Token(Token = "0x40124C5")]
        [FieldOffset(Offset = "0x20")]
        public static Func<ItemAttribute, bool> _003C_003E9__59_0;

        [Token(Token = "0x40124C6")]
        [FieldOffset(Offset = "0x28")]
        public static Func<ItemAttribute, bool> _003C_003E9__59_1;

        [Token(Token = "0x40124C7")]
        [FieldOffset(Offset = "0x30")]
        public static Func<ItemAttribute, bool> _003C_003E9__59_2;

        [Token(Token = "0x40124C8")]
        [FieldOffset(Offset = "0x38")]
        public static Func<ArmorComponent, bool> _003C_003E9__59_3;

        [Token(Token = "0x40124C9")]
        [FieldOffset(Offset = "0x40")]
        public static Func<ArmorComponent, float> _003C_003E9__59_7;

        [Token(Token = "0x40124CA")]
        [FieldOffset(Offset = "0x48")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__59_10;

        [Token(Token = "0x40124CB")]
        [FieldOffset(Offset = "0x50")]
        public static Func<Weapon, string> _003C_003E9__59_11;

        [Token(Token = "0x40124CC")]
        [FieldOffset(Offset = "0x58")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__59_13;

        [Token(Token = "0x40124CD")]
        [FieldOffset(Offset = "0x60")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__59_15;

        [Token(Token = "0x40124CE")]
        [FieldOffset(Offset = "0x68")]
        public static Func<Color> _003C_003E9__60_2;

        [Token(Token = "0x40124CF")]
        [FieldOffset(Offset = "0x70")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__60_3;

        [Token(Token = "0x40124D0")]
        [FieldOffset(Offset = "0x78")]
        public static Func<Color> _003C_003E9__60_6;

        [Token(Token = "0x40124D1")]
        [FieldOffset(Offset = "0x80")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__60_7;

        [Token(Token = "0x40124D2")]
        [FieldOffset(Offset = "0x88")]
        public static Func<ItemAttribute, bool> _003C_003E9__61_0;

        [Token(Token = "0x40124D3")]
        [FieldOffset(Offset = "0x90")]
        public static Func<ItemAttribute, bool> _003C_003E9__61_1;

        [Token(Token = "0x40124D4")]
        [FieldOffset(Offset = "0x98")]
        public static Func<ItemAttribute, bool> _003C_003E9__61_2;

        [Token(Token = "0x40124D5")]
        [FieldOffset(Offset = "0xA0")]
        public static Predicate<ItemAttribute> _003C_003E9__61_4;

        [Token(Token = "0x40124D6")]
        [FieldOffset(Offset = "0xA8")]
        public static Func<Slot, Item> _003C_003E9__73_0;

        [Token(Token = "0x40124D7")]
        [FieldOffset(Offset = "0xB0")]
        public static Func<Item, bool> _003C_003E9__73_1;

        [Token(Token = "0x40124D8")]
        [FieldOffset(Offset = "0xB8")]
        public static Func<Item, FakeSlot> _003C_003E9__73_2;

        [Token(Token = "0x40124D9")]
        [FieldOffset(Offset = "0xC0")]
        public static Func<Item, FakeSlot> _003C_003E9__73_3;

        [Token(Token = "0x6015C66")]
        [Address(RVA = "0x15540C0", Offset = "0x1552AC0", VA = "0x1815540C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C66 token=0x6015C66 RVA=0x15540C0");
        }

        [Token(Token = "0x6015C67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C67 token=0x6015C67 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C68")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003CUpdateInfoWindowParameters_003Eb__55_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C68 token=0x6015C68 RVA=0x1455930");
        }

        [Token(Token = "0x6015C69")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
        internal float _003CUpdateInfoWindowParameters_003Eb__55_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C69 token=0x6015C69 RVA=0x7D5FC0");
        }

        [Token(Token = "0x6015C6A")]
        [Address(RVA = "0x1554160", Offset = "0x1552B60", VA = "0x181554160")]
        internal bool _003CUpdateInfoWindowParameters_003Eb__55_3(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C6A token=0x6015C6A RVA=0x1554160");
        }

        [Token(Token = "0x6015C6B")]
        [Address(RVA = "0x15541E0", Offset = "0x1552BE0", VA = "0x1815541E0")]
        internal bool _003CRecreateAttributeBars_003Eb__59_0(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C6B token=0x6015C6B RVA=0x15541E0");
        }

        [Token(Token = "0x6015C6C")]
        [Address(RVA = "0x1554220", Offset = "0x1552C20", VA = "0x181554220")]
        internal bool _003CRecreateAttributeBars_003Eb__59_1(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C6C token=0x6015C6C RVA=0x1554220");
        }

        [Token(Token = "0x6015C6D")]
        [Address(RVA = "0x1554260", Offset = "0x1552C60", VA = "0x181554260")]
        internal bool _003CRecreateAttributeBars_003Eb__59_2(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C6D token=0x6015C6D RVA=0x1554260");
        }

        [Token(Token = "0x6015C6E")]
        [Address(RVA = "0x15542A0", Offset = "0x1552CA0", VA = "0x1815542A0")]
        internal bool _003CRecreateAttributeBars_003Eb__59_3(ArmorComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C6E token=0x6015C6E RVA=0x15542A0");
        }

        [Token(Token = "0x6015C6F")]
        [Address(RVA = "0x1554300", Offset = "0x1552D00", VA = "0x181554300")]
        internal float _003CRecreateAttributeBars_003Eb__59_7(ArmorComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C6F token=0x6015C6F RVA=0x1554300");
        }

        [Token(Token = "0x6015C70")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CRecreateAttributeBars_003Eb__59_10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C70 token=0x6015C70 RVA=0xB5B000");
        }

        [Token(Token = "0x6015C71")]
        [Address(RVA = "0x1554330", Offset = "0x1552D30", VA = "0x181554330")]
        internal string _003CRecreateAttributeBars_003Eb__59_11(Weapon item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C71 token=0x6015C71 RVA=0x1554330");
        }

        [Token(Token = "0x6015C72")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CRecreateAttributeBars_003Eb__59_13()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C72 token=0x6015C72 RVA=0xB5B000");
        }

        [Token(Token = "0x6015C73")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CRecreateAttributeBars_003Eb__59_15()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C73 token=0x6015C73 RVA=0xB5B000");
        }

        [Token(Token = "0x6015C74")]
        [Address(RVA = "0x1554450", Offset = "0x1552E50", VA = "0x181554450")]
        internal Color _003CTryGetRagfairAttribute_003Eb__60_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C74 token=0x6015C74 RVA=0x1554450");
        }

        [Token(Token = "0x6015C75")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CTryGetRagfairAttribute_003Eb__60_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C75 token=0x6015C75 RVA=0xB5B000");
        }

        [Token(Token = "0x6015C76")]
        [Address(RVA = "0x15544B0", Offset = "0x1552EB0", VA = "0x1815544B0")]
        internal Color _003CTryGetRagfairAttribute_003Eb__60_6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C76 token=0x6015C76 RVA=0x15544B0");
        }

        [Token(Token = "0x6015C77")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CTryGetRagfairAttribute_003Eb__60_7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C77 token=0x6015C77 RVA=0xB5B000");
        }

        [Token(Token = "0x6015C78")]
        [Address(RVA = "0x15541E0", Offset = "0x1552BE0", VA = "0x1815541E0")]
        internal bool _003CCompare_003Eb__61_0(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C78 token=0x6015C78 RVA=0x15541E0");
        }

        [Token(Token = "0x6015C79")]
        [Address(RVA = "0x1554220", Offset = "0x1552C20", VA = "0x181554220")]
        internal bool _003CCompare_003Eb__61_1(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C79 token=0x6015C79 RVA=0x1554220");
        }

        [Token(Token = "0x6015C7A")]
        [Address(RVA = "0x1554260", Offset = "0x1552C60", VA = "0x181554260")]
        internal bool _003CCompare_003Eb__61_2(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C7A token=0x6015C7A RVA=0x1554260");
        }

        [Token(Token = "0x6015C7B")]
        [Address(RVA = "0x1554510", Offset = "0x1552F10", VA = "0x181554510")]
        internal bool _003CCompare_003Eb__61_4(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C7B token=0x6015C7B RVA=0x1554510");
        }

        [Token(Token = "0x6015C7C")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CCreateModSlots_003Eb__73_0(Slot camora)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C7C token=0x6015C7C RVA=0x7BF060");
        }

        [Token(Token = "0x6015C7D")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CCreateModSlots_003Eb__73_1(Item ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C7D token=0x6015C7D RVA=0x76A2A0");
        }

        [Token(Token = "0x6015C7E")]
        [Address(RVA = "0x1554590", Offset = "0x1552F90", VA = "0x181554590")]
        internal FakeSlot _003CCreateModSlots_003Eb__73_2(Item ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C7E token=0x6015C7E RVA=0x1554590");
        }

        [Token(Token = "0x6015C7F")]
        [Address(RVA = "0x15545F0", Offset = "0x1552FF0", VA = "0x1815545F0")]
        internal FakeSlot _003CCreateModSlots_003Eb__73_3(Item ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C7F token=0x6015C7F RVA=0x15545F0");
        }
    }

    [Token(Token = "0x20038E8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x40124DA")]
        [FieldOffset(Offset = "0x10")]
        public ItemSpecificationPanel _003C_003E4__this;

        [Token(Token = "0x40124DB")]
        [FieldOffset(Offset = "0x18")]
        public InventoryController inventoryController;

        [Token(Token = "0x6015C80")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C80 token=0x6015C80 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C81")]
        [Address(RVA = "0x1554650", Offset = "0x1553050", VA = "0x181554650")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C81 token=0x6015C81 RVA=0x1554650");
        }

        [Token(Token = "0x6015C82")]
        [Address(RVA = "0x1554800", Offset = "0x1553200", VA = "0x181554800")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C82 token=0x6015C82 RVA=0x1554800");
        }

        [Token(Token = "0x6015C83")]
        [Address(RVA = "0x15548B0", Offset = "0x15532B0", VA = "0x1815548B0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C83 token=0x6015C83 RVA=0x15548B0");
        }
    }

    [Token(Token = "0x20038E9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x40124DC")]
        [FieldOffset(Offset = "0x10")]
        public ItemSpecificationPanel _003C_003E4__this;

        [Token(Token = "0x40124DD")]
        [FieldOffset(Offset = "0x18")]
        public Mastering mastered;

        [Token(Token = "0x6015C84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C84 token=0x6015C84 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C85")]
        [Address(RVA = "0x1554A30", Offset = "0x1553430", VA = "0x181554A30")]
        internal float _003CUpdateInfoWindowParameters_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C85 token=0x6015C85 RVA=0x1554A30");
        }
    }

    [Token(Token = "0x20038EA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x40124DE")]
        [FieldOffset(Offset = "0x10")]
        public ArmorPlate armorPlate;

        [Token(Token = "0x40124DF")]
        [FieldOffset(Offset = "0x18")]
        public ItemSpecificationPanel _003C_003E4__this;

        [Token(Token = "0x6015C86")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C86 token=0x6015C86 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C87")]
        [Address(RVA = "0x1554B30", Offset = "0x1553530", VA = "0x181554B30")]
        internal string _003CRecreateAttributeBars_003Eb__14()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C87 token=0x6015C87 RVA=0x1554B30");
        }

        [Token(Token = "0x6015C88")]
        [Address(RVA = "0x1554F60", Offset = "0x1553960", VA = "0x181554F60")]
        internal void _003CRecreateAttributeBars_003Eb__4(ItemAttribute attribute, CharacteristicPanel viewer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C88 token=0x6015C88 RVA=0x1554F60");
        }

        [Token(Token = "0x6015C89")]
        [Address(RVA = "0x1554F60", Offset = "0x1553960", VA = "0x181554F60")]
        internal void _003CRecreateAttributeBars_003Eb__5(ItemAttribute attribute, CompactCharacteristicPanel viewer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C89 token=0x6015C89 RVA=0x1554F60");
        }

        [Token(Token = "0x6015C8A")]
        [Address(RVA = "0x1554F60", Offset = "0x1553960", VA = "0x181554F60")]
        internal void _003CRecreateAttributeBars_003Eb__6(ItemAttribute attribute, CompactCharacteristicDropdownPanel viewer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C8A token=0x6015C8A RVA=0x1554F60");
        }
    }

    [Token(Token = "0x20038EB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_1
    {
        [Token(Token = "0x40124E0")]
        [FieldOffset(Offset = "0x10")]
        public float maxDurability;

        [Token(Token = "0x6015C8B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C8B token=0x6015C8B RVA=0x6C2000");
        }

        [Token(Token = "0x6015C8C")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        internal float _003CRecreateAttributeBars_003Eb__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C8C token=0x6015C8C RVA=0x7262B0");
        }

        [Token(Token = "0x6015C8D")]
        [Address(RVA = "0x1555000", Offset = "0x1553A00", VA = "0x181555000")]
        internal string _003CRecreateAttributeBars_003Eb__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C8D token=0x6015C8D RVA=0x1555000");
        }
    }

    [Token(Token = "0x20038EC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_2
    {
        [Token(Token = "0x40124E1")]
        [FieldOffset(Offset = "0x10")]
        public string[] weaponNames;

        [Token(Token = "0x6015C8E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C8E token=0x6015C8E RVA=0x6C2000");
        }

        [Token(Token = "0x6015C8F")]
        [Address(RVA = "0x1555170", Offset = "0x1553B70", VA = "0x181555170")]
        internal string _003CRecreateAttributeBars_003Eb__12()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C8F token=0x6015C8F RVA=0x1555170");
        }
    }

    [Token(Token = "0x20038ED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x40124E2")]
        [FieldOffset(Offset = "0x10")]
        public int level;

        [Token(Token = "0x40124E3")]
        [FieldOffset(Offset = "0x18")]
        public string lvlText;

        [Token(Token = "0x6015C90")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C90 token=0x6015C90 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C91")]
        [Address(RVA = "0x1065D40", Offset = "0x1064740", VA = "0x181065D40")]
        internal float _003CTryGetRagfairAttribute_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C91 token=0x6015C91 RVA=0x1065D40");
        }

        [Token(Token = "0x6015C92")]
        [Address(RVA = "0x1555270", Offset = "0x1553C70", VA = "0x181555270")]
        internal string _003CTryGetRagfairAttribute_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C92 token=0x6015C92 RVA=0x1555270");
        }
    }

    [Token(Token = "0x20038EE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0<TPanelType>
        where TPanelType : CompactCharacteristicPanel
    {
        [Token(Token = "0x40124E4")]
        [FieldOffset(Offset = "0x0")]
        public ItemAttribute attribute;

        [Token(Token = "0x6015C93")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C93 token=0x6015C93 RVA=unavailable");
        }

        [Token(Token = "0x6015C94")]
        internal bool _003CCompare_003Eb__5(ItemAttribute attr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C94 token=0x6015C94 RVA=unavailable");
        }
    }

    [Token(Token = "0x20038EF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_0
    {
        [Token(Token = "0x40124E5")]
        [FieldOffset(Offset = "0x10")]
        public float cellSize;

        [Token(Token = "0x6015C95")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C95 token=0x6015C95 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C96")]
        [Address(RVA = "0x1555310", Offset = "0x1553D10", VA = "0x181555310")]
        internal bool _003CProcessCompactCells_003Eb__0(KeyValuePair<ItemAttribute, CompactCharacteristicPanel> view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C96 token=0x6015C96 RVA=0x1555310");
        }
    }

    [Token(Token = "0x20038F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass73_0
    {
        [Token(Token = "0x40124E6")]
        [FieldOffset(Offset = "0x10")]
        public Slot slot;

        [Token(Token = "0x40124E7")]
        [FieldOffset(Offset = "0x18")]
        public ItemSpecificationPanel _003C_003E4__this;

        [Token(Token = "0x6015C97")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass73_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C97 token=0x6015C97 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C98")]
        [Address(RVA = "0x1555380", Offset = "0x1553D80", VA = "0x181555380")]
        internal void _003CCreateModSlots_003Eg__CheckAcceptHandler_007C4(DragItemContext dragItemContext)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C98 token=0x6015C98 RVA=0x1555380");
        }

        [Token(Token = "0x6015C99")]
        [Address(RVA = "0x15553F0", Offset = "0x1553DF0", VA = "0x1815553F0")]
        internal void _003CCreateModSlots_003Eg__CheckRemoveModHandler_007C5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C99 token=0x6015C99 RVA=0x15553F0");
        }
    }

    [Token(Token = "0x20038F1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass73_1
    {
        [Token(Token = "0x40124E8")]
        [FieldOffset(Offset = "0x10")]
        public ModSlotView modSlotView;

        [Token(Token = "0x40124E9")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass73_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015C9A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass73_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C9A token=0x6015C9A RVA=0x6C2000");
        }

        [Token(Token = "0x6015C9B")]
        [Address(RVA = "0x1555480", Offset = "0x1553E80", VA = "0x181555480")]
        internal void _003CCreateModSlots_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C9B token=0x6015C9B RVA=0x1555480");
        }
    }

    [Token(Token = "0x20038F2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass76_0
    {
        [Token(Token = "0x40124EA")]
        [FieldOffset(Offset = "0x10")]
        public ItemSpecificationPanel _003C_003E4__this;

        [Token(Token = "0x40124EB")]
        [FieldOffset(Offset = "0x18")]
        public List<ItemAttribute> newAttributes;

        [Token(Token = "0x6015C9C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass76_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C9C token=0x6015C9C RVA=0x6C2000");
        }

        [Token(Token = "0x6015C9D")]
        [Address(RVA = "0x1555860", Offset = "0x1554260", VA = "0x181555860")]
        internal bool _003CSyncCompareAttributes_003Eb__0(ItemAttribute attribute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C9D token=0x6015C9D RVA=0x1555860");
        }

        [Token(Token = "0x6015C9E")]
        [Address(RVA = "0x15559B0", Offset = "0x15543B0", VA = "0x1815559B0")]
        internal bool _003CSyncCompareAttributes_003Eb__1(ItemAttribute attribute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C9E token=0x6015C9E RVA=0x15559B0");
        }
    }

    [Token(Token = "0x20038F3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass76_1
    {
        [Token(Token = "0x40124EC")]
        [FieldOffset(Offset = "0x10")]
        public ItemAttribute attribute;

        [Token(Token = "0x6015C9F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass76_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C9F token=0x6015C9F RVA=0x6C2000");
        }

        [Token(Token = "0x6015CA0")]
        [Address(RVA = "0x10CA7D0", Offset = "0x10C91D0", VA = "0x1810CA7D0")]
        internal bool _003CSyncCompareAttributes_003Eb__2(ItemAttribute a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CA0 token=0x6015CA0 RVA=0x10CA7D0");
        }
    }

    [Token(Token = "0x20038F4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass76_2
    {
        [Token(Token = "0x40124ED")]
        [FieldOffset(Offset = "0x10")]
        public ItemAttribute attribute;

        [Token(Token = "0x6015CA1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass76_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CA1 token=0x6015CA1 RVA=0x6C2000");
        }

        [Token(Token = "0x6015CA2")]
        [Address(RVA = "0x10CA7D0", Offset = "0x10C91D0", VA = "0x1810CA7D0")]
        internal bool _003CSyncCompareAttributes_003Eb__3(ItemAttribute a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CA2 token=0x6015CA2 RVA=0x10CA7D0");
        }

        [Token(Token = "0x6015CA3")]
        [Address(RVA = "0x10CA7D0", Offset = "0x10C91D0", VA = "0x1810CA7D0")]
        internal bool _003CSyncCompareAttributes_003Eb__4(ItemAttribute a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CA3 token=0x6015CA3 RVA=0x10CA7D0");
        }
    }

    [Token(Token = "0x4012493")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ItemInfoWindowLabels _itemLabels;

    [Token(Token = "0x4012494")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4012495")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CameraImage _cameraImage;

    [Token(Token = "0x4012496")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private QuestItemViewPanel _questItemViewPanel;

    [Token(Token = "0x4012497")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _wishlistIcon;

    [Token(Token = "0x4012498")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Scrollbar _modsScrollBar;

    [Token(Token = "0x4012499")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Transform _modsPanel;

    [Token(Token = "0x401249A")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _modsContainer;

    [Token(Token = "0x401249B")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _masteringPanel;

    [Token(Token = "0x401249C")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _masteringText;

    [Token(Token = "0x401249D")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _masteringBg;

    [Token(Token = "0x401249E")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CharacteristicPanel _charPanelTemplate;

    [Token(Token = "0x401249F")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CharacteristicPanel _charDurability;

    [Token(Token = "0x40124A0")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CharacteristicPanel _charMastering;

    [Token(Token = "0x40124A1")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private InteractionButtonsContainer _interactionButtonsContainer;

    [Token(Token = "0x40124A2")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private CompactCharacteristicPanel _compactCharTemplate;

    [Token(Token = "0x40124A3")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CompactCharacteristicDropdownPanel _compactCharDropdownTemplate;

    [Token(Token = "0x40124A4")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private ExamineCharacteristicPanel _examineCharacteristicPanel;

    [Token(Token = "0x40124A5")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Transform _charPanelContainer;

    [Token(Token = "0x40124A6")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private ModSlotView _modSlotViewPrefab;

    [Token(Token = "0x40124A7")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Transform _compactPanel;

    [Token(Token = "0x40124A8")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private RecorderPanel _recorderPanel;

    [Token(Token = "0x40124A9")]
    [FieldOffset(Offset = "0x120")]
    private ItemContext _itemContext;

    [Token(Token = "0x40124AA")]
    [FieldOffset(Offset = "0x128")]
    private Item _item;

    [Token(Token = "0x40124AB")]
    [FieldOffset(Offset = "0x130")]
    private InventoryEquipment _equipment;

    [Token(Token = "0x40124AC")]
    [FieldOffset(Offset = "0x138")]
    private HandbookNode _handbookNode;

    [Token(Token = "0x40124AD")]
    [FieldOffset(Offset = "0x140")]
    private ItemController _itemController;

    [Token(Token = "0x40124AE")]
    [FieldOffset(Offset = "0x148")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x40124AF")]
    [FieldOffset(Offset = "0x150")]
    private SkillManager _skills;

    [Token(Token = "0x40124B0")]
    [FieldOffset(Offset = "0x158")]
    private Profile _profile;

    [Token(Token = "0x40124B1")]
    [FieldOffset(Offset = "0x160")]
    private IItemOwner _itemOwner;

    [Token(Token = "0x40124B2")]
    [FieldOffset(Offset = "0x168")]
    private SimpleTooltip _secondaryTooltip;

    [Token(Token = "0x40124B3")]
    [FieldOffset(Offset = "0x170")]
    private GridLayoutGroup _compactLayoutGroup;

    [Token(Token = "0x40124B4")]
    [FieldOffset(Offset = "0x178")]
    private List<MongoID> _checkedChambers;

    [Token(Token = "0x40124B5")]
    [FieldOffset(Offset = "0x180")]
    private CompoundItem[] _playerCollections;

    [Token(Token = "0x40124B6")]
    [FieldOffset(Offset = "0x188")]
    private ViewList<ItemAttribute, CompactCharacteristicPanel> _compactBarAttributeViewers;

    [Token(Token = "0x40124B7")]
    [FieldOffset(Offset = "0x190")]
    private ViewList<ItemAttribute, CharacteristicPanel> _fullBarAttributeViewers;

    [Token(Token = "0x40124B8")]
    [FieldOffset(Offset = "0x198")]
    private ViewList<ItemAttribute, CompactCharacteristicDropdownPanel> _createdCompatibleAttrivieViewers;

    [Token(Token = "0x40124B9")]
    [FieldOffset(Offset = "0x1A0")]
    private WeaponPreviewPool _weaponPreviewPool;

    [Token(Token = "0x40124BA")]
    [FieldOffset(Offset = "0x1A8")]
    private WeaponPreview _weaponPreview;

    [Token(Token = "0x40124BB")]
    [FieldOffset(Offset = "0x1B0")]
    private float _previousWidth;

    [Token(Token = "0x40124BC")]
    [FieldOffset(Offset = "0x1B4")]
    private bool _requiresExamination;

    [Token(Token = "0x40124BD")]
    [FieldOffset(Offset = "0x1B8")]
    private Slot _draggedSlot;

    [Token(Token = "0x40124BE")]
    [FieldOffset(Offset = "0x1C0")]
    private readonly CompositeDisposable _modViewsCompositeDisposable;

    [Token(Token = "0x40124BF")]
    [FieldOffset(Offset = "0x1C8")]
    private WishlistManager _wishlist;

    [Token(Token = "0x17003887")]
    private bool Examined
    {
        [Token(Token = "0x6015C37")]
        [Address(RVA = "0x15498A0", Offset = "0x15482A0", VA = "0x1815498A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C37 token=0x6015C37 RVA=0x15498A0"); }
    }

    [Token(Token = "0x17003888")]
    private bool ShowSingleItemWeight
    {
        [Token(Token = "0x6015C38")]
        [Address(RVA = "0x15498F0", Offset = "0x15482F0", VA = "0x1815498F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C38 token=0x6015C38 RVA=0x15498F0"); }
    }

    [Token(Token = "0x17003889")]
    private string ItemName
    {
        [Token(Token = "0x6015C39")]
        [Address(RVA = "0x1549960", Offset = "0x1548360", VA = "0x181549960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C39 token=0x6015C39 RVA=0x1549960"); }
    }

    [Token(Token = "0x6015C3A")]
    [Address(RVA = "0x1549AD0", Offset = "0x15484D0", VA = "0x181549AD0")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C3A token=0x6015C3A RVA=0x1549AD0");
    }

    [Token(Token = "0x6015C3B")]
    [Address(RVA = "0x1549DA0", Offset = "0x15487A0", VA = "0x181549DA0")]
    [UsedImplicitly]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C3B token=0x6015C3B RVA=0x1549DA0");
    }

    [Token(Token = "0x6015C3C")]
    [Address(RVA = "0x1549F10", Offset = "0x1548910", VA = "0x181549F10")]
    public void Show(
        ItemContext itemContext,
        List<MongoID> checkedChambers,
        ItemController itemController,
        CompoundItem[] playerCollections,
        SkillManager skills,
        WeaponPreviewPool weaponPreviewPool,
        ItemUiContext itemUiContext,
        ContextInteractions<EItemInfoButton> contextInteractions,
        SimpleTooltip secondaryTooltip,
        InventoryEquipment equipment,
        Profile profile
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C3C token=0x6015C3C RVA=0x1549F10");
    }

    [Token(Token = "0x6015C3D")]
    [Address(RVA = "0x154B050", Offset = "0x1549A50", VA = "0x18154B050")]
    private void UpdateNameLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C3D token=0x6015C3D RVA=0x154B050");
    }

    [Token(Token = "0x6015C3E")]
    [Address(RVA = "0x154B1F0", Offset = "0x1549BF0", VA = "0x18154B1F0")]
    private void UpdateInfoWindowParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C3E token=0x6015C3E RVA=0x154B1F0");
    }

    [Token(Token = "0x6015C3F")]
    [Address(RVA = "0x154C1B0", Offset = "0x154ABB0", VA = "0x18154C1B0")]
    private void UpdateQuestStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C3F token=0x6015C3F RVA=0x154C1B0");
    }

    [Token(Token = "0x6015C40")]
    [Address(RVA = "0x154C510", Offset = "0x154AF10", VA = "0x18154C510")]
    private void CompactItemTextCalculated(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C40 token=0x6015C40 RVA=0x154C510");
    }

    [Token(Token = "0x6015C41")]
    [Address(RVA = "0x154C770", Offset = "0x154B170", VA = "0x18154C770")]
    private void InitInteractionButtonsPanel([CanBeNull] ContextInteractions<EItemInfoButton> contextInteractions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C41 token=0x6015C41 RVA=0x154C770");
    }

    [Token(Token = "0x6015C42")]
    [Address(RVA = "0x154CC60", Offset = "0x154B660", VA = "0x18154CC60")]
    private void RecreateAttributeBars()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C42 token=0x6015C42 RVA=0x154CC60");
    }

    [Token(Token = "0x6015C43")]
    [Address(RVA = "0x154E4A0", Offset = "0x154CEA0", VA = "0x18154E4A0")]
    private bool TryGetRagfairAttribute(out ItemAttribute attribute)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C43 token=0x6015C43 RVA=0x154E4A0");
    }

    [Token(Token = "0x6015C44")]
    [Address(RVA = "0x154E6B0", Offset = "0x154D0B0", VA = "0x18154E6B0")]
    private void Compare(Item compareItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C44 token=0x6015C44 RVA=0x154E6B0");
    }

    [Token(Token = "0x6015C45")]
    [Address(RVA = "0x154EE20", Offset = "0x154D820", VA = "0x18154EE20")]
    private void SetupItemPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C45 token=0x6015C45 RVA=0x154EE20");
    }

    [Token(Token = "0x6015C46")]
    [Address(RVA = "0x154EF40", Offset = "0x154D940", VA = "0x18154EF40")]
    private void ClearModSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C46 token=0x6015C46 RVA=0x154EF40");
    }

    [Token(Token = "0x6015C47")]
    [Address(RVA = "0x154F260", Offset = "0x154DC60", VA = "0x18154F260")]
    private static string GetParentName(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C47 token=0x6015C47 RVA=0x154F260");
    }

    [Token(Token = "0x6015C48")]
    [Address(RVA = "0x154F440", Offset = "0x154DE40", VA = "0x18154F440")]
    private void OnRemoveFromSlotEvent(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C48 token=0x6015C48 RVA=0x154F440");
    }

    [Token(Token = "0x6015C49")]
    [Address(RVA = "0x154F4F0", Offset = "0x154DEF0", VA = "0x18154F4F0")]
    private void OnRefreshItemEvent(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C49 token=0x6015C49 RVA=0x154F4F0");
    }

    [Token(Token = "0x6015C4A")]
    [Address(RVA = "0x154F580", Offset = "0x154DF80", VA = "0x18154F580")]
    private void OnItemExaminedEvent(ExamineItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C4A token=0x6015C4A RVA=0x154F580");
    }

    [Token(Token = "0x6015C4B")]
    [Address(RVA = "0x154F440", Offset = "0x154DE40", VA = "0x18154F440")]
    private void OnItemAddedEvent(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C4B token=0x6015C4B RVA=0x154F440");
    }

    [Token(Token = "0x6015C4C")]
    [Address(RVA = "0x154F740", Offset = "0x154E140", VA = "0x18154F740")]
    private void OnRefreshItemEvent(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C4C token=0x6015C4C RVA=0x154F740");
    }

    [Token(Token = "0x6015C4D")]
    [Address(RVA = "0x154F780", Offset = "0x154E180", VA = "0x18154F780")]
    private void ProcessCompactCells(float deltaX)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C4D token=0x6015C4D RVA=0x154F780");
    }

    [Token(Token = "0x6015C4E")]
    [Address(RVA = "0x154F9A0", Offset = "0x154E3A0", VA = "0x18154F9A0")]
    private void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C4E token=0x6015C4E RVA=0x154F9A0");
    }

    [Token(Token = "0x6015C4F")]
    [Address(RVA = "0x154FB80", Offset = "0x154E580", VA = "0x18154FB80")]
    private void CheckSlot([CanBeNull] ItemAddress ownerLocation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C4F token=0x6015C4F RVA=0x154FB80");
    }

    [Token(Token = "0x6015C50")]
    [Address(RVA = "0x154FC00", Offset = "0x154E600", VA = "0x18154FC00")]
    private void CreateModSlots(CompoundItem compoundItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C50 token=0x6015C50 RVA=0x154FC00");
    }

    [Token(Token = "0x6015C51")]
    [Address(RVA = "0x1550D70", Offset = "0x154F770", VA = "0x181550D70")]
    private void OnResetCompare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C51 token=0x6015C51 RVA=0x1550D70");
    }

    [Token(Token = "0x6015C52")]
    [Address(RVA = "0x1550F00", Offset = "0x154F900", VA = "0x181550F00")]
    private void OnCompareRequired(Slot slot, DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C52 token=0x6015C52 RVA=0x1550F00");
    }

    [Token(Token = "0x6015C53")]
    [Address(RVA = "0x1551430", Offset = "0x154FE30", VA = "0x181551430")]
    private void SyncCompareAttributes(Item compareItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C53 token=0x6015C53 RVA=0x1551430");
    }

    [Token(Token = "0x6015C54")]
    [Address(RVA = "0x1551930", Offset = "0x1550330", VA = "0x181551930")]
    private KeyValuePair<EModLockedState, ModSlotView.TooltipData> GetModLockedState(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C54 token=0x6015C54 RVA=0x1551930");
    }

    [Token(Token = "0x6015C55")]
    [Address(RVA = "0x15520D0", Offset = "0x1550AD0", VA = "0x1815520D0")]
    private bool IsChamberLocked(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C55 token=0x6015C55 RVA=0x15520D0");
    }

    [Token(Token = "0x6015C56")]
    [Address(RVA = "0x1552410", Offset = "0x1550E10", VA = "0x181552410")]
    private void OnAddInWishlist(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C56 token=0x6015C56 RVA=0x1552410");
    }

    [Token(Token = "0x6015C57")]
    [Address(RVA = "0x15525A0", Offset = "0x1550FA0", VA = "0x1815525A0")]
    private void OnRemoveFromWishlist(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C57 token=0x6015C57 RVA=0x15525A0");
    }

    [Token(Token = "0x6015C58")]
    [Address(RVA = "0x1552820", Offset = "0x1551220", VA = "0x181552820")]
    private void OnChangeWishlistGroup(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C58 token=0x6015C58 RVA=0x1552820");
    }

    [Token(Token = "0x6015C59")]
    [Address(RVA = "0x1552980", Offset = "0x1551380", VA = "0x181552980")]
    private void ValidateRecorderPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C59 token=0x6015C59 RVA=0x1552980");
    }

    [Token(Token = "0x6015C5A")]
    [Address(RVA = "0x1552BA0", Offset = "0x15515A0", VA = "0x181552BA0")]
    private void RecorderStartPlayingHandler(TapeItem tapeItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C5A token=0x6015C5A RVA=0x1552BA0");
    }

    [Token(Token = "0x6015C5B")]
    [Address(RVA = "0x1552C00", Offset = "0x1551600", VA = "0x181552C00", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C5B token=0x6015C5B RVA=0x1552C00");
    }

    [Token(Token = "0x6015C5C")]
    [Address(RVA = "0x1553390", Offset = "0x1551D90", VA = "0x181553390")]
    private bool IsSlotOfItem(ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C5C token=0x6015C5C RVA=0x1553390");
    }

    [Token(Token = "0x6015C5D")]
    [Address(RVA = "0x1553460", Offset = "0x1551E60", VA = "0x181553460")]
    public ItemSpecificationPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C5D token=0x6015C5D RVA=0x1553460");
    }

    [Token(Token = "0x6015C5E")]
    [Address(RVA = "0x1553560", Offset = "0x1551F60", VA = "0x181553560")]
    [CompilerGenerated]
    internal static bool _003CTryGetRagfairAttribute_003Eg__GetNotForSellAttribute_007C60_0(out ItemAttribute result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C5E token=0x6015C5E RVA=0x1553560");
    }

    [Token(Token = "0x6015C5F")]
    [Address(RVA = "0x1553980", Offset = "0x1552380", VA = "0x181553980")]
    [CompilerGenerated]
    internal static bool _003CTryGetRagfairAttribute_003Eg__GetLockedByLevelAttribute_007C60_1(int level, out ItemAttribute result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C5F token=0x6015C5F RVA=0x1553980");
    }

    [Token(Token = "0x6015C60")]
    [CompilerGenerated]
    internal static void _003CCompare_003Eg__CompareAttributes_007C61_3<TPanelType>(
        ViewList<ItemAttribute, TPanelType> viewList,
        IReadOnlyCollection<ItemAttribute> changedList
    )
        where TPanelType : CompactCharacteristicPanel
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C60 token=0x6015C60 RVA=unavailable");
    }

    [Token(Token = "0x6015C61")]
    [Address(RVA = "0x1553E90", Offset = "0x1552890", VA = "0x181553E90")]
    [CompilerGenerated]
    private void _003CSetupItemPreview_003Eb__62_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C61 token=0x6015C61 RVA=0x1553E90");
    }

    [Token(Token = "0x6015C62")]
    [Address(RVA = "0x1553EE0", Offset = "0x15528E0", VA = "0x181553EE0")]
    [CompilerGenerated]
    private void _003CSetupItemPreview_003Eb__62_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C62 token=0x6015C62 RVA=0x1553EE0");
    }
}
