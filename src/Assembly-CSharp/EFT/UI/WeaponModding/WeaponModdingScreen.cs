// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.WeaponModding;

[Token(Token = "0x2003E09")]
public sealed class WeaponModdingScreen : ItemObserveScreen<WeaponModdingScreen.WeaponModdingScreenController, WeaponModdingScreen>
{
    [Token(Token = "0x2003E0A")]
    public sealed class WeaponModdingScreenController
        : EftScreenManager.EftScreenController<WeaponModdingScreenController, WeaponModdingScreen>
    {
        [Token(Token = "0x4014089")]
        [FieldOffset(Offset = "0x58")]
        public readonly Item Item;

        [Token(Token = "0x401408A")]
        [FieldOffset(Offset = "0x60")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x401408B")]
        [FieldOffset(Offset = "0x68")]
        public readonly CompoundItem[] Collections;

        [Token(Token = "0x17003B8E")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60178FD")]
            [Address(RVA = "0xF08D10", Offset = "0xF07710", VA = "0x180F08D10", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178FD token=0x60178FD RVA=0xF08D10"); }
        }

        [Token(Token = "0x17003B8F")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x60178FE")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178FE token=0x60178FE RVA=0x90B070"); }
        }

        [Token(Token = "0x60178FF")]
        [Address(RVA = "0x17E7320", Offset = "0x17E5D20", VA = "0x1817E7320")]
        public WeaponModdingScreenController(Item item, InventoryController inventoryController, CompoundItem[] collections)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178FF token=0x60178FF RVA=0x17E7320");
        }
    }

    [Token(Token = "0x4014084")]
    [FieldOffset(Offset = "0x180")]
    [SerializeField]
    private TextMeshProUGUI _headerLabel;

    [Token(Token = "0x4014085")]
    [FieldOffset(Offset = "0x188")]
    [SerializeField]
    private Toggle _allClassesToggle;

    [Token(Token = "0x4014086")]
    [FieldOffset(Offset = "0x190")]
    [SerializeField]
    private GameObject _warningPanel;

    [Token(Token = "0x4014087")]
    [FieldOffset(Offset = "0x198")]
    [SerializeField]
    private LocalizedText _warningLabel;

    [Token(Token = "0x4014088")]
    [FieldOffset(Offset = "0x1A0")]
    private CompoundItem[] _collections;

    [Token(Token = "0x60178F4")]
    [Address(RVA = "0x17E6570", Offset = "0x17E4F70", VA = "0x1817E6570", Slot = "37")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F4 token=0x60178F4 RVA=0x17E6570");
    }

    [Token(Token = "0x60178F5")]
    [Address(RVA = "0x17E6650", Offset = "0x17E5050", VA = "0x1817E6650", Slot = "25")]
    public override void Show(WeaponModdingScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F5 token=0x60178F5 RVA=0x17E6650");
    }

    [Token(Token = "0x60178F6")]
    [Address(RVA = "0x17E6680", Offset = "0x17E5080", VA = "0x1817E6680")]
    private void Show(Item item, InventoryController inventoryController, CompoundItem[] collections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F6 token=0x60178F6 RVA=0x17E6680");
    }

    [Token(Token = "0x60178F7")]
    [Address(RVA = "0x17E6B60", Offset = "0x17E5560", VA = "0x1817E6B60", Slot = "38")]
    protected override DropdownManipulation CreateBuildManipulation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F7 token=0x60178F7 RVA=0x17E6B60");
    }

    [Token(Token = "0x60178F8")]
    [Address(RVA = "0x17E6BF0", Offset = "0x17E55F0", VA = "0x1817E6BF0", Slot = "42")]
    protected override void ToggleChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F8 token=0x60178F8 RVA=0x17E6BF0");
    }

    [Token(Token = "0x60178F9")]
    [Address(RVA = "0x17E6FA0", Offset = "0x17E59A0", VA = "0x1817E6FA0", Slot = "41")]
    protected override void CheckForVitalParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178F9 token=0x60178F9 RVA=0x17E6FA0");
    }

    [Token(Token = "0x60178FA")]
    [Address(RVA = "0x17E7190", Offset = "0x17E5B90", VA = "0x1817E7190", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178FA token=0x60178FA RVA=0x17E7190");
    }

    [Token(Token = "0x60178FB")]
    [Address(RVA = "0x17E7280", Offset = "0x17E5C80", VA = "0x1817E7280")]
    public WeaponModdingScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178FB token=0x60178FB RVA=0x17E7280");
    }

    [Token(Token = "0x60178FC")]
    [Address(RVA = "0x17E72C0", Offset = "0x17E5CC0", VA = "0x1817E72C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_0(bool x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060178FC token=0x60178FC RVA=0x17E72C0");
    }
}
