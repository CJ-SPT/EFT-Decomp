// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037F6")]
public class SearchButton : Button
{
    [Token(Token = "0x4011FFD")]
    private const string SEARCHING_TEXT = "SEARCHING...";

    [Token(Token = "0x4011FFE")]
    private const string SEARCH_TEXT = "SEARCH";

    [Token(Token = "0x4011FFF")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TMP_Text _buttonCaption;

    [Token(Token = "0x4012000")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4012001")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private GameObject _searchIcon;

    [Token(Token = "0x4012002")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Button _stopSearchButton;

    [Token(Token = "0x4012003")]
    [FieldOffset(Offset = "0x128")]
    private bool _isSearching;

    [Token(Token = "0x4012004")]
    [FieldOffset(Offset = "0x130")]
    private readonly BindableEvent<bool> _onSearchStatusChanged;

    [Token(Token = "0x170037E2")]
    public BindableEvent<bool> OnSearchStatusChanged
    {
        [Token(Token = "0x601571D")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        get
        {
            // Reimplemented token=0x0601571D nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._onSearchStatusChanged;
        }
    }

    [Token(Token = "0x601571E")]
    [Address(RVA = "0x14DAAA0", Offset = "0x14D94A0", VA = "0x1814DAAA0", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601571E token=0x601571E RVA=0x14DAAA0");
    }

    [Token(Token = "0x601571F")]
    [Address(RVA = "0x14DAC50", Offset = "0x14D9650", VA = "0x1814DAC50")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601571F token=0x601571F RVA=0x14DAC50");
    }

    [Token(Token = "0x6015720")]
    [Address(RVA = "0x14DAD30", Offset = "0x14D9730", VA = "0x1814DAD30")]
    public void SetEnabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015720 token=0x6015720 RVA=0x14DAD30");
    }

    [Token(Token = "0x6015721")]
    [Address(RVA = "0x14DAF30", Offset = "0x14D9930", VA = "0x1814DAF30")]
    public void SetSearchStatus(bool active, bool changeButtonEnabling = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015721 token=0x6015721 RVA=0x14DAF30");
    }

    [Token(Token = "0x6015722")]
    [Address(RVA = "0x14DB230", Offset = "0x14D9C30", VA = "0x1814DB230")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015722 token=0x6015722 RVA=0x14DB230");
    }

    [Token(Token = "0x6015723")]
    [Address(RVA = "0x14DB410", Offset = "0x14D9E10", VA = "0x1814DB410")]
    public SearchButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015723 token=0x6015723 RVA=0x14DB410");
    }

    [Token(Token = "0x6015724")]
    [Address(RVA = "0x14DB4C0", Offset = "0x14D9EC0", VA = "0x1814DB4C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015724 token=0x6015724 RVA=0x14DB4C0");
    }

    [Token(Token = "0x6015725")]
    [Address(RVA = "0x14DB530", Offset = "0x14D9F30", VA = "0x1814DB530")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015725 token=0x6015725 RVA=0x14DB530");
    }
}
