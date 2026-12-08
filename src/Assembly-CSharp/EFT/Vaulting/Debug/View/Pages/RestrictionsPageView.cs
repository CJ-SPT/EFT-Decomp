// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View.Pages;

[Token(Token = "0x2002870")]
public class RestrictionsPageView : IVaultingDebugPageView
{
    [Token(Token = "0x400E1C1")]
    [FieldOffset(Offset = "0x10")]
    private string _minDistantToVault;

    [Token(Token = "0x400E1C2")]
    [FieldOffset(Offset = "0x18")]
    private string _minVaultHeight;

    [Token(Token = "0x400E1C3")]
    [FieldOffset(Offset = "0x20")]
    private string _maxVaultHeight;

    [Token(Token = "0x400E1C4")]
    [FieldOffset(Offset = "0x28")]
    private string _minVaultLength;

    [Token(Token = "0x400E1C5")]
    [FieldOffset(Offset = "0x30")]
    private string _maxVaultLength;

    [Token(Token = "0x400E1C6")]
    [FieldOffset(Offset = "0x38")]
    private string _minClimbHeight;

    [Token(Token = "0x400E1C7")]
    [FieldOffset(Offset = "0x40")]
    private string _maxClimbHeight;

    [Token(Token = "0x400E1C8")]
    [FieldOffset(Offset = "0x48")]
    private string _minClimbLength;

    [Token(Token = "0x400E1C9")]
    [FieldOffset(Offset = "0x50")]
    private string _maxClimbLength;

    [Token(Token = "0x400E1CA")]
    [FieldOffset(Offset = "0x58")]
    private bool _isSubmitButtonClick;

    [Token(Token = "0x400E1CB")]
    [FieldOffset(Offset = "0x59")]
    private bool _isBackButtonClick;

    [Token(Token = "0x400E1CC")]
    [FieldOffset(Offset = "0x5A")]
    private bool _isInputBadData;

    [Token(Token = "0x400E1CD")]
    [FieldOffset(Offset = "0x5B")]
    private bool _isSuccsessUpdateData;

    [Token(Token = "0x400E1CE")]
    [FieldOffset(Offset = "0x60")]
    private readonly PageViewer _mainView;

    [Token(Token = "0x400E1CF")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_OnClickSubmitButton;

    [Token(Token = "0x400E1D0")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnClickBackButton;

    [Token(Token = "0x1400030A")]
    public event Action OnClickSubmitButton
    {
        [Token(Token = "0x600FD3D")]
        [Address(RVA = "0xEAA040", Offset = "0xEA8A40", VA = "0x180EAA040")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD3D token=0x600FD3D RVA=0xEAA040"); }
        [Token(Token = "0x600FD3E")]
        [Address(RVA = "0xEAA130", Offset = "0xEA8B30", VA = "0x180EAA130")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD3E token=0x600FD3E RVA=0xEAA130"); }
    }

    [Token(Token = "0x1400030B")]
    public event Action OnClickBackButton
    {
        [Token(Token = "0x600FD3F")]
        [Address(RVA = "0xEAA220", Offset = "0xEA8C20", VA = "0x180EAA220")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD3F token=0x600FD3F RVA=0xEAA220"); }
        [Token(Token = "0x600FD40")]
        [Address(RVA = "0xEAA310", Offset = "0xEA8D10", VA = "0x180EAA310")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD40 token=0x600FD40 RVA=0xEAA310"); }
    }

    [Token(Token = "0x600FD41")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
    public RestrictionsPageView(PageViewer view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD41 token=0x600FD41 RVA=0x7227D0");
    }

    [Token(Token = "0x600FD42")]
    [Address(RVA = "0xEAA400", Offset = "0xEA8E00", VA = "0x180EAA400", Slot = "5")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD42 token=0x600FD42 RVA=0xEAA400");
    }

    [Token(Token = "0x600FD43")]
    [Address(RVA = "0xEAA470", Offset = "0xEA8E70", VA = "0x180EAA470", Slot = "4")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD43 token=0x600FD43 RVA=0xEAA470");
    }

    [Token(Token = "0x600FD44")]
    [Address(RVA = "0xEAA990", Offset = "0xEA9390", VA = "0x180EAA990")]
    private GUIStyle GetHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD44 token=0x600FD44 RVA=0xEAA990");
    }

    [Token(Token = "0x600FD45")]
    [Address(RVA = "0xEAACF0", Offset = "0xEA96F0", VA = "0x180EAACF0")]
    private GUIStyle GetInputFieldStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD45 token=0x600FD45 RVA=0xEAACF0");
    }

    [Token(Token = "0x600FD46")]
    [Address(RVA = "0xEAAE10", Offset = "0xEA9810", VA = "0x180EAAE10")]
    private GUIStyle GetParameterStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD46 token=0x600FD46 RVA=0xEAAE10");
    }

    [Token(Token = "0x600FD47")]
    [Address(RVA = "0xEAB060", Offset = "0xEA9A60", VA = "0x180EAB060")]
    private GUIStyle GetSuccsessDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD47 token=0x600FD47 RVA=0xEAB060");
    }

    [Token(Token = "0x600FD48")]
    [Address(RVA = "0xEAB2E0", Offset = "0xEA9CE0", VA = "0x180EAB2E0")]
    private GUIStyle GetBadDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD48 token=0x600FD48 RVA=0xEAB2E0");
    }

    [Token(Token = "0x600FD49")]
    [Address(RVA = "0xEAB560", Offset = "0xEA9F60", VA = "0x180EAB560")]
    private void DrawDistanceSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD49 token=0x600FD49 RVA=0xEAB560");
    }

    [Token(Token = "0x600FD4A")]
    [Address(RVA = "0xEACF90", Offset = "0xEAB990", VA = "0x180EACF90")]
    private void CheckActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD4A token=0x600FD4A RVA=0xEACF90");
    }

    [Token(Token = "0x600FD4B")]
    [Address(RVA = "0xEACFE0", Offset = "0xEAB9E0", VA = "0x180EACFE0")]
    public void SetInitialRestrictions(VaultingRestrictionsPageModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD4B token=0x600FD4B RVA=0xEACFE0");
    }

    [Token(Token = "0x600FD4C")]
    [Address(RVA = "0xEAD5B0", Offset = "0xEABFB0", VA = "0x180EAD5B0")]
    public bool TryUpdateVaultingRestrictions(out VaultingRestrictionsPageModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD4C token=0x600FD4C RVA=0xEAD5B0");
    }
}
