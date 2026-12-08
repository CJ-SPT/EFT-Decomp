// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D50")]
public class ArmorHolderComponent : ItemComponent
{
    [Token(Token = "0x2002D51")]
    private enum EArmorPlateFiltering
    {
        [Token(Token = "0x400F478")]
        Both,

        [Token(Token = "0x400F479")]
        Locked,

        [Token(Token = "0x400F47A")]
        MoveAble,
    }

    [Serializable]
    [Token(Token = "0x2002D52")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F47B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F47C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CompositeArmorComponent, IEnumerable<EBodyPartColliderType>> _003C_003E9__8_0;

        [Token(Token = "0x400F47D")]
        [FieldOffset(Offset = "0x10")]
        public static Func<CompositeArmorComponent, IEnumerable<EArmorPlateCollider>> _003C_003E9__10_0;

        [Token(Token = "0x400F47E")]
        [FieldOffset(Offset = "0x18")]
        public static Func<EBodyPartColliderType, string> _003C_003E9__26_3;

        [Token(Token = "0x400F47F")]
        [FieldOffset(Offset = "0x20")]
        public static Func<EArmorPlateCollider, string> _003C_003E9__26_4;

        [Token(Token = "0x400F480")]
        [FieldOffset(Offset = "0x28")]
        public static Func<EBodyPartColliderType, bool> _003C_003E9__26_7;

        [Token(Token = "0x400F481")]
        [FieldOffset(Offset = "0x30")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__26_6;

        [Token(Token = "0x6011876")]
        [Address(RVA = "0x1062D70", Offset = "0x1061770", VA = "0x181062D70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011876 token=0x6011876 RVA=0x1062D70");
        }

        [Token(Token = "0x6011877")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011877 token=0x6011877 RVA=0x6C2000");
        }

        [Token(Token = "0x6011878")]
        [Address(RVA = "0x7E42C0", Offset = "0x7E2CC0", VA = "0x1807E42C0")]
        internal IEnumerable<EBodyPartColliderType> _003Cget_ArmorColliders_003Eb__8_0(CompositeArmorComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011878 token=0x6011878 RVA=0x7E42C0");
        }

        [Token(Token = "0x6011879")]
        [Address(RVA = "0x1062E10", Offset = "0x1061810", VA = "0x181062E10")]
        internal IEnumerable<EArmorPlateCollider> _003Cget_ArmorPlateColliders_003Eb__10_0(CompositeArmorComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011879 token=0x6011879 RVA=0x1062E10");
        }

        [Token(Token = "0x601187A")]
        [Address(RVA = "0x1062E30", Offset = "0x1061830", VA = "0x181062E30")]
        internal string _003C_002Ector_003Eb__26_3(EBodyPartColliderType zone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601187A token=0x601187A RVA=0x1062E30");
        }

        [Token(Token = "0x601187B")]
        [Address(RVA = "0x1062F40", Offset = "0x1061940", VA = "0x181062F40")]
        internal string _003C_002Ector_003Eb__26_4(EArmorPlateCollider armorCollider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601187B token=0x601187B RVA=0x1062F40");
        }

        [Token(Token = "0x601187C")]
        [Address(RVA = "0x1063050", Offset = "0x1061A50", VA = "0x181063050")]
        internal bool _003C_002Ector_003Eb__26_7(EBodyPartColliderType armorCollider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601187C token=0x601187C RVA=0x1063050");
        }

        [Token(Token = "0x601187D")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__26_6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601187D token=0x601187D RVA=0xB5B000");
        }
    }

    [Token(Token = "0x2002D53")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x400F482")]
        [FieldOffset(Offset = "0x10")]
        public ArmorHolderComponent _003C_003E4__this;

        [Token(Token = "0x400F483")]
        [FieldOffset(Offset = "0x18")]
        public CompoundItem item;

        [Token(Token = "0x601187E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601187E token=0x601187E RVA=0x6C2000");
        }

        [Token(Token = "0x601187F")]
        [Address(RVA = "0x1063070", Offset = "0x1061A70", VA = "0x181063070")]
        internal float _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601187F token=0x601187F RVA=0x1063070");
        }

        [Token(Token = "0x6011880")]
        [Address(RVA = "0x1063110", Offset = "0x1061B10", VA = "0x181063110")]
        internal string _003C_002Ector_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011880 token=0x6011880 RVA=0x1063110");
        }

        [Token(Token = "0x6011881")]
        [Address(RVA = "0x1063470", Offset = "0x1061E70", VA = "0x181063470")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011881 token=0x6011881 RVA=0x1063470");
        }

        [Token(Token = "0x6011882")]
        [Address(RVA = "0x1063520", Offset = "0x1061F20", VA = "0x181063520")]
        internal string _003C_002Ector_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011882 token=0x6011882 RVA=0x1063520");
        }

        [Token(Token = "0x6011883")]
        [Address(RVA = "0x1063940", Offset = "0x1062340", VA = "0x181063940")]
        internal string _003C_002Ector_003Eb__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011883 token=0x6011883 RVA=0x1063940");
        }

        [Token(Token = "0x6011884")]
        [Address(RVA = "0x1063AF0", Offset = "0x10624F0", VA = "0x181063AF0")]
        internal MultiLineInfo _003C_002Ector_003Eb__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011884 token=0x6011884 RVA=0x1063AF0");
        }

        [Token(Token = "0x6011885")]
        [Address(RVA = "0x1063B50", Offset = "0x1062550", VA = "0x181063B50")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011885 token=0x6011885 RVA=0x1063B50");
        }
    }

    [Token(Token = "0x2002D54")]
    [CompilerGenerated]
    private sealed class _003CGetArmorPlatesInternal_003Ed__24
        : IEnumerable<ArmorPlate>,
            IEnumerable,
            IEnumerator<ArmorPlate>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F484")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F485")]
        [FieldOffset(Offset = "0x18")]
        private ArmorPlate _003C_003E2__current;

        [Token(Token = "0x400F486")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F487")]
        [FieldOffset(Offset = "0x28")]
        public ArmorHolderComponent _003C_003E4__this;

        [Token(Token = "0x400F488")]
        [FieldOffset(Offset = "0x30")]
        private EArmorPlateFiltering filtering;

        [Token(Token = "0x400F489")]
        [FieldOffset(Offset = "0x34")]
        public EArmorPlateFiltering _003C_003E3__filtering;

        [Token(Token = "0x400F48A")]
        [FieldOffset(Offset = "0x38")]
        private Slot[] _003C_003E7__wrap1;

        [Token(Token = "0x400F48B")]
        [FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400F48C")]
        [FieldOffset(Offset = "0x48")]
        private IEnumerator<Item> _003C_003E7__wrap3;

        [Token(Token = "0x17002B29")]
        private ArmorPlate System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EArmorPlate_003E_002ECurrent
        {
            [Token(Token = "0x601188A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601188A token=0x601188A RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002B2A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601188C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601188C token=0x601188C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6011886")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetArmorPlatesInternal_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011886 token=0x6011886 RVA=0x76B320");
        }

        [Token(Token = "0x6011887")]
        [Address(RVA = "0x1063C50", Offset = "0x1062650", VA = "0x181063C50", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011887 token=0x6011887 RVA=0x1063C50");
        }

        [Token(Token = "0x6011888")]
        [Address(RVA = "0x1063D20", Offset = "0x1062720", VA = "0x181063D20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011888 token=0x6011888 RVA=0x1063D20");
        }

        [Token(Token = "0x6011889")]
        [Address(RVA = "0x1064180", Offset = "0x1062B80", VA = "0x181064180")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011889 token=0x6011889 RVA=0x1064180");
        }

        [Token(Token = "0x601188B")]
        [Address(RVA = "0x10641E0", Offset = "0x1062BE0", VA = "0x1810641E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601188B token=0x601188B RVA=0x10641E0");
        }

        [Token(Token = "0x601188D")]
        [Address(RVA = "0x1064220", Offset = "0x1062C20", VA = "0x181064220", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ArmorPlate> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EArmorPlate_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601188D token=0x601188D RVA=0x1064220");
        }

        [Token(Token = "0x601188E")]
        [Address(RVA = "0x1064220", Offset = "0x1062C20", VA = "0x181064220", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601188E token=0x601188E RVA=0x1064220");
        }
    }

    [Token(Token = "0x2002D55")]
    [CompilerGenerated]
    private sealed class _003CGetArmorSlotsInternal_003Ed__23
        : IEnumerable<ArmorSlot>,
            IEnumerable,
            IEnumerator<ArmorSlot>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400F48D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F48E")]
        [FieldOffset(Offset = "0x18")]
        private ArmorSlot _003C_003E2__current;

        [Token(Token = "0x400F48F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400F490")]
        [FieldOffset(Offset = "0x28")]
        public ArmorHolderComponent _003C_003E4__this;

        [Token(Token = "0x400F491")]
        [FieldOffset(Offset = "0x30")]
        private EArmorPlateFiltering filtering;

        [Token(Token = "0x400F492")]
        [FieldOffset(Offset = "0x34")]
        public EArmorPlateFiltering _003C_003E3__filtering;

        [Token(Token = "0x400F493")]
        [FieldOffset(Offset = "0x38")]
        private Slot[] _003C_003E7__wrap1;

        [Token(Token = "0x400F494")]
        [FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400F495")]
        [FieldOffset(Offset = "0x48")]
        private ArmorSlot _003CarmorSlot_003E5__4;

        [Token(Token = "0x17002B2B")]
        private ArmorSlot System_002ECollections_002EGeneric_002EIEnumerator_003CArmorSlot_003E_002ECurrent
        {
            [Token(Token = "0x6011892")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011892 token=0x6011892 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002B2C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6011894")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011894 token=0x6011894 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601188F")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetArmorSlotsInternal_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601188F token=0x601188F RVA=0x76B320");
        }

        [Token(Token = "0x6011890")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011890 token=0x6011890 RVA=0x6C2000");
        }

        [Token(Token = "0x6011891")]
        [Address(RVA = "0x1064300", Offset = "0x1062D00", VA = "0x181064300", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011891 token=0x6011891 RVA=0x1064300");
        }

        [Token(Token = "0x6011893")]
        [Address(RVA = "0x10645E0", Offset = "0x1062FE0", VA = "0x1810645E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011893 token=0x6011893 RVA=0x10645E0");
        }

        [Token(Token = "0x6011895")]
        [Address(RVA = "0x1064620", Offset = "0x1063020", VA = "0x181064620", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ArmorSlot> System_002ECollections_002EGeneric_002EIEnumerable_003CArmorSlot_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011895 token=0x6011895 RVA=0x1064620");
        }

        [Token(Token = "0x6011896")]
        [Address(RVA = "0x1064620", Offset = "0x1063020", VA = "0x181064620", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011896 token=0x6011896 RVA=0x1064620");
        }
    }

    [Token(Token = "0x400F475")]
    [FieldOffset(Offset = "0x18")]
    private readonly IArmorComponentTemplate Template;

    [Token(Token = "0x400F476")]
    [FieldOffset(Offset = "0x20")]
    private new CompoundItem Item;

    [Token(Token = "0x17002B1F")]
    private EArmorMaterial ArmorMaterial
    {
        [Token(Token = "0x6011868")]
        [Address(RVA = "0x1061940", Offset = "0x1060340", VA = "0x181061940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011868 token=0x6011868 RVA=0x1061940"); }
    }

    [Token(Token = "0x17002B20")]
    private EArmorType ArmorType
    {
        [Token(Token = "0x6011869")]
        [Address(RVA = "0x1061990", Offset = "0x1060390", VA = "0x181061990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011869 token=0x6011869 RVA=0x1061990"); }
    }

    [Token(Token = "0x17002B21")]
    private IEnumerable<EBodyPartColliderType> ArmorColliders
    {
        [Token(Token = "0x601186A")]
        [Address(RVA = "0x10619E0", Offset = "0x10603E0", VA = "0x1810619E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601186A token=0x601186A RVA=0x10619E0"); }
    }

    [Token(Token = "0x17002B22")]
    private IEnumerable<EArmorPlateCollider> ArmorPlateColliders
    {
        [Token(Token = "0x601186B")]
        [Address(RVA = "0x1061B90", Offset = "0x1060590", VA = "0x181061B90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601186B token=0x601186B RVA=0x1061B90"); }
    }

    [Token(Token = "0x17002B23")]
    public IEnumerable<ArmorPlate> ArmorPlates
    {
        [Token(Token = "0x601186C")]
        [Address(RVA = "0x1061F70", Offset = "0x1060970", VA = "0x181061F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601186C token=0x601186C RVA=0x1061F70"); }
    }

    [Token(Token = "0x17002B24")]
    public IEnumerable<ArmorPlate> LockedArmorPlates
    {
        [Token(Token = "0x601186D")]
        [Address(RVA = "0x1061F80", Offset = "0x1060980", VA = "0x181061F80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601186D token=0x601186D RVA=0x1061F80"); }
    }

    [Token(Token = "0x17002B25")]
    public IEnumerable<ArmorPlate> MoveAbleArmorPlates
    {
        [Token(Token = "0x601186E")]
        [Address(RVA = "0x1061F90", Offset = "0x1060990", VA = "0x181061F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601186E token=0x601186E RVA=0x1061F90"); }
    }

    [Token(Token = "0x17002B26")]
    public IEnumerable<ArmorSlot> ArmorSlots
    {
        [Token(Token = "0x601186F")]
        [Address(RVA = "0x1061FA0", Offset = "0x10609A0", VA = "0x181061FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601186F token=0x601186F RVA=0x1061FA0"); }
    }

    [Token(Token = "0x17002B27")]
    public IEnumerable<ArmorSlot> LockedArmorSlots
    {
        [Token(Token = "0x6011870")]
        [Address(RVA = "0x1061FB0", Offset = "0x10609B0", VA = "0x181061FB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011870 token=0x6011870 RVA=0x1061FB0"); }
    }

    [Token(Token = "0x17002B28")]
    public IEnumerable<ArmorSlot> MoveAbleArmorSlots
    {
        [Token(Token = "0x6011871")]
        [Address(RVA = "0x1061FC0", Offset = "0x10609C0", VA = "0x181061FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011871 token=0x6011871 RVA=0x1061FC0"); }
    }

    [Token(Token = "0x6011872")]
    [Address(RVA = "0x1061FD0", Offset = "0x10609D0", VA = "0x181061FD0")]
    [IteratorStateMachine(typeof(_003CGetArmorSlotsInternal_003Ed__23))]
    private IEnumerable<ArmorSlot> GetArmorSlotsInternal(EArmorPlateFiltering filtering)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011872 token=0x6011872 RVA=0x1061FD0");
    }

    [Token(Token = "0x6011873")]
    [Address(RVA = "0x1062090", Offset = "0x1060A90", VA = "0x181062090")]
    [IteratorStateMachine(typeof(_003CGetArmorPlatesInternal_003Ed__24))]
    private IEnumerable<ArmorPlate> GetArmorPlatesInternal(EArmorPlateFiltering filtering)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011873 token=0x6011873 RVA=0x1062090");
    }

    [Token(Token = "0x6011874")]
    [Address(RVA = "0x1062150", Offset = "0x1060B50", VA = "0x181062150")]
    public bool IsModSuitable(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011874 token=0x6011874 RVA=0x1062150");
    }

    [Token(Token = "0x6011875")]
    [Address(RVA = "0x1062350", Offset = "0x1060D50", VA = "0x181062350")]
    public ArmorHolderComponent(CompoundItem item, IArmorComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011875 token=0x6011875 RVA=0x1062350");
    }
}
