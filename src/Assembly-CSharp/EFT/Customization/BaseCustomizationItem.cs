// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Customization;

[Token(Token = "0x2003469")]
public abstract class BaseCustomizationItem
{
    [Token(Token = "0x4010C2A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public MongoID Id;

    [Token(Token = "0x4010C2B")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("name")]
    public string Name;

    [Token(Token = "0x4010C2C")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("parent")]
    public string Parent;

    [Token(Token = "0x4010C2D")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("side")]
    public EPlayerSide[] Side;

    [Token(Token = "0x4010C2E")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("hiddenByDefault")]
    public bool HiddenByDefault;

    [Token(Token = "0x4010C2F")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("ShopCustomizationUrl")]
    public string ExpansionsUrl;

    [Token(Token = "0x4010C30")]
    [FieldOffset(Offset = "0x50")]
    public string[] ProfileVersionsIgnoresSide;

    [Token(Token = "0x17003400")]
    public abstract ECustomizationItemCategory Category
    {
        [Token(Token = "0x6013DC3")]
        get;
    }

    [Token(Token = "0x17003401")]
    public string NameLocalizationKey
    {
        [Token(Token = "0x6013DC4")]
        [Address(RVA = "0x12B56A0", Offset = "0x12B40A0", VA = "0x1812B56A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC4 token=0x6013DC4 RVA=0x12B56A0"); }
    }

    [Token(Token = "0x17003402")]
    public string DescriptionLocalizationKey
    {
        [Token(Token = "0x6013DC5")]
        [Address(RVA = "0x12B5750", Offset = "0x12B4150", VA = "0x1812B5750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC5 token=0x6013DC5 RVA=0x12B5750"); }
    }

    [Token(Token = "0x6013DC6")]
    [Address(RVA = "0x12B5800", Offset = "0x12B4200", VA = "0x1812B5800")]
    public bool IsAllSidesCustomizationAllowed(string profileVersion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC6 token=0x6013DC6 RVA=0x12B5800");
    }

    [Token(Token = "0x6013DC7")]
    [Address(RVA = "0x12B58E0", Offset = "0x12B42E0", VA = "0x1812B58E0", Slot = "0")]
    public override bool Equals(object otherObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC7 token=0x6013DC7 RVA=0x12B58E0");
    }

    [Token(Token = "0x6013DC8")]
    [Address(RVA = "0x12B59B0", Offset = "0x12B43B0", VA = "0x1812B59B0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC8 token=0x6013DC8 RVA=0x12B59B0");
    }

    [Token(Token = "0x6013DC9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseCustomizationItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DC9 token=0x6013DC9 RVA=0x6C2000");
    }
}
