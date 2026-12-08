// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200067E")]
public class BotDistanceStat
{
    [Token(Token = "0x4002775")]
    [FieldOffset(Offset = "0x10")]
    public float distance;

    [Token(Token = "0x4002776")]
    [FieldOffset(Offset = "0x14")]
    public int shoots;

    [Token(Token = "0x4002777")]
    [FieldOffset(Offset = "0x18")]
    public int hits;

    [Token(Token = "0x4002778")]
    [FieldOffset(Offset = "0x1C")]
    public float damage;

    [Token(Token = "0x4002779")]
    [FieldOffset(Offset = "0x20")]
    public float armorDamage;

    [Token(Token = "0x400277A")]
    [FieldOffset(Offset = "0x28")]
    public Dictionary<string, int> bonesHits;

    [Token(Token = "0x400277B")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<string, int> partsHits;

    [Token(Token = "0x6003114")]
    [Address(RVA = "0x1BC6770", Offset = "0x1BC5170", VA = "0x181BC6770")]
    public void BoneHit(string bone, EBodyPart bodyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003114 token=0x6003114 RVA=0x1BC6770");
    }

    [Token(Token = "0x6003115")]
    [Address(RVA = "0x1BC6990", Offset = "0x1BC5390", VA = "0x181BC6990")]
    public BotDistanceStat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003115 token=0x6003115 RVA=0x1BC6990");
    }
}
