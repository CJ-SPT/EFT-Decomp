// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EFD")]
public sealed class QuestItemView : StaticGridItemView
{
    [Token(Token = "0x2003EFE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x401463B")]
        [FieldOffset(Offset = "0x10")]
        public IInventoryProfileInfo profile;

        [Token(Token = "0x401463C")]
        [FieldOffset(Offset = "0x18")]
        public QuestItemView _003C_003E4__this;

        [Token(Token = "0x6018063")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018063 token=0x6018063 RVA=0x6C2000");
        }

        [Token(Token = "0x6018064")]
        [Address(RVA = "0x1873700", Offset = "0x1872100", VA = "0x181873700")]
        internal void _003CInitCompletableIcon_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018064 token=0x6018064 RVA=0x1873700");
        }
    }

    [Token(Token = "0x4014639")]
    [FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private GameObject _selectedQuestItemBorder;

    [Token(Token = "0x401463A")]
    [FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private Image _completeIcon;

    [Token(Token = "0x601805C")]
    [Address(RVA = "0x1872D10", Offset = "0x1871710", VA = "0x181872D10")]
    public static QuestItemView Create(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601805C token=0x601805C RVA=0x1872D10");
    }

    [Token(Token = "0x601805D")]
    [Address(RVA = "0x1872E80", Offset = "0x1871880", VA = "0x181872E80")]
    private QuestItemView NewQuestItemView(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601805D token=0x601805D RVA=0x1872E80");
    }

    [Token(Token = "0x601805E")]
    [Address(RVA = "0x1872F10", Offset = "0x1871910", VA = "0x181872F10", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601805E token=0x601805E RVA=0x1872F10");
    }

    [Token(Token = "0x601805F")]
    [Address(RVA = "0x1873170", Offset = "0x1871B70", VA = "0x181873170")]
    public void SetSelectedStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601805F token=0x601805F RVA=0x1873170");
    }

    [Token(Token = "0x6018060")]
    [Address(RVA = "0x18731A0", Offset = "0x1871BA0", VA = "0x1818731A0")]
    private void InitCompletableIcon(Item item, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018060 token=0x6018060 RVA=0x18731A0");
    }

    [Token(Token = "0x6018061")]
    [Address(RVA = "0x18735B0", Offset = "0x1871FB0", VA = "0x1818735B0")]
    private void OnCompletableItemStatusChange(MongoID itemTemplateId, bool completed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018061 token=0x6018061 RVA=0x18735B0");
    }

    [Token(Token = "0x6018062")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    public QuestItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018062 token=0x6018062 RVA=0x14DAA50");
    }
}
