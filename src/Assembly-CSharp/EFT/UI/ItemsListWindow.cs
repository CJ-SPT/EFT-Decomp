// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003972")]
public sealed class ItemsListWindow : UIElement
{
    [Token(Token = "0x2003973")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x401280B")]
        [FieldOffset(Offset = "0x10")]
        public ItemsListWindow _003C_003E4__this;

        [Token(Token = "0x401280C")]
        [FieldOffset(Offset = "0x18")]
        public Handbook handbook;

        [Token(Token = "0x401280D")]
        [FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x401280E")]
        [FieldOffset(Offset = "0x28")]
        public ItemUiContext itemUiContext;

        [Token(Token = "0x401280F")]
        [FieldOffset(Offset = "0x30")]
        public InsuranceCompany insuranceCompany;

        [Token(Token = "0x6015F83")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F83 token=0x6015F83 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F84")]
        [Address(RVA = "0x8BE800", Offset = "0x8BD200", VA = "0x1808BE800")]
        internal AssembleModPanel _003CShow_003Eb__0(Item arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F84 token=0x6015F84 RVA=0x8BE800");
        }

        [Token(Token = "0x6015F85")]
        [Address(RVA = "0x15BB030", Offset = "0x15B9A30", VA = "0x1815BB030")]
        internal Transform _003CShow_003Eb__1(Item arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F85 token=0x6015F85 RVA=0x15BB030");
        }

        [Token(Token = "0x6015F86")]
        [Address(RVA = "0x15BB050", Offset = "0x15B9A50", VA = "0x1815BB050")]
        internal void _003CShow_003Eb__2(Item item, AssembleModPanel panel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F86 token=0x6015F86 RVA=0x15BB050");
        }
    }

    [Token(Token = "0x4012803")]
    private const string CAPTION_LABEL = "LOOT FROM SCAVS";

    [Token(Token = "0x4012804")]
    private const string MESSAGE_LABEL = "Scavs has brought you:";

    [Token(Token = "0x4012805")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _captionLabel;

    [Token(Token = "0x4012806")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4012807")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private AssembleModPanel _assemblePanelTemplate;

    [Token(Token = "0x4012808")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _assemblePanelContainer;

    [Token(Token = "0x4012809")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _messageLabel;

    [Token(Token = "0x401280A")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private DefaultUIButton _receiveButtonSpawner;

    [Token(Token = "0x6015F80")]
    [Address(RVA = "0x15BAAB0", Offset = "0x15B94B0", VA = "0x1815BAAB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F80 token=0x6015F80 RVA=0x15BAAB0");
    }

    [Token(Token = "0x6015F81")]
    [Address(RVA = "0x15BABB0", Offset = "0x15B95B0", VA = "0x1815BABB0")]
    public void Show(
        IEnumerable<Item> newItems,
        Handbook handbook,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        InsuranceCompany insuranceCompany
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F81 token=0x6015F81 RVA=0x15BABB0");
    }

    [Token(Token = "0x6015F82")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ItemsListWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F82 token=0x6015F82 RVA=0xBD6320");
    }
}
