// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B62")]
public abstract class ToggleButtonFeedback : ButtonFeedback
{
    [Token(Token = "0x4013280")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    protected EUISoundType _toggleOnSound;

    [Token(Token = "0x4013281")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    protected EUISoundType _toggleOffSound;

    [Token(Token = "0x170039C1")]
    protected abstract bool IsToggledOn
    {
        [Token(Token = "0x601694A")]
        get;
    }

    [Token(Token = "0x601694B")]
    [Address(RVA = "0x168EEF0", Offset = "0x168D8F0", VA = "0x18168EEF0", Slot = "30")]
    protected override void PlayPointerClickSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601694B token=0x601694B RVA=0x168EEF0");
    }

    [Token(Token = "0x601694C")]
    [Address(RVA = "0x168EFE0", Offset = "0x168D9E0", VA = "0x18168EFE0")]
    protected ToggleButtonFeedback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601694C token=0x601694C RVA=0x168EFE0");
    }
}
