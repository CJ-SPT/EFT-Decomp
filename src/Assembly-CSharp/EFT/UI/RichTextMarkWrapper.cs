// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;
using TMPro;

namespace EFT.UI;

[Token(Token = "0x2003AF6")]
public class RichTextMarkWrapper
{
    [Token(Token = "0x2003AF7")]
    private class MarkStringNode
    {
        [Token(Token = "0x401304D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Value;

        [Token(Token = "0x401304E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool HasMark;

        [Token(Token = "0x401304F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<MarkStringNode> ChildNodes;

        [Token(Token = "0x6016784")]
        [Address(RVA = "0x1663BB0", Offset = "0x16625B0", VA = "0x181663BB0")]
        public static MarkStringNode TextNode(string value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016784 token=0x6016784 RVA=0x1663BB0");
        }

        [Token(Token = "0x6016785")]
        [Address(RVA = "0x1663C60", Offset = "0x1662660", VA = "0x181663C60")]
        public static MarkStringNode MarkNode(string value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016785 token=0x6016785 RVA=0x1663C60");
        }

        [Token(Token = "0x6016786")]
        [Address(RVA = "0x1663D10", Offset = "0x1662710", VA = "0x181663D10")]
        public void AppendTo(StringBuilder sb)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016786 token=0x6016786 RVA=0x1663D10");
        }

        [Token(Token = "0x6016787")]
        [Address(RVA = "0x1663EC0", Offset = "0x16628C0", VA = "0x181663EC0")]
        public MarkStringNode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016787 token=0x6016787 RVA=0x1663EC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AF8")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4013050")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int matchCount;

        [Token(Token = "0x4013051")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int len;

        [Token(Token = "0x4013052")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public int matchStartIndex;

        [Token(Token = "0x4013053")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public int searchStartIndex;

        [Token(Token = "0x4013054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string processString;

        [Token(Token = "0x4013055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<MarkStringNode> nodes;

        [Token(Token = "0x4013056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool matchProcess;
    }

    [Token(Token = "0x401304A")]
    private const string TEMPLATE = "<mark=#aaaaaaaa>{0}</mark>";

    [Token(Token = "0x401304B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly TMP_Text _label;

    [Token(Token = "0x401304C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly string _originalString;

    [Token(Token = "0x601677F")]
    [Address(RVA = "0x16630E0", Offset = "0x1661AE0", VA = "0x1816630E0")]
    public RichTextMarkWrapper(TMP_Text label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601677F token=0x601677F RVA=0x16630E0");
    }

    [Token(Token = "0x6016780")]
    [Address(RVA = "0x16631D0", Offset = "0x1661BD0", VA = "0x1816631D0")]
    public void SetMask(IEnumerable<string> filterMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016780 token=0x6016780 RVA=0x16631D0");
    }

    [Token(Token = "0x6016781")]
    [Address(RVA = "0x1663490", Offset = "0x1661E90", VA = "0x181663490")]
    private void SeparateNodeRecursive(MarkStringNode node, string mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016781 token=0x6016781 RVA=0x1663490");
    }

    [Token(Token = "0x6016782")]
    [Address(RVA = "0x16636E0", Offset = "0x16620E0", VA = "0x1816636E0")]
    private List<MarkStringNode> ToNodeList(string input, string mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016782 token=0x6016782 RVA=0x16636E0");
    }

    [Token(Token = "0x6016783")]
    [Address(RVA = "0x16639D0", Offset = "0x16623D0", VA = "0x1816639D0")]
    [CompilerGenerated]
    private static bool _003CToNodeList_003Eg__TryEvaluateString_007C7_0(ref _003C_003Ec__DisplayClass7_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016783 token=0x6016783 RVA=0x16639D0");
    }
}
