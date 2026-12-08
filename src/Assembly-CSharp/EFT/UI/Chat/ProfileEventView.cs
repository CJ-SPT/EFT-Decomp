// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Communications;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F55")]
public class ProfileEventView : UIElement
{
    [Token(Token = "0x4014867")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4014868")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DefaultUIButton _applyButton;

    [Token(Token = "0x4014869")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [NonSerialized]
    [Token(Token = "0x401486A")]
    [FieldOffset(Offset = "0x88")]
    public BindableEvent<ProfileChangeEvent> OnRedeem;

    [Token(Token = "0x401486B")]
    [FieldOffset(Offset = "0x90")]
    private ProfileChangeEvent _profileEvent;

    [Token(Token = "0x6018270")]
    [Address(RVA = "0x18BD620", Offset = "0x18BC020", VA = "0x1818BD620")]
    public void Show(ProfileChangeEvent profileEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018270 token=0x6018270 RVA=0x18BD620");
    }

    [Token(Token = "0x6018271")]
    [Address(RVA = "0x18BD9A0", Offset = "0x18BC3A0", VA = "0x1818BD9A0")]
    private void UpdateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018271 token=0x6018271 RVA=0x18BD9A0");
    }

    [Token(Token = "0x6018272")]
    [Address(RVA = "0x18BDA70", Offset = "0x18BC470", VA = "0x1818BDA70")]
    private void ApplyEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018272 token=0x6018272 RVA=0x18BDA70");
    }

    [Token(Token = "0x6018273")]
    [Address(RVA = "0x18BDAD0", Offset = "0x18BC4D0", VA = "0x1818BDAD0")]
    public ProfileEventView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018273 token=0x6018273 RVA=0x18BDAD0");
    }

    [Token(Token = "0x6018274")]
    [Address(RVA = "0x18BDB80", Offset = "0x18BC580", VA = "0x1818BDB80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018274 token=0x6018274 RVA=0x18BDB80");
    }
}
