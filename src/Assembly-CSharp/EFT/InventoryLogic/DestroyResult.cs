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

[Token(Token = "0x2003094")]
public sealed class DestroyResult : ISyncOperation, IRollable, IDestroyResult, IOperationResult
{
    [Token(Token = "0x2003095")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemsToDestroy_003Ed__16
        : IEnumerable<ItemsCount>,
            IEnumerable,
            IEnumerator<ItemsCount>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FE64")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FE65")]
        [FieldOffset(Offset = "0x18")]
        private ItemsCount _003C_003E2__current;

        [Token(Token = "0x400FE66")]
        [FieldOffset(Offset = "0x28")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FE67")]
        [FieldOffset(Offset = "0x30")]
        public DestroyResult _003C_003E4__this;

        [Token(Token = "0x400FE68")]
        [FieldOffset(Offset = "0x38")]
        private IEnumerator<IRemoveToNowhereResult> _003C_003E7__wrap1;

        [Token(Token = "0x17002FA3")]
        private ItemsCount System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItemsCount_003E_002ECurrent
        {
            [Token(Token = "0x60128F2")]
            [Address(RVA = "0x76CF50", Offset = "0x76B950", VA = "0x18076CF50", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F2 token=0x60128F2 RVA=0x76CF50"); }
        }

        [Token(Token = "0x17002FA4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60128F4")]
            [Address(RVA = "0x11657E0", Offset = "0x11641E0", VA = "0x1811657E0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F4 token=0x60128F4 RVA=0x11657E0"); }
        }

        [Token(Token = "0x60128EE")]
        [Address(RVA = "0x76C530", Offset = "0x76AF30", VA = "0x18076C530")]
        [DebuggerHidden]
        public _003Cget_ItemsToDestroy_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128EE token=0x60128EE RVA=0x76C530");
        }

        [Token(Token = "0x60128EF")]
        [Address(RVA = "0x1165340", Offset = "0x1163D40", VA = "0x181165340", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128EF token=0x60128EF RVA=0x1165340");
        }

        [Token(Token = "0x60128F0")]
        [Address(RVA = "0x1165410", Offset = "0x1163E10", VA = "0x181165410", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F0 token=0x60128F0 RVA=0x1165410");
        }

        [Token(Token = "0x60128F1")]
        [Address(RVA = "0x1165740", Offset = "0x1164140", VA = "0x181165740")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F1 token=0x60128F1 RVA=0x1165740");
        }

        [Token(Token = "0x60128F3")]
        [Address(RVA = "0x11657A0", Offset = "0x11641A0", VA = "0x1811657A0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F3 token=0x60128F3 RVA=0x11657A0");
        }

        [Token(Token = "0x60128F5")]
        [Address(RVA = "0x1165830", Offset = "0x1164230", VA = "0x181165830", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ItemsCount> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItemsCount_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F5 token=0x60128F5 RVA=0x1165830");
        }

        [Token(Token = "0x60128F6")]
        [Address(RVA = "0x1165830", Offset = "0x1164230", VA = "0x181165830", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128F6 token=0x60128F6 RVA=0x1165830");
        }
    }

    [Token(Token = "0x400FE5B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE5C")]
    [FieldOffset(Offset = "0x18")]
    private readonly IAntiRMTItemController _sourceLimitedController;

    [Token(Token = "0x400FE5D")]
    [FieldOffset(Offset = "0x20")]
    [CanBeNull]
    private readonly IAntiRMTItemController _targetLimitedController;

    [Token(Token = "0x400FE5E")]
    [FieldOffset(Offset = "0x28")]
    private readonly int _originalStackSize;

    [Token(Token = "0x400FE5F")]
    [FieldOffset(Offset = "0x30")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FE60")]
    [FieldOffset(Offset = "0x38")]
    private readonly IReadOnlyList<IRemoveToNowhereResult> _destroyItemResults;

    [Token(Token = "0x400FE61")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly bool ItemsDestroyRequired__BackingField;

    [Token(Token = "0x400FE62")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x400FE63")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly ItemAddress To__BackingField;

    [Token(Token = "0x17002F9E")]
    public bool ItemsDestroyRequired
    {
        [Token(Token = "0x60128E3")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128E3 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemsDestroyRequired__BackingField;
        }
    }

    [Token(Token = "0x17002F9F")]
    public ItemAddress From
    {
        [Token(Token = "0x60128E4")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128E4 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002FA0")]
    public ItemAddress To
    {
        [Token(Token = "0x60128E5")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128E5 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x17002FA1")]
    public IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x60128E6")]
        [Address(RVA = "0x11645C0", Offset = "0x1162FC0", VA = "0x1811645C0", Slot = "8")]
        [IteratorStateMachine(typeof(_003Cget_ItemsToDestroy_003Ed__16))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E6 token=0x60128E6 RVA=0x11645C0"); }
    }

    [Token(Token = "0x17002FA2")]
    public bool DestroysMainItem
    {
        [Token(Token = "0x60128E8")]
        [Address(RVA = "0x1164BD0", Offset = "0x11635D0", VA = "0x181164BD0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E8 token=0x60128E8 RVA=0x1164BD0"); }
    }

    [Token(Token = "0x60128E7")]
    [Address(RVA = "0x1164670", Offset = "0x1163070", VA = "0x181164670")]
    public DestroyResult(
        Item item,
        int originalStackSize,
        IAntiRMTItemController from,
        [CanBeNull] ItemAddress to,
        IReadOnlyList<IRemoveToNowhereResult> destroyItemResults,
        ItemController itemController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E7 token=0x60128E7 RVA=0x1164670");
    }

    [Token(Token = "0x60128E9")]
    [Address(RVA = "0x1164C30", Offset = "0x1163630", VA = "0x181164C30", Slot = "9")]
    public bool Contains(Item item, out ItemsCount numberToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E9 token=0x60128E9 RVA=0x1164C30");
    }

    [Token(Token = "0x60128EA")]
    [Address(RVA = "0x1164C70", Offset = "0x1163670", VA = "0x181164C70", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128EA token=0x60128EA RVA=0x1164C70");
    }

    [Token(Token = "0x60128EB")]
    [Address(RVA = "0x1164F10", Offset = "0x1163910", VA = "0x181164F10", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128EB token=0x60128EB RVA=0x1164F10");
    }

    [Token(Token = "0x60128EC")]
    [Address(RVA = "0x1164FE0", Offset = "0x11639E0", VA = "0x181164FE0", Slot = "10")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128EC token=0x60128EC RVA=0x1164FE0");
    }

    [Token(Token = "0x60128ED")]
    [Address(RVA = "0x1165300", Offset = "0x1163D00", VA = "0x181165300", Slot = "11")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128ED token=0x60128ED RVA=0x1165300");
    }
}
