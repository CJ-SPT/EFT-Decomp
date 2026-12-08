// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x20035D4")]
public abstract class NodeReference
{
    [Token(Token = "0x20035D5")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40113DE")]
        [FieldOffset(Offset = "0x0")]
        public static Func<LootPointNode, NodeReference> _003C0_003E__CreateReferenceTree;
    }

    [Token(Token = "0x40113DD")]
    [FieldOffset(Offset = "0x10")]
    public LootPointNode Node;

    [Token(Token = "0x17003628")]
    public abstract ENodeStatus CurrentStatus
    {
        [Token(Token = "0x6014AAB")]
        get;
    }

    [Token(Token = "0x6014AAA")]
    [Address(RVA = "0x13BFE20", Offset = "0x13BE820", VA = "0x1813BFE20")]
    public static NodeReference CreateReferenceTree(LootPointNode root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AAA token=0x6014AAA RVA=0x13BFE20");
    }

    [Token(Token = "0x6014AAC")]
    public abstract void SetSelected(bool value);

    [Token(Token = "0x6014AAD")]
    public abstract void SetFilter(IEnumerable<string> filters);

    [Token(Token = "0x6014AAE")]
    public abstract IEnumerable<NodeReference> GetSelected();

    [Token(Token = "0x6014AAF")]
    public abstract void GetSelectedLeavesNonAlloc(List<NodeReference> list);

    [Token(Token = "0x6014AB0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected NodeReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AB0 token=0x6014AB0 RVA=0x6C2000");
    }
}
