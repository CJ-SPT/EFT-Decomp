// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ECC")]
[UsedImplicitly]
public class SearchableSlotView : SlotView
{
    [Serializable]
    [Token(Token = "0x2003ECD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014528")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014529")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Slot, bool> _003C_003E9__12_0;

        [Token(Token = "0x6017E82")]
        [Address(RVA = "0x184A940", Offset = "0x1849340", VA = "0x18184A940")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E82 token=0x6017E82 RVA=0x184A940");
        }

        [Token(Token = "0x6017E83")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E83 token=0x6017E83 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E84")]
        [Address(RVA = "0x184A9E0", Offset = "0x18493E0", VA = "0x18184A9E0")]
        internal bool _003CCreateSlots_003Eb__12_0(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E84 token=0x6017E84 RVA=0x184A9E0");
        }
    }

    [Token(Token = "0x2003ECE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x401452A")]
        [FieldOffset(Offset = "0x10")]
        public SlotView itemSlotView;

        [Token(Token = "0x6017E85")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E85 token=0x6017E85 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E86")]
        [Address(RVA = "0x184AA60", Offset = "0x1849460", VA = "0x18184AA60")]
        internal void _003CCreateSlots_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E86 token=0x6017E86 RVA=0x184AA60");
        }
    }

    [Token(Token = "0x401451F")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private SearchableItemView _searchableItemView;

    [Token(Token = "0x4014520")]
    [FieldOffset(Offset = "0x178")]
    [SerializeField]
    private Transform _specSlotsPanel;

    [Token(Token = "0x4014521")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private SlotView _specSlotTemplate;

    [Token(Token = "0x4014522")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private TMP_Text _specSlotHeader;

    [Token(Token = "0x4014523")]
    private const string POCKETS_SLOT_ID = "Pockets";

    [Token(Token = "0x4014524")]
    private const string SPECIAL_SLOTS_HEADER = "InventoryScreen/SpecialSlotsHeader";

    [Token(Token = "0x4014525")]
    [FieldOffset(Offset = "0x190")]
    [CanBeNull]
    private IPlayerSearchController _searchController;

    [Token(Token = "0x4014526")]
    [FieldOffset(Offset = "0x198")]
    private readonly CompositeDisposable _slotsDisposable;

    [Token(Token = "0x4014527")]
    [FieldOffset(Offset = "0x1A0")]
    private bool _showSlots;

    [Token(Token = "0x6017E77")]
    [Address(RVA = "0x18491C0", Offset = "0x1847BC0", VA = "0x1818491C0", Slot = "30")]
    public override void Show(
        Slot slot,
        ItemContext parentItemContext,
        ItemController itemController,
        ItemUiContext itemUiContext,
        SkillManager skills,
        InsuranceCompany insurance,
        bool canClickOnHeader = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E77 token=0x6017E77 RVA=0x18491C0");
    }

    [Token(Token = "0x6017E78")]
    [Address(RVA = "0x18496C0", Offset = "0x18480C0", VA = "0x1818496C0")]
    private void ShowContent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E78 token=0x6017E78 RVA=0x18496C0");
    }

    [Token(Token = "0x6017E79")]
    [Address(RVA = "0x18497E0", Offset = "0x18481E0", VA = "0x1818497E0")]
    private void TryShowSearchableItemView(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E79 token=0x6017E79 RVA=0x18497E0");
    }

    [Token(Token = "0x6017E7A")]
    [Address(RVA = "0x1849900", Offset = "0x1848300", VA = "0x181849900")]
    private void CreateSlots(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E7A token=0x6017E7A RVA=0x1849900");
    }

    [Token(Token = "0x6017E7B")]
    [Address(RVA = "0x184A0A0", Offset = "0x1848AA0", VA = "0x18184A0A0")]
    private void SearchOperationsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E7B token=0x6017E7B RVA=0x184A0A0");
    }

    [Token(Token = "0x6017E7C")]
    [Address(RVA = "0x184A480", Offset = "0x1848E80", VA = "0x18184A480", Slot = "35")]
    public override void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E7C token=0x6017E7C RVA=0x184A480");
    }

    [Token(Token = "0x6017E7D")]
    [Address(RVA = "0x184A4D0", Offset = "0x1848ED0", VA = "0x18184A4D0", Slot = "36")]
    public override void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E7D token=0x6017E7D RVA=0x184A4D0");
    }

    [Token(Token = "0x6017E7E")]
    [Address(RVA = "0x184A520", Offset = "0x1848F20", VA = "0x18184A520", Slot = "33")]
    protected override void OnAddToSlot(Item item, AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E7E token=0x6017E7E RVA=0x184A520");
    }

    [Token(Token = "0x6017E7F")]
    [Address(RVA = "0x184A5F0", Offset = "0x1848FF0", VA = "0x18184A5F0", Slot = "34")]
    protected override void OnRemoveFromSlot(Item item, RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E7F token=0x6017E7F RVA=0x184A5F0");
    }

    [Token(Token = "0x6017E80")]
    [Address(RVA = "0x184A7E0", Offset = "0x18491E0", VA = "0x18184A7E0")]
    public SearchableSlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E80 token=0x6017E80 RVA=0x184A7E0");
    }

    [Token(Token = "0x6017E81")]
    [Address(RVA = "0x184A900", Offset = "0x1849300", VA = "0x18184A900")]
    [CompilerGenerated]
    private void _003CCreateSlots_003Eb__12_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E81 token=0x6017E81 RVA=0x184A900");
    }
}
