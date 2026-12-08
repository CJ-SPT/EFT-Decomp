// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003794")]
public class UISpawnableToggle : ButtonFeedback
{
    [Token(Token = "0x4011DEE")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _headerLabel;

    [Token(Token = "0x4011DEF")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _sizeLabel;

    [Token(Token = "0x4011DF0")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _iconSprite;

    [Token(Token = "0x4011DF1")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private bool _isBoldOnHover;

    [Token(Token = "0x4011DF2")]
    [FieldOffset(Offset = "0xC8")]
    private GameObject HoverImage;

    [Token(Token = "0x4011DF3")]
    [FieldOffset(Offset = "0xD0")]
    public AnimatedToggle Toggle;

    [Token(Token = "0x4011DF4")]
    [FieldOffset(Offset = "0xD8")]
    private FontStyles _originalFontStyle;

    [Token(Token = "0x170037A1")]
    internal bool IsToggled
    {
        [Token(Token = "0x6015500")]
        [Address(RVA = "0x14B4FA0", Offset = "0x14B39A0", VA = "0x1814B4FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015500 token=0x6015500 RVA=0x14B4FA0"); }
        [Token(Token = "0x6015501")]
        [Address(RVA = "0x14B4FD0", Offset = "0x14B39D0", VA = "0x1814B4FD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015501 token=0x6015501 RVA=0x14B4FD0"); }
    }

    [Token(Token = "0x170037A2")]
    public override bool Interactable
    {
        [Token(Token = "0x6015502")]
        [Address(RVA = "0x1485540", Offset = "0x1483F40", VA = "0x181485540", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015502 token=0x6015502 RVA=0x1485540"); }
        [Token(Token = "0x6015503")]
        [Address(RVA = "0x14B5030", Offset = "0x14B3A30", VA = "0x1814B5030", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015503 token=0x6015503 RVA=0x14B5030"); }
    }

    [Token(Token = "0x6015504")]
    [Address(RVA = "0x14B50B0", Offset = "0x14B3AB0", VA = "0x1814B50B0")]
    internal void Init(ToggleGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015504 token=0x6015504 RVA=0x14B50B0");
    }

    [Token(Token = "0x6015505")]
    [Address(RVA = "0x14B5100", Offset = "0x14B3B00", VA = "0x1814B5100")]
    internal void InitSpawnableButton(string headerText, int headerSize, [CanBeNull] Sprite sprite, [CanBeNull] GameObject hoverImage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015505 token=0x6015505 RVA=0x14B5100");
    }

    [Token(Token = "0x6015506")]
    [Address(RVA = "0x14B53E0", Offset = "0x14B3DE0", VA = "0x1814B53E0")]
    internal void SetEllipsis(bool useEllipsis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015506 token=0x6015506 RVA=0x14B53E0");
    }

    [Token(Token = "0x6015507")]
    [Address(RVA = "0x14B5570", Offset = "0x14B3F70", VA = "0x1814B5570")]
    internal void SetMinWidth(float minWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015507 token=0x6015507 RVA=0x14B5570");
    }

    [Token(Token = "0x6015508")]
    [Address(RVA = "0x14B5690", Offset = "0x14B4090", VA = "0x1814B5690")]
    [Obfuscation(Exclude = true)]
    public void Highlighted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015508 token=0x6015508 RVA=0x14B5690");
    }

    [Token(Token = "0x6015509")]
    [Address(RVA = "0x14B57E0", Offset = "0x14B41E0", VA = "0x1814B57E0")]
    [Obfuscation(Exclude = true)]
    public void Default()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015509 token=0x6015509 RVA=0x14B57E0");
    }

    [Token(Token = "0x601550A")]
    [Address(RVA = "0x14B5920", Offset = "0x14B4320", VA = "0x1814B5920")]
    public UISpawnableToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601550A token=0x601550A RVA=0x14B5920");
    }
}
