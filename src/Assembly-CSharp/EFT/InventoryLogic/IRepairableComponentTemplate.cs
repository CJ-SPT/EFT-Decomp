// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DA7")]
public interface IRepairableComponentTemplate
{
    [Token(Token = "0x17002BB0")]
    int Durability
    {
        [Token(Token = "0x60119E3")]
        get;
    }

    [Token(Token = "0x17002BB1")]
    int MaxDurability
    {
        [Token(Token = "0x60119E4")]
        get;
    }

    [Token(Token = "0x17002BB2")]
    float MinRepairDegradation
    {
        [Token(Token = "0x60119E5")]
        get;
    }

    [Token(Token = "0x17002BB3")]
    float MaxRepairDegradation
    {
        [Token(Token = "0x60119E6")]
        get;
    }

    [Token(Token = "0x17002BB4")]
    float MinRepairKitDegradation
    {
        [Token(Token = "0x60119E7")]
        get;
    }

    [Token(Token = "0x17002BB5")]
    float MaxRepairKitDegradation
    {
        [Token(Token = "0x60119E8")]
        get;
    }
}
