// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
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

[Token(Token = "0x2002EDB")]
public class Magazine : GearMod, IAmmoContainer
{
    [Token(Token = "0x2002EDC")]
    public sealed class LoadInsertedMagazineError : InventoryError
    {
        [Token(Token = "0x400F8A7")]
        [FieldOffset(Offset = "0x10")]
        public readonly Magazine Magazine;

        [Token(Token = "0x400F8A8")]
        [FieldOffset(Offset = "0x18")]
        public readonly Ammo Ammo;

        [Token(Token = "0x6012016")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public LoadInsertedMagazineError(Magazine magazine, Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012016 token=0x6012016 RVA=0x106FBB0");
        }

        [Token(Token = "0x6012017")]
        [Address(RVA = "0x10E4FF0", Offset = "0x10E39F0", VA = "0x1810E4FF0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012017 token=0x6012017 RVA=0x10E4FF0");
        }

        [Token(Token = "0x6012018")]
        [Address(RVA = "0x10E51A0", Offset = "0x10E3BA0", VA = "0x1810E51A0", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012018 token=0x6012018 RVA=0x10E51A0");
        }
    }

    [Token(Token = "0x2002EDD")]
    public sealed class ItemFiltersWontAllowError : InventoryError
    {
        [Serializable]
        [Token(Token = "0x2002EDE")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F8AB")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F8AC")]
            [FieldOffset(Offset = "0x8")]
            public static Func<ItemFilter, IEnumerable<MongoID>> _003C_003E9__3_0;

            [Token(Token = "0x400F8AD")]
            [FieldOffset(Offset = "0x10")]
            public static Func<MongoID, string> _003C_003E9__3_1;

            [Token(Token = "0x601201C")]
            [Address(RVA = "0x10E5800", Offset = "0x10E4200", VA = "0x1810E5800")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601201C token=0x601201C RVA=0x10E5800");
            }

            [Token(Token = "0x601201D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601201D token=0x601201D RVA=0x6C2000");
            }

            [Token(Token = "0x601201E")]
            [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
            internal IEnumerable<MongoID> _003CToString_003Eb__3_0(ItemFilter x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601201E token=0x601201E RVA=0xAD7900");
            }

            [Token(Token = "0x601201F")]
            [Address(RVA = "0x10E58A0", Offset = "0x10E42A0", VA = "0x1810E58A0")]
            internal string _003CToString_003Eb__3_1(MongoID x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601201F token=0x601201F RVA=0x10E58A0");
            }
        }

        [Token(Token = "0x400F8A9")]
        [FieldOffset(Offset = "0x10")]
        public readonly StackSlot CartridgeSlot;

        [Token(Token = "0x400F8AA")]
        [FieldOffset(Offset = "0x18")]
        public readonly Ammo Ammo;

        [Token(Token = "0x6012019")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public ItemFiltersWontAllowError(StackSlot cartridgeSlot, Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012019 token=0x6012019 RVA=0x106FBB0");
        }

        [Token(Token = "0x601201A")]
        [Address(RVA = "0x10E5240", Offset = "0x10E3C40", VA = "0x1810E5240", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601201A token=0x601201A RVA=0x10E5240");
        }

        [Token(Token = "0x601201B")]
        [Address(RVA = "0x10E5760", Offset = "0x10E4160", VA = "0x1810E5760", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601201B token=0x601201B RVA=0x10E5760");
        }
    }

    [Token(Token = "0x2002EDF")]
    public sealed class FullMagazineError : InventoryError
    {
        [Token(Token = "0x400F8AE")]
        [FieldOffset(Offset = "0x10")]
        public readonly Magazine Magazine;

        [Token(Token = "0x400F8AF")]
        [FieldOffset(Offset = "0x18")]
        public readonly Ammo Ammo;

        [Token(Token = "0x6012020")]
        [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
        public FullMagazineError(Magazine magazine, Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012020 token=0x6012020 RVA=0x106FBB0");
        }

        [Token(Token = "0x6012021")]
        [Address(RVA = "0x10E59D0", Offset = "0x10E43D0", VA = "0x1810E59D0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012021 token=0x6012021 RVA=0x10E59D0");
        }

        [Token(Token = "0x6012022")]
        [Address(RVA = "0x10E5B10", Offset = "0x10E4510", VA = "0x1810E5B10", Slot = "4")]
        public override string GetLocalizedDescription()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012022 token=0x6012022 RVA=0x10E5B10");
        }
    }

    [Serializable]
    [Token(Token = "0x2002EE0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F8B0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F8B1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__26_2;

        [Token(Token = "0x400F8B2")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__26_5;

        [Token(Token = "0x400F8B3")]
        [FieldOffset(Offset = "0x18")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__26_8;

        [Token(Token = "0x400F8B4")]
        [FieldOffset(Offset = "0x20")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__26_11;

        [Token(Token = "0x400F8B5")]
        [FieldOffset(Offset = "0x28")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__26_14;

        [Token(Token = "0x6012023")]
        [Address(RVA = "0x10E5BB0", Offset = "0x10E45B0", VA = "0x1810E5BB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012023 token=0x6012023 RVA=0x10E5BB0");
        }

        [Token(Token = "0x6012024")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012024 token=0x6012024 RVA=0x6C2000");
        }

        [Token(Token = "0x6012025")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CSetAttributes_003Eb__26_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012025 token=0x6012025 RVA=0xB5B000");
        }

        [Token(Token = "0x6012026")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CSetAttributes_003Eb__26_5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012026 token=0x6012026 RVA=0xB5B000");
        }

        [Token(Token = "0x6012027")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CSetAttributes_003Eb__26_8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012027 token=0x6012027 RVA=0xB5B000");
        }

        [Token(Token = "0x6012028")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CSetAttributes_003Eb__26_11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012028 token=0x6012028 RVA=0xB5B000");
        }

        [Token(Token = "0x6012029")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CSetAttributes_003Eb__26_14()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012029 token=0x6012029 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x2002EE1")]
    [CompilerGenerated]
    private sealed class _003Cget_Containers_003Ed__46
        : IEnumerable<IContainer>,
            IEnumerable,
            IEnumerator<IContainer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F8B6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F8B7")]
        [FieldOffset(Offset = "0x18")]
        private IContainer _003C_003E2__current;

        [Token(Token = "0x400F8B8")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F8B9")]
        [FieldOffset(Offset = "0x28")]
        public Magazine _003C_003E4__this;

        [Token(Token = "0x17002D81")]
        private IContainer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EIContainer_003E_002ECurrent
        {
            [Token(Token = "0x601202D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601202D token=0x601202D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002D82")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601202F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601202F token=0x601202F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601202A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Containers_003Ed__46(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601202A token=0x601202A RVA=0x76B320");
        }

        [Token(Token = "0x601202B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601202B token=0x601202B RVA=0x6C2000");
        }

        [Token(Token = "0x601202C")]
        [Address(RVA = "0x10E5C50", Offset = "0x10E4650", VA = "0x1810E5C50", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601202C token=0x601202C RVA=0x10E5C50");
        }

        [Token(Token = "0x601202E")]
        [Address(RVA = "0x10E5CF0", Offset = "0x10E46F0", VA = "0x1810E5CF0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601202E token=0x601202E RVA=0x10E5CF0");
        }

        [Token(Token = "0x6012030")]
        [Address(RVA = "0x10E5D30", Offset = "0x10E4730", VA = "0x1810E5D30", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IContainer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EIContainer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012030 token=0x6012030 RVA=0x10E5D30");
        }

        [Token(Token = "0x6012031")]
        [Address(RVA = "0x10E5D30", Offset = "0x10E4730", VA = "0x1810E5D30", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012031 token=0x6012031 RVA=0x10E5D30");
        }
    }

    [Token(Token = "0x2002EE2")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__33
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F8BA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F8BB")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F8BC")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F8BD")]
        [FieldOffset(Offset = "0x20")]
        public Magazine _003C_003E4__this;

        [Token(Token = "0x400F8BE")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x400F8BF")]
        [FieldOffset(Offset = "0x30")]
        private List<EItemInfoButton>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x17002D83")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6012037")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012037 token=0x6012037 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002D84")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012039")]
            [Address(RVA = "0x10E6650", Offset = "0x10E5050", VA = "0x1810E6650", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012039 token=0x6012039 RVA=0x10E6650"); }
        }

        [Token(Token = "0x6012032")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__33(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012032 token=0x6012032 RVA=0x1060EB0");
        }

        [Token(Token = "0x6012033")]
        [Address(RVA = "0x10E5E00", Offset = "0x10E4800", VA = "0x1810E5E00", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012033 token=0x6012033 RVA=0x10E5E00");
        }

        [Token(Token = "0x6012034")]
        [Address(RVA = "0x10E5FB0", Offset = "0x10E49B0", VA = "0x1810E5FB0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012034 token=0x6012034 RVA=0x10E5FB0");
        }

        [Token(Token = "0x6012035")]
        [Address(RVA = "0x10E6560", Offset = "0x10E4F60", VA = "0x1810E6560")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012035 token=0x6012035 RVA=0x10E6560");
        }

        [Token(Token = "0x6012036")]
        [Address(RVA = "0x10E65C0", Offset = "0x10E4FC0", VA = "0x1810E65C0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012036 token=0x6012036 RVA=0x10E65C0");
        }

        [Token(Token = "0x6012038")]
        [Address(RVA = "0x10E6610", Offset = "0x10E5010", VA = "0x1810E6610", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012038 token=0x6012038 RVA=0x10E6610");
        }

        [Token(Token = "0x601203A")]
        [Address(RVA = "0x10E66A0", Offset = "0x10E50A0", VA = "0x1810E66A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601203A token=0x601203A RVA=0x10E66A0");
        }

        [Token(Token = "0x601203B")]
        [Address(RVA = "0x10E66A0", Offset = "0x10E50A0", VA = "0x1810E66A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601203B token=0x601203B RVA=0x10E66A0");
        }
    }

    [Token(Token = "0x400F8A1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string[] MalfChancesKeys;

    [Token(Token = "0x400F8A2")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly TagComponent Tag;

    [Token(Token = "0x400F8A3")]
    [FieldOffset(Offset = "0x98")]
    private readonly string[] _lvlZero;

    [Token(Token = "0x400F8A4")]
    [FieldOffset(Offset = "0x8")]
    private static List<EItemInfoButton> _magInteractions;

    [Token(Token = "0x400F8A5")]
    [FieldOffset(Offset = "0xA0")]
    public int ObservedMagazineCount;

    [Token(Token = "0x400F8A6")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly StackSlot Cartridges__BackingField;

    [Token(Token = "0x17002D72")]
    public virtual int MaxCount
    {
        [Token(Token = "0x6011FE9")]
        [Address(RVA = "0x10E15E0", Offset = "0x10DFFE0", VA = "0x1810E15E0", Slot = "48")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FE9 token=0x6011FE9 RVA=0x10E15E0"); }
    }

    [Token(Token = "0x17002D73")]
    public int magAnimationIndex
    {
        [Token(Token = "0x6011FEA")]
        [Address(RVA = "0x10E1600", Offset = "0x10E0000", VA = "0x1810E1600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FEA token=0x6011FEA RVA=0x10E1600"); }
    }

    [Token(Token = "0x17002D74")]
    public float LoadUnloadModifier
    {
        [Token(Token = "0x6011FEB")]
        [Address(RVA = "0x10E1650", Offset = "0x10E0050", VA = "0x1810E1650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FEB token=0x6011FEB RVA=0x10E1650"); }
    }

    [Token(Token = "0x17002D75")]
    public float CheckTimeModifier
    {
        [Token(Token = "0x6011FEC")]
        [Address(RVA = "0x10E16B0", Offset = "0x10E00B0", VA = "0x1810E16B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FEC token=0x6011FEC RVA=0x10E16B0"); }
    }

    [Token(Token = "0x17002D76")]
    public List<MagazineTemplate.VisibleRange> VisibleAmmoRanges
    {
        [Token(Token = "0x6011FED")]
        [Address(RVA = "0x10E1710", Offset = "0x10E0110", VA = "0x1810E1710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FED token=0x6011FED RVA=0x10E1710"); }
    }

    [Token(Token = "0x17002D77")]
    public Weapon.EReloadMode ReloadMagType
    {
        [Token(Token = "0x6011FEE")]
        [Address(RVA = "0x10E18B0", Offset = "0x10E02B0", VA = "0x1810E18B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FEE token=0x6011FEE RVA=0x10E18B0"); }
    }

    [Token(Token = "0x17002D78")]
    public float MalfunctionChance
    {
        [Token(Token = "0x6011FEF")]
        [Address(RVA = "0x10E1900", Offset = "0x10E0300", VA = "0x1810E1900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FEF token=0x6011FEF RVA=0x10E1900"); }
    }

    [Token(Token = "0x17002D79")]
    public bool IsMagazineWithBelt
    {
        [Token(Token = "0x6011FF0")]
        [Address(RVA = "0x10E1960", Offset = "0x10E0360", VA = "0x1810E1960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF0 token=0x6011FF0 RVA=0x10E1960"); }
    }

    [Token(Token = "0x17002D7A")]
    public int BeltMagazineRefreshCount
    {
        [Token(Token = "0x6011FF1")]
        [Address(RVA = "0x10E19C0", Offset = "0x10E03C0", VA = "0x1810E19C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF1 token=0x6011FF1 RVA=0x10E19C0"); }
    }

    [Token(Token = "0x17002D7B")]
    public bool IsMagazineForStationaryWeapon
    {
        [Token(Token = "0x6011FF2")]
        [Address(RVA = "0x10E1A10", Offset = "0x10E0410", VA = "0x1810E1A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF2 token=0x6011FF2 RVA=0x10E1A10"); }
    }

    [Token(Token = "0x17002D7C")]
    public int CheckOverride
    {
        [Token(Token = "0x6011FF3")]
        [Address(RVA = "0x10E1A70", Offset = "0x10E0470", VA = "0x1810E1A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF3 token=0x6011FF3 RVA=0x10E1A70"); }
    }

    [Token(Token = "0x17002D7D")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6011FFA")]
        [Address(RVA = "0x10E2FF0", Offset = "0x10E19F0", VA = "0x1810E2FF0", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__33))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FFA token=0x6011FFA RVA=0x10E2FF0"); }
    }

    [Token(Token = "0x17002D7E")]
    public virtual int Count
    {
        [Token(Token = "0x6011FFC")]
        [Address(RVA = "0x10E3300", Offset = "0x10E1D00", VA = "0x1810E3300", Slot = "49")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FFC token=0x6011FFC RVA=0x10E3300"); }
    }

    [Token(Token = "0x17002D7F")]
    public StackSlot Cartridges
    {
        [Token(Token = "0x6011FFE")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "43")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011FFE nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cartridges__BackingField;
        }
    }

    [Token(Token = "0x17002D80")]
    public override IEnumerable<IContainer> Containers
    {
        [Token(Token = "0x6011FFF")]
        [Address(RVA = "0x10E3360", Offset = "0x10E1D60", VA = "0x1810E3360", Slot = "29")]
        [IteratorStateMachine(typeof(_003Cget_Containers_003Ed__46))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FFF token=0x6011FFF RVA=0x10E3360"); }
    }

    [Token(Token = "0x6011FF4")]
    [Address(RVA = "0x10E1AE0", Offset = "0x10E04E0", VA = "0x1810E1AE0")]
    public Magazine(string id, MagazineTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF4 token=0x6011FF4 RVA=0x10E1AE0");
    }

    [Token(Token = "0x6011FF5")]
    [Address(RVA = "0x10E1DD0", Offset = "0x10E07D0", VA = "0x1810E1DD0")]
    protected void SetAttributes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF5 token=0x6011FF5 RVA=0x10E1DD0");
    }

    [Token(Token = "0x6011FF6")]
    [Address(RVA = "0x10E2B60", Offset = "0x10E1560", VA = "0x1810E2B60")]
    private string ModifierStringValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF6 token=0x6011FF6 RVA=0x10E2B60");
    }

    [Token(Token = "0x6011FF7")]
    [Address(RVA = "0x10E2C90", Offset = "0x10E1690", VA = "0x1810E2C90")]
    public string GetAmmoCountByLevel(
        int ammoCount,
        int maxAmmoCount,
        int skill,
        string color,
        bool @checked,
        bool itemInHands,
        string valueFormat
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF7 token=0x6011FF7 RVA=0x10E2C90");
    }

    [Token(Token = "0x6011FF8")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "25")]
    [CanBeNull]
    public override Magazine GetCurrentMagazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF8 token=0x6011FF8 RVA=0xCE87D0");
    }

    [Token(Token = "0x6011FF9")]
    [Address(RVA = "0x10E2EE0", Offset = "0x10E18E0", VA = "0x1810E2EE0", Slot = "26")]
    public override bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FF9 token=0x6011FF9 RVA=0x10E2EE0");
    }

    [Token(Token = "0x6011FFB")]
    [Address(RVA = "0x10E30A0", Offset = "0x10E1AA0", VA = "0x1810E30A0", Slot = "24")]
    public override int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FFB token=0x6011FFB RVA=0x10E30A0");
    }

    [Token(Token = "0x6011FFD")]
    [Address(RVA = "0x10E3330", Offset = "0x10E1D30", VA = "0x1810E3330", Slot = "50")]
    public virtual Item FirstRealAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FFD token=0x6011FFD RVA=0x10E3330");
    }

    [Token(Token = "0x6012000")]
    [Address(RVA = "0x10E3410", Offset = "0x10E1E10", VA = "0x1810E3410", Slot = "31")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012000 token=0x6012000 RVA=0x10E3410");
    }

    [Token(Token = "0x6012001")]
    [Address(RVA = "0x10E3490", Offset = "0x10E1E90", VA = "0x1810E3490", Slot = "30")]
    public override IContainer GetContainer(string containerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012001 token=0x6012001 RVA=0x10E3490");
    }

    [Token(Token = "0x6012002")]
    [Address(RVA = "0x10E3500", Offset = "0x10E1F00", VA = "0x1810E3500", Slot = "47")]
    public Ammo GetBulletAtPosition(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012002 token=0x6012002 RVA=0x10E3500");
    }

    [Token(Token = "0x6012003")]
    [Address(RVA = "0x10E35A0", Offset = "0x10E1FA0", VA = "0x1810E35A0")]
    public bool IsAmmoCompatible(Slot[] chambers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012003 token=0x6012003 RVA=0x10E35A0");
    }

    [Token(Token = "0x6012004")]
    [Address(RVA = "0x10E36C0", Offset = "0x10E20C0", VA = "0x1810E36C0", Slot = "37")]
    public override OperationResult Apply([NotNull] ItemController itemController, [NotNull] Item item, int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012004 token=0x6012004 RVA=0x10E36C0");
    }

    [Token(Token = "0x6012005")]
    [Address(RVA = "0x10E3710", Offset = "0x10E2110", VA = "0x1810E3710")]
    protected OperationResult ApplyItemBase([NotNull] ItemController itemController, [NotNull] Item item, int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012005 token=0x6012005 RVA=0x10E3710");
    }

    [Token(Token = "0x6012006")]
    [Address(RVA = "0x10E3760", Offset = "0x10E2160", VA = "0x1810E3760", Slot = "51")]
    protected virtual OperationResult ApplyItem([NotNull] ItemController itemController, [NotNull] Item item, int count, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012006 token=0x6012006 RVA=0x10E3760");
    }

    [Token(Token = "0x6012007")]
    [Address(RVA = "0x10E39C0", Offset = "0x10E23C0", VA = "0x1810E39C0", Slot = "52")]
    public virtual OperationResult ApplyWithoutRestrictions(
        [NotNull] ItemController itemController,
        [NotNull] Ammo ammo,
        int count,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012007 token=0x6012007 RVA=0x10E39C0");
    }

    [Token(Token = "0x6012008")]
    [Address(RVA = "0x10E4210", Offset = "0x10E2C10", VA = "0x1810E4210", Slot = "53")]
    public virtual bool CheckCompatibility(Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012008 token=0x6012008 RVA=0x10E4210");
    }

    [Token(Token = "0x6012009")]
    [Address(RVA = "0x10E4240", Offset = "0x10E2C40", VA = "0x1810E4240")]
    public int GetMaxVisibleAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012009 token=0x6012009 RVA=0x10E4240");
    }

    [Token(Token = "0x601200A")]
    [Address(RVA = "0x10E44D0", Offset = "0x10E2ED0", VA = "0x1810E44D0")]
    static Magazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601200A token=0x601200A RVA=0x10E44D0");
    }

    [Token(Token = "0x601200B")]
    [Address(RVA = "0x10E49B0", Offset = "0x10E33B0", VA = "0x1810E49B0")]
    [CompilerGenerated]
    private float _003CSetAttributes_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601200B token=0x601200B RVA=0x10E49B0");
    }

    [Token(Token = "0x601200C")]
    [Address(RVA = "0x10E49E0", Offset = "0x10E33E0", VA = "0x1810E49E0")]
    [CompilerGenerated]
    private string _003CSetAttributes_003Eb__26_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601200C token=0x601200C RVA=0x10E49E0");
    }

    [Token(Token = "0x601200D")]
    [Address(RVA = "0x10E1650", Offset = "0x10E0050", VA = "0x1810E1650")]
    [CompilerGenerated]
    private float _003CSetAttributes_003Eb__26_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601200D token=0x601200D RVA=0x10E1650");
    }

    [Token(Token = "0x601200E")]
    [Address(RVA = "0x10E4A90", Offset = "0x10E3490", VA = "0x1810E4A90")]
    [CompilerGenerated]
    private string _003CSetAttributes_003Eb__26_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601200E token=0x601200E RVA=0x10E4A90");
    }

    [Token(Token = "0x601200F")]
    [Address(RVA = "0x10E16B0", Offset = "0x10E00B0", VA = "0x1810E16B0")]
    [CompilerGenerated]
    private float _003CSetAttributes_003Eb__26_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601200F token=0x601200F RVA=0x10E16B0");
    }

    [Token(Token = "0x6012010")]
    [Address(RVA = "0x10E4AF0", Offset = "0x10E34F0", VA = "0x1810E4AF0")]
    [CompilerGenerated]
    private string _003CSetAttributes_003Eb__26_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012010 token=0x6012010 RVA=0x10E4AF0");
    }

    [Token(Token = "0x6012011")]
    [Address(RVA = "0x10E4B50", Offset = "0x10E3550", VA = "0x1810E4B50")]
    [CompilerGenerated]
    private float _003CSetAttributes_003Eb__26_9()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012011 token=0x6012011 RVA=0x10E4B50");
    }

    [Token(Token = "0x6012012")]
    [Address(RVA = "0x10E4B70", Offset = "0x10E3570", VA = "0x1810E4B70")]
    [CompilerGenerated]
    private string _003CSetAttributes_003Eb__26_10()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012012 token=0x6012012 RVA=0x10E4B70");
    }

    [Token(Token = "0x6012013")]
    [Address(RVA = "0x10E1900", Offset = "0x10E0300", VA = "0x1810E1900")]
    [CompilerGenerated]
    private float _003CSetAttributes_003Eb__26_12()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012013 token=0x6012013 RVA=0x10E1900");
    }

    [Token(Token = "0x6012014")]
    [Address(RVA = "0x10E4C10", Offset = "0x10E3610", VA = "0x1810E4C10")]
    [CompilerGenerated]
    private string _003CSetAttributes_003Eb__26_13()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012014 token=0x6012014 RVA=0x10E4C10");
    }

    [Token(Token = "0x6012015")]
    [Address(RVA = "0x10E4F40", Offset = "0x10E3940", VA = "0x1810E4F40")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerable<EItemInfoButton> _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012015 token=0x6012015 RVA=0x10E4F40");
    }
}
