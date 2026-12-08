// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x200286C")]
public class GridOptionsPageView : IVaultingDebugPageView
{
    [Token(Token = "0x400E1A6")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _mainView;

    [Token(Token = "0x400E1A7")]
    [FieldOffset(Offset = "0x18")]
    private string _gridSizeX;

    [Token(Token = "0x400E1A8")]
    [FieldOffset(Offset = "0x20")]
    private string _gridSizeY;

    [Token(Token = "0x400E1A9")]
    [FieldOffset(Offset = "0x28")]
    private string _gridSizeZ;

    [Token(Token = "0x400E1AA")]
    [FieldOffset(Offset = "0x30")]
    private string _steppingLengthX;

    [Token(Token = "0x400E1AB")]
    [FieldOffset(Offset = "0x38")]
    private string _steppingLengthY;

    [Token(Token = "0x400E1AC")]
    [FieldOffset(Offset = "0x40")]
    private string _steppingLengthZ;

    [Token(Token = "0x400E1AD")]
    [FieldOffset(Offset = "0x48")]
    private string _gridOffsetX;

    [Token(Token = "0x400E1AE")]
    [FieldOffset(Offset = "0x50")]
    private string _gridOffsetY;

    [Token(Token = "0x400E1AF")]
    [FieldOffset(Offset = "0x58")]
    private string _gridOffsetZ;

    [Token(Token = "0x400E1B0")]
    [FieldOffset(Offset = "0x60")]
    private string _offsetFactor;

    [Token(Token = "0x400E1B1")]
    [FieldOffset(Offset = "0x68")]
    private bool _isSubmitButtonClick;

    [Token(Token = "0x400E1B2")]
    [FieldOffset(Offset = "0x69")]
    private bool _isBackButtonClick;

    [Token(Token = "0x400E1B3")]
    [FieldOffset(Offset = "0x6A")]
    private bool _isInputBadData;

    [Token(Token = "0x400E1B4")]
    [FieldOffset(Offset = "0x6B")]
    private bool _isSuccsessUpdateData;

    [Token(Token = "0x400E1B5")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnClickSubmitButton;

    [Token(Token = "0x400E1B6")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnClickBackButton;

    [Token(Token = "0x14000306")]
    public event Action OnClickSubmitButton
    {
        [Token(Token = "0x600FD15")]
        [Address(RVA = "0xEA3D20", Offset = "0xEA2720", VA = "0x180EA3D20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD15 token=0x600FD15 RVA=0xEA3D20"); }
        [Token(Token = "0x600FD16")]
        [Address(RVA = "0xEA3E10", Offset = "0xEA2810", VA = "0x180EA3E10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD16 token=0x600FD16 RVA=0xEA3E10"); }
    }

    [Token(Token = "0x14000307")]
    public event Action OnClickBackButton
    {
        [Token(Token = "0x600FD17")]
        [Address(RVA = "0xEA3F00", Offset = "0xEA2900", VA = "0x180EA3F00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD17 token=0x600FD17 RVA=0xEA3F00"); }
        [Token(Token = "0x600FD18")]
        [Address(RVA = "0xEA3FF0", Offset = "0xEA29F0", VA = "0x180EA3FF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD18 token=0x600FD18 RVA=0xEA3FF0"); }
    }

    [Token(Token = "0x600FD19")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public GridOptionsPageView(PageViewer view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD19 token=0x600FD19 RVA=0x700780");
    }

    [Token(Token = "0x600FD1A")]
    [Address(RVA = "0xEA40E0", Offset = "0xEA2AE0", VA = "0x180EA40E0", Slot = "5")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD1A token=0x600FD1A RVA=0xEA40E0");
    }

    [Token(Token = "0x600FD1B")]
    [Address(RVA = "0xEA4150", Offset = "0xEA2B50", VA = "0x180EA4150", Slot = "4")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD1B token=0x600FD1B RVA=0xEA4150");
    }

    [Token(Token = "0x600FD1C")]
    [Address(RVA = "0xEA4810", Offset = "0xEA3210", VA = "0x180EA4810")]
    private GUIStyle GetHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD1C token=0x600FD1C RVA=0xEA4810");
    }

    [Token(Token = "0x600FD1D")]
    [Address(RVA = "0xEA4B70", Offset = "0xEA3570", VA = "0x180EA4B70")]
    private GUIStyle GetInputFieldStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD1D token=0x600FD1D RVA=0xEA4B70");
    }

    [Token(Token = "0x600FD1E")]
    [Address(RVA = "0xEA4C90", Offset = "0xEA3690", VA = "0x180EA4C90")]
    private GUIStyle GetParameterStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD1E token=0x600FD1E RVA=0xEA4C90");
    }

    [Token(Token = "0x600FD1F")]
    [Address(RVA = "0xEA4EE0", Offset = "0xEA38E0", VA = "0x180EA4EE0")]
    private GUIStyle GetSuccsessDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD1F token=0x600FD1F RVA=0xEA4EE0");
    }

    [Token(Token = "0x600FD20")]
    [Address(RVA = "0xEA5160", Offset = "0xEA3B60", VA = "0x180EA5160")]
    private GUIStyle GetBadDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD20 token=0x600FD20 RVA=0xEA5160");
    }

    [Token(Token = "0x600FD21")]
    [Address(RVA = "0xEA53E0", Offset = "0xEA3DE0", VA = "0x180EA53E0")]
    private void DrawGridSizeSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD21 token=0x600FD21 RVA=0xEA53E0");
    }

    [Token(Token = "0x600FD22")]
    [Address(RVA = "0xEA5C80", Offset = "0xEA4680", VA = "0x180EA5C80")]
    private void DrawGridSteppingSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD22 token=0x600FD22 RVA=0xEA5C80");
    }

    [Token(Token = "0x600FD23")]
    [Address(RVA = "0xEA6520", Offset = "0xEA4F20", VA = "0x180EA6520")]
    private void DrawGridOffsetSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD23 token=0x600FD23 RVA=0xEA6520");
    }

    [Token(Token = "0x600FD24")]
    [Address(RVA = "0xEA6DC0", Offset = "0xEA57C0", VA = "0x180EA6DC0")]
    private void DrawDynamicGridOffsetSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD24 token=0x600FD24 RVA=0xEA6DC0");
    }

    [Token(Token = "0x600FD25")]
    [Address(RVA = "0xEA71E0", Offset = "0xEA5BE0", VA = "0x180EA71E0")]
    private void CheckActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD25 token=0x600FD25 RVA=0xEA71E0");
    }

    [Token(Token = "0x600FD26")]
    [Address(RVA = "0xEA7230", Offset = "0xEA5C30", VA = "0x180EA7230")]
    public void SetInitialParameters(GridOptionsDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD26 token=0x600FD26 RVA=0xEA7230");
    }

    [Token(Token = "0x600FD27")]
    [Address(RVA = "0xEA78A0", Offset = "0xEA62A0", VA = "0x180EA78A0")]
    public bool TryUpdateGridOptions(out GridOptionsDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD27 token=0x600FD27 RVA=0xEA78A0");
    }
}
