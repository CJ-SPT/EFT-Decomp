// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x200286A")]
public class DiscreteSurfacePageView : IDiscreteSurfacePageView, IVaultingDebugPageView
{
    [Token(Token = "0x400E19B")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _mainView;

    [Token(Token = "0x400E19C")]
    [FieldOffset(Offset = "0x18")]
    private string _maxHeightOffset;

    [Token(Token = "0x400E19D")]
    [FieldOffset(Offset = "0x20")]
    private string _slopeThreshold;

    [Token(Token = "0x400E19E")]
    [FieldOffset(Offset = "0x28")]
    private string _rectangleThreshold;

    [Token(Token = "0x400E19F")]
    [FieldOffset(Offset = "0x30")]
    private bool _isSubmitButtonClick;

    [Token(Token = "0x400E1A0")]
    [FieldOffset(Offset = "0x31")]
    private bool _isBackButtonClick;

    [Token(Token = "0x400E1A1")]
    [FieldOffset(Offset = "0x32")]
    private bool _isInputBadData;

    [Token(Token = "0x400E1A2")]
    [FieldOffset(Offset = "0x33")]
    private bool _isSuccsessUpdateData;

    [Token(Token = "0x400E1A3")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnNeedUpdateData;

    [Token(Token = "0x400E1A4")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnClickSubmitButton;

    [Token(Token = "0x400E1A5")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnClickBackButton;

    [Token(Token = "0x14000300")]
    public event Action OnNeedUpdateData
    {
        [Token(Token = "0x600FCFA")]
        [Address(RVA = "0xEA0F10", Offset = "0xE9F910", VA = "0x180EA0F10", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCFA token=0x600FCFA RVA=0xEA0F10"); }
        [Token(Token = "0x600FCFB")]
        [Address(RVA = "0xEA1000", Offset = "0xE9FA00", VA = "0x180EA1000", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCFB token=0x600FCFB RVA=0xEA1000"); }
    }

    [Token(Token = "0x14000301")]
    public event Action OnClickSubmitButton
    {
        [Token(Token = "0x600FCFC")]
        [Address(RVA = "0xEA10F0", Offset = "0xE9FAF0", VA = "0x180EA10F0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCFC token=0x600FCFC RVA=0xEA10F0"); }
        [Token(Token = "0x600FCFD")]
        [Address(RVA = "0xEA11E0", Offset = "0xE9FBE0", VA = "0x180EA11E0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCFD token=0x600FCFD RVA=0xEA11E0"); }
    }

    [Token(Token = "0x14000302")]
    public event Action OnClickBackButton
    {
        [Token(Token = "0x600FCFE")]
        [Address(RVA = "0xEA12D0", Offset = "0xE9FCD0", VA = "0x180EA12D0", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCFE token=0x600FCFE RVA=0xEA12D0"); }
        [Token(Token = "0x600FCFF")]
        [Address(RVA = "0xEA13C0", Offset = "0xE9FDC0", VA = "0x180EA13C0", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCFF token=0x600FCFF RVA=0xEA13C0"); }
    }

    [Token(Token = "0x600FD00")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public DiscreteSurfacePageView(PageViewer mainView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD00 token=0x600FD00 RVA=0x700780");
    }

    [Token(Token = "0x600FD01")]
    [Address(RVA = "0xEA14B0", Offset = "0xE9FEB0", VA = "0x180EA14B0", Slot = "13")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD01 token=0x600FD01 RVA=0xEA14B0");
    }

    [Token(Token = "0x600FD02")]
    [Address(RVA = "0xEA1520", Offset = "0xE9FF20", VA = "0x180EA1520", Slot = "12")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD02 token=0x600FD02 RVA=0xEA1520");
    }

    [Token(Token = "0x600FD03")]
    [Address(RVA = "0xEA1C20", Offset = "0xEA0620", VA = "0x180EA1C20")]
    private GUIStyle GetHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD03 token=0x600FD03 RVA=0xEA1C20");
    }

    [Token(Token = "0x600FD04")]
    [Address(RVA = "0xEA1F80", Offset = "0xEA0980", VA = "0x180EA1F80")]
    private GUIStyle GetInputFieldStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD04 token=0x600FD04 RVA=0xEA1F80");
    }

    [Token(Token = "0x600FD05")]
    [Address(RVA = "0xEA20A0", Offset = "0xEA0AA0", VA = "0x180EA20A0")]
    private GUIStyle GetParameterStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD05 token=0x600FD05 RVA=0xEA20A0");
    }

    [Token(Token = "0x600FD06")]
    [Address(RVA = "0xEA22F0", Offset = "0xEA0CF0", VA = "0x180EA22F0")]
    private GUIStyle GetSuccsessDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD06 token=0x600FD06 RVA=0xEA22F0");
    }

    [Token(Token = "0x600FD07")]
    [Address(RVA = "0xEA2570", Offset = "0xEA0F70", VA = "0x180EA2570")]
    private GUIStyle GetBadDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD07 token=0x600FD07 RVA=0xEA2570");
    }

    [Token(Token = "0x600FD08")]
    [Address(RVA = "0xEA27F0", Offset = "0xEA11F0", VA = "0x180EA27F0")]
    private void DrawSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD08 token=0x600FD08 RVA=0xEA27F0");
    }

    [Token(Token = "0x600FD09")]
    [Address(RVA = "0xEA3090", Offset = "0xEA1A90", VA = "0x180EA3090")]
    private void DrawDiscreteSurfaceInfo(float distance, float height, float length, string type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD09 token=0x600FD09 RVA=0xEA3090");
    }

    [Token(Token = "0x600FD0A")]
    [Address(RVA = "0xEA39F0", Offset = "0xEA23F0", VA = "0x180EA39F0")]
    private void CheckActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD0A token=0x600FD0A RVA=0xEA39F0");
    }

    [Token(Token = "0x600FD0B")]
    [Address(RVA = "0xEA3A40", Offset = "0xEA2440", VA = "0x180EA3A40", Slot = "10")]
    public void SetParameters(DiscreteSurfaceDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD0B token=0x600FD0B RVA=0xEA3A40");
    }

    [Token(Token = "0x600FD0C")]
    [Address(RVA = "0xEA3C50", Offset = "0xEA2650", VA = "0x180EA3C50", Slot = "11")]
    public bool TryUpdateGridOptions(out DiscreteSurfaceDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FD0C token=0x600FD0C RVA=0xEA3C50");
    }
}
