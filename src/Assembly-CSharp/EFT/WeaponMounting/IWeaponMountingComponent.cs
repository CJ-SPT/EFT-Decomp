// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.WeaponMounting;

[Token(Token = "0x2002828")]
public interface IWeaponMountingComponent : IDisposable
{
    [Token(Token = "0x170024BB")]
    IMountingPointDetectionSettings MountingPointDetectionSettings
    {
        [Token(Token = "0x600FAA6")]
        get;
    }

    [Token(Token = "0x170024BC")]
    Action OnNothingFound
    {
        [Token(Token = "0x600FAA7")]
        get;
        [Token(Token = "0x600FAA8")]
        set;
    }

    [Token(Token = "0x600FAA4")]
    void TryMountWeapon(Player.FirearmController controller);

    [Token(Token = "0x600FAA5")]
    void CancelFindingPoint();
}
