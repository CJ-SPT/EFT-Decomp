// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Interactive;

[Token(Token = "0x20035D7")]
public class NonLeafReference : NodeReference
{
    [Serializable]
    [Token(Token = "0x20035D8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40113E2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40113E3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<NodeReference, bool> _003C_003E9__3_0;

        [Token(Token = "0x40113E4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<NodeReference, bool> _003C_003E9__3_1;

        [Token(Token = "0x40113E5")]
        [FieldOffset(Offset = "0x18")]
        public static Func<NodeReference, IEnumerable<NodeReference>> _003C_003E9__6_0;

        [Token(Token = "0x6014ABD")]
        [Address(RVA = "0x13C0AA0", Offset = "0x13BF4A0", VA = "0x1813C0AA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ABD token=0x6014ABD RVA=0x13C0AA0");
        }

        [Token(Token = "0x6014ABE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ABE token=0x6014ABE RVA=0x6C2000");
        }

        [Token(Token = "0x6014ABF")]
        [Address(RVA = "0x1395C50", Offset = "0x1394650", VA = "0x181395C50")]
        internal bool _003Cget_CurrentStatus_003Eb__3_0(NodeReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ABF token=0x6014ABF RVA=0x1395C50");
        }

        [Token(Token = "0x6014AC0")]
        [Address(RVA = "0x1395C90", Offset = "0x1394690", VA = "0x181395C90")]
        internal bool _003Cget_CurrentStatus_003Eb__3_1(NodeReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AC0 token=0x6014AC0 RVA=0x1395C90");
        }

        [Token(Token = "0x6014AC1")]
        [Address(RVA = "0xD3E350", Offset = "0xD3CD50", VA = "0x180D3E350")]
        internal IEnumerable<NodeReference> _003CGetSelected_003Eb__6_0(NodeReference x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AC1 token=0x6014AC1 RVA=0xD3E350");
        }
    }

    [Token(Token = "0x40113E0")]
    [FieldOffset(Offset = "0x18")]
    public bool Open;

    [Token(Token = "0x40113E1")]
    [FieldOffset(Offset = "0x20")]
    public NodeReference[] Children;

    [Token(Token = "0x1700362A")]
    public override ENodeStatus CurrentStatus
    {
        [Token(Token = "0x6014AB7")]
        [Address(RVA = "0x13C0360", Offset = "0x13BED60", VA = "0x1813C0360", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AB7 token=0x6014AB7 RVA=0x13C0360"); }
    }

    [Token(Token = "0x6014AB8")]
    [Address(RVA = "0x13C0600", Offset = "0x13BF000", VA = "0x1813C0600", Slot = "5")]
    public override void SetSelected(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AB8 token=0x6014AB8 RVA=0x13C0600");
    }

    [Token(Token = "0x6014AB9")]
    [Address(RVA = "0x13C0680", Offset = "0x13BF080", VA = "0x1813C0680", Slot = "6")]
    public override void SetFilter([CanBeNull] IEnumerable<string> filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AB9 token=0x6014AB9 RVA=0x13C0680");
    }

    [Token(Token = "0x6014ABA")]
    [Address(RVA = "0x13C0860", Offset = "0x13BF260", VA = "0x1813C0860", Slot = "7")]
    public override IEnumerable<NodeReference> GetSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ABA token=0x6014ABA RVA=0x13C0860");
    }

    [Token(Token = "0x6014ABB")]
    [Address(RVA = "0x13C0A20", Offset = "0x13BF420", VA = "0x1813C0A20", Slot = "8")]
    public override void GetSelectedLeavesNonAlloc(List<NodeReference> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ABB token=0x6014ABB RVA=0x13C0A20");
    }

    [Token(Token = "0x6014ABC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NonLeafReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ABC token=0x6014ABC RVA=0x6C2000");
    }
}
