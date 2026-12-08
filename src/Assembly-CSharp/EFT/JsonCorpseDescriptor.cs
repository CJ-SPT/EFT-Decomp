// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001940")]
public sealed class JsonCorpseDescriptor : JsonLootItemDescriptor
{
    [Token(Token = "0x40094C6")]
    [FieldOffset(Offset = "0x50")]
    public Dictionary<int, MongoID> Customization;

    [Token(Token = "0x40094C7")]
    [FieldOffset(Offset = "0x58")]
    public EPlayerSide Side;

    [Token(Token = "0x40094C8")]
    [FieldOffset(Offset = "0x60")]
    public ClassTransformSync[] Bones;

    [Token(Token = "0x40094C9")]
    [FieldOffset(Offset = "0x68")]
    public string PlayerProfileID;

    [Token(Token = "0x40094CA")]
    [FieldOffset(Offset = "0x70")]
    public bool IsZombieCorpse;

    [Token(Token = "0x6009FA8")]
    [Address(RVA = "0x25A76B0", Offset = "0x25A60B0", VA = "0x1825A76B0")]
    public JsonCorpseDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009FA8 token=0x6009FA8 RVA=0x25A76B0");
    }
}
