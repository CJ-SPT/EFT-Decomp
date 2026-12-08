// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Repairing;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B37")]
public class ArmorRepairStrategy : IRepairStrategy
{
    [Token(Token = "0x2000B38")]
    private class ItemRepairInfo
    {
        [Serializable]
        [Token(Token = "0x2000B39")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400437A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400437B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Predicate<ItemAttribute> _003C_003E9__4_0;

            [Token(Token = "0x400437C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Predicate<ItemAttribute> _003C_003E9__4_1;

            [Token(Token = "0x6004FC9")]
            [Address(RVA = "0x1E7DA80", Offset = "0x1E7C480", VA = "0x181E7DA80")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC9 token=0x6004FC9 RVA=0x1E7DA80");
            }

            [Token(Token = "0x6004FCA")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FCA token=0x6004FCA RVA=0x6C2000");
            }

            [Token(Token = "0x6004FCB")]
            [Address(RVA = "0x1E7DB20", Offset = "0x1E7C520", VA = "0x181E7DB20")]
            internal bool _003C_002Ector_003Eb__4_0(ItemAttribute attribute)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FCB token=0x6004FCB RVA=0x1E7DB20");
            }

            [Token(Token = "0x6004FCC")]
            [Address(RVA = "0x1E7DBA0", Offset = "0x1E7C5A0", VA = "0x181E7DBA0")]
            internal bool _003C_002Ector_003Eb__4_1(ItemAttribute attribute)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FCC token=0x6004FCC RVA=0x1E7DBA0");
            }
        }

        [Token(Token = "0x4004376")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item Item;

        [Token(Token = "0x4004377")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemAttribute Durability;

        [Token(Token = "0x4004378")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemAttribute MaxDurability;

        [Token(Token = "0x4004379")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RepairableComponent Repairable;

        [Token(Token = "0x6004FC7")]
        [Address(RVA = "0x1E7D630", Offset = "0x1E7C030", VA = "0x181E7D630")]
        public ItemRepairInfo(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC7 token=0x6004FC7 RVA=0x1E7D630");
        }

        [Token(Token = "0x6004FC8")]
        [Address(RVA = "0x1E7DA50", Offset = "0x1E7C450", VA = "0x181E7DA50")]
        public bool NotNull()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC8 token=0x6004FC8 RVA=0x1E7DA50");
        }
    }

    [Serializable]
    [Token(Token = "0x2000B3A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400437D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400437E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RepairableComponent, Item> _003C_003E9__14_0;

        [Token(Token = "0x400437F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, ItemRepairInfo> _003C_003E9__14_1;

        [Token(Token = "0x4004380")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ItemRepairInfo, bool> _003C_003E9__14_2;

        [Token(Token = "0x4004381")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ItemRepairInfo, bool> _003C_003E9__24_0;

        [Token(Token = "0x4004382")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<ItemRepairInfo, int> _003C_003E9__25_0;

        [Token(Token = "0x4004383")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<ItemRepairInfo, float> _003C_003E9__26_0;

        [Token(Token = "0x4004384")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<ItemRepairInfo, float> _003C_003E9__27_0;

        [Token(Token = "0x4004385")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<ItemRepairInfo, float> _003C_003E9__30_0;

        [Token(Token = "0x4004386")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<ItemRepairInfo, float> _003C_003E9__31_0;

        [Token(Token = "0x6004FCD")]
        [Address(RVA = "0x1E7DC20", Offset = "0x1E7C620", VA = "0x181E7DC20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FCD token=0x6004FCD RVA=0x1E7DC20");
        }

        [Token(Token = "0x6004FCE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FCE token=0x6004FCE RVA=0x6C2000");
        }

        [Token(Token = "0x6004FCF")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal Item _003C_002Ector_003Eb__14_0(RepairableComponent repairable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FCF token=0x6004FCF RVA=0x9381A0");
        }

        [Token(Token = "0x6004FD0")]
        [Address(RVA = "0x1E7DCC0", Offset = "0x1E7C6C0", VA = "0x181E7DCC0")]
        internal ItemRepairInfo _003C_002Ector_003Eb__14_1(Item subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD0 token=0x6004FD0 RVA=0x1E7DCC0");
        }

        [Token(Token = "0x6004FD1")]
        [Address(RVA = "0x1E7DD20", Offset = "0x1E7C720", VA = "0x181E7DD20")]
        internal bool _003C_002Ector_003Eb__14_2(ItemRepairInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD1 token=0x6004FD1 RVA=0x1E7DD20");
        }

        [Token(Token = "0x6004FD2")]
        [Address(RVA = "0x1E7DD60", Offset = "0x1E7C760", VA = "0x181E7DD60")]
        internal bool _003CBrokenItemError_003Eb__24_0(ItemRepairInfo repairable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD2 token=0x6004FD2 RVA=0x1E7DD60");
        }

        [Token(Token = "0x6004FD3")]
        [Address(RVA = "0x1E7DDB0", Offset = "0x1E7C7B0", VA = "0x181E7DDB0")]
        internal int _003CTemplateDurability_003Eb__25_0(ItemRepairInfo repairableItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD3 token=0x6004FD3 RVA=0x1E7DDB0");
        }

        [Token(Token = "0x6004FD4")]
        [Address(RVA = "0x1E7DE10", Offset = "0x1E7C810", VA = "0x181E7DE10")]
        internal float _003CDurability_003Eb__26_0(ItemRepairInfo repairable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD4 token=0x6004FD4 RVA=0x1E7DE10");
        }

        [Token(Token = "0x6004FD5")]
        [Address(RVA = "0x1E7DE40", Offset = "0x1E7C840", VA = "0x181E7DE40")]
        internal float _003CMaxDurability_003Eb__27_0(ItemRepairInfo subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD5 token=0x6004FD5 RVA=0x1E7DE40");
        }

        [Token(Token = "0x6004FD6")]
        [Address(RVA = "0x1E7DE70", Offset = "0x1E7C870", VA = "0x181E7DE70")]
        internal float _003CGetCurrentDurabilityFraction_003Eb__30_0(ItemRepairInfo subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD6 token=0x6004FD6 RVA=0x1E7DE70");
        }

        [Token(Token = "0x6004FD7")]
        [Address(RVA = "0x1E7DEB0", Offset = "0x1E7C8B0", VA = "0x181E7DEB0")]
        internal float _003CGetMaxDurabilityFraction_003Eb__31_0(ItemRepairInfo subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD7 token=0x6004FD7 RVA=0x1E7DEB0");
        }
    }

    [Token(Token = "0x2000B3B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4004387")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ArmorRepairStrategy _003C_003E4__this;

        [Token(Token = "0x4004388")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float repairAmount;

        [Token(Token = "0x4004389")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public bool any;

        [Token(Token = "0x6004FD8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD8 token=0x6004FD8 RVA=0x6C2000");
        }

        [Token(Token = "0x6004FD9")]
        [Address(RVA = "0x1E7DEF0", Offset = "0x1E7C8F0", VA = "0x181E7DEF0")]
        internal double _003CTryGetEnhancementChance_003Eb__0(ItemRepairInfo itemInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FD9 token=0x6004FD9 RVA=0x1E7DEF0");
        }
    }

    [Token(Token = "0x2000B3C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x400438A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ArmorRepairStrategy _003C_003E4__this;

        [Token(Token = "0x400438B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IRepairer repairer;

        [Token(Token = "0x400438C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID[] excludedCategories;

        [Token(Token = "0x6004FDA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FDA token=0x6004FDA RVA=0x6C2000");
        }

        [Token(Token = "0x6004FDB")]
        [Address(RVA = "0x1E7E080", Offset = "0x1E7CA80", VA = "0x181E7E080")]
        internal bool _003CCanRepair_003Eb__0(ItemRepairInfo subItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FDB token=0x6004FDB RVA=0x1E7E080");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000B3D")]
    [CompilerGenerated]
    private struct _003CRepairItem_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x400438D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400438E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400438F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float repairAmount;

        [Token(Token = "0x4004390")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ArmorRepairStrategy _003C_003E4__this;

        [Token(Token = "0x4004391")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public RepairKit draggedRepairKit;

        [Token(Token = "0x4004392")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CrepairAmountLeft_003E5__2;

        [Token(Token = "0x4004393")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private ItemRepairInfo[] _003C_003E7__wrap2;

        [Token(Token = "0x4004394")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x4004395")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ItemRepairInfo _003Citem_003E5__5;

        [Token(Token = "0x4004396")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6004FDC")]
        [Address(RVA = "0x1E7E1C0", Offset = "0x1E7CBC0", VA = "0x181E7E1C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FDC token=0x6004FDC RVA=0x1E7E1C0");
        }

        [Token(Token = "0x6004FDD")]
        [Address(RVA = "0x1E7E900", Offset = "0x1E7D300", VA = "0x181E7E900", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FDD token=0x6004FDD RVA=0x1E7E900");
        }
    }

    [Token(Token = "0x2000B3E")]
    [CompilerGenerated]
    private sealed class _003Cget_Repairers_003Ed__9 : IEnumerable<IRepairer>, IEnumerable, IEnumerator<IRepairer>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004397")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004398")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private IRepairer _003C_003E2__current;

        [Token(Token = "0x4004399")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400439A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ArmorRepairStrategy _003C_003E4__this;

        [Token(Token = "0x400439B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<RepairKitsCollection>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x400439C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<IRepairer>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x17000C55")]
        private IRepairer System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002ERepairing_002EIRepairer_003E_002ECurrent
        {
            [Token(Token = "0x6004FE3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE3 token=0x6004FE3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C56")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004FE5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE5 token=0x6004FE5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004FDE")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Repairers_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FDE token=0x6004FDE RVA=0x76B320");
        }

        [Token(Token = "0x6004FDF")]
        [Address(RVA = "0x1E7E970", Offset = "0x1E7D370", VA = "0x181E7E970", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FDF token=0x6004FDF RVA=0x1E7E970");
        }

        [Token(Token = "0x6004FE0")]
        [Address(RVA = "0x1E7EB20", Offset = "0x1E7D520", VA = "0x181E7EB20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE0 token=0x6004FE0 RVA=0x1E7EB20");
        }

        [Token(Token = "0x6004FE1")]
        [Address(RVA = "0x1E7F020", Offset = "0x1E7DA20", VA = "0x181E7F020")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE1 token=0x6004FE1 RVA=0x1E7F020");
        }

        [Token(Token = "0x6004FE2")]
        [Address(RVA = "0x1E7F070", Offset = "0x1E7DA70", VA = "0x181E7F070")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE2 token=0x6004FE2 RVA=0x1E7F070");
        }

        [Token(Token = "0x6004FE4")]
        [Address(RVA = "0x1E7F0C0", Offset = "0x1E7DAC0", VA = "0x181E7F0C0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE4 token=0x6004FE4 RVA=0x1E7F0C0");
        }

        [Token(Token = "0x6004FE6")]
        [Address(RVA = "0x1E7F100", Offset = "0x1E7DB00", VA = "0x181E7F100", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<IRepairer> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002ERepairing_002EIRepairer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE6 token=0x6004FE6 RVA=0x1E7F100");
        }

        [Token(Token = "0x6004FE7")]
        [Address(RVA = "0x1E7F100", Offset = "0x1E7DB00", VA = "0x181E7F100", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FE7 token=0x6004FE7 RVA=0x1E7F100");
        }
    }

    [Token(Token = "0x4004370")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly List<RepairKitsCollection> RepairKitsCollections__BackingField;

    [Token(Token = "0x4004371")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Item _rootItem;

    [Token(Token = "0x4004372")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ItemRepairInfo[] _repairableItems;

    [Token(Token = "0x4004373")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private RepairController _repairController;

    [Token(Token = "0x4004374")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private List<IRepairer> _traders;

    [Token(Token = "0x4004375")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private IRepairer CurrentRepairer__BackingField;

    [Token(Token = "0x17000C52")]
    public List<RepairKitsCollection> RepairKitsCollections
    {
        [Token(Token = "0x6004FA4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004FA4 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RepairKitsCollections__BackingField;
        }
    }

    [Token(Token = "0x17000C53")]
    public IEnumerable<IRepairer> Repairers
    {
        [Token(Token = "0x6004FA5")]
        [Address(RVA = "0x1E5B480", Offset = "0x1E59E80", VA = "0x181E5B480", Slot = "24")]
        [IteratorStateMachine(typeof(_003Cget_Repairers_003Ed__9))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA5 token=0x6004FA5 RVA=0x1E5B480"); }
    }

    [Token(Token = "0x17000C54")]
    public IRepairer CurrentRepairer
    {
        [Token(Token = "0x6004FA6")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004FA6 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentRepairer__BackingField;
        }
        [Token(Token = "0x6004FA7")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160", Slot = "26")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA7 token=0x6004FA7 RVA=0x72C160"); }
    }

    [Token(Token = "0x6004FA8")]
    [Address(RVA = "0x1E5B530", Offset = "0x1E59F30", VA = "0x181E5B530")]
    public ArmorRepairStrategy(Item item, RepairController repairController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA8 token=0x6004FA8 RVA=0x1E5B530");
    }

    [Token(Token = "0x6004FA9")]
    [Address(RVA = "0x1E5BFC0", Offset = "0x1E5A9C0", VA = "0x181E5BFC0")]
    private int OrderRepair(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FA9 token=0x6004FA9 RVA=0x1E5BFC0");
    }

    [Token(Token = "0x6004FAA")]
    [Address(RVA = "0x1E5C660", Offset = "0x1E5B060", VA = "0x181E5C660", Slot = "27")]
    public void AddRepairKitToRepairers(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FAA token=0x6004FAA RVA=0x1E5C660");
    }

    [Token(Token = "0x6004FAB")]
    [Address(RVA = "0x1E5C830", Offset = "0x1E5B230", VA = "0x181E5C830", Slot = "4")]
    public bool TryGetEnhancementChance(float repairAmount, out double enhancementChance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FAB token=0x6004FAB RVA=0x1E5C830");
    }

    [Token(Token = "0x6004FAC")]
    [Address(RVA = "0x1E5C9B0", Offset = "0x1E5B3B0", VA = "0x181E5C9B0", Slot = "5")]
    public string RepairabilityText(bool isRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FAC token=0x6004FAC RVA=0x1E5C9B0");
    }

    [Token(Token = "0x6004FAD")]
    [Address(RVA = "0x1E5CBC0", Offset = "0x1E5B5C0", VA = "0x181E5CBC0", Slot = "16")]
    public float GetRepairQualityForDisplay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FAD token=0x6004FAD RVA=0x1E5CBC0");
    }

    [Token(Token = "0x6004FAE")]
    [Address(RVA = "0x1E5CC80", Offset = "0x1E5B680", VA = "0x181E5CC80", Slot = "17")]
    public float GetRepairQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FAE token=0x6004FAE RVA=0x1E5CC80");
    }

    [Token(Token = "0x6004FAF")]
    [Address(RVA = "0x1E5CD40", Offset = "0x1E5B740", VA = "0x181E5CD40", Slot = "18")]
    public double GetRepairPrice(float repairAmountLeft, RepairKitsCollection repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FAF token=0x6004FAF RVA=0x1E5CD40");
    }

    [Token(Token = "0x6004FB0")]
    [Address(RVA = "0x1E5CEE0", Offset = "0x1E5B8E0", VA = "0x181E5CEE0", Slot = "19")]
    public bool IsNoCorrespondingArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB0 token=0x6004FB0 RVA=0x1E5CEE0");
    }

    [Token(Token = "0x6004FB1")]
    [Address(RVA = "0x1E5CF90", Offset = "0x1E5B990", VA = "0x181E5CF90", Slot = "20")]
    public bool IsEligibleForBuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB1 token=0x6004FB1 RVA=0x1E5CF90");
    }

    [Token(Token = "0x6004FB2")]
    [Address(RVA = "0x1E5D030", Offset = "0x1E5BA30", VA = "0x181E5D030", Slot = "21")]
    public bool BrokenItemError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB2 token=0x6004FB2 RVA=0x1E5D030");
    }

    [Token(Token = "0x6004FB3")]
    [Address(RVA = "0x1E5D1A0", Offset = "0x1E5BBA0", VA = "0x181E5D1A0", Slot = "6")]
    public int TemplateDurability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB3 token=0x6004FB3 RVA=0x1E5D1A0");
    }

    [Token(Token = "0x6004FB4")]
    [Address(RVA = "0x1E5D330", Offset = "0x1E5BD30", VA = "0x181E5D330", Slot = "7")]
    public float Durability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB4 token=0x6004FB4 RVA=0x1E5D330");
    }

    [Token(Token = "0x6004FB5")]
    [Address(RVA = "0x1E5D4C0", Offset = "0x1E5BEC0", VA = "0x181E5D4C0", Slot = "8")]
    public float MaxDurability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB5 token=0x6004FB5 RVA=0x1E5D4C0");
    }

    [Token(Token = "0x6004FB6")]
    [Address(RVA = "0x1E5D650", Offset = "0x1E5C050", VA = "0x181E5D650", Slot = "11")]
    public float HowMuchRepairScoresCanAccept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB6 token=0x6004FB6 RVA=0x1E5D650");
    }

    [Token(Token = "0x6004FB7")]
    [Address(RVA = "0x1E5D800", Offset = "0x1E5C200", VA = "0x181E5D800", Slot = "12")]
    public (bool, bool) GetBuffState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB7 token=0x6004FB7 RVA=0x1E5D800");
    }

    [Token(Token = "0x6004FB8")]
    [Address(RVA = "0x1E5D900", Offset = "0x1E5C300", VA = "0x181E5D900", Slot = "9")]
    public float GetCurrentDurabilityFraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB8 token=0x6004FB8 RVA=0x1E5D900");
    }

    [Token(Token = "0x6004FB9")]
    [Address(RVA = "0x1E5DAF0", Offset = "0x1E5C4F0", VA = "0x181E5DAF0", Slot = "10")]
    public float GetMaxDurabilityFraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FB9 token=0x6004FB9 RVA=0x1E5DAF0");
    }

    [Token(Token = "0x6004FBA")]
    [Address(RVA = "0x1E5DCE0", Offset = "0x1E5C6E0", VA = "0x181E5DCE0", Slot = "13")]
    public Vector2 GetDegradationValues(float repairAmountLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FBA token=0x6004FBA RVA=0x1E5DCE0");
    }

    [Token(Token = "0x6004FBB")]
    [Address(RVA = "0x1E5DE80", Offset = "0x1E5C880", VA = "0x181E5DE80", Slot = "14")]
    public double GetPriceRate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FBB token=0x6004FBB RVA=0x1E5DE80");
    }

    [Token(Token = "0x6004FBC")]
    [Address(RVA = "0x1E5DF40", Offset = "0x1E5C940", VA = "0x181E5DF40", Slot = "15")]
    public bool CanRepair(IRepairer repairer, MongoID[] excludedCategories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FBC token=0x6004FBC RVA=0x1E5DF40");
    }

    [Token(Token = "0x6004FBD")]
    [Address(RVA = "0x1E5E120", Offset = "0x1E5CB20", VA = "0x181E5E120")]
    private bool CanRepair(IRepairer repairer, Item item, MongoID[] excludedCategories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FBD token=0x6004FBD RVA=0x1E5E120");
    }

    [Token(Token = "0x6004FBE")]
    [Address(RVA = "0x1E5E240", Offset = "0x1E5CC40", VA = "0x181E5E240", Slot = "22")]
    public int GetCurrencyPrice(float repairAmountLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FBE token=0x6004FBE RVA=0x1E5E240");
    }

    [Token(Token = "0x6004FBF")]
    [Address(RVA = "0x1E5E390", Offset = "0x1E5CD90", VA = "0x181E5E390")]
    private int GetCurrencyPrice(Item item, float amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FBF token=0x6004FBF RVA=0x1E5E390");
    }

    [Token(Token = "0x6004FC0")]
    [Address(RVA = "0x1E5E510", Offset = "0x1E5CF10", VA = "0x181E5E510", Slot = "28")]
    [AsyncStateMachine(typeof(_003CRepairItem_003Ed__38))]
    public Task<IResult> RepairItem(float repairAmount, RepairKit draggedRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC0 token=0x6004FC0 RVA=0x1E5E510");
    }

    [Token(Token = "0x6004FC1")]
    [Address(RVA = "0x1E5E730", Offset = "0x1E5D130", VA = "0x181E5E730")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__14_3(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC1 token=0x6004FC1 RVA=0x1E5E730");
    }

    [Token(Token = "0x6004FC2")]
    [Address(RVA = "0x1E5E770", Offset = "0x1E5D170", VA = "0x181E5E770")]
    [CompilerGenerated]
    private float _003CGetRepairQualityForDisplay_003Eb__19_0(ItemRepairInfo item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC2 token=0x6004FC2 RVA=0x1E5E770");
    }

    [Token(Token = "0x6004FC3")]
    [Address(RVA = "0x1E5E7A0", Offset = "0x1E5D1A0", VA = "0x181E5E7A0")]
    [CompilerGenerated]
    private float _003CGetRepairQuality_003Eb__20_0(ItemRepairInfo item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC3 token=0x6004FC3 RVA=0x1E5E7A0");
    }

    [Token(Token = "0x6004FC4")]
    [Address(RVA = "0x1E5E800", Offset = "0x1E5D200", VA = "0x181E5E800")]
    [CompilerGenerated]
    private bool _003CIsNoCorrespondingArea_003Eb__22_0(ItemRepairInfo item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC4 token=0x6004FC4 RVA=0x1E5E800");
    }

    [Token(Token = "0x6004FC5")]
    [Address(RVA = "0x1E5E880", Offset = "0x1E5D280", VA = "0x181E5E880")]
    [CompilerGenerated]
    private bool _003CIsEligibleForBuff_003Eb__23_0(ItemRepairInfo item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC5 token=0x6004FC5 RVA=0x1E5E880");
    }

    [Token(Token = "0x6004FC6")]
    [Address(RVA = "0x1E5E8B0", Offset = "0x1E5D2B0", VA = "0x181E5E8B0")]
    [CompilerGenerated]
    private double _003CGetPriceRate_003Eb__33_0(ItemRepairInfo subItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FC6 token=0x6004FC6 RVA=0x1E5E8B0");
    }
}
