// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Hideout;

[Token(Token = "0x2000FE6")]
public sealed class HideoutCustomizationScreen : UIScreen
{
    [Token(Token = "0x2000FE7")]
    private sealed class TabController : SimpleTabController
    {
        [Token(Token = "0x400632B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly HideoutCustomizationScreen _screen;

        [Token(Token = "0x400632C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly EHideoutCustomizationType _customizationType;

        [Token(Token = "0x6006B1D")]
        [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
        public TabController(HideoutCustomizationScreen screen, EHideoutCustomizationType customizationType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B1D token=0x6006B1D RVA=0xAC5950");
        }

        [Token(Token = "0x6006B1E")]
        [Address(RVA = "0x2143C00", Offset = "0x2142600", VA = "0x182143C00", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B1E token=0x6006B1E RVA=0x2143C00");
        }
    }

    [Token(Token = "0x400631C")]
    private const string STARTUP_POINT_NAME = "Wall";

    [Token(Token = "0x400631D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Tab _wallButton;

    [Token(Token = "0x400631E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Tab _floorButton;

    [Token(Token = "0x400631F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Tab _ceilingButton;

    [Token(Token = "0x4006320")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Tab _lightButton;

    [Token(Token = "0x4006321")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Tab _shootingRangeTargetsButton;

    [Token(Token = "0x4006322")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Tab _postersButton;

    [Token(Token = "0x4006323")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Tab _itemsButton;

    [Token(Token = "0x4006324")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4006325")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private HideoutCustomizationOptionsWithSlotsPanel _optionWithSlotsPanel;

    [Token(Token = "0x4006326")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private HideoutCustomizationSimpleOptionsPanel _simpleOptionPanel;

    [Token(Token = "0x4006327")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private HideoutCustomizationController _customizationController;

    [Token(Token = "0x4006328")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private HideoutCustomizationItemModelSpawnPoint _currentChosenObject;

    [Token(Token = "0x4006329")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private TabGroup _tabs;

    [Token(Token = "0x400632A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Action _closeAction;

    [Token(Token = "0x6006B14")]
    [Address(RVA = "0x2142680", Offset = "0x2141080", VA = "0x182142680")]
    public void Init(HideoutCustomizationController customizationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B14 token=0x6006B14 RVA=0x2142680");
    }

    [Token(Token = "0x6006B15")]
    [Address(RVA = "0x2142A90", Offset = "0x2141490", VA = "0x182142A90")]
    public void Show([Optional] Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B15 token=0x6006B15 RVA=0x2142A90");
    }

    [Token(Token = "0x6006B16")]
    [Address(RVA = "0x2142E00", Offset = "0x2141800", VA = "0x182142E00")]
    private void ShowCustomizationContentPanel(EHideoutCustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B16 token=0x6006B16 RVA=0x2142E00");
    }

    [Token(Token = "0x6006B17")]
    [Address(RVA = "0x2143190", Offset = "0x2141B90", VA = "0x182143190")]
    private void CreateTabGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B17 token=0x6006B17 RVA=0x2143190");
    }

    [Token(Token = "0x6006B18")]
    [Address(RVA = "0x2143450", Offset = "0x2141E50", VA = "0x182143450")]
    private void OnCellClickHandler(HideoutCustomizationOffer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B18 token=0x6006B18 RVA=0x2143450");
    }

    [Token(Token = "0x6006B19")]
    [Address(RVA = "0x21435E0", Offset = "0x2141FE0", VA = "0x1821435E0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B19 token=0x6006B19 RVA=0x21435E0");
    }

    [Token(Token = "0x6006B1A")]
    [Address(RVA = "0x2143670", Offset = "0x2142070", VA = "0x182143670")]
    private void ChooseObject(HideoutCustomizationItemModelSpawnPoint customizationItemModelSpawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B1A token=0x6006B1A RVA=0x2143670");
    }

    [Token(Token = "0x6006B1B")]
    [Address(RVA = "0x2143910", Offset = "0x2142310", VA = "0x182143910", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B1B token=0x6006B1B RVA=0x2143910");
    }

    [Token(Token = "0x6006B1C")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public HideoutCustomizationScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B1C token=0x6006B1C RVA=0xDC8C00");
    }
}
