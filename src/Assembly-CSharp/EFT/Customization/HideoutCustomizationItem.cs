// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Customization;

[Token(Token = "0x2003474")]
public sealed class HideoutCustomizationItem : BaseCustomizationItem
{
    [Token(Token = "0x4010C47")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("AssetPath")]
    public ResourceKey Prefab;

    [Token(Token = "0x4010C48")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("hideGarbage")]
    public bool HideGarbage;

    [Token(Token = "0x1700340F")]
    public override ECustomizationItemCategory Category
    {
        [Token(Token = "0x6013DEB")]
        [Address(RVA = "0xC9E750", Offset = "0xC9D150", VA = "0x180C9E750", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DEB token=0x6013DEB RVA=0xC9E750"); }
    }

    [Token(Token = "0x6013DEC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HideoutCustomizationItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DEC token=0x6013DEC RVA=0x6C2000");
    }
}
