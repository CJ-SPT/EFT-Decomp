// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.Notes;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039C6")]
[Obfuscation(Exclude = true)]
public class NoteWindow : MonoBehaviour
{
    [Token(Token = "0x4012A17")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RectTransform _mainWindow;

    [Token(Token = "0x4012A18")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x4012A19")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4012A1A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private TMP_InputField _note;

    [Token(Token = "0x4012A1B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CustomTextMeshProUGUI _lettersCounter;

    [Token(Token = "0x4012A1C")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private DefaultUIButton _button;

    [Token(Token = "0x4012A1D")]
    [FieldOffset(Offset = "0x50")]
    private Action<string> _acceptAction;

    [Token(Token = "0x4012A1E")]
    [FieldOffset(Offset = "0x58")]
    private Action _cancelAction;

    [Token(Token = "0x1700392D")]
    private RectTransform RectTransform
    {
        [Token(Token = "0x60161A1")]
        [Address(RVA = "0x15E1720", Offset = "0x15E0120", VA = "0x1815E1720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A1 token=0x60161A1 RVA=0x15E1720"); }
    }

    [Token(Token = "0x60161A2")]
    [Address(RVA = "0x15E1780", Offset = "0x15E0180", VA = "0x1815E1780")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A2 token=0x60161A2 RVA=0x15E1780");
    }

    [Token(Token = "0x60161A3")]
    [Address(RVA = "0x15E1960", Offset = "0x15E0360", VA = "0x1815E1960")]
    public void Show(Action<string> acceptAction, Action cancelAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A3 token=0x60161A3 RVA=0x15E1960");
    }

    [Token(Token = "0x60161A4")]
    [Address(RVA = "0x15E1B70", Offset = "0x15E0570", VA = "0x1815E1B70")]
    public void FillData(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A4 token=0x60161A4 RVA=0x15E1B70");
    }

    [Token(Token = "0x60161A5")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A5 token=0x60161A5 RVA=0xBD95E0");
    }

    [Token(Token = "0x60161A6")]
    [Address(RVA = "0x15E1BA0", Offset = "0x15E05A0", VA = "0x1815E1BA0")]
    public void TextChangedHandler(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A6 token=0x60161A6 RVA=0x15E1BA0");
    }

    [Token(Token = "0x60161A7")]
    [Address(RVA = "0x15E1D80", Offset = "0x15E0780", VA = "0x1815E1D80")]
    public void TitleChangedHandler(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A7 token=0x60161A7 RVA=0x15E1D80");
    }

    [Token(Token = "0x60161A8")]
    [Address(RVA = "0x15E1D80", Offset = "0x15E0780", VA = "0x1815E1D80")]
    public void UpdateAcceptButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A8 token=0x60161A8 RVA=0x15E1D80");
    }

    [Token(Token = "0x60161A9")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public NoteWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161A9 token=0x60161A9 RVA=0x6C3700");
    }

    [Token(Token = "0x60161AA")]
    [Address(RVA = "0x15E1DD0", Offset = "0x15E07D0", VA = "0x1815E1DD0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161AA token=0x60161AA RVA=0x15E1DD0");
    }

    [Token(Token = "0x60161AB")]
    [Address(RVA = "0x15E1E00", Offset = "0x15E0800", VA = "0x1815E1E00")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__10_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161AB token=0x60161AB RVA=0x15E1E00");
    }
}
