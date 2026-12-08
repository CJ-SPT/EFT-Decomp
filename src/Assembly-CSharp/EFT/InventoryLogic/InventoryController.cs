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
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FD2")]
public class InventoryController : PersonItemController, IMalfunctionController, IContainer, IItemContainer
{
    [Serializable]
    [Token(Token = "0x2002FD3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FB4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FB50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<GlobalConfiguration.RestrictionInRaid, string> _003C_003E9__53_0;

        [Token(Token = "0x400FB51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<GlobalConfiguration.RestrictionInRaid, int> _003C_003E9__53_1;

        [Token(Token = "0x400FB52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Item, MongoID> _003C_003E9__89_0;

        [Token(Token = "0x400FB53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Item, int> _003C_003E9__89_3;

        [Token(Token = "0x400FB54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Item, int> _003C_003E9__89_1;

        [Token(Token = "0x60124A7")]
        [Address(RVA = "0x11133C0", Offset = "0x1111DC0", VA = "0x1811133C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A7 token=0x60124A7 RVA=0x11133C0");
        }

        [Token(Token = "0x60124A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A8 token=0x60124A8 RVA=0x6C2000");
        }

        [Token(Token = "0x60124A9")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003C_002Ector_003Eb__53_0(GlobalConfiguration.RestrictionInRaid restriction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A9 token=0x60124A9 RVA=0x9381A0");
        }

        [Token(Token = "0x60124AA")]
        [Address(RVA = "0x1113460", Offset = "0x1111E60", VA = "0x181113460")]
        internal int _003C_002Ector_003Eb__53_1(GlobalConfiguration.RestrictionInRaid restriction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124AA token=0x60124AA RVA=0x1113460");
        }

        [Token(Token = "0x60124AB")]
        [Address(RVA = "0x1113480", Offset = "0x1111E80", VA = "0x181113480")]
        internal MongoID _003CCheckOverLimit_003Eb__89_0(Item selecting)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124AB token=0x60124AB RVA=0x1113480");
        }

        [Token(Token = "0x60124AC")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CCheckOverLimit_003Eb__89_3(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124AC token=0x60124AC RVA=0x768970");
        }

        [Token(Token = "0x60124AD")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CCheckOverLimit_003Eb__89_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124AD token=0x60124AD RVA=0x768970");
        }
    }

    [Token(Token = "0x2002FD4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass67_0
    {
        [Token(Token = "0x400FB55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryController _003C_003E4__this;

        [Token(Token = "0x400FB56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Slot parentSlot;

        [Token(Token = "0x60124AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass67_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124AE token=0x60124AE RVA=0x6C2000");
        }

        [Token(Token = "0x60124AF")]
        [Address(RVA = "0x11134D0", Offset = "0x1111ED0", VA = "0x1811134D0")]
        internal Slot _003CIsAtBindablePlace_003Eb__0(EquipmentSlot slotType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124AF token=0x60124AF RVA=0x11134D0");
        }

        [Token(Token = "0x60124B0")]
        [Address(RVA = "0x1113520", Offset = "0x1111F20", VA = "0x181113520")]
        internal bool _003CIsAtBindablePlace_003Eb__1(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B0 token=0x60124B0 RVA=0x1113520");
        }
    }

    [Token(Token = "0x2002FD5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass78_0
    {
        [Token(Token = "0x400FB57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x60124B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass78_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B1 token=0x60124B1 RVA=0x6C2000");
        }

        [Token(Token = "0x60124B2")]
        [Address(RVA = "0x1113530", Offset = "0x1111F30", VA = "0x181113530")]
        internal bool _003CUnbindItemDirect_003Eb__0(KeyValuePair<EBoundItem, Item> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B2 token=0x60124B2 RVA=0x1113530");
        }
    }

    [Token(Token = "0x2002FD6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass81_0
    {
        [Token(Token = "0x400FB58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryController _003C_003E4__this;

        [Token(Token = "0x400FB59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ExamineOperation operation;

        [Token(Token = "0x400FB5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback callback;

        [Token(Token = "0x400FB5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback _003C_003E9__1;

        [Token(Token = "0x60124B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass81_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B3 token=0x60124B3 RVA=0x6C2000");
        }

        [Token(Token = "0x60124B4")]
        [Address(RVA = "0x1113580", Offset = "0x1111F80", VA = "0x181113580")]
        internal void _003CExamine_003Eb__0(IResult examineResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B4 token=0x60124B4 RVA=0x1113580");
        }

        [Token(Token = "0x60124B5")]
        [Address(RVA = "0x11136C0", Offset = "0x11120C0", VA = "0x1811136C0")]
        internal void _003CExamine_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B5 token=0x60124B5 RVA=0x11136C0");
        }
    }

    [Token(Token = "0x2002FD7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass89_0
    {
        [Token(Token = "0x400FB5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item first;

        [Token(Token = "0x60124B6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass89_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B6 token=0x60124B6 RVA=0x6C2000");
        }

        [Token(Token = "0x60124B7")]
        [Address(RVA = "0x1113700", Offset = "0x1112100", VA = "0x181113700")]
        internal bool _003CCheckOverLimit_003Eb__2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B7 token=0x60124B7 RVA=0x1113700");
        }
    }

    [Token(Token = "0x2002FD8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass92_0
    {
        [Token(Token = "0x400FB5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Magazine magazine;

        [Token(Token = "0x400FB5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool status;

        [Token(Token = "0x60124B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass92_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B8 token=0x60124B8 RVA=0x6C2000");
        }

        [Token(Token = "0x60124B9")]
        [Address(RVA = "0x1113840", Offset = "0x1112240", VA = "0x181113840")]
        internal void _003CSetMagazineCheckedStatus_003Eb__0(IResult arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124B9 token=0x60124B9 RVA=0x1113840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002FD9")]
    [CompilerGenerated]
    private struct _003CTryPurchaseTraderServiceInternal_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x400FB5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FB60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Option> _003C_003Et__builder;

        [Token(Token = "0x400FB61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ETraderServiceType serviceType;

        [Token(Token = "0x400FB62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string subServiceId;

        [Token(Token = "0x400FB63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public QuestController questController;

        [Token(Token = "0x400FB64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public InventoryController _003C_003E4__this;

        [Token(Token = "0x400FB65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool simulate;

        [Token(Token = "0x400FB66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60124BA")]
        [Address(RVA = "0x1113980", Offset = "0x1112380", VA = "0x181113980", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124BA token=0x60124BA RVA=0x1113980");
        }

        [Token(Token = "0x60124BB")]
        [Address(RVA = "0x1113F50", Offset = "0x1112950", VA = "0x181113F50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124BB token=0x60124BB RVA=0x1113F50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002FDA")]
    [CompilerGenerated]
    private struct _003CUnloadAmmoInstantly_003Ed__72<TContainer> : IAsyncStateMachine
        where TContainer : Item, IAmmoContainer
    {
        [Token(Token = "0x400FB67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FB68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400FB69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TContainer ammoContainer;

        [Token(Token = "0x400FB6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InventoryController _003C_003E4__this;

        [Token(Token = "0x400FB6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool equipmentBlocked;

        [Token(Token = "0x400FB6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private string _003Csound_003E5__2;

        [Token(Token = "0x400FB6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003ChadSuccess_003E5__3;

        [Token(Token = "0x400FB6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private OperationResult _003Cresult_003E5__4;

        [Token(Token = "0x400FB6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private IEnumerable<CompoundItem> _003Ctargets_003E5__5;

        [Token(Token = "0x400FB70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _003CisAmmoBox_003E5__6;

        [Token(Token = "0x400FB71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60124BC")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124BC token=0x60124BC RVA=unavailable");
        }

        [Token(Token = "0x60124BD")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124BD token=0x60124BD RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002FDB")]
    [CompilerGenerated]
    private struct _003CUnloadSlots_003Ed__75 : IAsyncStateMachine
    {
        [Token(Token = "0x400FB72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FB73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400FB74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IReadOnlyList<Slot> slots;

        [Token(Token = "0x400FB75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryController _003C_003E4__this;

        [Token(Token = "0x400FB76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool equipmentBlocked;

        [Token(Token = "0x400FB77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerable<CompoundItem> _003Ctargets_003E5__2;

        [Token(Token = "0x400FB78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private string _003Csound_003E5__3;

        [Token(Token = "0x400FB79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003Ci_003E5__4;

        [Token(Token = "0x400FB7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60124BE")]
        [Address(RVA = "0x1113FC0", Offset = "0x11129C0", VA = "0x181113FC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124BE token=0x60124BE RVA=0x1113FC0");
        }

        [Token(Token = "0x60124BF")]
        [Address(RVA = "0x11148C0", Offset = "0x11132C0", VA = "0x1811148C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124BF token=0x60124BF RVA=0x11148C0");
        }
    }

    [Token(Token = "0x2002FDC")]
    [CompilerGenerated]
    private sealed class _003Cget_EquipmentItems_003Ed__51
        : IEnumerable<CompoundItem>,
            IEnumerable,
            IEnumerator<CompoundItem>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FB7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FB7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private CompoundItem _003C_003E2__current;

        [Token(Token = "0x400FB7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FB7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryController _003C_003E4__this;

        [Token(Token = "0x400FB7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Slot[] _003C_003E7__wrap1;

        [Token(Token = "0x400FB80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17002F0B")]
        private CompoundItem System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002ECompoundItem_003E_002ECurrent
        {
            [Token(Token = "0x60124C3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C3 token=0x60124C3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F0C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60124C5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C5 token=0x60124C5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60124C0")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_EquipmentItems_003Ed__51(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C0 token=0x60124C0 RVA=0x76B320");
        }

        [Token(Token = "0x60124C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C1 token=0x60124C1 RVA=0x6C2000");
        }

        [Token(Token = "0x60124C2")]
        [Address(RVA = "0x1114930", Offset = "0x1113330", VA = "0x181114930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C2 token=0x60124C2 RVA=0x1114930");
        }

        [Token(Token = "0x60124C4")]
        [Address(RVA = "0x1114B30", Offset = "0x1113530", VA = "0x181114B30", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C4 token=0x60124C4 RVA=0x1114B30");
        }

        [Token(Token = "0x60124C6")]
        [Address(RVA = "0x1114B70", Offset = "0x1113570", VA = "0x181114B70", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<CompoundItem> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002ECompoundItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C6 token=0x60124C6 RVA=0x1114B70");
        }

        [Token(Token = "0x60124C7")]
        [Address(RVA = "0x1114B70", Offset = "0x1113570", VA = "0x181114B70", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124C7 token=0x60124C7 RVA=0x1114B70");
        }
    }

    [Token(Token = "0x400FB3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private Inventory Inventory__BackingField;

    [Token(Token = "0x400FB3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private readonly IInventoryProfileInfo Profile__BackingField;

    [Token(Token = "0x400FB3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private readonly ContainerCollection QuestStashItem__BackingField;

    [Token(Token = "0x400FB40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private readonly ContainerCollection QuestRaidItem__BackingField;

    [Token(Token = "0x400FB41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private PlayerRecorderController RecorderController__BackingField;

    [Token(Token = "0x400FB42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly EquipmentSlot[] _hiddenFromSelf;

    [Token(Token = "0x400FB43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly EquipmentSlot[] _hiddenFromOthers;

    [Token(Token = "0x400FB44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly EquipmentSlot[] _animatedSlots;

    [Token(Token = "0x400FB45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Action m_CriticalInventoryErrorHappened;

    [Token(Token = "0x400FB46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Action<int> m_OnAmmoLoaded;

    [Token(Token = "0x400FB47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Action<int> m_OnAmmoUnloaded;

    [Token(Token = "0x400FB48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private Action m_OnMagazineCheck;

    [Token(Token = "0x400FB49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private CompletableStatusDelegate m_OnCompletableItemProgressChanged;

    [Token(Token = "0x400FB4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private Action m_OnProfileUpdate;

    [Token(Token = "0x400FB4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private Action<Weapon> m_ExamineMalfunctionEvent;

    [Token(Token = "0x400FB4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private readonly Dictionary<string, int> _restrictionsInRaid;

    [Token(Token = "0x400FB4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly bool _examined;

    [Token(Token = "0x400FB4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x169")]
    private bool _examining;

    [Token(Token = "0x17002F01")]
    public Inventory Inventory
    {
        [Token(Token = "0x601243E")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601243E nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inventory__BackingField;
        }
        [Token(Token = "0x601243F")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601243F token=0x601243F RVA=0x723020"); }
    }

    [Token(Token = "0x17002F02")]
    public virtual IInventoryProfileInfo Profile
    {
        [Token(Token = "0x6012440")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080", Slot = "114")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012440 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17002F03")]
    public override CompoundItem Root
    {
        [Token(Token = "0x6012441")]
        [Address(RVA = "0x110BD00", Offset = "0x110A700", VA = "0x18110BD00", Slot = "63")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012441 token=0x6012441 RVA=0x110BD00"); }
    }

    [Token(Token = "0x17002F04")]
    [CanBeNull]
    protected ContainerCollection QuestStashItem
    {
        [Token(Token = "0x6012442")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012442 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestStashItem__BackingField;
        }
    }

    [Token(Token = "0x17002F05")]
    [CanBeNull]
    protected ContainerCollection QuestRaidItem
    {
        [Token(Token = "0x6012443")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012443 nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestRaidItem__BackingField;
        }
    }

    [Token(Token = "0x17002F06")]
    public PlayerRecorderController RecorderController
    {
        [Token(Token = "0x6012444")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012444 nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RecorderController__BackingField;
        }
        [Token(Token = "0x6012445")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012445 token=0x6012445 RVA=0x7231C0"); }
    }

    [Token(Token = "0x17002F07")]
    public virtual Item ItemInHands
    {
        [Token(Token = "0x6012454")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "115")]
        get
        {
            // Reimplemented token=0x06012454 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17002F08")]
    public FastAccess FastAccess
    {
        [Token(Token = "0x6012455")]
        [Address(RVA = "0xD33110", Offset = "0xD31B10", VA = "0x180D33110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012455 token=0x6012455 RVA=0xD33110"); }
    }

    [Token(Token = "0x17002F09")]
    public IEnumerable<CompoundItem> EquipmentItems
    {
        [Token(Token = "0x6012456")]
        [Address(RVA = "0x110CBE0", Offset = "0x110B5E0", VA = "0x18110CBE0")]
        [IteratorStateMachine(typeof(_003Cget_EquipmentItems_003Ed__51))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012456 token=0x6012456 RVA=0x110CBE0"); }
    }

    [Token(Token = "0x17002F0A")]
    protected virtual int MalfunctionOwnerRaidId
    {
        [Token(Token = "0x6012480")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "129")]
        get
        {
            // Reimplemented token=0x06012480 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x140003AD")]
    public event Action CriticalInventoryErrorHappened
    {
        [Token(Token = "0x6012446")]
        [Address(RVA = "0x110BD20", Offset = "0x110A720", VA = "0x18110BD20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012446 token=0x6012446 RVA=0x110BD20"); }
        [Token(Token = "0x6012447")]
        [Address(RVA = "0x110BE20", Offset = "0x110A820", VA = "0x18110BE20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012447 token=0x6012447 RVA=0x110BE20"); }
    }

    [Token(Token = "0x140003AE")]
    public event Action<int> OnAmmoLoaded
    {
        [Token(Token = "0x6012448")]
        [Address(RVA = "0x110BF20", Offset = "0x110A920", VA = "0x18110BF20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012448 token=0x6012448 RVA=0x110BF20"); }
        [Token(Token = "0x6012449")]
        [Address(RVA = "0x110C040", Offset = "0x110AA40", VA = "0x18110C040")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012449 token=0x6012449 RVA=0x110C040"); }
    }

    [Token(Token = "0x140003AF")]
    public event Action<int> OnAmmoUnloaded
    {
        [Token(Token = "0x601244A")]
        [Address(RVA = "0x110C160", Offset = "0x110AB60", VA = "0x18110C160")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601244A token=0x601244A RVA=0x110C160"); }
        [Token(Token = "0x601244B")]
        [Address(RVA = "0x110C280", Offset = "0x110AC80", VA = "0x18110C280")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601244B token=0x601244B RVA=0x110C280"); }
    }

    [Token(Token = "0x140003B0")]
    public event Action OnMagazineCheck
    {
        [Token(Token = "0x601244C")]
        [Address(RVA = "0x110C3A0", Offset = "0x110ADA0", VA = "0x18110C3A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601244C token=0x601244C RVA=0x110C3A0"); }
        [Token(Token = "0x601244D")]
        [Address(RVA = "0x110C4A0", Offset = "0x110AEA0", VA = "0x18110C4A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601244D token=0x601244D RVA=0x110C4A0"); }
    }

    [Token(Token = "0x140003B1")]
    public event CompletableStatusDelegate OnCompletableItemProgressChanged
    {
        [Token(Token = "0x601244E")]
        [Address(RVA = "0x110C5A0", Offset = "0x110AFA0", VA = "0x18110C5A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601244E token=0x601244E RVA=0x110C5A0"); }
        [Token(Token = "0x601244F")]
        [Address(RVA = "0x110C6A0", Offset = "0x110B0A0", VA = "0x18110C6A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601244F token=0x601244F RVA=0x110C6A0"); }
    }

    [Token(Token = "0x140003B2")]
    public event Action OnProfileUpdate
    {
        [Token(Token = "0x6012450")]
        [Address(RVA = "0x110C7A0", Offset = "0x110B1A0", VA = "0x18110C7A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012450 token=0x6012450 RVA=0x110C7A0"); }
        [Token(Token = "0x6012451")]
        [Address(RVA = "0x110C8A0", Offset = "0x110B2A0", VA = "0x18110C8A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012451 token=0x6012451 RVA=0x110C8A0"); }
    }

    [Token(Token = "0x140003B3")]
    public event Action<Weapon> ExamineMalfunctionEvent
    {
        [Token(Token = "0x6012452")]
        [Address(RVA = "0x110C9A0", Offset = "0x110B3A0", VA = "0x18110C9A0", Slot = "106")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012452 token=0x6012452 RVA=0x110C9A0"); }
        [Token(Token = "0x6012453")]
        [Address(RVA = "0x110CAC0", Offset = "0x110B4C0", VA = "0x18110CAC0", Slot = "107")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012453 token=0x6012453 RVA=0x110CAC0"); }
    }

    [Token(Token = "0x6012457")]
    [Address(RVA = "0x110CC90", Offset = "0x110B690", VA = "0x18110CC90")]
    public void SetStudyProgress(Item studyItem, float progress, EStudyState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012457 token=0x6012457 RVA=0x110CC90");
    }

    [Token(Token = "0x6012458")]
    [Address(RVA = "0x110CDA0", Offset = "0x110B7A0", VA = "0x18110CDA0")]
    public InventoryController(IInventoryProfileInfo profile, bool examined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012458 token=0x6012458 RVA=0x110CDA0");
    }

    [Token(Token = "0x6012459")]
    [Address(RVA = "0x110D400", Offset = "0x110BE00", VA = "0x18110D400")]
    public void ReportProfileUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012459 token=0x6012459 RVA=0x110D400");
    }

    [Token(Token = "0x601245A")]
    [Address(RVA = "0x110D460", Offset = "0x110BE60", VA = "0x18110D460", Slot = "116")]
    public virtual Option<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601245A token=0x601245A RVA=0x110D460");
    }

    [Token(Token = "0x601245B")]
    [Address(RVA = "0x110D4A0", Offset = "0x110BEA0", VA = "0x18110D4A0")]
    protected void ReplaceInventory(Inventory newInventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601245B token=0x601245B RVA=0x110D4A0");
    }

    [Token(Token = "0x601245C")]
    [Address(RVA = "0x110D820", Offset = "0x110C220", VA = "0x18110D820", Slot = "84")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601245C token=0x601245C RVA=0x110D820");
    }

    [Token(Token = "0x601245D")]
    [Address(RVA = "0x110D910", Offset = "0x110C310", VA = "0x18110D910", Slot = "85")]
    public override bool TryFindItem(Func<Item, bool> predicate, out Item result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601245D token=0x601245D RVA=0x110D910");
    }

    [Token(Token = "0x601245E")]
    [Address(RVA = "0x110DB10", Offset = "0x110C510", VA = "0x18110DB10", Slot = "117")]
    [CanBeNull]
    public virtual GridItemAddress FindQuestGridToPickUp(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601245E token=0x601245E RVA=0x110DB10");
    }

    [Token(Token = "0x601245F")]
    [Address(RVA = "0x110DB60", Offset = "0x110C560", VA = "0x18110DB60", Slot = "118")]
    public virtual bool IsInventoryBlocked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601245F token=0x601245F RVA=0x110DB60");
    }

    [Token(Token = "0x6012460")]
    [Address(RVA = "0x110DB80", Offset = "0x110C580", VA = "0x18110DB80", Slot = "119")]
    public virtual bool IsAllowedToSeeSlot(Slot slot, EquipmentSlot slotName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012460 token=0x6012460 RVA=0x110DB80");
    }

    [Token(Token = "0x6012461")]
    [Address(RVA = "0x110DCA0", Offset = "0x110C6A0", VA = "0x18110DCA0", Slot = "120")]
    public virtual bool IsAllowedToSeeEquipmentSlot(Slot slot, EquipmentSlot slotName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012461 token=0x6012461 RVA=0x110DCA0");
    }

    [Token(Token = "0x6012462")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "121")]
    public virtual bool IsAllowedToSort(CompoundItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012462 token=0x6012462 RVA=0x6C3680");
    }

    [Token(Token = "0x6012463")]
    [Address(RVA = "0x110DDE0", Offset = "0x110C7E0", VA = "0x18110DDE0", Slot = "105")]
    protected override IContainer FindContainer(ContainerDescriptor container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012463 token=0x6012463 RVA=0x110DDE0");
    }

    [Token(Token = "0x6012464")]
    [Address(RVA = "0x110E000", Offset = "0x110CA00", VA = "0x18110E000")]
    public Option<IEnumerable<ItemsCount>> FindDestroyedItems(IEnumerable<DestroyedItem> itemsData, bool skipMissingItems = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012464 token=0x6012464 RVA=0x110E000");
    }

    [Token(Token = "0x6012465")]
    [Address(RVA = "0x80C2D0", Offset = "0x80ACD0", VA = "0x18080C2D0", Slot = "122")]
    public virtual bool HasCultistAmulet(out CultistAmulet amulet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012465 token=0x6012465 RVA=0x80C2D0");
    }

    [Token(Token = "0x6012466")]
    [Address(RVA = "0x110E7E0", Offset = "0x110D1E0", VA = "0x18110E7E0")]
    public bool IsAtBindablePlace(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012466 token=0x6012466 RVA=0x110E7E0");
    }

    [Token(Token = "0x6012467")]
    [Address(RVA = "0x110EE30", Offset = "0x110D830", VA = "0x18110EE30")]
    public bool IsAnimatedSlot(ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012467 token=0x6012467 RVA=0x110EE30");
    }

    [Token(Token = "0x6012468")]
    [Address(RVA = "0x110EF20", Offset = "0x110D920", VA = "0x18110EF20")]
    public bool IsAtReachablePlace(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012468 token=0x6012468 RVA=0x110EF20");
    }

    [Token(Token = "0x6012469")]
    [Address(RVA = "0x110F330", Offset = "0x110DD30", VA = "0x18110F330")]
    [AsyncStateMachine(typeof(_003CTryPurchaseTraderServiceInternal_003Ed__70))]
    private Task<Option> TryPurchaseTraderServiceInternal(
        ETraderServiceType serviceType,
        QuestController questController,
        [Optional] string subServiceId,
        bool simulate = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012469 token=0x6012469 RVA=0x110F330");
    }

    [Token(Token = "0x601246A")]
    [Address(RVA = "0x110F590", Offset = "0x110DF90", VA = "0x18110F590", Slot = "70")]
    protected override bool IsRootAddressIsStash(ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601246A token=0x601246A RVA=0x110F590");
    }

    [Token(Token = "0x601246B")]
    [AsyncStateMachine(typeof(_003CUnloadAmmoInstantly_003Ed__72<>))]
    public Task<IResult> UnloadAmmoInstantly<TContainer>(TContainer ammoContainer, bool equipmentBlocked)
        where TContainer : Item, IAmmoContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601246B token=0x601246B RVA=unavailable");
    }

    [Token(Token = "0x601246C")]
    [Address(RVA = "0x110F730", Offset = "0x110E130", VA = "0x18110F730")]
    public void UnbindItem(EBoundItem boundItemIndex, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601246C token=0x601246C RVA=0x110F730");
    }

    [Token(Token = "0x601246D")]
    [Address(RVA = "0x110FA10", Offset = "0x110E410", VA = "0x18110FA10", Slot = "123")]
    public virtual Task<IResult> UnloadMagazine(Magazine magazine, bool equipmentBlocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601246D token=0x601246D RVA=0x110FA10");
    }

    [Token(Token = "0x601246E")]
    [Address(RVA = "0x110FAE0", Offset = "0x110E4E0", VA = "0x18110FAE0")]
    [AsyncStateMachine(typeof(_003CUnloadSlots_003Ed__75))]
    public Task<IResult> UnloadSlots(IReadOnlyList<Slot> slots, bool equipmentBlocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601246E token=0x601246E RVA=0x110FAE0");
    }

    [Token(Token = "0x601246F")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "124")]
    public virtual bool CheckedMagazine(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601246F token=0x601246F RVA=0x746A10");
    }

    [Token(Token = "0x6012470")]
    [Address(RVA = "0x110FCF0", Offset = "0x110E6F0", VA = "0x18110FCF0", Slot = "125")]
    public virtual void InventoryCheckMagazine(Magazine magazine, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012470 token=0x6012470 RVA=0x110FCF0");
    }

    [Token(Token = "0x6012471")]
    [Address(RVA = "0x110FE60", Offset = "0x110E860", VA = "0x18110FE60")]
    public OperationResult<UnbindResult> UnbindItemDirect(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012471 token=0x6012471 RVA=0x110FE60");
    }

    [Token(Token = "0x6012472")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "126")]
    public virtual void SetupItem(
        Item item,
        string zone,
        Vector3 position,
        Quaternion rotation,
        float setupTime,
        [Optional] Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012472 token=0x6012472 RVA=0x6C2000");
    }

    [Token(Token = "0x6012473")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "127")]
    public virtual void PlantTripwire(
        ThrowWeap grenade,
        PlantingKit plantingKit,
        Vector3 fromPosition,
        Vector3 toPosition,
        [Optional] Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012473 token=0x6012473 RVA=0x6C2000");
    }

    [Token(Token = "0x6012474")]
    [Address(RVA = "0x1110100", Offset = "0x110EB00", VA = "0x181110100", Slot = "79")]
    public override void Examine(Item item, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012474 token=0x6012474 RVA=0x1110100");
    }

    [Token(Token = "0x6012475")]
    [Address(RVA = "0x1110430", Offset = "0x110EE30", VA = "0x181110430", Slot = "86")]
    public override void OnAmmoLoadedCall(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012475 token=0x6012475 RVA=0x1110430");
    }

    [Token(Token = "0x6012476")]
    [Address(RVA = "0x1110450", Offset = "0x110EE50", VA = "0x181110450", Slot = "87")]
    public override void OnAmmoUnloadedCall(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012476 token=0x6012476 RVA=0x1110450");
    }

    [Token(Token = "0x6012477")]
    [Address(RVA = "0x1110470", Offset = "0x110EE70", VA = "0x181110470", Slot = "88")]
    public override void OnMagazineCheckCall()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012477 token=0x6012477 RVA=0x1110470");
    }

    [Token(Token = "0x6012478")]
    [Address(RVA = "0x1110490", Offset = "0x110EE90", VA = "0x181110490", Slot = "75")]
    public override bool CheckedChamber(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012478 token=0x6012478 RVA=0x1110490");
    }

    [Token(Token = "0x6012479")]
    [Address(RVA = "0x11105E0", Offset = "0x110EFE0", VA = "0x1811105E0", Slot = "76")]
    public override void CheckChamber(Weapon weapon, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012479 token=0x6012479 RVA=0x11105E0");
    }

    [Token(Token = "0x601247A")]
    [Address(RVA = "0x1110940", Offset = "0x110F340", VA = "0x181110940", Slot = "81")]
    protected override bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601247A token=0x601247A RVA=0x1110940");
    }

    [Token(Token = "0x601247B")]
    [Address(RVA = "0x11109F0", Offset = "0x110F3F0", VA = "0x1811109F0", Slot = "82")]
    public override bool IsLimitedAtAddress(Item item, [CanBeNull] ItemAddress address, out int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601247B token=0x601247B RVA=0x11109F0");
    }

    [Token(Token = "0x601247C")]
    [Address(RVA = "0x1110CC0", Offset = "0x110F6C0", VA = "0x181110CC0", Slot = "83")]
    public override bool CheckOverLimit(
        IEnumerable<Item> items,
        [CanBeNull] ItemAddress to,
        bool useItemCountInEquipment,
        out ItemManipulator.CountLimitError error
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601247C token=0x601247C RVA=0x1110CC0");
    }

    [Token(Token = "0x601247D")]
    [Address(RVA = "0x11114B0", Offset = "0x110FEB0", VA = "0x1811114B0")]
    public IResult CheckInRaidItemsRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601247D token=0x601247D RVA=0x11114B0");
    }

    [Token(Token = "0x601247E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "128")]
    protected virtual void NotifyMagazineChecked(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601247E token=0x601247E RVA=0x6C2000");
    }

    [Token(Token = "0x601247F")]
    [Address(RVA = "0x1111610", Offset = "0x1110010", VA = "0x181111610")]
    protected void SetMagazineCheckedStatus(Magazine magazine, bool status, int skill, bool useOperation = true, bool notify = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601247F token=0x601247F RVA=0x1111610");
    }

    [Token(Token = "0x6012481")]
    [Address(RVA = "0x1111830", Offset = "0x1110230", VA = "0x181111830", Slot = "112")]
    private bool EFT_002EInventoryLogic_002EIMalfunctionController_002EHasKnownMalfunction(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012481 token=0x6012481 RVA=0x1111830");
    }

    [Token(Token = "0x6012482")]
    [Address(RVA = "0x1111880", Offset = "0x1110280", VA = "0x181111880", Slot = "113")]
    private bool EFT_002EInventoryLogic_002EIMalfunctionController_002EHasKnownMalfType(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012482 token=0x6012482 RVA=0x1111880");
    }

    [Token(Token = "0x6012483")]
    [Address(RVA = "0x1111880", Offset = "0x1110280", VA = "0x181111880")]
    protected bool HasKnownMalfType(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012483 token=0x6012483 RVA=0x1111880");
    }

    [Token(Token = "0x6012484")]
    [Address(RVA = "0x11118D0", Offset = "0x11102D0", VA = "0x1811118D0", Slot = "130")]
    public virtual void ExamineMalfunction(Weapon weapon, bool clearRest = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012484 token=0x6012484 RVA=0x11118D0");
    }

    [Token(Token = "0x6012485")]
    [Address(RVA = "0x1111AD0", Offset = "0x11104D0", VA = "0x181111AD0", Slot = "80")]
    public override bool Examined(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012485 token=0x6012485 RVA=0x1111AD0");
    }

    [Token(Token = "0x6012486")]
    [Address(RVA = "0x1111B80", Offset = "0x1110580", VA = "0x181111B80", Slot = "131")]
    public virtual void ExamineMalfunctionType(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012486 token=0x6012486 RVA=0x1111B80");
    }

    [Token(Token = "0x6012487")]
    [Address(RVA = "0x1111CA0", Offset = "0x11106A0", VA = "0x181111CA0")]
    public bool Examined(MongoID item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012487 token=0x6012487 RVA=0x1111CA0");
    }

    [Token(Token = "0x6012488")]
    [Address(RVA = "0x1111D90", Offset = "0x1110790", VA = "0x181111D90", Slot = "132")]
    public virtual Task<Option> TryPurchaseTraderService(
        ETraderServiceType serviceType,
        QuestController questController,
        [Optional] string subServiceId,
        bool simulate = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012488 token=0x6012488 RVA=0x1111D90");
    }

    [Token(Token = "0x6012489")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "133")]
    public virtual void CallUnknownMalfunctionStartRepair(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012489 token=0x6012489 RVA=0x6C2000");
    }

    [Token(Token = "0x601248A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "134")]
    public virtual void CallMalfunctionRepaired(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601248A token=0x601248A RVA=0x6C2000");
    }

    [Token(Token = "0x601248B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "135")]
    public virtual void ProcessFastWeaponSwitchAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601248B token=0x601248B RVA=0x6C2000");
    }

    [Token(Token = "0x601248C")]
    [Address(RVA = "0x1111DB0", Offset = "0x11107B0", VA = "0x181111DB0")]
    public void RechamberWeapon(Weapon weapon, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601248C token=0x601248C RVA=0x1111DB0");
    }

    [Token(Token = "0x601248D")]
    [Address(RVA = "0x1111FD0", Offset = "0x11109D0", VA = "0x181111FD0", Slot = "136")]
    public virtual void GetTraderServicesDataFromServer(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601248D token=0x601248D RVA=0x1111FD0");
    }

    [Token(Token = "0x601248E")]
    [Obsolete("Use GetReachableItemsOfTypeNonAlloc instead")]
    public IEnumerable<TItem> GetReachableItemsOfType<TItem>([Optional] Predicate<TItem> predicate)
        where TItem : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601248E token=0x601248E RVA=unavailable");
    }

    [Token(Token = "0x601248F")]
    public void GetReachableItemsOfTypeNonAlloc<TItem>([NotNull] IList<TItem> preAllocatedList, [Optional] Predicate<TItem> predicate)
        where TItem : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601248F token=0x601248F RVA=unavailable");
    }

    [Token(Token = "0x6012490")]
    public virtual void GetAcceptableItemsNonAlloc<TItem>(
        [NotNull] EquipmentSlot[] equipmentSlots,
        [NotNull] IList<TItem> preAllocatedList,
        [Optional] Predicate<TItem> predicate,
        [Optional] Predicate<ContainerCollection> goDeeperPredicate
    )
        where TItem : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012490 token=0x6012490 RVA=unavailable");
    }

    [Token(Token = "0x6012491")]
    [Address(RVA = "0x1112010", Offset = "0x1110A10", VA = "0x181112010", Slot = "57")]
    private int EFT_002EInventoryLogic_002EIContainer_002EGetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012491 token=0x6012491 RVA=0x1112010");
    }

    [Token(Token = "0x6012492")]
    [Address(RVA = "0xA29E50", Offset = "0xA28850", VA = "0x180A29E50")]
    public void RaiseCriticalError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012492 token=0x6012492 RVA=0xA29E50");
    }

    [Token(Token = "0x6012493")]
    [Address(RVA = "0x1112040", Offset = "0x1110A40", VA = "0x181112040", Slot = "138")]
    public virtual void StopRecorderOperation(bool immediate, out Task completionTask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012493 token=0x6012493 RVA=0x1112040");
    }

    [Token(Token = "0x6012494")]
    [Address(RVA = "0x1112120", Offset = "0x1110B20", VA = "0x181112120", Slot = "139")]
    public virtual Task<IResult> UseRecorder(RecorderItem item, TapeItem tape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012494 token=0x6012494 RVA=0x1112120");
    }

    [Token(Token = "0x6012495")]
    [Address(RVA = "0x11121D0", Offset = "0x1110BD0", VA = "0x1811121D0", Slot = "140")]
    public virtual Task PlayStopRecorderAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012495 token=0x6012495 RVA=0x11121D0");
    }

    [Token(Token = "0x6012496")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "141")]
    public virtual void PlayTapeAudio(TapeItem tape, RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012496 token=0x6012496 RVA=0x6C2000");
    }

    [Token(Token = "0x6012497")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "142")]
    public virtual void CollectCompletableItem(CompletableItem completable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012497 token=0x6012497 RVA=0x6C2000");
    }

    [Token(Token = "0x6012498")]
    [Address(RVA = "0x1112270", Offset = "0x1110C70", VA = "0x181112270", Slot = "143")]
    public virtual void PlayTape([CanBeNull] TapeItem tape, [Optional] RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012498 token=0x6012498 RVA=0x1112270");
    }

    [Token(Token = "0x6012499")]
    [Address(RVA = "0x11122B0", Offset = "0x1110CB0", VA = "0x1811122B0", Slot = "144")]
    public virtual IResult IsRecorderEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012499 token=0x6012499 RVA=0x11122B0");
    }

    [Token(Token = "0x601249A")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "145")]
    public virtual StudyItemBaseOperation StudyItem(CompletableItem item, [CanBeNull] RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601249A token=0x601249A RVA=0x6C36F0");
    }

    [Token(Token = "0x601249B")]
    [Address(RVA = "0x11123B0", Offset = "0x1110DB0", VA = "0x1811123B0", Slot = "146")]
    public virtual Task<IResult> FinishQuest(ConditionalFinishResult<Quest> questFinishResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601249B token=0x601249B RVA=0x11123B0");
    }

    [Token(Token = "0x601249C")]
    [Address(RVA = "0x11124D0", Offset = "0x1110ED0", VA = "0x1811124D0")]
    public Task<IResult> ReadChapterConditions(
        QuestChapter chapter,
        Profile profile,
        QuestBook quests,
        ReadChapterConditionsOperation.EChapterConditionType type
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601249C token=0x601249C RVA=0x11124D0");
    }

    [Token(Token = "0x601249D")]
    [Address(RVA = "0x1112640", Offset = "0x1111040", VA = "0x181112640")]
    public Task<IResult> ReadQuestNote(QuestNote note, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601249D token=0x601249D RVA=0x1112640");
    }

    [Token(Token = "0x601249E")]
    [Address(RVA = "0x11127A0", Offset = "0x11111A0", VA = "0x1811127A0")]
    public Task<IResult> ReadQuestNoteLink(QuestNoteLink link, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601249E token=0x601249E RVA=0x11127A0");
    }

    [Token(Token = "0x601249F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "147")]
    public virtual void RemoveItem(Item item, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601249F token=0x601249F RVA=0x6C2000");
    }

    [Token(Token = "0x60124A0")]
    [Address(RVA = "0x1112900", Offset = "0x1111300", VA = "0x181112900")]
    public void RaiseEvent(SetInHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A0 token=0x60124A0 RVA=0x1112900");
    }

    [Token(Token = "0x60124A1")]
    [Address(RVA = "0x1112B20", Offset = "0x1111520", VA = "0x181112B20")]
    public void RaiseEvent(RemoveFromHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A1 token=0x60124A1 RVA=0x1112B20");
    }

    [Token(Token = "0x60124A2")]
    [Address(RVA = "0x1112D40", Offset = "0x1111740", VA = "0x181112D40")]
    public void RaiseEvent(FireOperationEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A2 token=0x60124A2 RVA=0x1112D40");
    }

    [Token(Token = "0x60124A3")]
    [Address(RVA = "0x1112D40", Offset = "0x1111740", VA = "0x181112D40")]
    public void RaiseEvent(RepairMalfunctionEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A3 token=0x60124A3 RVA=0x1112D40");
    }

    [Token(Token = "0x60124A4")]
    [Address(RVA = "0x1112D50", Offset = "0x1111750", VA = "0x181112D50", Slot = "101")]
    public override void RaiseBindItemEvent(BindItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A4 token=0x60124A4 RVA=0x1112D50");
    }

    [Token(Token = "0x60124A5")]
    [Address(RVA = "0x1112F70", Offset = "0x1111970", VA = "0x181112F70", Slot = "102")]
    public override void RaiseUnbindItemEvent(UnbindItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A5 token=0x60124A5 RVA=0x1112F70");
    }

    [Token(Token = "0x60124A6")]
    [Address(RVA = "0x1113190", Offset = "0x1111B90", VA = "0x181113190")]
    static InventoryController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124A6 token=0x60124A6 RVA=0x1113190");
    }
}
