// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.HandBook;

[Token(Token = "0x20031F1")]
public sealed class HandbookNodes : BindableDictionary<string, HandbookNode>
{
    [Token(Token = "0x40102AE")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<string, HandbookNode> _cachedNodes;

    [Token(Token = "0x170030C4")]
    public Dictionary<string, HandbookNode>.ValueCollection AllNodes
    {
        [Token(Token = "0x6012F1E")]
        [Address(RVA = "0x11CA790", Offset = "0x11C9190", VA = "0x1811CA790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F1E token=0x6012F1E RVA=0x11CA790"); }
    }

    [Token(Token = "0x170030C5")]
    [CanBeNull]
    public override HandbookNode this[string index]
    {
        [Token(Token = "0x6012F21")]
        [Address(RVA = "0x11CAE40", Offset = "0x11C9840", VA = "0x1811CAE40", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F21 token=0x6012F21 RVA=0x11CAE40"); }
        [Token(Token = "0x6012F22")]
        [Address(RVA = "0x11CAEB0", Offset = "0x11C98B0", VA = "0x1811CAEB0", Slot = "22")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F22 token=0x6012F22 RVA=0x11CAEB0"); }
    }

    [Token(Token = "0x6012F1F")]
    [Address(RVA = "0x11CA7E0", Offset = "0x11C91E0", VA = "0x1811CA7E0")]
    public HandbookNodes(IDictionary<string, HandbookNode> nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F1F token=0x6012F1F RVA=0x11CA7E0");
    }

    [Token(Token = "0x6012F20")]
    [Address(RVA = "0x11CAD00", Offset = "0x11C9700", VA = "0x1811CAD00")]
    public HandbookNodes(HandbookNodes nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F20 token=0x6012F20 RVA=0x11CAD00");
    }

    [Token(Token = "0x6012F23")]
    [Address(RVA = "0x11CB040", Offset = "0x11C9A40", VA = "0x1811CB040", Slot = "23")]
    public override bool Remove(string existingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F23 token=0x6012F23 RVA=0x11CB040");
    }

    [Token(Token = "0x6012F24")]
    [Address(RVA = "0x11CB190", Offset = "0x11C9B90", VA = "0x1811CB190", Slot = "24")]
    public override void Add(string key, HandbookNode value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F24 token=0x6012F24 RVA=0x11CB190");
    }

    [Token(Token = "0x6012F25")]
    [Address(RVA = "0x11CB280", Offset = "0x11C9C80", VA = "0x1811CB280")]
    public void AddVirtual(string key, HandbookNode value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F25 token=0x6012F25 RVA=0x11CB280");
    }

    [Token(Token = "0x6012F26")]
    [Address(RVA = "0x11CB310", Offset = "0x11C9D10", VA = "0x1811CB310")]
    public void RemoveVirtual(string existingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F26 token=0x6012F26 RVA=0x11CB310");
    }

    [Token(Token = "0x6012F27")]
    [Address(RVA = "0x11CB370", Offset = "0x11C9D70", VA = "0x1811CB370", Slot = "25")]
    public override void AddRange(IDictionary<string, HandbookNode> dict)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F27 token=0x6012F27 RVA=0x11CB370");
    }

    [Token(Token = "0x6012F28")]
    [Address(RVA = "0x11CB660", Offset = "0x11CA060", VA = "0x1811CB660", Slot = "26")]
    public override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F28 token=0x6012F28 RVA=0x11CB660");
    }

    [Token(Token = "0x6012F29")]
    [Address(RVA = "0x11CB770", Offset = "0x11CA170", VA = "0x1811CB770")]
    private void CacheNode(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F29 token=0x6012F29 RVA=0x11CB770");
    }

    [Token(Token = "0x6012F2A")]
    [Address(RVA = "0x11CBA20", Offset = "0x11CA420", VA = "0x1811CBA20")]
    private static int GetNodeCount(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F2A token=0x6012F2A RVA=0x11CBA20");
    }
}
