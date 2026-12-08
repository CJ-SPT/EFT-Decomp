// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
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
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031C4")]
public sealed class ChangeItemsOperation : AbstractOperation, IMultipleItemsOperation, IInventoryOperation
{
    [Serializable]
    [Token(Token = "0x20031C5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40101E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40101E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, IEnumerable<ResourceKey>> _003C_003E9__13_0;

        [Token(Token = "0x6012E10")]
        [Address(RVA = "0x11B28C0", Offset = "0x11B12C0", VA = "0x1811B28C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E10 token=0x6012E10 RVA=0x11B28C0");
        }

        [Token(Token = "0x6012E11")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E11 token=0x6012E11 RVA=0x6C2000");
        }

        [Token(Token = "0x6012E12")]
        [Address(RVA = "0x97C5A0", Offset = "0x97AFA0", VA = "0x18097C5A0")]
        internal IEnumerable<ResourceKey> _003CLoadBundles_003Eb__13_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E12 token=0x6012E12 RVA=0x97C5A0");
        }
    }

    [Token(Token = "0x20031C6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x40101E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Callback callback;

        [Token(Token = "0x6012E13")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E13 token=0x6012E13 RVA=0x6C2000");
        }

        [Token(Token = "0x6012E14")]
        [Address(RVA = "0x11B2960", Offset = "0x11B1360", VA = "0x1811B2960")]
        internal void _003CExecuteInternal_003Eb__0(Task<IResult> task)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E14 token=0x6012E14 RVA=0x11B2960");
        }
    }

    [Token(Token = "0x20031C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20031C8")]
        private struct _003C_003CExecuteInternal_003Eg__InProcess_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x40101EC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40101ED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40101EE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

            [Token(Token = "0x40101EF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Item item;

            [Token(Token = "0x40101F0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public ItemAddress to;

            [Token(Token = "0x40101F1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6012E19")]
            [Address(RVA = "0x11B2E60", Offset = "0x11B1860", VA = "0x1811B2E60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E19 token=0x6012E19 RVA=0x11B2E60");
            }

            [Token(Token = "0x6012E1A")]
            [Address(RVA = "0x11B3340", Offset = "0x11B1D40", VA = "0x1811B3340", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E1A token=0x6012E1A RVA=0x11B3340");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20031C9")]
        private struct _003C_003CExecuteInternal_003Eg__OutProcess_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x40101F2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40101F3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40101F4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

            [Token(Token = "0x40101F5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Item item;

            [Token(Token = "0x40101F6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6012E1B")]
            [Address(RVA = "0x11B33A0", Offset = "0x11B1DA0", VA = "0x1811B33A0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E1B token=0x6012E1B RVA=0x11B33A0");
            }

            [Token(Token = "0x6012E1C")]
            [Address(RVA = "0x11B38A0", Offset = "0x11B22A0", VA = "0x1811B38A0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E1C token=0x6012E1C RVA=0x11B38A0");
            }
        }

        [Token(Token = "0x40101EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ChangeItemsOperation _003C_003E4__this;

        [Token(Token = "0x40101EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IResult result;

        [Token(Token = "0x6012E15")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E15 token=0x6012E15 RVA=0x6C2000");
        }

        [Token(Token = "0x6012E16")]
        [Address(RVA = "0x11B29F0", Offset = "0x11B13F0", VA = "0x1811B29F0")]
        [AsyncStateMachine(typeof(_003C_003CExecuteInternal_003Eg__OutProcess_007C0_003Ed))]
        internal Task _003CExecuteInternal_003Eg__OutProcess_007C0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E16 token=0x6012E16 RVA=0x11B29F0");
        }

        [Token(Token = "0x6012E17")]
        [Address(RVA = "0x11B2BF0", Offset = "0x11B15F0", VA = "0x1811B2BF0")]
        [AsyncStateMachine(typeof(_003C_003CExecuteInternal_003Eg__InProcess_007C1_003Ed))]
        internal Task _003CExecuteInternal_003Eg__InProcess_007C1(Item item, ItemAddress to)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E17 token=0x6012E17 RVA=0x11B2BF0");
        }

        [Token(Token = "0x6012E18")]
        internal IResult _003CExecuteInternal_003Eg__TryAddOperationResult_007C2<TResult>(OperationResult<TResult> operationResult)
            where TResult : IOperationResult
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E18 token=0x6012E18 RVA=unavailable");
        }
    }

    [Token(Token = "0x20031CA")]
    [CompilerGenerated]
    private sealed class _003CEFT_002DInventoryLogic_002DOperations_002DIMultipleItemsOperation_002Dget_Items_003Ed__9
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40101F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40101F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x40101F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40101FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ChangeItemsOperation _003C_003E4__this;

        [Token(Token = "0x40101FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x40101FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<KeyValuePair<Item, ItemAddress>> _003C_003E7__wrap2;

        [Token(Token = "0x40101FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<KeyValuePair<IItemInfoContainer, ItemInfo>> _003C_003E7__wrap3;

        [Token(Token = "0x1700309E")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6012E24")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E24 token=0x6012E24 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700309F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012E26")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E26 token=0x6012E26 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012E1D")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CEFT_002DInventoryLogic_002DOperations_002DIMultipleItemsOperation_002Dget_Items_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E1D token=0x6012E1D RVA=0x76B320");
        }

        [Token(Token = "0x6012E1E")]
        [Address(RVA = "0x11B3900", Offset = "0x11B2300", VA = "0x1811B3900", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E1E token=0x6012E1E RVA=0x11B3900");
        }

        [Token(Token = "0x6012E1F")]
        [Address(RVA = "0x11B3C20", Offset = "0x11B2620", VA = "0x1811B3C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E1F token=0x6012E1F RVA=0x11B3C20");
        }

        [Token(Token = "0x6012E20")]
        [Address(RVA = "0x11B48B0", Offset = "0x11B32B0", VA = "0x1811B48B0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E20 token=0x6012E20 RVA=0x11B48B0");
        }

        [Token(Token = "0x6012E21")]
        [Address(RVA = "0x11B4910", Offset = "0x11B3310", VA = "0x1811B4910")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E21 token=0x6012E21 RVA=0x11B4910");
        }

        [Token(Token = "0x6012E22")]
        [Address(RVA = "0x11B4970", Offset = "0x11B3370", VA = "0x1811B4970")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E22 token=0x6012E22 RVA=0x11B4970");
        }

        [Token(Token = "0x6012E23")]
        [Address(RVA = "0x11B49D0", Offset = "0x11B33D0", VA = "0x1811B49D0")]
        private void _003C_003Em__Finally4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E23 token=0x6012E23 RVA=0x11B49D0");
        }

        [Token(Token = "0x6012E25")]
        [Address(RVA = "0x11B4A30", Offset = "0x11B3430", VA = "0x1811B4A30", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E25 token=0x6012E25 RVA=0x11B4A30");
        }

        [Token(Token = "0x6012E27")]
        [Address(RVA = "0x11B4A70", Offset = "0x11B3470", VA = "0x1811B4A70", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E27 token=0x6012E27 RVA=0x11B4A70");
        }

        [Token(Token = "0x6012E28")]
        [Address(RVA = "0x11B4A70", Offset = "0x11B3470", VA = "0x1811B4A70", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E28 token=0x6012E28 RVA=0x11B4A70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031CB")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x40101FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40101FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4010200")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ChangeItemsOperation _003C_003E4__this;

        [Token(Token = "0x4010201")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

        [Token(Token = "0x4010202")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<Task> _003CbundleTasks_003E5__2;

        [Token(Token = "0x4010203")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x4010204")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Item _003CremovedItem_003E5__4;

        [Token(Token = "0x4010205")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4010206")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private IEnumerator<KeyValuePair<Item, ItemAddress>> _003C_003E7__wrap4;

        [Token(Token = "0x4010207")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private ItemAddress _003Caddress_003E5__6;

        [Token(Token = "0x4010208")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6012E29")]
        [Address(RVA = "0x11B4B40", Offset = "0x11B3540", VA = "0x1811B4B40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E29 token=0x6012E29 RVA=0x11B4B40");
        }

        [Token(Token = "0x6012E2A")]
        [Address(RVA = "0x11B71F0", Offset = "0x11B5BF0", VA = "0x1811B71F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E2A token=0x6012E2A RVA=0x11B71F0");
        }
    }

    [Token(Token = "0x40101DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CanBeNull]
    private readonly IReadOnlyCollection<Item> _removedItems;

    [Token(Token = "0x40101E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CanBeNull]
    private readonly IReadOnlyDictionary<Item, ItemAddress> _newItems;

    [Token(Token = "0x40101E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CanBeNull]
    private readonly IReadOnlyDictionary<Item, ItemAddress> _movedItems;

    [Token(Token = "0x40101E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CanBeNull]
    private readonly IReadOnlyDictionary<IItemInfoContainer, ItemInfo> _changedItems;

    [Token(Token = "0x40101E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly IPlayer _player;

    [Token(Token = "0x40101E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly InventoryOperationDescriptor _internalOperationDescriptor;

    [Token(Token = "0x40101E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private AbstractOperation _internalOperation;

    [Token(Token = "0x40101E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private List<IOperationResult> _operationResults;

    [Token(Token = "0x1700309D")]
    private IEnumerable<Item> EFT_002EInventoryLogic_002EOperations_002EIMultipleItemsOperation_002EItems
    {
        [Token(Token = "0x6012E08")]
        [Address(RVA = "0x11B1A10", Offset = "0x11B0410", VA = "0x1811B1A10", Slot = "13")]
        [IteratorStateMachine(typeof(_003CEFT_002DInventoryLogic_002DOperations_002DIMultipleItemsOperation_002Dget_Items_003Ed__9))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E08 token=0x6012E08 RVA=0x11B1A10"); }
    }

    [Token(Token = "0x6012E09")]
    [Address(RVA = "0x11B1AC0", Offset = "0x11B04C0", VA = "0x1811B1AC0")]
    public ChangeItemsOperation(
        ushort operationId,
        IReadOnlyCollection<Item> removedItems,
        IReadOnlyDictionary<Item, ItemAddress> newItems,
        IReadOnlyDictionary<Item, ItemAddress> movedItems,
        IReadOnlyDictionary<IItemInfoContainer, ItemInfo> changedItems,
        InventoryOperationDescriptor internalOperationDescriptor,
        IPlayer player
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E09 token=0x6012E09 RVA=0x11B1AC0");
    }

    [Token(Token = "0x6012E0A")]
    [Address(RVA = "0x11B1D50", Offset = "0x11B0750", VA = "0x1811B1D50", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E0A token=0x6012E0A RVA=0x11B1D50");
    }

    [Token(Token = "0x6012E0B")]
    [Address(RVA = "0x11B2080", Offset = "0x11B0A80", VA = "0x1811B2080")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__12))]
    private Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E0B token=0x6012E0B RVA=0x11B2080");
    }

    [Token(Token = "0x6012E0C")]
    [Address(RVA = "0x11B2230", Offset = "0x11B0C30", VA = "0x1811B2230")]
    private static Task LoadBundles(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E0C token=0x6012E0C RVA=0x11B2230");
    }

    [Token(Token = "0x6012E0D")]
    [Address(RVA = "0x11B2540", Offset = "0x11B0F40", VA = "0x1811B2540", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E0D token=0x6012E0D RVA=0x11B2540");
    }

    [Token(Token = "0x6012E0E")]
    [Address(RVA = "0x11B2820", Offset = "0x11B1220", VA = "0x1811B2820", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E0E token=0x6012E0E RVA=0x11B2820");
    }

    [Token(Token = "0x6012E0F")]
    [Address(RVA = "0x11B2870", Offset = "0x11B1270", VA = "0x1811B2870", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E0F token=0x6012E0F RVA=0x11B2870");
    }
}
