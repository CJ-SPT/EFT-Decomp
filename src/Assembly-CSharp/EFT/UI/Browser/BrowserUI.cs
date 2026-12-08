// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Browser;

[Serializable]
[Token(Token = "0x2003F66")]
public class BrowserUI
{
    [Token(Token = "0x40148C8")]
    [FieldOffset(Offset = "0x10")]
    [Header("Top bar")]
    [SerializeField]
    private GameObject _rootControlsGroup;

    [Token(Token = "0x40148C9")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x40148CA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DefaultUIButton _forwardButton;

    [Token(Token = "0x40148CB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private DefaultUIButton _reloadButton;

    [Token(Token = "0x40148CC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private DefaultUIButton _closeButton;

    [Token(Token = "0x40148CD")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ValidationInputField _addressField;

    [Token(Token = "0x40148CE")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TextMeshProUGUI _statusLabel;

    [Token(Token = "0x40148CF")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private PreloaderPanelBase _defaultPlaceholder;

    [Token(Token = "0x40148D0")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private PreloaderPanelBase _shopPlaceholder;

    [Token(Token = "0x40148D1")]
    [FieldOffset(Offset = "0x58")]
    private bool _suppressAddressSubmit;

    [Token(Token = "0x40148D2")]
    [FieldOffset(Offset = "0x59")]
    private bool _navigationEnabled;

    [Token(Token = "0x40148D3")]
    [FieldOffset(Offset = "0x5C")]
    private EBrowserType _browserType;

    [Token(Token = "0x40148D4")]
    [FieldOffset(Offset = "0x60")]
    private PreloaderPanelBase _selectedPlaceholder;

    [Token(Token = "0x17003C98")]
    public bool IsAddressSubmitSuppressed
    {
        [Token(Token = "0x60182E6")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        get
        {
            // Reimplemented token=0x060182E6 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._suppressAddressSubmit;
        }
    }

    [Token(Token = "0x60182DF")]
    [Address(RVA = "0x18C7060", Offset = "0x18C5A60", VA = "0x1818C7060")]
    public void Initialize(
        EBrowserType browserType,
        UnityAction onBack,
        UnityAction onForward,
        UnityAction onReload,
        UnityAction onClose,
        UnityAction<string> onAddressSubmit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182DF token=0x60182DF RVA=0x18C7060");
    }

    [Token(Token = "0x60182E0")]
    [Address(RVA = "0x18C7310", Offset = "0x18C5D10", VA = "0x1818C7310")]
    private void SelectPlaceholder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E0 token=0x60182E0 RVA=0x18C7310");
    }

    [Token(Token = "0x60182E1")]
    [Address(RVA = "0x18C7530", Offset = "0x18C5F30", VA = "0x1818C7530")]
    public void SetPlaceholderVisible(bool visible, bool soft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E1 token=0x60182E1 RVA=0x18C7530");
    }

    [Token(Token = "0x60182E2")]
    [Address(RVA = "0x18C7660", Offset = "0x18C6060", VA = "0x1818C7660")]
    public void SetNavigationEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E2 token=0x60182E2 RVA=0x18C7660");
    }

    [Token(Token = "0x60182E3")]
    [Address(RVA = "0x18C7690", Offset = "0x18C6090", VA = "0x1818C7690")]
    public void SetAddress(string url)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E3 token=0x60182E3 RVA=0x18C7690");
    }

    [Token(Token = "0x60182E4")]
    [Address(RVA = "0x18C77E0", Offset = "0x18C61E0", VA = "0x1818C77E0")]
    public void SetStatus(string status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E4 token=0x60182E4 RVA=0x18C77E0");
    }

    [Token(Token = "0x60182E5")]
    [Address(RVA = "0x18C7900", Offset = "0x18C6300", VA = "0x1818C7900")]
    public void UpdateNavigationButtons(bool canGoBack, bool canGoForward, bool canReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E5 token=0x60182E5 RVA=0x18C7900");
    }

    [Token(Token = "0x60182E7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BrowserUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182E7 token=0x60182E7 RVA=0x6C2000");
    }
}
