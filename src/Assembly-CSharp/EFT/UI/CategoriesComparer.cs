// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.HandBook;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003BC0")]
public sealed class CategoriesComparer : IComparer<HandbookNode>
{
    [Token(Token = "0x4013497")]
    [FieldOffset(Offset = "0x0")]
    public static readonly CategoriesComparer Instance;

    [Token(Token = "0x4013498")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, string> _localizedNames;

    [Token(Token = "0x4013499")]
    [FieldOffset(Offset = "0x18")]
    private string _culture;

    [Token(Token = "0x6016BD9")]
    [Address(RVA = "0x16C4710", Offset = "0x16C3110", VA = "0x1816C4710", Slot = "4")]
    public int Compare(HandbookNode x, HandbookNode y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BD9 token=0x6016BD9 RVA=0x16C4710");
    }

    [Token(Token = "0x6016BDA")]
    [Address(RVA = "0x16C48E0", Offset = "0x16C32E0", VA = "0x1816C48E0")]
    private string GetLocalizedName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BDA token=0x6016BDA RVA=0x16C48E0");
    }

    [Token(Token = "0x6016BDB")]
    [Address(RVA = "0x16C4B00", Offset = "0x16C3500", VA = "0x1816C4B00")]
    public CategoriesComparer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BDB token=0x6016BDB RVA=0x16C4B00");
    }

    [Token(Token = "0x6016BDC")]
    [Address(RVA = "0x16C4BC0", Offset = "0x16C35C0", VA = "0x1816C4BC0")]
    static CategoriesComparer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016BDC token=0x6016BDC RVA=0x16C4BC0");
    }
}
