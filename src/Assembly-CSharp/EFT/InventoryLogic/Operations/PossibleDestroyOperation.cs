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

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003129")]
public abstract class PossibleDestroyOperation<TResult>
    : AbstractAsyncOperation<TResult>,
        IPossibleDestroyOperation,
        IObservedOperation,
        IOperationInfo
    where TResult : class, ISyncOperation, IPossibleDestroyResult
{
    [Token(Token = "0x200312A")]
    [CompilerGenerated]
    private sealed class _003CGetDif_003Ed__12
        : IEnumerable<(Item, int, int)>,
            IEnumerable,
            IEnumerator<(Item, int, int)>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401003F")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010040")]
        [FieldOffset(Offset = "0x0")]
        private (Item UnexpectedItem, int ExpectedCount, int FoundCount) _003C_003E2__current;

        [Token(Token = "0x4010041")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010042")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerable<ItemsCount> itemsToSearch;

        [Token(Token = "0x4010043")]
        [FieldOffset(Offset = "0x0")]
        public IEnumerable<ItemsCount> _003C_003E3__itemsToSearch;

        [Token(Token = "0x4010044")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerable<ItemsCount> searchIn;

        [Token(Token = "0x4010045")]
        [FieldOffset(Offset = "0x0")]
        public IEnumerable<ItemsCount> _003C_003E3__searchIn;

        [Token(Token = "0x4010046")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<ItemsCount> _003C_003E7__wrap1;

        [Token(Token = "0x4010047")]
        [FieldOffset(Offset = "0x0")]
        private Item _003CexpectedItem_003E5__3;

        [Token(Token = "0x4010048")]
        [FieldOffset(Offset = "0x0")]
        private int _003CexpectedCount_003E5__4;

        [Token(Token = "0x4010049")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<ItemsCount> _003C_003E7__wrap4;

        [Token(Token = "0x1700302F")]
        private (
            Item,
            int,
            int
        ) System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EValueTuple_003CEFT_002EInventoryLogic_002EItem_002CSystem_002EInt32_002CSystem_002EInt32_003E_003E_002ECurrent
        {
            [Token(Token = "0x6012BDB")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BDB token=0x6012BDB RVA=unavailable"); }
        }

        [Token(Token = "0x17003030")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012BDD")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BDD token=0x6012BDD RVA=unavailable"); }
        }

        [Token(Token = "0x6012BD6")]
        [DebuggerHidden]
        public _003CGetDif_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD6 token=0x6012BD6 RVA=unavailable");
        }

        [Token(Token = "0x6012BD7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD7 token=0x6012BD7 RVA=unavailable");
        }

        [Token(Token = "0x6012BD8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD8 token=0x6012BD8 RVA=unavailable");
        }

        [Token(Token = "0x6012BD9")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD9 token=0x6012BD9 RVA=unavailable");
        }

        [Token(Token = "0x6012BDA")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BDA token=0x6012BDA RVA=unavailable");
        }

        [Token(Token = "0x6012BDC")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BDC token=0x6012BDC RVA=unavailable");
        }

        [Token(Token = "0x6012BDE")]
        [DebuggerHidden]
        private IEnumerator<(
            Item,
            int,
            int
        )> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EValueTuple_003CEFT_002EInventoryLogic_002EItem_002CSystem_002EInt32_002CSystem_002EInt32_003E_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BDE token=0x6012BDE RVA=unavailable");
        }

        [Token(Token = "0x6012BDF")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BDF token=0x6012BDF RVA=unavailable");
        }
    }

    [Token(Token = "0x401003D")]
    [FieldOffset(Offset = "0x0")]
    private readonly IEnumerable<ItemsCount> _initialItemsToDestroy;

    [Token(Token = "0x401003E")]
    [FieldOffset(Offset = "0x0")]
    private IEnumerable<ItemsCount> _realItemsToDestroy;

    [Token(Token = "0x1700302B")]
    public abstract Item Item
    {
        [Token(Token = "0x6012BCF")]
        get;
    }

    [Token(Token = "0x1700302C")]
    protected abstract ItemAddress From
    {
        [Token(Token = "0x6012BD0")]
        get;
    }

    [Token(Token = "0x1700302D")]
    protected abstract bool DestroysMainItem
    {
        [Token(Token = "0x6012BD1")]
        get;
    }

    [Token(Token = "0x1700302E")]
    [CanBeNull]
    protected IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x6012BD2")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD2 token=0x6012BD2 RVA=unavailable"); }
    }

    [Token(Token = "0x6012BD3")]
    protected PossibleDestroyOperation(
        ushort id,
        ItemController controller,
        TResult simulatedResult,
        [CanBeNull] IEnumerable<ItemsCount> itemsToDestroy
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD3 token=0x6012BD3 RVA=unavailable");
    }

    [Token(Token = "0x6012BD4")]
    protected sealed override OperationResult<TResult> Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD4 token=0x6012BD4 RVA=unavailable");
    }

    [Token(Token = "0x6012BD5")]
    [IteratorStateMachine(typeof(PossibleDestroyOperation<>._003CGetDif_003Ed__12))]
    private static IEnumerable<(Item, int, int)> GetDif(IEnumerable<ItemsCount> searchIn, IEnumerable<ItemsCount> itemsToSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BD5 token=0x6012BD5 RVA=unavailable");
    }
}
