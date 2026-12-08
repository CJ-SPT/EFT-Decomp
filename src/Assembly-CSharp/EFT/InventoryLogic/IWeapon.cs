// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003039")]
public interface IWeapon
{
    [Token(Token = "0x17002F4D")]
    float TotalWeight
    {
        [Token(Token = "0x601268E")]
        get;
    }

    [Token(Token = "0x17002F4E")]
    float RecoilForceBack
    {
        [Token(Token = "0x601268F")]
        get;
    }

    [Token(Token = "0x17002F4F")]
    float RecoilBase
    {
        [Token(Token = "0x6012690")]
        get;
    }

    [Token(Token = "0x17002F50")]
    float SpeedFactor
    {
        [Token(Token = "0x6012691")]
        get;
    }

    [Token(Token = "0x17002F51")]
    bool IsUnderbarrelWeapon
    {
        [Token(Token = "0x6012692")]
        get;
    }

    [Token(Token = "0x17002F52")]
    float RecoilDelta
    {
        [Token(Token = "0x6012693")]
        get;
    }

    [Token(Token = "0x17002F53")]
    Weapon.MalfunctionState MalfState
    {
        [Token(Token = "0x6012694")]
        get;
    }

    [Token(Token = "0x17002F54")]
    Item Item
    {
        [Token(Token = "0x6012696")]
        get;
    }

    [Token(Token = "0x17002F55")]
    WeaponTemplate WeaponTemplate
    {
        [Token(Token = "0x6012697")]
        get;
    }

    [Token(Token = "0x17002F56")]
    Slot[] Chambers
    {
        [Token(Token = "0x6012698")]
        get;
    }

    [Token(Token = "0x6012695")]
    int GetCurrentMagazineCount();
}
