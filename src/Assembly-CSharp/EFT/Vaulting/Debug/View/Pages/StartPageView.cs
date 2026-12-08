// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View.Pages;

[Token(Token = "0x2002871")]
public class StartPageView : IVaultingDebugPageView
{
    [Token(Token = "0x400E1D1")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _mainView;

    [Token(Token = "0x400E1D2")]
    [FieldOffset(Offset = "0x18")]
    private bool _buttonShowGridOptions;

    [Token(Token = "0x400E1D3")]
    [FieldOffset(Offset = "0x19")]
    private bool _buttonShowVaultingOptions;

    [Token(Token = "0x400E1D4")]
    [FieldOffset(Offset = "0x1A")]
    private bool _buttonShowMainInfo;

    [Token(Token = "0x400E1D5")]
    [FieldOffset(Offset = "0x1B")]
    private bool _buttonDiscreteSurfaceOptions;

    [Token(Token = "0x400E1D6")]
    [FieldOffset(Offset = "0x1C")]
    private bool _buttonAutomaticVaultingOptions;

    [Token(Token = "0x400E1D7")]
    [FieldOffset(Offset = "0x1D")]
    private bool _buttonApproximationVaultingOptions;

    [Token(Token = "0x400E1D8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnClickShowGridOptionsButton;

    [Token(Token = "0x400E1D9")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnClickShowVaultingOptionsButton;

    [Token(Token = "0x400E1DA")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnClickShowMainInfoButton;

    [Token(Token = "0x400E1DB")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnClickDiscreteSurfaceOptionsButton;

    [Token(Token = "0x400E1DC")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnClickAutomaticVaultingOptionsButton;

    [Token(Token = "0x400E1DD")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnClickApproximationVaultingOptionsButton;

    [Token(Token = "0x1400030C")]
    public event Action OnClickShowGridOptionsButton
    {
        [Token(Token = "0x600FD4D")]
        [Address(RVA = "0xEAD750", Offset = "0xEAC150", VA = "0x180EAD750")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD4D token=0x600FD4D RVA=0xEAD750"); }
        [Token(Token = "0x600FD4E")]
        [Address(RVA = "0xEAD840", Offset = "0xEAC240", VA = "0x180EAD840")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD4E token=0x600FD4E RVA=0xEAD840"); }
    }

    [Token(Token = "0x1400030D")]
    public event Action OnClickShowVaultingOptionsButton
    {
        [Token(Token = "0x600FD4F")]
        [Address(RVA = "0xEAD930", Offset = "0xEAC330", VA = "0x180EAD930")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD4F token=0x600FD4F RVA=0xEAD930"); }
        [Token(Token = "0x600FD50")]
        [Address(RVA = "0xEADA20", Offset = "0xEAC420", VA = "0x180EADA20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD50 token=0x600FD50 RVA=0xEADA20"); }
    }

    [Token(Token = "0x1400030E")]
    public event Action OnClickShowMainInfoButton
    {
        [Token(Token = "0x600FD51")]
        [Address(RVA = "0xEADB10", Offset = "0xEAC510", VA = "0x180EADB10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD51 token=0x600FD51 RVA=0xEADB10"); }
        [Token(Token = "0x600FD52")]
        [Address(RVA = "0xEADC00", Offset = "0xEAC600", VA = "0x180EADC00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD52 token=0x600FD52 RVA=0xEADC00"); }
    }

    [Token(Token = "0x1400030F")]
    public event Action OnClickDiscreteSurfaceOptionsButton
    {
        [Token(Token = "0x600FD53")]
        [Address(RVA = "0xEADCF0", Offset = "0xEAC6F0", VA = "0x180EADCF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD53 token=0x600FD53 RVA=0xEADCF0"); }
        [Token(Token = "0x600FD54")]
        [Address(RVA = "0xEADDE0", Offset = "0xEAC7E0", VA = "0x180EADDE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD54 token=0x600FD54 RVA=0xEADDE0"); }
    }

    [Token(Token = "0x14000310")]
    public event Action OnClickAutomaticVaultingOptionsButton
    {
        [Token(Token = "0x600FD55")]
        [Address(RVA = "0xEADED0", Offset = "0xEAC8D0", VA = "0x180EADED0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD55 token=0x600FD55 RVA=0xEADED0"); }
        [Token(Token = "0x600FD56")]
        [Address(RVA = "0xEADFC0", Offset = "0xEAC9C0", VA = "0x180EADFC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD56 token=0x600FD56 RVA=0xEADFC0"); }
    }

    [Token(Token = "0x14000311")]
    public event Action OnClickApproximationVaultingOptionsButton
    {
        [Token(Token = "0x600FD57")]
        [Address(RVA = "0xEAE0B0", Offset = "0xEACAB0", VA = "0x180EAE0B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD57 token=0x600FD57 RVA=0xEAE0B0"); }
        [Token(Token = "0x600FD58")]
        [Address(RVA = "0xEAE1A0", Offset = "0xEACBA0", VA = "0x180EAE1A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD58 token=0x600FD58 RVA=0xEAE1A0"); }
    }

    [Token(Token = "0x600FD59")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public StartPageView(PageViewer mainView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD59 token=0x600FD59 RVA=0x700780");
    }

    [Token(Token = "0x600FD5A")]
    [Address(RVA = "0xEAE290", Offset = "0xEACC90", VA = "0x180EAE290", Slot = "4")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD5A token=0x600FD5A RVA=0xEAE290");
    }

    [Token(Token = "0x600FD5B")]
    [Address(RVA = "0xEAE790", Offset = "0xEAD190", VA = "0x180EAE790")]
    private GUIStyle GetButtonStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD5B token=0x600FD5B RVA=0xEAE790");
    }

    [Token(Token = "0x600FD5C")]
    [Address(RVA = "0xEAEA20", Offset = "0xEAD420", VA = "0x180EAEA20")]
    private void CheckEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD5C token=0x600FD5C RVA=0xEAEA20");
    }

    [Token(Token = "0x600FD5D")]
    [Address(RVA = "0xE9B5F0", Offset = "0xE99FF0", VA = "0x180E9B5F0", Slot = "5")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD5D token=0x600FD5D RVA=0xE9B5F0");
    }
}
