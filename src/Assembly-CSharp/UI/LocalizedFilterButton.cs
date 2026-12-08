// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace UI;

[Token(Token = "0x2000FBB")]
public class LocalizedFilterButton : UIElement
{
    [Token(Token = "0x4006243")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4006244")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private string _localizationKey;

    [Token(Token = "0x17001054")]
    public string LocalizationKey
    {
        [Token(Token = "0x6006A3E")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06006A3E nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._localizationKey;
        }
    }

    [Token(Token = "0x17001055")]
    public Button.ButtonClickedEvent OnClick
    {
        [Token(Token = "0x6006A3F")]
        [Address(RVA = "0x14FD1D0", Offset = "0x14FBBD0", VA = "0x1814FD1D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A3F token=0x6006A3F RVA=0x14FD1D0"); }
    }

    [Token(Token = "0x6006A40")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public LocalizedFilterButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A40 token=0x6006A40 RVA=0xBD6320");
    }
}
