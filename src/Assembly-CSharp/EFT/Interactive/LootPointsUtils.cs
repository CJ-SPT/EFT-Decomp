// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x20035D2")]
public static class LootPointsUtils
{
    [Serializable]
    [Token(Token = "0x20035D3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40113D8")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40113D9")]
        [FieldOffset(Offset = "0x8")]
        public static Func<NodeReference, string> _003C_003E9__2_0;

        [Token(Token = "0x40113DA")]
        [FieldOffset(Offset = "0x10")]
        public static Func<NodeReference, LootPointNode> _003C_003E9__3_0;

        [Token(Token = "0x40113DB")]
        [FieldOffset(Offset = "0x18")]
        public static Func<LootPointNode, IEnumerable<LootPointNode>> _003C_003E9__3_1;

        [Token(Token = "0x40113DC")]
        [FieldOffset(Offset = "0x20")]
        public static Func<LootPointNode, bool> _003C_003E9__3_2;

        [Token(Token = "0x6014AA4")]
        [Address(RVA = "0x13BFCB0", Offset = "0x13BE6B0", VA = "0x1813BFCB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA4 token=0x6014AA4 RVA=0x13BFCB0");
        }

        [Token(Token = "0x6014AA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA5 token=0x6014AA5 RVA=0x6C2000");
        }

        [Token(Token = "0x6014AA6")]
        [Address(RVA = "0x13BFD50", Offset = "0x13BE750", VA = "0x1813BFD50")]
        internal string _003CGetNodeIds_003Eb__2_0(NodeReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA6 token=0x6014AA6 RVA=0x13BFD50");
        }

        [Token(Token = "0x6014AA7")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal LootPointNode _003CGetItemNodes_003Eb__3_0(NodeReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA7 token=0x6014AA7 RVA=0x9381A0");
        }

        [Token(Token = "0x6014AA8")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal IEnumerable<LootPointNode> _003CGetItemNodes_003Eb__3_1(LootPointNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA8 token=0x6014AA8 RVA=0x9C74B0");
        }

        [Token(Token = "0x6014AA9")]
        [Address(RVA = "0x13BFD80", Offset = "0x13BE780", VA = "0x1813BFD80")]
        internal bool _003CGetItemNodes_003Eb__3_2(LootPointNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA9 token=0x6014AA9 RVA=0x13BFD80");
        }
    }

    [Token(Token = "0x6014AA0")]
    [Address(RVA = "0x13BF2A0", Offset = "0x13BDCA0", VA = "0x1813BF2A0")]
    public static void Expand(this IEnumerable<NodeReference> source, bool recursive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA0 token=0x6014AA0 RVA=0x13BF2A0");
    }

    [Token(Token = "0x6014AA1")]
    [Address(RVA = "0x13BF510", Offset = "0x13BDF10", VA = "0x1813BF510")]
    public static void Collapse(this IEnumerable<NodeReference> source, bool recursive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA1 token=0x6014AA1 RVA=0x13BF510");
    }

    [Token(Token = "0x6014AA2")]
    [Address(RVA = "0x13BF760", Offset = "0x13BE160", VA = "0x1813BF760")]
    public static IEnumerable<string> GetNodeIds(this IEnumerable<NodeReference> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA2 token=0x6014AA2 RVA=0x13BF760");
    }

    [Token(Token = "0x6014AA3")]
    [Address(RVA = "0x13BF8C0", Offset = "0x13BE2C0", VA = "0x1813BF8C0")]
    public static IEnumerable<LootPointNode> GetItemNodes(this IEnumerable<NodeReference> source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AA3 token=0x6014AA3 RVA=0x13BF8C0");
    }
}
