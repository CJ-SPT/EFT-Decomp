// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace JsonType;

[Token(Token = "0x200143D")]
public sealed class ItemPreset
{
    [Token(Token = "0x4007B06")]
    private const string DEFAULT_LABEL = "Stock build";

    [Token(Token = "0x4007B07")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4007B08")]
    [FieldOffset(Offset = "0x18")]
    public string Parent;

    [Token(Token = "0x4007B09")]
    [FieldOffset(Offset = "0x20")]
    public Item Item;

    [Token(Token = "0x4007B0A")]
    [FieldOffset(Offset = "0x28")]
    public MongoID[] Children;

    [Token(Token = "0x4007B0B")]
    [FieldOffset(Offset = "0x30")]
    public string Name;

    [Token(Token = "0x4007B0C")]
    [FieldOffset(Offset = "0x38")]
    public bool ChangeWeaponName;

    [Token(Token = "0x4007B0D")]
    [FieldOffset(Offset = "0x3C")]
    public NodeType Type;

    [Token(Token = "0x4007B0E")]
    [FieldOffset(Offset = "0x40")]
    public string Encyclopedia;

    [Token(Token = "0x1700134A")]
    public bool SaveAsPreset
    {
        [Token(Token = "0x600830C")]
        [Address(RVA = "0x2359020", Offset = "0x2357A20", VA = "0x182359020")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600830C token=0x600830C RVA=0x2359020"); }
    }

    [Token(Token = "0x1700134B")]
    public string BuildName
    {
        [Token(Token = "0x600830D")]
        [Address(RVA = "0x2359040", Offset = "0x2357A40", VA = "0x182359040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600830D token=0x600830D RVA=0x2359040"); }
    }

    [Token(Token = "0x600830E")]
    [Address(RVA = "0x23590E0", Offset = "0x2357AE0", VA = "0x1823590E0")]
    public static ItemPreset FromItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600830E token=0x600830E RVA=0x23590E0");
    }

    [Token(Token = "0x600830F")]
    [Address(RVA = "0x23592B0", Offset = "0x2357CB0", VA = "0x1823592B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600830F token=0x600830F RVA=0x23592B0");
    }

    [Token(Token = "0x6008310")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ItemPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008310 token=0x6008310 RVA=0x6C2000");
    }
}
