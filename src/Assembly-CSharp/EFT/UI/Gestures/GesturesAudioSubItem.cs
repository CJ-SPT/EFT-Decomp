// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F91")]
public sealed class GesturesAudioSubItem : GestureBaseItem
{
    [Token(Token = "0x40149CF")]
    [FieldOffset(Offset = "0x80")]
    public EPhraseTrigger PhraseTrigger;

    [Token(Token = "0x40149D0")]
    [FieldOffset(Offset = "0x84")]
    public bool IsSituational;

    [Token(Token = "0x40149D1")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x40149D2")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _situationalMarker;

    [Token(Token = "0x40149D3")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _textField;

    [Token(Token = "0x40149D4")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    [Space]
    private GameObject _bindObject;

    [Token(Token = "0x40149D5")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _bindLabel;

    [Token(Token = "0x40149D6")]
    [FieldOffset(Offset = "0xB0")]
    private Sprite _defaultBackground;

    [Token(Token = "0x40149D7")]
    [FieldOffset(Offset = "0xB8")]
    private Sprite _selectedBackground;

    [Token(Token = "0x40149D8")]
    [FieldOffset(Offset = "0xC0")]
    private Color _defaultAudioColor;

    [Token(Token = "0x40149D9")]
    [FieldOffset(Offset = "0xD0")]
    private Color _selectedAudioColor;

    [Token(Token = "0x40149DA")]
    [FieldOffset(Offset = "0xE0")]
    private ECommand _command;

    [Token(Token = "0x17003CAC")]
    public override int ItemIndex
    {
        [Token(Token = "0x60183E2")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E2 token=0x60183E2 RVA=0xBAC3F0"); }
    }

    [Token(Token = "0x60183E3")]
    [Address(RVA = "0x18DCCC0", Offset = "0x18DB6C0", VA = "0x1818DCCC0")]
    public void Show(
        Sprite defaultBackground,
        Sprite selectedBackground,
        Color defaultAudioColor,
        Color selectedAudioColor,
        GestureCommands binds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E3 token=0x60183E3 RVA=0x18DCCC0");
    }

    [Token(Token = "0x60183E4")]
    [Address(RVA = "0x18DD040", Offset = "0x18DBA40", VA = "0x1818DD040", Slot = "23")]
    protected override void BindUpdatedHandler(GesturesMenu.UpdatedGestureBind bind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E4 token=0x60183E4 RVA=0x18DD040");
    }

    [Token(Token = "0x60183E5")]
    [Address(RVA = "0x18DD130", Offset = "0x18DBB30", VA = "0x1818DD130", Slot = "24")]
    protected override void UnderPointerChanged(bool isUnderPointer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E5 token=0x60183E5 RVA=0x18DD130");
    }

    [Token(Token = "0x60183E6")]
    [Address(RVA = "0x18DD1B0", Offset = "0x18DBBB0", VA = "0x1818DD1B0")]
    public GesturesAudioSubItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E6 token=0x60183E6 RVA=0x18DD1B0");
    }

    [Token(Token = "0x60183E7")]
    [Address(RVA = "0x18DD1D0", Offset = "0x18DBBD0", VA = "0x1818DD1D0")]
    [CompilerGenerated]
    private bool _003CShow_003Eb__14_0(KeyValuePair<ECommand, int> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E7 token=0x60183E7 RVA=0x18DD1D0");
    }
}
