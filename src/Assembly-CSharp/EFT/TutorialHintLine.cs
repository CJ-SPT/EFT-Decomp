// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI.Tutorial;
using Il2CppDummyDll;
using TMPro;

namespace EFT;

[Serializable]
[Token(Token = "0x20021C8")]
public class TutorialHintLine
{
    [Token(Token = "0x400C2C4")]
    [FieldOffset(Offset = "0x10")]
    public string Text;

    [Token(Token = "0x400C2C5")]
    [FieldOffset(Offset = "0x18")]
    public ETutorialHintLineStyle Style;

    [Token(Token = "0x400C2C6")]
    [FieldOffset(Offset = "0x20")]
    public KeyCombination KeyCombination;

    [Token(Token = "0x400C2C7")]
    [FieldOffset(Offset = "0x0")]
    public static Dictionary<ETutorialHintLineStyle, TutorialHintLineStyle> LineStyles;

    [Token(Token = "0x17001F15")]
    public bool ShowKeyCombination
    {
        [Token(Token = "0x600DA41")]
        [Address(RVA = "0xBCFB50", Offset = "0xBCE550", VA = "0x180BCFB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA41 token=0x600DA41 RVA=0xBCFB50"); }
    }

    [Token(Token = "0x600DA42")]
    [Address(RVA = "0xBCFC60", Offset = "0xBCE660", VA = "0x180BCFC60")]
    public void SetStyle(TMP_Text label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA42 token=0x600DA42 RVA=0xBCFC60");
    }

    [Token(Token = "0x600DA43")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TutorialHintLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA43 token=0x600DA43 RVA=0x6C2000");
    }

    [Token(Token = "0x600DA44")]
    [Address(RVA = "0xBCFDE0", Offset = "0xBCE7E0", VA = "0x180BCFDE0")]
    static TutorialHintLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA44 token=0x600DA44 RVA=0xBCFDE0");
    }
}
