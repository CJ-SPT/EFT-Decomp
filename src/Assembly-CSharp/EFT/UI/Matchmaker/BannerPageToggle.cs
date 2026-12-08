// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E1B")]
public sealed class BannerPageToggle : Toggle, IDisposable
{
    [Token(Token = "0x401410D")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Action<bool> m_OnSelected;

    [Token(Token = "0x401410E")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x401410F")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Sprite _onSprite;

    [Token(Token = "0x4014110")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Sprite _offSprite;

    [Token(Token = "0x140004BB")]
    public event Action<bool> OnSelected
    {
        [Token(Token = "0x6017978")]
        [Address(RVA = "0x17F0CE0", Offset = "0x17EF6E0", VA = "0x1817F0CE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017978 token=0x6017978 RVA=0x17F0CE0"); }
        [Token(Token = "0x6017979")]
        [Address(RVA = "0x17F0E00", Offset = "0x17EF800", VA = "0x1817F0E00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017979 token=0x6017979 RVA=0x17F0E00"); }
    }

    [Token(Token = "0x601797A")]
    [Address(RVA = "0x17F0F20", Offset = "0x17EF920", VA = "0x1817F0F20")]
    public void Init(ToggleGroup toggleGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601797A token=0x601797A RVA=0x17F0F20");
    }

    [Token(Token = "0x601797B")]
    [Address(RVA = "0x17F1080", Offset = "0x17EFA80", VA = "0x1817F1080")]
    private void OnValueChangedHandler(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601797B token=0x601797B RVA=0x17F1080");
    }

    [Token(Token = "0x601797C")]
    [Address(RVA = "0x17F10D0", Offset = "0x17EFAD0", VA = "0x1817F10D0")]
    public void SetSprite(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601797C token=0x601797C RVA=0x17F10D0");
    }

    [Token(Token = "0x601797D")]
    [Address(RVA = "0x17F11D0", Offset = "0x17EFBD0", VA = "0x1817F11D0")]
    public void ResetForPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601797D token=0x601797D RVA=0x17F11D0");
    }

    [Token(Token = "0x601797E")]
    [Address(RVA = "0x17F14D0", Offset = "0x17EFED0", VA = "0x1817F14D0", Slot = "51")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601797E token=0x601797E RVA=0x17F14D0");
    }

    [Token(Token = "0x601797F")]
    [Address(RVA = "0x1485530", Offset = "0x1483F30", VA = "0x181485530")]
    public BannerPageToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601797F token=0x601797F RVA=0x1485530");
    }
}
