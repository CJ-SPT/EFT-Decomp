// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002866")]
public class ApproximationPageView : IApproximationVaultingPageView, IVaultingDebugPageView
{
    [Token(Token = "0x400E17E")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _pageViewer;

    [Token(Token = "0x400E17F")]
    [FieldOffset(Offset = "0x18")]
    private string _approximationTolerance;

    [Token(Token = "0x400E180")]
    [FieldOffset(Offset = "0x20")]
    private bool _isBackButtonClicked;

    [Token(Token = "0x400E181")]
    [FieldOffset(Offset = "0x21")]
    private bool _isSubmitButtonClick;

    [Token(Token = "0x400E182")]
    [FieldOffset(Offset = "0x22")]
    private bool _isInputBadData;

    [Token(Token = "0x400E183")]
    [FieldOffset(Offset = "0x23")]
    private bool _isSuccsessUpdateData;

    [Token(Token = "0x400E184")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnClickSubmitButtonEvent;

    [Token(Token = "0x400E185")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnClickBackButtonEvent;

    [Token(Token = "0x140002F4")]
    public event Action OnClickSubmitButtonEvent
    {
        [Token(Token = "0x600FCC1")]
        [Address(RVA = "0xE9B0D0", Offset = "0xE99AD0", VA = "0x180E9B0D0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC1 token=0x600FCC1 RVA=0xE9B0D0"); }
        [Token(Token = "0x600FCC2")]
        [Address(RVA = "0xE9B1C0", Offset = "0xE99BC0", VA = "0x180E9B1C0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC2 token=0x600FCC2 RVA=0xE9B1C0"); }
    }

    [Token(Token = "0x140002F5")]
    public event Action OnClickBackButtonEvent
    {
        [Token(Token = "0x600FCC3")]
        [Address(RVA = "0xE9B2B0", Offset = "0xE99CB0", VA = "0x180E9B2B0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC3 token=0x600FCC3 RVA=0xE9B2B0"); }
        [Token(Token = "0x600FCC4")]
        [Address(RVA = "0xE9B3A0", Offset = "0xE99DA0", VA = "0x180E9B3A0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC4 token=0x600FCC4 RVA=0xE9B3A0"); }
    }

    [Token(Token = "0x600FCC5")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ApproximationPageView(PageViewer pageViewer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC5 token=0x600FCC5 RVA=0x700780");
    }

    [Token(Token = "0x600FCC6")]
    [Address(RVA = "0xE9B490", Offset = "0xE99E90", VA = "0x180E9B490", Slot = "8")]
    public void SetParameters(ApproximationVaultingDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC6 token=0x600FCC6 RVA=0xE9B490");
    }

    [Token(Token = "0x600FCC7")]
    [Address(RVA = "0xE9B560", Offset = "0xE99F60", VA = "0x180E9B560", Slot = "9")]
    public bool TryToApplyParameters(out ApproximationVaultingDataModel newModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC7 token=0x600FCC7 RVA=0xE9B560");
    }

    [Token(Token = "0x600FCC8")]
    [Address(RVA = "0xE9B5F0", Offset = "0xE99FF0", VA = "0x180E9B5F0", Slot = "11")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC8 token=0x600FCC8 RVA=0xE9B5F0");
    }

    [Token(Token = "0x600FCC9")]
    [Address(RVA = "0xE9B660", Offset = "0xE9A060", VA = "0x180E9B660", Slot = "10")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC9 token=0x600FCC9 RVA=0xE9B660");
    }

    [Token(Token = "0x600FCCA")]
    [Address(RVA = "0xE9BE60", Offset = "0xE9A860", VA = "0x180E9BE60")]
    private void DrawSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCCA token=0x600FCCA RVA=0xE9BE60");
    }

    [Token(Token = "0x600FCCB")]
    [Address(RVA = "0xE9C1D0", Offset = "0xE9ABD0", VA = "0x180E9C1D0")]
    private void CheckActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCCB token=0x600FCCB RVA=0xE9C1D0");
    }

    [Token(Token = "0x600FCCC")]
    [Address(RVA = "0xE9C220", Offset = "0xE9AC20", VA = "0x180E9C220")]
    private GUIStyle GetHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCCC token=0x600FCCC RVA=0xE9C220");
    }

    [Token(Token = "0x600FCCD")]
    [Address(RVA = "0xE9C580", Offset = "0xE9AF80", VA = "0x180E9C580")]
    private GUIStyle GetParameterStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCCD token=0x600FCCD RVA=0xE9C580");
    }

    [Token(Token = "0x600FCCE")]
    [Address(RVA = "0xE9C7D0", Offset = "0xE9B1D0", VA = "0x180E9C7D0")]
    private GUIStyle GetToggleStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCCE token=0x600FCCE RVA=0xE9C7D0");
    }

    [Token(Token = "0x600FCCF")]
    [Address(RVA = "0xE9C8B0", Offset = "0xE9B2B0", VA = "0x180E9C8B0")]
    private GUIStyle GetInputFieldStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCCF token=0x600FCCF RVA=0xE9C8B0");
    }

    [Token(Token = "0x600FCD0")]
    [Address(RVA = "0xE9C9D0", Offset = "0xE9B3D0", VA = "0x180E9C9D0")]
    private GUIStyle GetBadDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCD0 token=0x600FCD0 RVA=0xE9C9D0");
    }

    [Token(Token = "0x600FCD1")]
    [Address(RVA = "0xE9CC50", Offset = "0xE9B650", VA = "0x180E9CC50")]
    private GUIStyle GetSuccsessDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCD1 token=0x600FCD1 RVA=0xE9CC50");
    }
}
