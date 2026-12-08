// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B0B")]
public interface IGrenadeController : IWeaponController, IHandsController, ICompassController
{
    [Token(Token = "0x17001AB1")]
    new ThrowWeap Item
    {
        [Token(Token = "0x600B1AD")]
        get;
    }

    [Token(Token = "0x17001AB2")]
    Weapon.EFireMode CurrentFireMode
    {
        [Token(Token = "0x600B1AE")]
        get;
    }

    [Token(Token = "0x17001AB3")]
    bool WaitingForHighThrow
    {
        [Token(Token = "0x600B1B1")]
        get;
    }

    [Token(Token = "0x17001AB4")]
    bool WaitingForLowThrow
    {
        [Token(Token = "0x600B1B4")]
        get;
    }

    [Token(Token = "0x600B1AF")]
    void ExamineWeapon();

    [Token(Token = "0x600B1B0")]
    void PullRingForHighThrow();

    [Token(Token = "0x600B1B2")]
    void HighThrow();

    [Token(Token = "0x600B1B3")]
    void PullRingForLowThrow();

    [Token(Token = "0x600B1B5")]
    void LowThrow();

    [Token(Token = "0x600B1B6")]
    void SetOnUsedCallback(Callback<IGrenadeController> callback);

    [Token(Token = "0x600B1B7")]
    bool CanThrow();

    [Token(Token = "0x600B1B8")]
    bool CanChangeFireMode(Weapon.EFireMode fireMode);

    [Token(Token = "0x600B1B9")]
    void ChangeFireMode(Weapon.EFireMode fireMode);

    [Token(Token = "0x600B1BA")]
    void HandleFireInput();

    [Token(Token = "0x600B1BB")]
    void HandleAltFireInput();
}
