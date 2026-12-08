// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Globalization;
using EFT.Customization;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT;

[Token(Token = "0x20021E1")]
public class RequiredItem : UIElement
{
    [Token(Token = "0x400C331")]
    private const string GROUP_SEPARATOR = " ";

    [Token(Token = "0x400C332")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _text;

    [Token(Token = "0x400C333")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x400C334")]
    [FieldOffset(Offset = "0x80")]
    private NumberFormatInfo _formatInfo;

    [Token(Token = "0x400C335")]
    [FieldOffset(Offset = "0x88")]
    private ItemRequirements _requirement;

    [Token(Token = "0x400C336")]
    [FieldOffset(Offset = "0x90")]
    private Func<bool> _available;

    [Token(Token = "0x400C337")]
    [FieldOffset(Offset = "0x98")]
    private Sprite _sprite;

    [Token(Token = "0x400C338")]
    [FieldOffset(Offset = "0xA0")]
    private Color _badColor;

    [Token(Token = "0x400C339")]
    [FieldOffset(Offset = "0xB0")]
    private Color _goodColor;

    [Token(Token = "0x600DAA5")]
    [Address(RVA = "0xBD5DF0", Offset = "0xBD47F0", VA = "0x180BD5DF0")]
    public void Show(ItemRequirements requirement, Color goodColor, Color badColor, Func<bool> available, Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA5 token=0x600DAA5 RVA=0xBD5DF0");
    }

    [Token(Token = "0x600DAA6")]
    [Address(RVA = "0xBD6140", Offset = "0xBD4B40", VA = "0x180BD6140")]
    public void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA6 token=0x600DAA6 RVA=0xBD6140");
    }

    [Token(Token = "0x600DAA7")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RequiredItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAA7 token=0x600DAA7 RVA=0xBD6320");
    }
}
