// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002674")]
[UsedImplicitly]
public sealed class RestSpaceGamePanel : UIElement
{
    [Token(Token = "0x400D766")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _header;

    [Token(Token = "0x400D767")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _gameDiscSlotContainer;

    [Token(Token = "0x400D768")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ItemSelectionCell _gameDiscSlotTemplate;

    [Token(Token = "0x400D769")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DefaultUIButton _playButton;

    [Token(Token = "0x400D76A")]
    [FieldOffset(Offset = "0x90")]
    private RestSpaceBehaviour _restSpaceBehaviour;

    [Token(Token = "0x400D76B")]
    [FieldOffset(Offset = "0x98")]
    private ItemSelectionCell _gameDiscSlot;

    [Token(Token = "0x400D76C")]
    [FieldOffset(Offset = "0xA0")]
    private Item _selectedGameDisc;

    [Token(Token = "0x400D76D")]
    [FieldOffset(Offset = "0xA8")]
    private AreaData _areaData;

    [Token(Token = "0x17002301")]
    private HideoutRepresentation HideoutRepresentation
    {
        [Token(Token = "0x600F0F2")]
        [Address(RVA = "0xDBF980", Offset = "0xDBE380", VA = "0x180DBF980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F2 token=0x600F0F2 RVA=0xDBF980"); }
    }

    [Token(Token = "0x600F0F3")]
    [Address(RVA = "0xDBF9E0", Offset = "0xDBE3E0", VA = "0x180DBF9E0")]
    public void Show(InventoryController inventoryController, AreaData areaData, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F3 token=0x600F0F3 RVA=0xDBF9E0");
    }

    [Token(Token = "0x600F0F4")]
    [Address(RVA = "0xDC0170", Offset = "0xDBEB70", VA = "0x180DC0170")]
    private void CreateGameDiscSlot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F4 token=0x600F0F4 RVA=0xDC0170");
    }

    [Token(Token = "0x600F0F5")]
    [Address(RVA = "0xDC05D0", Offset = "0xDBEFD0", VA = "0x180DC05D0")]
    private bool CanSelectGameDisc(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F5 token=0x600F0F5 RVA=0xDC05D0");
    }

    [Token(Token = "0x600F0F6")]
    [Address(RVA = "0xDC07E0", Offset = "0xDBF1E0", VA = "0x180DC07E0")]
    private void OnGameDiscSelectionChanged(Item selectedGameDisc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F6 token=0x600F0F6 RVA=0xDC07E0");
    }

    [Token(Token = "0x600F0F7")]
    [Address(RVA = "0xDC09A0", Offset = "0xDBF3A0", VA = "0x180DC09A0")]
    private void OnGameDiscInSlotChangedHandler(Item gameDisc, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F7 token=0x600F0F7 RVA=0xDC09A0");
    }

    [Token(Token = "0x600F0F8")]
    [Address(RVA = "0xDC0BD0", Offset = "0xDBF5D0", VA = "0x180DC0BD0")]
    private void OnGameDiscInsertedHandler(Item gameDisc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F8 token=0x600F0F8 RVA=0xDC0BD0");
    }

    [Token(Token = "0x600F0F9")]
    [Address(RVA = "0xDC0C10", Offset = "0xDBF610", VA = "0x180DC0C10")]
    private void OnGameDiscRemovedHandler(Item gameDisc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F9 token=0x600F0F9 RVA=0xDC0C10");
    }

    [Token(Token = "0x600F0FA")]
    [Address(RVA = "0xDC0C50", Offset = "0xDBF650", VA = "0x180DC0C50")]
    private void OnEnergyStatusChangedHandler(bool isEnergyOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0FA token=0x600F0FA RVA=0xDC0C50");
    }

    [Token(Token = "0x600F0FB")]
    [Address(RVA = "0xDC0D30", Offset = "0xDBF730", VA = "0x180DC0D30")]
    private void OnPlayButtonClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0FB token=0x600F0FB RVA=0xDC0D30");
    }

    [Token(Token = "0x600F0FC")]
    [Address(RVA = "0xDC0FE0", Offset = "0xDBF9E0", VA = "0x180DC0FE0")]
    private void UpdateUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0FC token=0x600F0FC RVA=0xDC0FE0");
    }

    [Token(Token = "0x600F0FD")]
    [Address(RVA = "0xDC1290", Offset = "0xDBFC90", VA = "0x180DC1290", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0FD token=0x600F0FD RVA=0xDC1290");
    }

    [Token(Token = "0x600F0FE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RestSpaceGamePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0FE token=0x600F0FE RVA=0xBD6320");
    }

    [Token(Token = "0x600F0FF")]
    [Address(RVA = "0xDC1730", Offset = "0xDC0130", VA = "0x180DC1730")]
    [CompilerGenerated]
    private void _003CCreateGameDiscSlot_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0FF token=0x600F0FF RVA=0xDC1730");
    }
}
