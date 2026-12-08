// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models.DataModels;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View.Pages;

[Token(Token = "0x200286F")]
public class MainInfoPageView : IVaultingDebugPageView
{
    [Token(Token = "0x400E1B8")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _mainView;

    [Token(Token = "0x400E1B9")]
    [FieldOffset(Offset = "0x18")]
    private float? _averageHeight;

    [Token(Token = "0x400E1BA")]
    [FieldOffset(Offset = "0x20")]
    private float? _averageLength;

    [Token(Token = "0x400E1BB")]
    [FieldOffset(Offset = "0x28")]
    private float? _averageDistance;

    [Token(Token = "0x400E1BC")]
    [FieldOffset(Offset = "0x30")]
    private Vector3? _currentMotion;

    [Token(Token = "0x400E1BD")]
    [FieldOffset(Offset = "0x40")]
    private float? _verticalOffset;

    [Token(Token = "0x400E1BE")]
    [FieldOffset(Offset = "0x48")]
    private bool _isBackButtonClicked;

    [Token(Token = "0x400E1BF")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnClickBackButton;

    [Token(Token = "0x400E1C0")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnNeedUpdateData;

    [Token(Token = "0x14000308")]
    public event Action OnClickBackButton
    {
        [Token(Token = "0x600FD2E")]
        [Address(RVA = "0xEA7B90", Offset = "0xEA6590", VA = "0x180EA7B90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD2E token=0x600FD2E RVA=0xEA7B90"); }
        [Token(Token = "0x600FD2F")]
        [Address(RVA = "0xEA7C80", Offset = "0xEA6680", VA = "0x180EA7C80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD2F token=0x600FD2F RVA=0xEA7C80"); }
    }

    [Token(Token = "0x14000309")]
    public event Action OnNeedUpdateData
    {
        [Token(Token = "0x600FD30")]
        [Address(RVA = "0xEA7D70", Offset = "0xEA6770", VA = "0x180EA7D70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD30 token=0x600FD30 RVA=0xEA7D70"); }
        [Token(Token = "0x600FD31")]
        [Address(RVA = "0xEA7E60", Offset = "0xEA6860", VA = "0x180EA7E60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD31 token=0x600FD31 RVA=0xEA7E60"); }
    }

    [Token(Token = "0x600FD32")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public MainInfoPageView(PageViewer pageViewer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD32 token=0x600FD32 RVA=0x700780");
    }

    [Token(Token = "0x600FD33")]
    [Address(RVA = "0xE9B5F0", Offset = "0xE99FF0", VA = "0x180E9B5F0", Slot = "5")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD33 token=0x600FD33 RVA=0xE9B5F0");
    }

    [Token(Token = "0x600FD34")]
    [Address(RVA = "0xEA7F50", Offset = "0xEA6950", VA = "0x180EA7F50", Slot = "4")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD34 token=0x600FD34 RVA=0xEA7F50");
    }

    [Token(Token = "0x600FD35")]
    [Address(RVA = "0xEA83D0", Offset = "0xEA6DD0", VA = "0x180EA83D0")]
    private void CheckEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD35 token=0x600FD35 RVA=0xEA83D0");
    }

    [Token(Token = "0x600FD36")]
    [Address(RVA = "0xEA83F0", Offset = "0xEA6DF0", VA = "0x180EA83F0")]
    private GUIStyle GetSurfaceHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD36 token=0x600FD36 RVA=0xEA83F0");
    }

    [Token(Token = "0x600FD37")]
    [Address(RVA = "0xEA8750", Offset = "0xEA7150", VA = "0x180EA8750")]
    private GUIStyle GetMotionHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD37 token=0x600FD37 RVA=0xEA8750");
    }

    [Token(Token = "0x600FD38")]
    [Address(RVA = "0xEA8AB0", Offset = "0xEA74B0", VA = "0x180EA8AB0")]
    private GUIStyle GetParametersStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD38 token=0x600FD38 RVA=0xEA8AB0");
    }

    [Token(Token = "0x600FD39")]
    [Address(RVA = "0xEA8D00", Offset = "0xEA7700", VA = "0x180EA8D00")]
    private void DrawObstacleParametersTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD39 token=0x600FD39 RVA=0xEA8D00");
    }

    [Token(Token = "0x600FD3A")]
    [Address(RVA = "0xEA9430", Offset = "0xEA7E30", VA = "0x180EA9430")]
    private void DrawMotionParametersTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD3A token=0x600FD3A RVA=0xEA9430");
    }

    [Token(Token = "0x600FD3B")]
    [Address(RVA = "0xEAA010", Offset = "0xEA8A10", VA = "0x180EAA010")]
    public void UpdateSurfaceParameters(SurfaceParameters model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD3B token=0x600FD3B RVA=0xEAA010");
    }

    [Token(Token = "0x600FD3C")]
    [Address(RVA = "0xEAA030", Offset = "0xEA8A30", VA = "0x180EAA030")]
    public void UpdateMotionParameters(MotionParameters model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD3C token=0x600FD3C RVA=0xEAA030");
    }
}
