// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004043")]
public class FiltersPanel : UIElement
{
    [Token(Token = "0x2004044")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4014DC8")]
        [FieldOffset(Offset = "0x10")]
        public FiltersPanel _003C_003E4__this;

        [Token(Token = "0x4014DC9")]
        [FieldOffset(Offset = "0x18")]
        public RagfairFilterButton button;

        [Token(Token = "0x4014DCA")]
        [FieldOffset(Offset = "0x20")]
        public ESortType sortType;

        [Token(Token = "0x6018805")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018805 token=0x6018805 RVA=0x6C2000");
        }

        [Token(Token = "0x6018806")]
        [Address(RVA = "0x193CA20", Offset = "0x193B420", VA = "0x18193CA20")]
        internal void _003CInitButton_003Eb__0(RagfairFilterButton _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018806 token=0x6018806 RVA=0x193CA20");
        }
    }

    [Token(Token = "0x4014DBD")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Toggle _checkBox;

    [Token(Token = "0x4014DBE")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RagfairFilterButton _barterButton;

    [Token(Token = "0x4014DBF")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RagfairFilterButton _ratingButton;

    [Token(Token = "0x4014DC0")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RagfairFilterButton _offerItemButton;

    [Token(Token = "0x4014DC1")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RagfairFilterButton _priceButton;

    [Token(Token = "0x4014DC2")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RagfairFilterButton _expirationButton;

    [Token(Token = "0x4014DC3")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private bool Ascending__BackingField;

    [Token(Token = "0x4014DC4")]
    [FieldOffset(Offset = "0xA8")]
    private readonly List<RagfairFilterButton> _buttons;

    [Token(Token = "0x4014DC5")]
    [FieldOffset(Offset = "0xB0")]
    private RagFair _ragfair;

    [Token(Token = "0x4014DC6")]
    [FieldOffset(Offset = "0xB8")]
    private RagfairFilterButton _previousButton;

    [Token(Token = "0x4014DC7")]
    [FieldOffset(Offset = "0xC0")]
    private bool _ignoreToggle;

    [Token(Token = "0x17003D36")]
    private bool Ascending
    {
        [Token(Token = "0x60187F7")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060187F7 nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Ascending__BackingField;
        }
        [Token(Token = "0x60187F8")]
        [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060187F8 nativeRVA=0x7A1C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Ascending__BackingField = value;
        }
    }

    [Token(Token = "0x17003D37")]
    private RagfairFilterButton ActiveFilterButton
    {
        [Token(Token = "0x60187F9")]
        [Address(RVA = "0x193B100", Offset = "0x1939B00", VA = "0x18193B100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187F9 token=0x60187F9 RVA=0x193B100"); }
    }

    [Token(Token = "0x60187FA")]
    [Address(RVA = "0x193B1D0", Offset = "0x1939BD0", VA = "0x18193B1D0")]
    public void Show(RagFair ragfair, EViewListType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187FA token=0x60187FA RVA=0x193B1D0");
    }

    [Token(Token = "0x60187FB")]
    [Address(RVA = "0x193B650", Offset = "0x193A050", VA = "0x18193B650")]
    private void OfferSelectionChangeHandler(Offer _, bool __)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187FB token=0x60187FB RVA=0x193B650");
    }

    [Token(Token = "0x60187FC")]
    [Address(RVA = "0x193B890", Offset = "0x193A290", VA = "0x18193B890")]
    private void CheckboxClickHandler(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187FC token=0x60187FC RVA=0x193B890");
    }

    [Token(Token = "0x60187FD")]
    [Address(RVA = "0x193BAB0", Offset = "0x193A4B0", VA = "0x18193BAB0")]
    private void InitButton(RagfairFilterButton button, ESortType sortType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187FD token=0x60187FD RVA=0x193BAB0");
    }

    [Token(Token = "0x60187FE")]
    [Address(RVA = "0x193BE30", Offset = "0x193A830", VA = "0x18193BE30")]
    private void OnButtonClick(RagfairFilterButton button, ESortType sortType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187FE token=0x60187FE RVA=0x193BE30");
    }

    [Token(Token = "0x60187FF")]
    [Address(RVA = "0x193C230", Offset = "0x193AC30", VA = "0x18193C230")]
    private void UpdateVisualStateButtons(RagfairFilterButton currentButton)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187FF token=0x60187FF RVA=0x193C230");
    }

    [Token(Token = "0x6018800")]
    [Address(RVA = "0x193C590", Offset = "0x193AF90", VA = "0x18193C590")]
    private void OnFilterRuleChangedHandler(bool finished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018800 token=0x6018800 RVA=0x193C590");
    }

    [Token(Token = "0x6018801")]
    [Address(RVA = "0x193C6C0", Offset = "0x193B0C0", VA = "0x18193C6C0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018801 token=0x6018801 RVA=0x193C6C0");
    }

    [Token(Token = "0x6018802")]
    [Address(RVA = "0x193C810", Offset = "0x193B210", VA = "0x18193C810")]
    public FiltersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018802 token=0x6018802 RVA=0x193C810");
    }

    [Token(Token = "0x6018803")]
    [Address(RVA = "0x193C8E0", Offset = "0x193B2E0", VA = "0x18193C8E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018803 token=0x6018803 RVA=0x193C8E0");
    }

    [Token(Token = "0x6018804")]
    [Address(RVA = "0x193C980", Offset = "0x193B380", VA = "0x18193C980")]
    [CompilerGenerated]
    private void _003CShow_003Eb__16_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018804 token=0x6018804 RVA=0x193C980");
    }
}
