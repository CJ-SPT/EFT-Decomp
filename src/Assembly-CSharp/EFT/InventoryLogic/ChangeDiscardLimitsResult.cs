// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003092")]
public sealed class ChangeDiscardLimitsResult : IDestroyResult, IOperationResult, IRollable
{
    [Token(Token = "0x2003093")]
    [CompilerGenerated]
    private sealed class _003Cget_ItemsToDestroy_003Ed__15
        : IEnumerable<ItemsCount>,
            IEnumerable,
            IEnumerator<ItemsCount>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400FE57")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FE58")]
        [FieldOffset(Offset = "0x18")]
        private ItemsCount _003C_003E2__current;

        [Token(Token = "0x400FE59")]
        [FieldOffset(Offset = "0x28")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FE5A")]
        [FieldOffset(Offset = "0x30")]
        public ChangeDiscardLimitsResult _003C_003E4__this;

        [Token(Token = "0x17002F9C")]
        private ItemsCount System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItemsCount_003E_002ECurrent
        {
            [Token(Token = "0x60128DE")]
            [Address(RVA = "0x76CF50", Offset = "0x76B950", VA = "0x18076CF50", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128DE token=0x60128DE RVA=0x76CF50"); }
        }

        [Token(Token = "0x17002F9D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60128E0")]
            [Address(RVA = "0x11644A0", Offset = "0x1162EA0", VA = "0x1811644A0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E0 token=0x60128E0 RVA=0x11644A0"); }
        }

        [Token(Token = "0x60128DB")]
        [Address(RVA = "0x76C530", Offset = "0x76AF30", VA = "0x18076C530")]
        [DebuggerHidden]
        public _003Cget_ItemsToDestroy_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128DB token=0x60128DB RVA=0x76C530");
        }

        [Token(Token = "0x60128DC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128DC token=0x60128DC RVA=0x6C2000");
        }

        [Token(Token = "0x60128DD")]
        [Address(RVA = "0x11643C0", Offset = "0x1162DC0", VA = "0x1811643C0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128DD token=0x60128DD RVA=0x11643C0");
        }

        [Token(Token = "0x60128DF")]
        [Address(RVA = "0x1164460", Offset = "0x1162E60", VA = "0x181164460", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128DF token=0x60128DF RVA=0x1164460");
        }

        [Token(Token = "0x60128E1")]
        [Address(RVA = "0x11644F0", Offset = "0x1162EF0", VA = "0x1811644F0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ItemsCount> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItemsCount_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E1 token=0x60128E1 RVA=0x11644F0");
        }

        [Token(Token = "0x60128E2")]
        [Address(RVA = "0x11644F0", Offset = "0x1162EF0", VA = "0x1811644F0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128E2 token=0x60128E2 RVA=0x11644F0");
        }
    }

    [Token(Token = "0x400FE51")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE52")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemsCount _itemsCount;

    [Token(Token = "0x400FE53")]
    [FieldOffset(Offset = "0x28")]
    [CanBeNull]
    private readonly IAntiRMTItemController _sourceLimitedController;

    [Token(Token = "0x400FE54")]
    [FieldOffset(Offset = "0x30")]
    [CanBeNull]
    private readonly IAntiRMTItemController _targetLimitedController;

    [Token(Token = "0x400FE55")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x400FE56")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly ItemAddress To__BackingField;

    [Token(Token = "0x17002F97")]
    public ItemAddress From
    {
        [Token(Token = "0x60128D1")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128D1 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002F98")]
    public ItemAddress To
    {
        [Token(Token = "0x60128D2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060128D2 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x17002F99")]
    public bool ItemsDestroyRequired
    {
        [Token(Token = "0x60128D3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x060128D3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002F9A")]
    public bool DestroysMainItem
    {
        [Token(Token = "0x60128D4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x060128D4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002F9B")]
    public IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x60128D5")]
        [Address(RVA = "0x1163F10", Offset = "0x1162910", VA = "0x181163F10", Slot = "6")]
        [IteratorStateMachine(typeof(_003Cget_ItemsToDestroy_003Ed__15))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128D5 token=0x60128D5 RVA=0x1163F10"); }
    }

    [Token(Token = "0x60128D6")]
    [Address(RVA = "0x1163FC0", Offset = "0x11629C0", VA = "0x181163FC0")]
    public ChangeDiscardLimitsResult(Item item, int numberToTransfer, [CanBeNull] IAntiRMTItemController from, [CanBeNull] ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128D6 token=0x60128D6 RVA=0x1163FC0");
    }

    [Token(Token = "0x60128D7")]
    [Address(RVA = "0x11642C0", Offset = "0x1162CC0", VA = "0x1811642C0", Slot = "7")]
    public bool Contains(Item item, out ItemsCount numberToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128D7 token=0x60128D7 RVA=0x11642C0");
    }

    [Token(Token = "0x60128D8")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128D8 token=0x60128D8 RVA=0x746A10");
    }

    [Token(Token = "0x60128D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128D9 token=0x60128D9 RVA=0x6C2000");
    }

    [Token(Token = "0x60128DA")]
    [Address(RVA = "0x1164320", Offset = "0x1162D20", VA = "0x181164320", Slot = "10")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128DA token=0x60128DA RVA=0x1164320");
    }
}
