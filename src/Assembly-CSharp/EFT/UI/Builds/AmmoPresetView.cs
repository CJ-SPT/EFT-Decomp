// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Builds;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Builds;

[Token(Token = "0x20040B8")]
[UsedImplicitly]
public sealed class AmmoPresetView
    : UIElement,
        ItemSelectionCell.IItemSelectionHandler,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerClickHandler,
        IPointerUpHandler,
        IPointerDownHandler
{
    [Token(Token = "0x40150C4")]
    [FieldOffset(Offset = "0x70")]
    private readonly BindableEvent<MagPreset.MagPresetItem> _onItemSelected;

    [Token(Token = "0x40150C5")]
    [FieldOffset(Offset = "0x78")]
    private readonly BindableEvent<MagPreset.MagPresetItem> _onCountChanged;

    [Token(Token = "0x40150C6")]
    [FieldOffset(Offset = "0x80")]
    private readonly BindableEvent _onMoveUp;

    [Token(Token = "0x40150C7")]
    [FieldOffset(Offset = "0x88")]
    private readonly BindableEvent _onMoveDown;

    [Token(Token = "0x40150C8")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _topIcon;

    [Token(Token = "0x40150C9")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Sprite _loopIcon;

    [Token(Token = "0x40150CA")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Sprite _bottomIcon;

    [Token(Token = "0x40150CB")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _compositionImage;

    [Token(Token = "0x40150CC")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _hoverObject;

    [Token(Token = "0x40150CD")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _ammoSelectedBack;

    [Token(Token = "0x40150CE")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TMP_InputField _countInputField;

    [Token(Token = "0x40150CF")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Button _decrementButton;

    [Token(Token = "0x40150D0")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _decrementLocker;

    [Token(Token = "0x40150D1")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Button _incrementButton;

    [Token(Token = "0x40150D2")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CanvasGroup _incrementLocker;

    [Token(Token = "0x40150D3")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private ItemSelectionCell _ammoSelector;

    [Token(Token = "0x40150D4")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TMP_Text _ammoName;

    [Token(Token = "0x40150D5")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private CanvasGroup _countContainer;

    [Token(Token = "0x40150D6")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Button _moveUpButton;

    [Token(Token = "0x40150D7")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private CanvasGroup _moveUpLocker;

    [Token(Token = "0x40150D8")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Button _moveDownButton;

    [Token(Token = "0x40150D9")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private CanvasGroup _moveDownLocker;

    [Token(Token = "0x40150DA")]
    [FieldOffset(Offset = "0x120")]
    [CanBeNull]
    private MagPreset.MagPresetItem _presetItem;

    [Token(Token = "0x40150DB")]
    [FieldOffset(Offset = "0x128")]
    [CanBeNull]
    private Item _selectedItem;

    [Token(Token = "0x40150DC")]
    [FieldOffset(Offset = "0x130")]
    private IEnumerable<Item> _availableAmmo;

    [Token(Token = "0x40150DD")]
    [FieldOffset(Offset = "0x138")]
    private bool _hover;

    [Token(Token = "0x40150DE")]
    [FieldOffset(Offset = "0x140")]
    private CompositeDisposable _itemDisposable;

    [Token(Token = "0x17003DA2")]
    public IBindableEvent<MagPreset.MagPresetItem> OnItemSelected
    {
        [Token(Token = "0x6018B05")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B05 token=0x6018B05 RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x17003DA3")]
    public IBindableEvent<MagPreset.MagPresetItem> OnCountChanged
    {
        [Token(Token = "0x6018B06")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B06 token=0x6018B06 RVA=0x722900"); }
    }

    [Token(Token = "0x17003DA4")]
    public IBindableEvent OnMoveUp
    {
        [Token(Token = "0x6018B07")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B07 token=0x6018B07 RVA=0x702D60"); }
    }

    [Token(Token = "0x17003DA5")]
    public IBindableEvent OnMoveDown
    {
        [Token(Token = "0x6018B08")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B08 token=0x6018B08 RVA=0x7229D0"); }
    }

    [Token(Token = "0x6018B09")]
    [Address(RVA = "0x19859C0", Offset = "0x19843C0", VA = "0x1819859C0")]
    public void Show(MagPreset preset, int ammoIndex, MagBuildsStorage storage, IEnumerable<Item> availableAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B09 token=0x6018B09 RVA=0x19859C0");
    }

    [Token(Token = "0x6018B0A")]
    [Address(RVA = "0x1986070", Offset = "0x1984A70", VA = "0x181986070")]
    private void SetPresetItem(MagPreset.MagPresetItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B0A token=0x6018B0A RVA=0x1986070");
    }

    [Token(Token = "0x6018B0B")]
    [Address(RVA = "0x1986470", Offset = "0x1984E70", VA = "0x181986470")]
    private void CountChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B0B token=0x6018B0B RVA=0x1986470");
    }

    [Token(Token = "0x6018B0C")]
    [Address(RVA = "0x17DB980", Offset = "0x17DA380", VA = "0x1817DB980")]
    private void MoveUpHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B0C token=0x6018B0C RVA=0x17DB980");
    }

    [Token(Token = "0x6018B0D")]
    [Address(RVA = "0x19864E0", Offset = "0x1984EE0", VA = "0x1819864E0")]
    private void MoveDownHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B0D token=0x6018B0D RVA=0x19864E0");
    }

    [Token(Token = "0x6018B0E")]
    [Address(RVA = "0x1986520", Offset = "0x1984F20", VA = "0x181986520")]
    private void SetHoverState(bool hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B0E token=0x6018B0E RVA=0x1986520");
    }

    [Token(Token = "0x6018B0F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B0F token=0x6018B0F RVA=0x6C2000");
    }

    [Token(Token = "0x6018B10")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B10 token=0x6018B10 RVA=0x6C2000");
    }

    [Token(Token = "0x6018B11")]
    [Address(RVA = "0x1986560", Offset = "0x1984F60", VA = "0x181986560", Slot = "24")]
    private void UnityEngine_002EEventSystems_002EIPointerClickHandler_002EOnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B11 token=0x6018B11 RVA=0x1986560");
    }

    [Token(Token = "0x6018B12")]
    [Address(RVA = "0x1986660", Offset = "0x1985060", VA = "0x181986660", Slot = "22")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B12 token=0x6018B12 RVA=0x1986660");
    }

    [Token(Token = "0x6018B13")]
    [Address(RVA = "0x19866A0", Offset = "0x19850A0", VA = "0x1819866A0", Slot = "23")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B13 token=0x6018B13 RVA=0x19866A0");
    }

    [Token(Token = "0x6018B14")]
    [Address(RVA = "0x19866A0", Offset = "0x19850A0", VA = "0x1819866A0")]
    [UsedImplicitly]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B14 token=0x6018B14 RVA=0x19866A0");
    }

    [Token(Token = "0x6018B15")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "19")]
    private bool EFT_002EUI_002EItemSelectionCell_002EIItemSelectionHandler_002ECanSelect(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B15 token=0x6018B15 RVA=0x746A10");
    }

    [Token(Token = "0x6018B16")]
    [Address(RVA = "0x19866E0", Offset = "0x19850E0", VA = "0x1819866E0", Slot = "20")]
    private void EFT_002EUI_002EItemSelectionCell_002EIItemSelectionHandler_002EItemSelectionHandler(Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B16 token=0x6018B16 RVA=0x19866E0");
    }

    [Token(Token = "0x6018B17")]
    [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290", Slot = "21")]
    private IEnumerable<Item> EFT_002EUI_002EItemSelectionCell_002EIItemSelectionHandler_002EGetAvailableItems()
    {
        // Reimplemented token=0x06018B17 nativeRVA=0x723290.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._availableAmmo;
    }

    [Token(Token = "0x6018B18")]
    [Address(RVA = "0x1986820", Offset = "0x1985220", VA = "0x181986820")]
    private void AmmoCountChangeHandler(string newCountText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B18 token=0x6018B18 RVA=0x1986820");
    }

    [Token(Token = "0x6018B19")]
    [Address(RVA = "0x1986990", Offset = "0x1985390", VA = "0x181986990")]
    private void DecrementClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B19 token=0x6018B19 RVA=0x1986990");
    }

    [Token(Token = "0x6018B1A")]
    [Address(RVA = "0x19869B0", Offset = "0x19853B0", VA = "0x1819869B0")]
    private void IncrementClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B1A token=0x6018B1A RVA=0x19869B0");
    }

    [Token(Token = "0x6018B1B")]
    [Address(RVA = "0x19869D0", Offset = "0x19853D0", VA = "0x1819869D0")]
    private void UpdateCountGroup(int newCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B1B token=0x6018B1B RVA=0x19869D0");
    }

    [Token(Token = "0x6018B1C")]
    [Address(RVA = "0x1986CF0", Offset = "0x19856F0", VA = "0x181986CF0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B1C token=0x6018B1C RVA=0x1986CF0");
    }

    [Token(Token = "0x6018B1D")]
    [Address(RVA = "0x1986DF0", Offset = "0x19857F0", VA = "0x181986DF0")]
    public AmmoPresetView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B1D token=0x6018B1D RVA=0x1986DF0");
    }

    [Token(Token = "0x6018B1E")]
    [Address(RVA = "0x19870A0", Offset = "0x1985AA0", VA = "0x1819870A0")]
    [CompilerGenerated]
    private void _003CSetPresetItem_003Eb__36_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018B1E token=0x6018B1E RVA=0x19870A0");
    }
}
