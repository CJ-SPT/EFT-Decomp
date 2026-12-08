// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004080")]
public class RenewOfferWindow : UIElement
{
    [Token(Token = "0x4014FC7")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x4014FC8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _captionLabel;

    [Token(Token = "0x4014FC9")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4014FCA")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _currentTimeLabel;

    [Token(Token = "0x4014FCB")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CanvasGroup _minusButtonGroup;

    [Token(Token = "0x4014FCC")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CanvasGroup _plusButtonGroup;

    [Token(Token = "0x4014FCD")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _minusButton;

    [Token(Token = "0x4014FCE")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _plusButton;

    [Token(Token = "0x4014FCF")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _renewButton;

    [Token(Token = "0x4014FD0")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _taxPriceLabel;

    [Token(Token = "0x4014FD1")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Offer Offer__BackingField;

    [Token(Token = "0x4014FD2")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private TimeSpan CurrentTime__BackingField;

    [Token(Token = "0x4014FD3")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private int HoursCount__BackingField;

    [Token(Token = "0x4014FD4")]
    [FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private bool Prioritized__BackingField;

    [Token(Token = "0x4014FD5")]
    [FieldOffset(Offset = "0xD8")]
    private Action _onRenew;

    [Token(Token = "0x4014FD6")]
    [FieldOffset(Offset = "0xE0")]
    private RagFair _ragfair;

    [Token(Token = "0x4014FD7")]
    [FieldOffset(Offset = "0xE8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014FD8")]
    [FieldOffset(Offset = "0xF0")]
    private TimeSpan _startingTime;

    [Token(Token = "0x4014FD9")]
    [FieldOffset(Offset = "0xF8")]
    private TimeSpan _maxTime;

    [Token(Token = "0x17003D71")]
    public Offer Offer
    {
        [Token(Token = "0x60189B5")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060189B5 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Offer__BackingField;
        }
        [Token(Token = "0x60189B6")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B6 token=0x60189B6 RVA=0x722CB0"); }
    }

    [Token(Token = "0x17003D72")]
    public TimeSpan CurrentTime
    {
        [Token(Token = "0x60189B7")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B7 token=0x60189B7 RVA=0x722D10"); }
        [Token(Token = "0x60189B8")]
        [Address(RVA = "0x1969BD0", Offset = "0x19685D0", VA = "0x181969BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189B8 token=0x60189B8 RVA=0x1969BD0"); }
    }

    [Token(Token = "0x17003D73")]
    public int HoursCount
    {
        [Token(Token = "0x60189B9")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060189B9 nativeRVA=0x729A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HoursCount__BackingField;
        }
        [Token(Token = "0x60189BA")]
        [Address(RVA = "0x729A40", Offset = "0x728440", VA = "0x180729A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060189BA nativeRVA=0x729A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HoursCount__BackingField = value;
        }
    }

    [Token(Token = "0x17003D74")]
    public bool Prioritized
    {
        [Token(Token = "0x60189BB")]
        [Address(RVA = "0x1969BE0", Offset = "0x19685E0", VA = "0x181969BE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060189BB nativeRVA=0x1969BE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Prioritized__BackingField;
        }
        [Token(Token = "0x60189BC")]
        [Address(RVA = "0x1969BF0", Offset = "0x19685F0", VA = "0x181969BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060189BC nativeRVA=0x1969BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Prioritized__BackingField = value;
        }
    }

    [Token(Token = "0x17003D75")]
    private TimeSpan CurrentTimeMinusHour
    {
        [Token(Token = "0x60189BD")]
        [Address(RVA = "0x1969C00", Offset = "0x1968600", VA = "0x181969C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189BD token=0x60189BD RVA=0x1969C00"); }
    }

    [Token(Token = "0x17003D76")]
    private TimeSpan CurrentTimePlusHour
    {
        [Token(Token = "0x60189BE")]
        [Address(RVA = "0x1969D00", Offset = "0x1968700", VA = "0x181969D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189BE token=0x60189BE RVA=0x1969D00"); }
    }

    [Token(Token = "0x60189BF")]
    [Address(RVA = "0x1969E00", Offset = "0x1968800", VA = "0x181969E00")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189BF token=0x60189BF RVA=0x1969E00");
    }

    [Token(Token = "0x60189C0")]
    [Address(RVA = "0x196A020", Offset = "0x1968A20", VA = "0x18196A020")]
    public void Show(InventoryController inventoryController, RagFair ragfair, Offer offer, TimeSpan time, Action onRenew)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C0 token=0x60189C0 RVA=0x196A020");
    }

    [Token(Token = "0x60189C1")]
    [Address(RVA = "0x196A4C0", Offset = "0x1968EC0", VA = "0x18196A4C0")]
    private void OnOfferRemoved(string offerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C1 token=0x60189C1 RVA=0x196A4C0");
    }

    [Token(Token = "0x60189C2")]
    [Address(RVA = "0x196A540", Offset = "0x1968F40", VA = "0x18196A540")]
    private void Renew()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C2 token=0x60189C2 RVA=0x196A540");
    }

    [Token(Token = "0x60189C3")]
    [Address(RVA = "0x196A580", Offset = "0x1968F80", VA = "0x18196A580")]
    private void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C3 token=0x60189C3 RVA=0x196A580");
    }

    [Token(Token = "0x60189C4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RenewOfferWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C4 token=0x60189C4 RVA=0xBD6320");
    }

    [Token(Token = "0x60189C5")]
    [Address(RVA = "0x196A960", Offset = "0x1969360", VA = "0x18196A960")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__35_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C5 token=0x60189C5 RVA=0x196A960");
    }

    [Token(Token = "0x60189C6")]
    [Address(RVA = "0x196A990", Offset = "0x1969390", VA = "0x18196A990")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__35_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C6 token=0x60189C6 RVA=0x196A990");
    }

    [Token(Token = "0x60189C7")]
    [Address(RVA = "0x196A9C0", Offset = "0x19693C0", VA = "0x18196A9C0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__36_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189C7 token=0x60189C7 RVA=0x196A9C0");
    }
}
