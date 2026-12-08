// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039E2")]
public abstract class PaginationWindow : HandoverItemsWindow
{
    [Serializable]
    [Token(Token = "0x20039E3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012AA0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012AA1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Grid, bool> _003C_003E9__20_0;

        [Token(Token = "0x6016249")]
        [Address(RVA = "0x15ECD60", Offset = "0x15EB760", VA = "0x1815ECD60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016249 token=0x6016249 RVA=0x15ECD60");
        }

        [Token(Token = "0x601624A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601624A token=0x601624A RVA=0x6C2000");
        }

        [Token(Token = "0x601624B")]
        [Address(RVA = "0x15ECE00", Offset = "0x15EB800", VA = "0x1815ECE00")]
        internal bool _003CFillGrids_003Eb__20_0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601624B token=0x601624B RVA=0x15ECE00");
        }
    }

    [Token(Token = "0x20039E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4012AA2")]
        [FieldOffset(Offset = "0x10")]
        public IItemOwner owner;

        [Token(Token = "0x4012AA3")]
        [FieldOffset(Offset = "0x18")]
        public PaginationWindow _003C_003E4__this;

        [Token(Token = "0x601624C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601624C token=0x601624C RVA=0x6C2000");
        }

        [Token(Token = "0x601624D")]
        [Address(RVA = "0x15ECEA0", Offset = "0x15EB8A0", VA = "0x1815ECEA0")]
        internal void _003CSetItemOwner_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601624D token=0x601624D RVA=0x15ECEA0");
        }
    }

    [Token(Token = "0x4012A9A")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    private PaginationPanel _paginationPanel;

    [Token(Token = "0x4012A9B")]
    [FieldOffset(Offset = "0x130")]
    private List<PageButton> _pageButtons;

    [Token(Token = "0x4012A9C")]
    [FieldOffset(Offset = "0x138")]
    private int _gridIndex;

    [Token(Token = "0x4012A9D")]
    [FieldOffset(Offset = "0x13C")]
    private int _currentPage;

    [Token(Token = "0x4012A9E")]
    [FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private bool ItemsUpdateRequired__BackingField;

    [Token(Token = "0x4012A9F")]
    [FieldOffset(Offset = "0x148")]
    private readonly CompositeDisposable _itemOwnerSubscriber;

    [Token(Token = "0x1700393B")]
    protected virtual bool ItemsUpdateRequired
    {
        [Token(Token = "0x601622F")]
        [Address(RVA = "0x15EADE0", Offset = "0x15E97E0", VA = "0x1815EADE0", Slot = "53")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601622F nativeRVA=0x15EADE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemsUpdateRequired__BackingField;
        }
        [Token(Token = "0x6016230")]
        [Address(RVA = "0x15EADF0", Offset = "0x15E97F0", VA = "0x1815EADF0", Slot = "54")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06016230 nativeRVA=0x15EADF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ItemsUpdateRequired__BackingField = value;
        }
    }

    [Token(Token = "0x1700393C")]
    protected override bool CanStretchVertically
    {
        [Token(Token = "0x6016231")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "49")]
        get
        {
            // Reimplemented token=0x06016231 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700393D")]
    protected override bool CanStretchHorizontally
    {
        [Token(Token = "0x6016232")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "50")]
        get
        {
            // Reimplemented token=0x06016232 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700393E")]
    private int PagesCount
    {
        [Token(Token = "0x6016233")]
        [Address(RVA = "0x15EAE00", Offset = "0x15E9800", VA = "0x1815EAE00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016233 token=0x6016233 RVA=0x15EAE00"); }
    }

    [Token(Token = "0x6016234")]
    [Address(RVA = "0x15EAE30", Offset = "0x15E9830", VA = "0x1815EAE30", Slot = "43")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016234 token=0x6016234 RVA=0x15EAE30");
    }

    [Token(Token = "0x6016235")]
    [Address(RVA = "0x15EAEC0", Offset = "0x15E98C0", VA = "0x1815EAEC0")]
    protected new DialogWindowContext Show(
        string title,
        string message,
        IInventoryProfileInfo profile,
        ItemController itemController,
        ItemContext itemContext,
        bool canShowCancelButton
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016235 token=0x6016235 RVA=0x15EAEC0");
    }

    [Token(Token = "0x6016236")]
    [Address(RVA = "0x15EB190", Offset = "0x15E9B90", VA = "0x1815EB190")]
    protected void SetItemOwner(IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016236 token=0x6016236 RVA=0x15EB190");
    }

    [Token(Token = "0x6016237")]
    [Address(RVA = "0x15EB460", Offset = "0x15E9E60", VA = "0x1815EB460")]
    private void InstantiatePageButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016237 token=0x6016237 RVA=0x15EB460");
    }

    [Token(Token = "0x6016238")]
    [Address(RVA = "0x15EB940", Offset = "0x15EA340", VA = "0x1815EB940", Slot = "51")]
    protected override void UpdateItems(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016238 token=0x6016238 RVA=0x15EB940");
    }

    [Token(Token = "0x6016239")]
    [Address(RVA = "0x15EB9A0", Offset = "0x15EA3A0", VA = "0x1815EB9A0")]
    private void FillGrids(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016239 token=0x6016239 RVA=0x15EB9A0");
    }

    [Token(Token = "0x601623A")]
    [Address(RVA = "0x15EC100", Offset = "0x15EAB00", VA = "0x1815EC100")]
    private void SetPage(int page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601623A token=0x601623A RVA=0x15EC100");
    }

    [Token(Token = "0x601623B")]
    [Address(RVA = "0x15EC390", Offset = "0x15EAD90", VA = "0x1815EC390")]
    private void UpdatePageButtonsGroupView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601623B token=0x601623B RVA=0x15EC390");
    }

    [Token(Token = "0x601623C")]
    [Address(RVA = "0x15EC480", Offset = "0x15EAE80", VA = "0x1815EC480")]
    private void UpdatePageNumberButtonsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601623C token=0x601623C RVA=0x15EC480");
    }

    [Token(Token = "0x601623D")]
    [Address(RVA = "0x15EC770", Offset = "0x15EB170", VA = "0x1815EC770")]
    private void UpdateSkipPageButtonsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601623D token=0x601623D RVA=0x15EC770");
    }

    [Token(Token = "0x601623E")]
    [Address(RVA = "0x15EC860", Offset = "0x15EB260", VA = "0x1815EC860")]
    private void ClearStashGrids()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601623E token=0x601623E RVA=0x15EC860");
    }

    [Token(Token = "0x601623F")]
    [Address(RVA = "0x15ECB40", Offset = "0x15EB540", VA = "0x1815ECB40")]
    private void OnItemAddedHandler(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601623F token=0x601623F RVA=0x15ECB40");
    }

    [Token(Token = "0x6016240")]
    [Address(RVA = "0x15ECB40", Offset = "0x15EB540", VA = "0x1815ECB40")]
    private void OnItemRemovedHandler(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016240 token=0x6016240 RVA=0x15ECB40");
    }

    [Token(Token = "0x6016241")]
    [Address(RVA = "0x15ECBA0", Offset = "0x15EB5A0", VA = "0x1815ECBA0")]
    private void OnItemRefreshHandler(RefreshItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016241 token=0x6016241 RVA=0x15ECBA0");
    }

    [Token(Token = "0x6016242")]
    protected abstract IEnumerable<Item> GetItemsToHandover();

    [Token(Token = "0x6016243")]
    protected abstract bool CheckForUpdateItemsRequirement(Item item, ItemAddress itemAddress);

    [Token(Token = "0x6016244")]
    [Address(RVA = "0x15ECC00", Offset = "0x15EB600", VA = "0x1815ECC00")]
    protected PaginationWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016244 token=0x6016244 RVA=0x15ECC00");
    }

    [Token(Token = "0x6016245")]
    [Address(RVA = "0x15ECD00", Offset = "0x15EB700", VA = "0x1815ECD00")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016245 token=0x6016245 RVA=0x15ECD00");
    }

    [Token(Token = "0x6016246")]
    [Address(RVA = "0x15ECD10", Offset = "0x15EB710", VA = "0x1815ECD10")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016246 token=0x6016246 RVA=0x15ECD10");
    }

    [Token(Token = "0x6016247")]
    [Address(RVA = "0x15ECD40", Offset = "0x15EB740", VA = "0x1815ECD40")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016247 token=0x6016247 RVA=0x15ECD40");
    }

    [Token(Token = "0x6016248")]
    [Address(RVA = "0x15ECD50", Offset = "0x15EB750", VA = "0x1815ECD50")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016248 token=0x6016248 RVA=0x15ECD50");
    }
}
