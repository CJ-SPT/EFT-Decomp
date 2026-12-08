// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Customization;

[Token(Token = "0x200346C")]
public sealed class CustomizationDogTag : BaseCustomizationItem
{
    [Token(Token = "0x4010C31")]
    [FieldOffset(Offset = "0x58")]
    public string[] ProfileVersions;

    [Token(Token = "0x4010C32")]
    [FieldOffset(Offset = "0x60")]
    public MongoID? BearTemplateId;

    [Token(Token = "0x4010C33")]
    [FieldOffset(Offset = "0x80")]
    public MongoID? UsecTemplateId;

    [Token(Token = "0x4010C34")]
    [FieldOffset(Offset = "0xA0")]
    private Item _item;

    [Token(Token = "0x17003405")]
    public Item ItemBear
    {
        [Token(Token = "0x6013DCE")]
        [Address(RVA = "0x12B5A00", Offset = "0x12B4400", VA = "0x1812B5A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DCE token=0x6013DCE RVA=0x12B5A00"); }
    }

    [Token(Token = "0x17003406")]
    public Item ItemUsec
    {
        [Token(Token = "0x6013DCF")]
        [Address(RVA = "0x12B5C30", Offset = "0x12B4630", VA = "0x1812B5C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DCF token=0x6013DCF RVA=0x12B5C30"); }
    }

    [Token(Token = "0x17003407")]
    public override ECustomizationItemCategory Category
    {
        [Token(Token = "0x6013DD0")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DD0 token=0x6013DD0 RVA=0xB5B940"); }
    }

    [Token(Token = "0x6013DD1")]
    [Address(RVA = "0x12B5E70", Offset = "0x12B4870", VA = "0x1812B5E70")]
    public Item GetItemClone(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DD1 token=0x6013DD1 RVA=0x12B5E70");
    }

    [Token(Token = "0x6013DD2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CustomizationDogTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DD2 token=0x6013DD2 RVA=0x6C2000");
    }
}
