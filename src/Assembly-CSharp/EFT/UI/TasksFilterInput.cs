// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B4B")]
public sealed class TasksFilterInput : UIElement
{
    [Token(Token = "0x40131EA")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<string> m_OnValueChanged;

    [Token(Token = "0x40131EB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ValidationInputField _inputField;

    [Token(Token = "0x40131EC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _textCanvasGroup;

    [Token(Token = "0x40131ED")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _pinButton;

    [Token(Token = "0x40131EE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _pinIcon;

    [Token(Token = "0x40131EF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _clearButton;

    [Token(Token = "0x40131F0")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _searchIcon;

    [Token(Token = "0x40131F1")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Sprite _pinOn;

    [Token(Token = "0x40131F2")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Sprite _pinOff;

    [Token(Token = "0x40131F3")]
    [FieldOffset(Offset = "0x0")]
    private static bool _isPinned;

    [Token(Token = "0x40131F4")]
    [FieldOffset(Offset = "0x8")]
    private static string _pinValue;

    [Token(Token = "0x40131F5")]
    [FieldOffset(Offset = "0x10")]
    private static string _profileForPin;

    [Token(Token = "0x170039B7")]
    public string CurrentValue
    {
        [Token(Token = "0x60168CE")]
        [Address(RVA = "0x1681AA0", Offset = "0x16804A0", VA = "0x181681AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168CE token=0x60168CE RVA=0x1681AA0"); }
    }

    [Token(Token = "0x170039B8")]
    public bool Interactable
    {
        [Token(Token = "0x60168CF")]
        [Address(RVA = "0x1681AC0", Offset = "0x16804C0", VA = "0x181681AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168CF token=0x60168CF RVA=0x1681AC0"); }
    }

    [Token(Token = "0x14000485")]
    public event Action<string> OnValueChanged
    {
        [Token(Token = "0x60168CC")]
        [Address(RVA = "0x1681880", Offset = "0x1680280", VA = "0x181681880")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168CC token=0x60168CC RVA=0x1681880"); }
        [Token(Token = "0x60168CD")]
        [Address(RVA = "0x1681990", Offset = "0x1680390", VA = "0x181681990")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168CD token=0x60168CD RVA=0x1681990"); }
    }

    [Token(Token = "0x60168D0")]
    [Address(RVA = "0x1681AE0", Offset = "0x16804E0", VA = "0x181681AE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D0 token=0x60168D0 RVA=0x1681AE0");
    }

    [Token(Token = "0x60168D1")]
    [Address(RVA = "0x1681D60", Offset = "0x1680760", VA = "0x181681D60")]
    public void SetInteractable(bool interactable, bool select)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D1 token=0x60168D1 RVA=0x1681D60");
    }

    [Token(Token = "0x60168D2")]
    [Address(RVA = "0x1681E30", Offset = "0x1680830", VA = "0x181681E30")]
    public void ValidateOnShow(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D2 token=0x60168D2 RVA=0x1681E30");
    }

    [Token(Token = "0x60168D3")]
    [Address(RVA = "0x1682050", Offset = "0x1680A50", VA = "0x181682050")]
    private void InputHandler(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D3 token=0x60168D3 RVA=0x1682050");
    }

    [Token(Token = "0x60168D4")]
    [Address(RVA = "0x16821C0", Offset = "0x1680BC0", VA = "0x1816821C0")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D4 token=0x60168D4 RVA=0x16821C0");
    }

    [Token(Token = "0x60168D5")]
    [Address(RVA = "0x1682210", Offset = "0x1680C10", VA = "0x181682210")]
    private void TogglePin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D5 token=0x60168D5 RVA=0x1682210");
    }

    [Token(Token = "0x60168D6")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TasksFilterInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168D6 token=0x60168D6 RVA=0xBD6320");
    }
}
