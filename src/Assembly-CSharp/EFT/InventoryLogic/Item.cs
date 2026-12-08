// MIXED SOURCE: marked bodies are reimplemented; remaining concrete bodies explicitly throw.
// Original Token/Address/FieldOffset metadata and unrecovered declarations are retained.
// Per-member evidence: .source-status.json and .unrecovered-methods.json.

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EB5")]
public class Item
{
    [Token(Token = "0x2002EB6")]
    private sealed class ItemComparer : IEqualityComparer<Item>
    {
        [Token(Token = "0x6011E87")]
        [Address(RVA = "0x10C9F50", Offset = "0x10C8950", VA = "0x1810C9F50", Slot = "4")]
        public bool Equals(Item x, Item y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E87 token=0x6011E87 RVA=0x10C9F50");
        }

        [Token(Token = "0x6011E88")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        public int GetHashCode(Item obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E88 token=0x6011E88 RVA=0x6C36F0");
        }

        [Token(Token = "0x6011E89")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ItemComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E89 token=0x6011E89 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2002EB7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F813")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F814")]
        [FieldOffset(Offset = "0x8")]
        public static Func<float> _003C_003E9__70_1;

        [Token(Token = "0x400F815")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__70_2;

        [Token(Token = "0x400F816")]
        [FieldOffset(Offset = "0x18")]
        public static Func<string> _003C_003E9__70_5;

        [Token(Token = "0x400F817")]
        [FieldOffset(Offset = "0x20")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__70_6;

        [Token(Token = "0x400F818")]
        [FieldOffset(Offset = "0x28")]
        public static Func<EBodyPartColliderType, bool> _003C_003E9__75_0;

        [Token(Token = "0x400F819")]
        [FieldOffset(Offset = "0x30")]
        public static Func<DogtagComponent, DogtagComponent, bool> _003C_003E9__133_0;

        [Token(Token = "0x400F81A")]
        [FieldOffset(Offset = "0x38")]
        public static Func<RepairableComponent, RepairableComponent, bool> _003C_003E9__133_1;

        [Token(Token = "0x400F81B")]
        [FieldOffset(Offset = "0x40")]
        public static Func<MedKitComponent, MedKitComponent, bool> _003C_003E9__133_2;

        [Token(Token = "0x400F81C")]
        [FieldOffset(Offset = "0x48")]
        public static Func<FoodDrinkComponent, FoodDrinkComponent, bool> _003C_003E9__133_3;

        [Token(Token = "0x400F81D")]
        [FieldOffset(Offset = "0x50")]
        public static Func<KeyComponent, KeyComponent, bool> _003C_003E9__133_4;

        [Token(Token = "0x400F81E")]
        [FieldOffset(Offset = "0x58")]
        public static Func<ResourceComponent, ResourceComponent, bool> _003C_003E9__133_5;

        [Token(Token = "0x400F81F")]
        [FieldOffset(Offset = "0x60")]
        public static Func<SideEffectComponent, SideEffectComponent, bool> _003C_003E9__133_6;

        [Token(Token = "0x400F820")]
        [FieldOffset(Offset = "0x68")]
        public static Func<RepairKitComponent, RepairKitComponent, bool> _003C_003E9__133_7;

        [Token(Token = "0x400F821")]
        [FieldOffset(Offset = "0x70")]
        public static Func<BuffComponent, BuffComponent, bool> _003C_003E9__133_8;

        [Token(Token = "0x400F822")]
        [FieldOffset(Offset = "0x78")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__133_9;

        [Token(Token = "0x400F823")]
        [FieldOffset(Offset = "0x80")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__133_10;

        [Token(Token = "0x400F824")]
        [FieldOffset(Offset = "0x88")]
        public static Func<Item, IContainer, bool> _003C_003E9__144_0;

        [Token(Token = "0x400F825")]
        [FieldOffset(Offset = "0x90")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__145_1;

        [Token(Token = "0x6011E8A")]
        [Address(RVA = "0x10C9F90", Offset = "0x10C8990", VA = "0x1810C9F90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E8A token=0x6011E8A RVA=0x10C9F90");
        }

        [Token(Token = "0x6011E8B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E8B token=0x6011E8B RVA=0x6C2000");
        }

        [Token(Token = "0x6011E8C")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0")]
        internal float _003C_002Ector_003Eb__70_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E8C token=0x6011E8C RVA=0x7D5FC0");
        }

        [Token(Token = "0x6011E8D")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__70_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E8D token=0x6011E8D RVA=0xB5B000");
        }

        [Token(Token = "0x6011E8E")]
        [Address(RVA = "0x10CA030", Offset = "0x10C8A30", VA = "0x1810CA030")]
        internal string _003C_002Ector_003Eb__70_5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E8E token=0x6011E8E RVA=0x10CA030");
        }

        [Token(Token = "0x6011E8F")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__70_6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E8F token=0x6011E8F RVA=0xB5B000");
        }

        [Token(Token = "0x6011E90")]
        [Address(RVA = "0x1063050", Offset = "0x1061A50", VA = "0x181063050")]
        internal bool _003CIsArmorMod_003Eb__75_0(EBodyPartColliderType collider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E90 token=0x6011E90 RVA=0x1063050");
        }

        [Token(Token = "0x6011E91")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        internal bool _003CCompare_003Eb__133_0(DogtagComponent comp1, DogtagComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E91 token=0x6011E91 RVA=0x6C3680");
        }

        [Token(Token = "0x6011E92")]
        [Address(RVA = "0x10CA0F0", Offset = "0x10C8AF0", VA = "0x1810CA0F0")]
        internal bool _003CCompare_003Eb__133_1(RepairableComponent comp1, RepairableComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E92 token=0x6011E92 RVA=0x10CA0F0");
        }

        [Token(Token = "0x6011E93")]
        [Address(RVA = "0x10CA1B0", Offset = "0x10C8BB0", VA = "0x1810CA1B0")]
        internal bool _003CCompare_003Eb__133_2(MedKitComponent comp1, MedKitComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E93 token=0x6011E93 RVA=0x10CA1B0");
        }

        [Token(Token = "0x6011E94")]
        [Address(RVA = "0x10CA2E0", Offset = "0x10C8CE0", VA = "0x1810CA2E0")]
        internal bool _003CCompare_003Eb__133_3(FoodDrinkComponent comp1, FoodDrinkComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E94 token=0x6011E94 RVA=0x10CA2E0");
        }

        [Token(Token = "0x6011E95")]
        [Address(RVA = "0x10CA420", Offset = "0x10C8E20", VA = "0x1810CA420")]
        internal bool _003CCompare_003Eb__133_4(KeyComponent comp1, KeyComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E95 token=0x6011E95 RVA=0x10CA420");
        }

        [Token(Token = "0x6011E96")]
        [Address(RVA = "0x10CA450", Offset = "0x10C8E50", VA = "0x1810CA450")]
        internal bool _003CCompare_003Eb__133_5(ResourceComponent comp1, ResourceComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E96 token=0x6011E96 RVA=0x10CA450");
        }

        [Token(Token = "0x6011E97")]
        [Address(RVA = "0x10CA4E0", Offset = "0x10C8EE0", VA = "0x1810CA4E0")]
        internal bool _003CCompare_003Eb__133_6(SideEffectComponent comp1, SideEffectComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E97 token=0x6011E97 RVA=0x10CA4E0");
        }

        [Token(Token = "0x6011E98")]
        [Address(RVA = "0x10CA570", Offset = "0x10C8F70", VA = "0x1810CA570")]
        internal bool _003CCompare_003Eb__133_7(RepairKitComponent comp1, RepairKitComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E98 token=0x6011E98 RVA=0x10CA570");
        }

        [Token(Token = "0x6011E99")]
        [Address(RVA = "0x10CA600", Offset = "0x10C9000", VA = "0x1810CA600")]
        internal bool _003CCompare_003Eb__133_8(BuffComponent comp1, BuffComponent comp2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E99 token=0x6011E99 RVA=0x10CA600");
        }

        [Token(Token = "0x6011E9A")]
        [Address(RVA = "0x10CA6E0", Offset = "0x10C90E0", VA = "0x1810CA6E0")]
        internal IEnumerable<Item> _003CCompare_003Eb__133_9(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E9A token=0x6011E9A RVA=0x10CA6E0");
        }

        [Token(Token = "0x6011E9B")]
        [Address(RVA = "0x10CA730", Offset = "0x10C9130", VA = "0x1810CA730")]
        internal IEnumerable<Item> _003CCompare_003Eb__133_10(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E9B token=0x6011E9B RVA=0x10CA730");
        }

        [Token(Token = "0x6011E9C")]
        [Address(RVA = "0x90B120", Offset = "0x909B20", VA = "0x18090B120")]
        internal bool _003CGetAllVisibleItems_003Eb__144_0(Item item, IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E9C token=0x6011E9C RVA=0x90B120");
        }

        [Token(Token = "0x6011E9D")]
        [Address(RVA = "0x10CA780", Offset = "0x10C9180", VA = "0x1810CA780")]
        internal IEnumerable<Item> _003CTraverseTree_003Eb__145_1(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E9D token=0x6011E9D RVA=0x10CA780");
        }
    }

    [Token(Token = "0x2002EB8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass141_0<TEnum, TSpecification>
        where TEnum : Enum
        where TSpecification : ISpecification
    {
        [Token(Token = "0x400F826")]
        [FieldOffset(Offset = "0x0")]
        public string postfix;

        [Token(Token = "0x400F827")]
        [FieldOffset(Offset = "0x0")]
        public EItemAttributeDisplayType displayType;

        [Token(Token = "0x400F828")]
        [FieldOffset(Offset = "0x0")]
        public EItemAttributeLabelVariations variation;

        [Token(Token = "0x400F829")]
        [FieldOffset(Offset = "0x0")]
        public Func<EItemAttributeDisplayType> _003C_003E9__3;

        [Token(Token = "0x6011E9E")]
        public _003C_003Ec__DisplayClass141_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E9E token=0x6011E9E RVA=unavailable");
        }

        [Token(Token = "0x6011E9F")]
        internal ItemAttribute _003CCreateAttributesFromDictionary_003Eb__0(KeyValuePair<TEnum, TSpecification> spec)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E9F token=0x6011E9F RVA=unavailable");
        }

        [Token(Token = "0x6011EA0")]
        internal EItemAttributeDisplayType _003CCreateAttributesFromDictionary_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA0 token=0x6011EA0 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002EB9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass141_1<TEnum, TSpecification>
        where TEnum : Enum
        where TSpecification : ISpecification
    {
        [Token(Token = "0x400F82A")]
        [FieldOffset(Offset = "0x0")]
        public KeyValuePair<TEnum, TSpecification> spec;

        [Token(Token = "0x400F82B")]
        [FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass141_0<TEnum, TSpecification> CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6011EA1")]
        public _003C_003Ec__DisplayClass141_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA1 token=0x6011EA1 RVA=unavailable");
        }

        [Token(Token = "0x6011EA2")]
        internal float _003CCreateAttributesFromDictionary_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA2 token=0x6011EA2 RVA=unavailable");
        }

        [Token(Token = "0x6011EA3")]
        internal string _003CCreateAttributesFromDictionary_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA3 token=0x6011EA3 RVA=unavailable");
        }

        [Token(Token = "0x6011EA4")]
        internal string _003CCreateAttributesFromDictionary_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA4 token=0x6011EA4 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002EBA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass143_0
    {
        [Token(Token = "0x400F82C")]
        [FieldOffset(Offset = "0x10")]
        public ItemAttribute itemAttribute;

        [Token(Token = "0x6011EA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass143_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA5 token=0x6011EA5 RVA=0x6C2000");
        }

        [Token(Token = "0x6011EA6")]
        [Address(RVA = "0x10CA7D0", Offset = "0x10C91D0", VA = "0x1810CA7D0")]
        internal bool _003CAddOrReplaceAttribute_003Eb__0(ItemAttribute attr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA6 token=0x6011EA6 RVA=0x10CA7D0");
        }
    }

    [Token(Token = "0x2002EBB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass145_0
    {
        [Token(Token = "0x400F82D")]
        [FieldOffset(Offset = "0x10")]
        public Func<Item, IContainer, bool> weHaveToGoDeeper;

        [Token(Token = "0x400F82E")]
        [FieldOffset(Offset = "0x18")]
        public Item item;

        [Token(Token = "0x400F82F")]
        [FieldOffset(Offset = "0x20")]
        public Func<IContainer, bool> _003C_003E9__0;

        [Token(Token = "0x6011EA7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass145_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA7 token=0x6011EA7 RVA=0x6C2000");
        }

        [Token(Token = "0x6011EA8")]
        [Address(RVA = "0x10CA810", Offset = "0x10C9210", VA = "0x1810CA810")]
        internal bool _003CTraverseTree_003Eb__0(IContainer container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA8 token=0x6011EA8 RVA=0x10CA810");
        }
    }

    [Token(Token = "0x2002EBC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass147_0<TEnum>
        where TEnum : Enum
    {
        [Token(Token = "0x400F830")]
        [FieldOffset(Offset = "0x0")]
        public EItemAttributeDisplayType displayType;

        [Token(Token = "0x400F831")]
        [FieldOffset(Offset = "0x0")]
        public Func<EItemAttributeDisplayType> _003C_003E9__0;

        [Token(Token = "0x6011EA9")]
        public _003C_003Ec__DisplayClass147_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EA9 token=0x6011EA9 RVA=unavailable");
        }

        [Token(Token = "0x6011EAA")]
        internal EItemAttributeDisplayType _003CCreateAttributesFromDictionary_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EAA token=0x6011EAA RVA=unavailable");
        }
    }

    [Token(Token = "0x2002EBD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass147_1<TEnum>
        where TEnum : Enum
    {
        [Token(Token = "0x400F832")]
        [FieldOffset(Offset = "0x0")]
        public DamageEffectSpecification spec;

        [Token(Token = "0x6011EAB")]
        public _003C_003Ec__DisplayClass147_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EAB token=0x6011EAB RVA=unavailable");
        }

        [Token(Token = "0x6011EAC")]
        internal string _003CCreateAttributesFromDictionary_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EAC token=0x6011EAC RVA=unavailable");
        }
    }

    [Token(Token = "0x2002EBE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass147_2<TEnum>
        where TEnum : Enum
    {
        [Token(Token = "0x400F833")]
        [FieldOffset(Offset = "0x0")]
        public string replacement;

        [Token(Token = "0x400F834")]
        [FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass147_1<TEnum> CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6011EAD")]
        public _003C_003Ec__DisplayClass147_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EAD token=0x6011EAD RVA=unavailable");
        }

        [Token(Token = "0x6011EAE")]
        internal string _003CCreateAttributesFromDictionary_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EAE token=0x6011EAE RVA=unavailable");
        }
    }

    [Token(Token = "0x2002EBF")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemInteractionButtons_003Ed__140
        : IEnumerable<EItemInfoButton>,
            IEnumerable,
            IEnumerator<EItemInfoButton>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F835")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F836")]
        [FieldOffset(Offset = "0x14")]
        private EItemInfoButton _003C_003E2__current;

        [Token(Token = "0x400F837")]
        [FieldOffset(Offset = "0x18")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F838")]
        [FieldOffset(Offset = "0x20")]
        public Item _003C_003E4__this;

        [Token(Token = "0x400F839")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator<EItemInfoButton> _003C_003E7__wrap1;

        [Token(Token = "0x17002D29")]
        private EItemInfoButton System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002ECurrent
        {
            [Token(Token = "0x6011EB3")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB3 token=0x6011EB3 RVA=0x871A20"); }
        }

        [Token(Token = "0x17002D2A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011EB5")]
            [Address(RVA = "0x10CAFE0", Offset = "0x10C99E0", VA = "0x1810CAFE0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB5 token=0x6011EB5 RVA=0x10CAFE0"); }
        }

        [Token(Token = "0x6011EAF")]
        [Address(RVA = "0x1060EB0", Offset = "0x105F8B0", VA = "0x181060EB0")]
        [DebuggerHidden]
        public _003Cget_ItemInteractionButtons_003Ed__140(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EAF token=0x6011EAF RVA=0x1060EB0");
        }

        [Token(Token = "0x6011EB0")]
        [Address(RVA = "0x10CA840", Offset = "0x10C9240", VA = "0x1810CA840", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB0 token=0x6011EB0 RVA=0x10CA840");
        }

        [Token(Token = "0x6011EB1")]
        [Address(RVA = "0x10CA910", Offset = "0x10C9310", VA = "0x1810CA910", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB1 token=0x6011EB1 RVA=0x10CA910");
        }

        [Token(Token = "0x6011EB2")]
        [Address(RVA = "0x10CAF40", Offset = "0x10C9940", VA = "0x1810CAF40")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB2 token=0x6011EB2 RVA=0x10CAF40");
        }

        [Token(Token = "0x6011EB4")]
        [Address(RVA = "0x10CAFA0", Offset = "0x10C99A0", VA = "0x1810CAFA0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB4 token=0x6011EB4 RVA=0x10CAFA0");
        }

        [Token(Token = "0x6011EB6")]
        [Address(RVA = "0x10CB030", Offset = "0x10C9A30", VA = "0x1810CB030", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<EItemInfoButton> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EEItemInfoButton_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB6 token=0x6011EB6 RVA=0x10CB030");
        }

        [Token(Token = "0x6011EB7")]
        [Address(RVA = "0x10CB030", Offset = "0x10C9A30", VA = "0x1810CB030", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011EB7 token=0x6011EB7 RVA=0x10CB030");
        }
    }

    [Token(Token = "0x400F800")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly int? DiscardLimit__BackingField;

    [Token(Token = "0x400F801")]
    [FieldOffset(Offset = "0x18")]
    public bool UnlimitedCount;

    [Token(Token = "0x400F802")]
    [FieldOffset(Offset = "0x1C")]
    public int BuyRestrictionMax;

    [Token(Token = "0x400F803")]
    [FieldOffset(Offset = "0x20")]
    [DefaultValue(0)]
    [Diffable]
    public int BuyRestrictionCurrent;

    [Token(Token = "0x400F804")]
    [FieldOffset(Offset = "0x24")]
    [DefaultValue(1)]
    [Diffable]
    public int StackObjectsCount;

    [Token(Token = "0x400F805")]
    [FieldOffset(Offset = "0x28")]
    public int Version;

    [Token(Token = "0x400F806")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly IEqualityComparer<Item> ItemNoHashComparer__BackingField;

    [Token(Token = "0x400F807")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Id__BackingField;

    [Token(Token = "0x400F808")]
    [FieldOffset(Offset = "0x38")]
    [CanBeNull]
    public ItemAddress OriginalAddress;

    [Token(Token = "0x400F809")]
    [FieldOffset(Offset = "0x40")]
    protected internal readonly List<IItemComponent> Components;

    [Token(Token = "0x400F80A")]
    [FieldOffset(Offset = "0x48")]
    private string _toStringCache;

    [Token(Token = "0x400F80B")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private ItemAddress CurrentAddress__BackingField;

    [NonSerialized]
    [Token(Token = "0x400F80C")]
    [FieldOffset(Offset = "0x58")]
    public readonly BindableEvent<Item> ChildrenChanged;

    [Token(Token = "0x400F80D")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly ItemTemplate Template__BackingField;

    [Token(Token = "0x400F80E")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private bool SpawnedInSession__BackingField;

    [Token(Token = "0x400F80F")]
    [FieldOffset(Offset = "0x6C")]
    [Diffable]
    [DefaultValue(EItemPinLockState.Free)]
    public EItemPinLockState PinLockState;

    [Token(Token = "0x400F810")]
    [FieldOffset(Offset = "0x70")]
    public List<ItemAttribute> Attributes;

    [Token(Token = "0x400F811")]
    [FieldOffset(Offset = "0x8")]
    private static readonly IEnumerable<EItemInfoButton> _itemInteractions;

    [Token(Token = "0x400F812")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<Enum, string> _replacements;

    [Token(Token = "0x17002CF6")]
    public string Name
    {
        [Token(Token = "0x6011E34")]
        [Address(RVA = "0x10C48E0", Offset = "0x10C32E0", VA = "0x1810C48E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E34 token=0x6011E34 RVA=0x10C48E0"); }
    }

    [Token(Token = "0x17002CF7")]
    public string ShortName
    {
        [Token(Token = "0x6011E35")]
        [Address(RVA = "0x10C4910", Offset = "0x10C3310", VA = "0x1810C4910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E35 token=0x6011E35 RVA=0x10C4910"); }
    }

    [Token(Token = "0x17002CF8")]
    public string Description
    {
        [Token(Token = "0x6011E36")]
        [Address(RVA = "0x10C4940", Offset = "0x10C3340", VA = "0x1810C4940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E36 token=0x6011E36 RVA=0x10C4940"); }
    }

    [Token(Token = "0x17002CF9")]
    public virtual float TotalWeight
    {
        [Token(Token = "0x6011E37")]
        [Address(RVA = "0x10C4A30", Offset = "0x10C3430", VA = "0x1810C4A30", Slot = "4")]
        get
        {
            // Reimplemented token=0x06011E37 nativeRVA=0x10C4A30.
            // Evidence: evidence/inventory-methods-native.json.
            return Weight * (StackObjectsCount > 0 ? StackObjectsCount : 1);
        }
    }

    [Token(Token = "0x17002CFA")]
    protected virtual float Weight
    {
        [Token(Token = "0x6011E38")]
        [Address(RVA = "0x10C4A80", Offset = "0x10C3480", VA = "0x1810C4A80", Slot = "5")]
        get
        {
            // Reimplemented token=0x06011E38 nativeRVA=0x10C4A80.
            // Evidence: evidence/inventory-methods-native.json.
            return Template.Weight;
        }
    }

    [Token(Token = "0x17002CFB")]
    public bool ExaminedByDefault
    {
        [Token(Token = "0x6011E39")]
        [Address(RVA = "0x10C4AB0", Offset = "0x10C34B0", VA = "0x1810C4AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E39 token=0x6011E39 RVA=0x10C4AB0"); }
    }

    [Token(Token = "0x17002CFC")]
    public float ExamineTime
    {
        [Token(Token = "0x6011E3A")]
        [Address(RVA = "0x10C4AE0", Offset = "0x10C34E0", VA = "0x1810C4AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E3A token=0x6011E3A RVA=0x10C4AE0"); }
    }

    [Token(Token = "0x17002CFD")]
    public virtual bool QuestItem
    {
        [Token(Token = "0x6011E3B")]
        [Address(RVA = "0x10C4B10", Offset = "0x10C3510", VA = "0x1810C4B10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E3B token=0x6011E3B RVA=0x10C4B10"); }
    }

    [Token(Token = "0x17002CFE")]
    public TaxonomyColor BackgroundColor
    {
        [Token(Token = "0x6011E3C")]
        [Address(RVA = "0x10C4B40", Offset = "0x10C3540", VA = "0x1810C4B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E3C token=0x6011E3C RVA=0x10C4B40"); }
    }

    [Token(Token = "0x17002CFF")]
    public int StackMaxSize
    {
        [Token(Token = "0x6011E3D")]
        [Address(RVA = "0x10C4B70", Offset = "0x10C3570", VA = "0x1810C4B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E3D token=0x6011E3D RVA=0x10C4B70"); }
    }

    [Token(Token = "0x17002D00")]
    public string ItemSound
    {
        [Token(Token = "0x6011E3E")]
        [Address(RVA = "0x10C4BA0", Offset = "0x10C35A0", VA = "0x1810C4BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E3E token=0x6011E3E RVA=0x10C4BA0"); }
    }

    [Token(Token = "0x17002D01")]
    public virtual ResourceKey Prefab
    {
        [Token(Token = "0x6011E3F")]
        [Address(RVA = "0x10C4BD0", Offset = "0x10C35D0", VA = "0x1810C4BD0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E3F token=0x6011E3F RVA=0x10C4BD0"); }
    }

    [Token(Token = "0x17002D02")]
    public ResourceKey UsePrefab
    {
        [Token(Token = "0x6011E40")]
        [Address(RVA = "0x10C4C00", Offset = "0x10C3600", VA = "0x1810C4C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E40 token=0x6011E40 RVA=0x10C4C00"); }
    }

    [Token(Token = "0x17002D03")]
    public bool NotShownInSlot
    {
        [Token(Token = "0x6011E41")]
        [Address(RVA = "0x10C4C30", Offset = "0x10C3630", VA = "0x1810C4C30")]
        get
        {
            // Reimplemented token=0x06011E41 nativeRVA=0x10C4C30.
            // Evidence: evidence/inventory-methods-native.json.
            return Template.NotShownInSlot;
        }
    }

    [Token(Token = "0x17002D04")]
    public bool ShownInSlot
    {
        [Token(Token = "0x6011E42")]
        [Address(RVA = "0x10C4C60", Offset = "0x10C3660", VA = "0x1810C4C60")]
        get
        {
            // Reimplemented token=0x06011E42 nativeRVA=0x10C4C60.
            // Evidence: evidence/inventory-methods-native.json.
            return !Template.NotShownInSlot;
        }
    }

    [Token(Token = "0x17002D05")]
    public int LootExperience
    {
        [Token(Token = "0x6011E43")]
        [Address(RVA = "0x10C4CA0", Offset = "0x10C36A0", VA = "0x1810C4CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E43 token=0x6011E43 RVA=0x10C4CA0"); }
    }

    [Token(Token = "0x17002D06")]
    public bool HideEntrails
    {
        [Token(Token = "0x6011E44")]
        [Address(RVA = "0x10C4CD0", Offset = "0x10C36D0", VA = "0x1810C4CD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E44 token=0x6011E44 RVA=0x10C4CD0"); }
    }

    [Token(Token = "0x17002D07")]
    public int ExamineExperience
    {
        [Token(Token = "0x6011E45")]
        [Address(RVA = "0x10C4D00", Offset = "0x10C3700", VA = "0x1810C4D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E45 token=0x6011E45 RVA=0x10C4D00"); }
    }

    [Token(Token = "0x17002D08")]
    public int RepairCost
    {
        [Token(Token = "0x6011E46")]
        [Address(RVA = "0x10C4D30", Offset = "0x10C3730", VA = "0x1810C4D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E46 token=0x6011E46 RVA=0x10C4D30"); }
    }

    [Token(Token = "0x17002D09")]
    public int RepairSpeed
    {
        [Token(Token = "0x6011E47")]
        [Address(RVA = "0x10C4D60", Offset = "0x10C3760", VA = "0x1810C4D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E47 token=0x6011E47 RVA=0x10C4D60"); }
    }

    [Token(Token = "0x17002D0A")]
    public virtual bool MergesWithChildren
    {
        [Token(Token = "0x6011E48")]
        [Address(RVA = "0x10C4D90", Offset = "0x10C3790", VA = "0x1810C4D90", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E48 token=0x6011E48 RVA=0x10C4D90"); }
    }

    [Token(Token = "0x17002D0B")]
    public virtual bool CanSellOnRagfair
    {
        [Token(Token = "0x6011E49")]
        [Address(RVA = "0x10C4DC0", Offset = "0x10C37C0", VA = "0x1810C4DC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E49 token=0x6011E49 RVA=0x10C4DC0"); }
    }

    [Token(Token = "0x17002D0C")]
    public virtual int RagfairLevelToTrade
    {
        [Token(Token = "0x6011E4A")]
        [Address(RVA = "0x10C4DF0", Offset = "0x10C37F0", VA = "0x1810C4DF0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E4A token=0x6011E4A RVA=0x10C4DF0"); }
    }

    [Token(Token = "0x17002D0D")]
    public bool CanRequireOnRagfair
    {
        [Token(Token = "0x6011E4B")]
        [Address(RVA = "0x10C4E20", Offset = "0x10C3820", VA = "0x1810C4E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E4B token=0x6011E4B RVA=0x10C4E20"); }
    }

    [Token(Token = "0x17002D0E")]
    public MongoID[] ConflictingItems
    {
        [Token(Token = "0x6011E4C")]
        [Address(RVA = "0x10C4E50", Offset = "0x10C3850", VA = "0x1810C4E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E4C token=0x6011E4C RVA=0x10C4E50"); }
    }

    [Token(Token = "0x17002D0F")]
    public bool IsUnremovable
    {
        [Token(Token = "0x6011E4D")]
        [Address(RVA = "0x10C4E80", Offset = "0x10C3880", VA = "0x1810C4E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E4D token=0x6011E4D RVA=0x10C4E80"); }
    }

    [Token(Token = "0x17002D10")]
    public bool IsSpecialSlotOnly
    {
        [Token(Token = "0x6011E4E")]
        [Address(RVA = "0x10C4EB0", Offset = "0x10C38B0", VA = "0x1810C4EB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E4E token=0x6011E4E RVA=0x10C4EB0"); }
    }

    [Token(Token = "0x17002D11")]
    public bool CanSellOnRagfairRaidRelated
    {
        [Token(Token = "0x6011E4F")]
        [Address(RVA = "0x10C4EE0", Offset = "0x10C38E0", VA = "0x1810C4EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E4F token=0x6011E4F RVA=0x10C4EE0"); }
    }

    [Token(Token = "0x17002D12")]
    public bool IsSecretExitRequirement
    {
        [Token(Token = "0x6011E50")]
        [Address(RVA = "0x10C4F00", Offset = "0x10C3900", VA = "0x1810C4F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E50 token=0x6011E50 RVA=0x10C4F00"); }
    }

    [Token(Token = "0x17002D13")]
    public bool LeftHandItem
    {
        [Token(Token = "0x6011E51")]
        [Address(RVA = "0x10C4F30", Offset = "0x10C3930", VA = "0x1810C4F30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E51 token=0x6011E51 RVA=0x10C4F30"); }
    }

    [Token(Token = "0x17002D14")]
    public virtual int? DiscardLimit
    {
        [Token(Token = "0x6011E52")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011E52 nativeRVA=0x747140.
            // Evidence: evidence/inventory-methods-native.json.
            return DiscardLimit__BackingField;
        }
    }

    [Token(Token = "0x17002D15")]
    public bool IsEmptyStack
    {
        [Token(Token = "0x6011E53")]
        [Address(RVA = "0x10C4F60", Offset = "0x10C3960", VA = "0x1810C4F60")]
        get
        {
            // Reimplemented token=0x06011E53 nativeRVA=0x10C4F60.
            // Evidence: evidence/simple-method-candidates.json.
            return StackObjectsCount <= 0;
        }
    }

    [Token(Token = "0x17002D16")]
    private static IEqualityComparer<Item> ItemNoHashComparer
    {
        [Token(Token = "0x6011E5A")]
        [Address(RVA = "0x10C6780", Offset = "0x10C5180", VA = "0x1810C6780")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E5A token=0x6011E5A RVA=0x10C6780"); }
    }

    [Token(Token = "0x17002D17")]
    public string Id
    {
        [Token(Token = "0x6011E5B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E5B token=0x6011E5B RVA=0x78C440"); }
    }

    [Token(Token = "0x17002D18")]
    public virtual int Width
    {
        [Token(Token = "0x6011E5C")]
        [Address(RVA = "0x10C67E0", Offset = "0x10C51E0", VA = "0x1810C67E0", Slot = "13")]
        get
        {
            // Reimplemented token=0x06011E5C nativeRVA=0x10C67E0.
            // Evidence: evidence/inventory-methods-native.json.
            return Template.Width;
        }
    }

    [Token(Token = "0x17002D19")]
    public virtual int Height
    {
        [Token(Token = "0x6011E5D")]
        [Address(RVA = "0x10C6810", Offset = "0x10C5210", VA = "0x1810C6810", Slot = "14")]
        get
        {
            // Reimplemented token=0x06011E5D nativeRVA=0x10C6810.
            // Evidence: evidence/inventory-methods-native.json.
            return Template.Height;
        }
    }

    [Token(Token = "0x17002D1A")]
    [CanBeNull]
    public ItemAddress CurrentAddress
    {
        [Token(Token = "0x6011E5E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E5E token=0x6011E5E RVA=0x7226E0"); }
        [Token(Token = "0x6011E5F")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E5F token=0x6011E5F RVA=0x7226F0"); }
    }

    [Token(Token = "0x17002D1B")]
    public ItemAddress Parent
    {
        [Token(Token = "0x6011E60")]
        [Address(RVA = "0x10C6840", Offset = "0x10C5240", VA = "0x1810C6840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E60 token=0x6011E60 RVA=0x10C6840"); }
    }

    [Token(Token = "0x17002D1C")]
    public IItemOwner Owner
    {
        [Token(Token = "0x6011E61")]
        [Address(RVA = "0x10C68E0", Offset = "0x10C52E0", VA = "0x1810C68E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E61 token=0x6011E61 RVA=0x10C68E0"); }
    }

    [Token(Token = "0x17002D1D")]
    public virtual ItemTemplate Template
    {
        [Token(Token = "0x6011E62")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011E62 nativeRVA=0x7227C0.
            // Evidence: evidence/inventory-methods-native.json.
            return Template__BackingField;
        }
    }

    [Token(Token = "0x17002D1E")]
    public virtual bool IsContainer
    {
        [Token(Token = "0x6011E63")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "16")]
        get
        {
            // Reimplemented token=0x06011E63 nativeRVA=0x6C3680.
            // Evidence: evidence/simple-method-candidates.json.
            return false;
        }
    }

    [Token(Token = "0x17002D1F")]
    public virtual bool CanBePickedUp
    {
        [Token(Token = "0x6011E64")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "17")]
        get
        {
            // Reimplemented token=0x06011E64 nativeRVA=0x746A10.
            // Evidence: evidence/simple-method-candidates.json.
            return true;
        }
    }

    [Token(Token = "0x17002D20")]
    public MongoID TemplateId
    {
        [Token(Token = "0x6011E65")]
        [Address(RVA = "0x10C6980", Offset = "0x10C5380", VA = "0x1810C6980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E65 token=0x6011E65 RVA=0x10C6980"); }
    }

    [Token(Token = "0x17002D21")]
    public string StringTemplateId
    {
        [Token(Token = "0x6011E66")]
        [Address(RVA = "0x10C69D0", Offset = "0x10C53D0", VA = "0x1810C69D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E66 token=0x6011E66 RVA=0x10C69D0"); }
    }

    [Token(Token = "0x17002D22")]
    [DefaultValue(false)]
    [Diffable]
    public virtual bool SpawnedInSession
    {
        [Token(Token = "0x6011E67")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011E67 nativeRVA=0x714AA0.
            // Evidence: evidence/inventory-methods-native.json.
            return SpawnedInSession__BackingField;
        }
        [Token(Token = "0x6011E68")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0", Slot = "19")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E68 token=0x6011E68 RVA=0x10C6AA0"); }
    }

    [Token(Token = "0x17002D23")]
    public virtual bool MarkedAsSpawnedInSession
    {
        [Token(Token = "0x6011E69")]
        [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E69 token=0x6011E69 RVA=0xD7C1A0"); }
    }

    [Token(Token = "0x17002D24")]
    public virtual bool ImportantForCheckSpawnedInSession
    {
        [Token(Token = "0x6011E6A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "21")]
        get
        {
            // Reimplemented token=0x06011E6A nativeRVA=0x746A10.
            // Evidence: evidence/simple-method-candidates.json.
            return true;
        }
    }

    [Token(Token = "0x17002D25")]
    public bool LimitedDiscard
    {
        [Token(Token = "0x6011E6B")]
        [Address(RVA = "0x10C6AB0", Offset = "0x10C54B0", VA = "0x1810C6AB0")]
        get
        {
            // Reimplemented token=0x06011E6B nativeRVA=0x10C6AB0.
            // Evidence: evidence/inventory-methods-native.json.
            return Undiscardable || (!SpawnedInSession && DiscardLimit.HasValue);
        }
    }

    [Token(Token = "0x17002D26")]
    public virtual bool Undiscardable
    {
        [Token(Token = "0x6011E6C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "22")]
        get
        {
            // Reimplemented token=0x06011E6C nativeRVA=0x6C3680.
            // Evidence: evidence/simple-method-candidates.json.
            return false;
        }
    }

    [Token(Token = "0x17002D27")]
    public bool CanBeRagfairForbidden
    {
        [Token(Token = "0x6011E78")]
        [Address(RVA = "0x10C8190", Offset = "0x10C6B90", VA = "0x1810C8190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E78 token=0x6011E78 RVA=0x10C8190"); }
    }

    [Token(Token = "0x17002D28")]
    public virtual IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6011E7A")]
        [Address(RVA = "0x10C83A0", Offset = "0x10C6DA0", VA = "0x1810C83A0", Slot = "27")]
        [IteratorStateMachine(typeof(_003Cget_ItemInteractionButtons_003Ed__140))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E7A token=0x6011E7A RVA=0x10C83A0"); }
    }

    [Token(Token = "0x6011E54")]
    [Address(RVA = "0x10C4F70", Offset = "0x10C3970", VA = "0x1810C4F70")]
    public Item(string id, ItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E54 token=0x6011E54 RVA=0x10C4F70");
    }

    [Token(Token = "0x6011E55")]
    [Address(RVA = "0x10C5E90", Offset = "0x10C4890", VA = "0x1810C5E90")]
    public Option CheckAction([CanBeNull] ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E55 token=0x6011E55 RVA=0x10C5E90");
    }

    [Token(Token = "0x6011E56")]
    [Address(RVA = "0x10C6120", Offset = "0x10C4B20", VA = "0x1810C6120")]
    private string GetSizeAttribute(int down, int up, int left, int right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E56 token=0x6011E56 RVA=0x10C6120");
    }

    [Token(Token = "0x6011E57")]
    [Address(RVA = "0x10C64E0", Offset = "0x10C4EE0", VA = "0x1810C64E0", Slot = "12")]
    public virtual IntVec2 CalculateCellSize()
    {
        // Reimplemented token=0x06011E57 nativeRVA=0x10C64E0.
        // Evidence: evidence/inventory-methods-native.json.
        return new IntVec2(Width, Height);
    }

    [Token(Token = "0x6011E58")]
    [Address(RVA = "0x10C6530", Offset = "0x10C4F30", VA = "0x1810C6530")]
    public IntVec2 CalculateRotatedSize(ItemRotation rotation)
    {
        // Reimplemented token=0x06011E58 nativeRVA=0x10C6530.
        // Evidence: evidence/inventory-methods-native.json.
        IntVec2 size = CalculateCellSize();
        return rotation == ItemRotation.Horizontal ? size : new IntVec2(size.Y, size.X);
    }

    [Token(Token = "0x6011E59")]
    [Address(RVA = "0x10C6590", Offset = "0x10C4F90", VA = "0x1810C6590")]
    public bool IsArmorMod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E59 token=0x6011E59 RVA=0x10C6590");
    }

    [Token(Token = "0x6011E6D")]
    [Address(RVA = "0x10C6B40", Offset = "0x10C5540", VA = "0x1810C6B40")]
    public void RaiseRefreshEvent(bool refreshIcon = false, bool checkMagazine = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E6D token=0x6011E6D RVA=0x10C6B40");
    }

    [Token(Token = "0x6011E6E")]
    protected T GetTemplate<T>()
        where T : ItemTemplate
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E6E token=0x6011E6E RVA=unavailable");
    }

    [Token(Token = "0x6011E6F")]
    public bool TryGetItemComponent<T>(out T component)
        where T : class, IItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E6F token=0x6011E6F RVA=unavailable");
    }

    [Token(Token = "0x6011E70")]
    private bool ComponentsEqual<TComponent>(Item item, Func<TComponent, TComponent, bool> comparator)
        where TComponent : class, IItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E70 token=0x6011E70 RVA=unavailable");
    }

    [Token(Token = "0x6011E71")]
    [CanBeNull]
    public T GetItemComponent<T>()
        where T : class, IItemComponent
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E71 token=0x6011E71 RVA=unavailable");
    }

    [Token(Token = "0x6011E72")]
    [Address(RVA = "0x10C6EB0", Offset = "0x10C58B0", VA = "0x1810C6EB0", Slot = "23")]
    public virtual ItemInfo GetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E72 token=0x6011E72 RVA=0x10C6EB0");
    }

    [Token(Token = "0x6011E73")]
    [Address(RVA = "0x10C7000", Offset = "0x10C5A00", VA = "0x1810C7000", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E73 token=0x6011E73 RVA=0x10C7000");
    }

    [Token(Token = "0x6011E74")]
    [Address(RVA = "0x10C7180", Offset = "0x10C5B80", VA = "0x1810C7180")]
    public string ToFullString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E74 token=0x6011E74 RVA=0x10C7180");
    }

    [Token(Token = "0x6011E75")]
    [Address(RVA = "0x10C7470", Offset = "0x10C5E70", VA = "0x1810C7470", Slot = "24")]
    public virtual int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E75 token=0x6011E75 RVA=0x10C7470");
    }

    [Token(Token = "0x6011E76")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "25")]
    [CanBeNull]
    public virtual Magazine GetCurrentMagazine()
    {
        // Reimplemented token=0x06011E76 nativeRVA=0x6C36F0.
        // Evidence: evidence/simple-method-candidates.json.
        return null;
    }

    [Token(Token = "0x6011E77")]
    [Address(RVA = "0x10C74B0", Offset = "0x10C5EB0", VA = "0x1810C74B0", Slot = "26")]
    public virtual bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E77 token=0x6011E77 RVA=0x10C74B0");
    }

    [Token(Token = "0x6011E79")]
    [Address(RVA = "0x10C8230", Offset = "0x10C6C30", VA = "0x1810C8230")]
    public void UpdateAttributes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E79 token=0x6011E79 RVA=0x10C8230");
    }

    [Token(Token = "0x6011E7B")]
    public void CreateAttributesFromDictionary<TEnum, TSpecification>(
        Dictionary<TEnum, TSpecification> specifications,
        EItemAttributeDisplayType displayType,
        EItemAttributeLabelVariations variation,
        string postfix = ""
    )
        where TEnum : Enum
        where TSpecification : ISpecification
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E7B token=0x6011E7B RVA=unavailable");
    }

    [Token(Token = "0x6011E7C")]
    [Address(RVA = "0x10C8450", Offset = "0x10C6E50", VA = "0x1810C8450")]
    public void SafelyAddAttributeToList(ItemAttribute itemAttribute)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E7C token=0x6011E7C RVA=0x10C8450");
    }

    [Token(Token = "0x6011E7D")]
    [Address(RVA = "0x10C84D0", Offset = "0x10C6ED0", VA = "0x1810C84D0")]
    public void AddOrReplaceAttribute(ItemAttribute itemAttribute, bool ignoreZero = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E7D token=0x6011E7D RVA=0x10C84D0");
    }

    [Token(Token = "0x6011E7E")]
    [Address(RVA = "0x10C8680", Offset = "0x10C7080", VA = "0x1810C8680")]
    public IEnumerable<Item> GetAllVisibleItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E7E token=0x6011E7E RVA=0x10C8680");
    }

    [Token(Token = "0x6011E7F")]
    [Address(RVA = "0x10C8860", Offset = "0x10C7260", VA = "0x1810C8860")]
    private static void TraverseTree(Item item, ICollection<Item> list, Func<Item, IContainer, bool> weHaveToGoDeeper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E7F token=0x6011E7F RVA=0x10C8860");
    }

    [Token(Token = "0x6011E80")]
    public void CreateAttributesFromDictionary<TEnum>(
        Dictionary<TEnum, DamageEffectSpecification> specifications,
        EItemAttributeDisplayType displayType
    )
        where TEnum : Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E80 token=0x6011E80 RVA=unavailable");
    }

    [Token(Token = "0x6011E81")]
    [Address(RVA = "0x10C8DF0", Offset = "0x10C77F0", VA = "0x1810C8DF0")]
    public IEnumerable<IContainer> GetPathOfContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E81 token=0x6011E81 RVA=0x10C8DF0");
    }

    [Token(Token = "0x6011E82")]
    [Address(RVA = "0x10C8FD0", Offset = "0x10C79D0", VA = "0x1810C8FD0")]
    public bool IsSameItem(Item other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E82 token=0x6011E82 RVA=0x10C8FD0");
    }

    [Token(Token = "0x6011E83")]
    [Address(RVA = "0x10C9170", Offset = "0x10C7B70", VA = "0x1810C9170")]
    static Item()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E83 token=0x6011E83 RVA=0x10C9170");
    }

    [Token(Token = "0x6011E84")]
    [Address(RVA = "0x10C9D10", Offset = "0x10C8710", VA = "0x1810C9D10")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eg__SizeStringGetter_007C70_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E84 token=0x6011E84 RVA=0x10C9D10");
    }

    [Token(Token = "0x6011E85")]
    [Address(RVA = "0x10C9DE0", Offset = "0x10C87E0", VA = "0x1810C9DE0")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__70_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E85 token=0x6011E85 RVA=0x10C9DE0");
    }

    [Token(Token = "0x6011E86")]
    [Address(RVA = "0x10C9E40", Offset = "0x10C8840", VA = "0x1810C9E40")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__70_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E86 token=0x6011E86 RVA=0x10C9E40");
    }
}
