// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x20035C0")]
public class LootPointNode
{
    [Token(Token = "0x4011385")]
    [FieldOffset(Offset = "0x10")]
    public ItemTemplate Template;

    [Token(Token = "0x4011386")]
    [FieldOffset(Offset = "0x18")]
    public string Name;

    [Token(Token = "0x4011387")]
    [FieldOffset(Offset = "0x20")]
    public string Id;

    [Token(Token = "0x4011388")]
    [FieldOffset(Offset = "0x28")]
    public readonly List<LootPointNode> Children;

    [Token(Token = "0x4011389")]
    [FieldOffset(Offset = "0x30")]
    private bool _open;

    [Token(Token = "0x6014A45")]
    [Address(RVA = "0x13B6BF0", Offset = "0x13B55F0", VA = "0x1813B6BF0")]
    public string GetReadableName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A45 token=0x6014A45 RVA=0x13B6BF0");
    }

    [Token(Token = "0x6014A46")]
    [Address(RVA = "0x13B6C50", Offset = "0x13B5650", VA = "0x1813B6C50")]
    public LootPointNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A46 token=0x6014A46 RVA=0x13B6C50");
    }
}
