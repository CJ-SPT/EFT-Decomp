// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace UI.Hideout;

[Token(Token = "0x2000FDF")]
public abstract class HideoutCustomizationOptionsPanel : UIElement
{
    [Token(Token = "0x2000FE0")]
    private sealed class TabController : SimpleTabController
    {
        [Token(Token = "0x400630F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly HideoutCustomizationOptionsPanel _screen;

        [Token(Token = "0x4006310")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly HideoutCustomizationCell _selfCell;

        [Token(Token = "0x6006AFE")]
        [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
        public TabController(HideoutCustomizationOptionsPanel screen, HideoutCustomizationCell selfCell)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AFE token=0x6006AFE RVA=0x6FF8D0");
        }

        [Token(Token = "0x6006AFF")]
        [Address(RVA = "0x2140640", Offset = "0x213F040", VA = "0x182140640", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AFF token=0x6006AFF RVA=0x2140640");
        }
    }

    [Token(Token = "0x4006305")]
    private const int MAX_CELLS_IN_A_ROW = 5;

    [Token(Token = "0x4006306")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HideoutCustomizationCell _cellTemplate;

    [Token(Token = "0x4006307")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _cellsRowContainerTemplate;

    [Token(Token = "0x4006308")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    protected GameObject _allCellsContainer;

    [Token(Token = "0x4006309")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected TMP_Text _header;

    [Token(Token = "0x400630A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    protected HideoutCustomizationIcons _icons;

    [Token(Token = "0x400630B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private TabGroup _tabs;

    [Token(Token = "0x400630C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    protected List<HideoutCustomizationCell> _cells;

    [Token(Token = "0x400630D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    protected Action<HideoutCustomizationOffer> _slotClickHandler;

    [Token(Token = "0x400630E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private HideoutCustomizationController _customizationController;

    [Token(Token = "0x6006AF8")]
    [Address(RVA = "0x213FC10", Offset = "0x213E610", VA = "0x18213FC10")]
    protected GameObject CreateNewCellsRowIfNeeded(GameObject currentCellsRow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF8 token=0x6006AF8 RVA=0x213FC10");
    }

    [Token(Token = "0x6006AF9")]
    [Address(RVA = "0x213FD70", Offset = "0x213E770", VA = "0x18213FD70")]
    protected HideoutCustomizationCell CreateCell(
        Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociations,
        GameObject currentCellsRow,
        string spriteId,
        string areaName,
        bool isLocked,
        [Optional] int? cellNumber
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AF9 token=0x6006AF9 RVA=0x213FD70");
    }

    [Token(Token = "0x6006AFA")]
    [Address(RVA = "0x213FFE0", Offset = "0x213E9E0", VA = "0x18213FFE0", Slot = "19")]
    protected virtual void OnCellSelected(HideoutCustomizationCell selectedCell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AFA token=0x6006AFA RVA=0x213FFE0");
    }

    [Token(Token = "0x6006AFB")]
    [Address(RVA = "0x2140280", Offset = "0x213EC80", VA = "0x182140280")]
    protected void CreateTabGroup(Tab initialTab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AFB token=0x6006AFB RVA=0x2140280");
    }

    [Token(Token = "0x6006AFC")]
    [Address(RVA = "0x21403C0", Offset = "0x213EDC0", VA = "0x1821403C0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AFC token=0x6006AFC RVA=0x21403C0");
    }

    [Token(Token = "0x6006AFD")]
    [Address(RVA = "0x2140570", Offset = "0x213EF70", VA = "0x182140570")]
    protected HideoutCustomizationOptionsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AFD token=0x6006AFD RVA=0x2140570");
    }
}
