// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017E9")]
[GenerateBinarySerialization]
public sealed class ItemInfoDescriptor : ItemComponentDescriptor
{
    [Token(Token = "0x4008FCF")]
    [FieldOffset(Offset = "0x10")]
    public MongoID Id;

    [Token(Token = "0x4008FD0")]
    [FieldOffset(Offset = "0x28")]
    public int Hash;

    [Token(Token = "0x4008FD1")]
    [FieldOffset(Offset = "0x2C")]
    public short Width;

    [Token(Token = "0x4008FD2")]
    [FieldOffset(Offset = "0x2E")]
    public short Height;

    [Token(Token = "0x4008FD3")]
    [FieldOffset(Offset = "0x30")]
    public float TotalWeight;

    [Token(Token = "0x600998B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ItemInfoDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600998B token=0x600998B RVA=0x6C2000");
    }

    [Token(Token = "0x600998C")]
    [Address(RVA = "0x2533260", Offset = "0x2531C60", VA = "0x182533260")]
    public ItemInfoDescriptor(ItemInfo itemInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600998C token=0x600998C RVA=0x2533260");
    }

    [Token(Token = "0x600998D")]
    [Address(RVA = "0x2533300", Offset = "0x2531D00", VA = "0x182533300")]
    public bool Equals(ItemInfoDescriptor anotherInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600998D token=0x600998D RVA=0x2533300");
    }
}
