// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B0D")]
public interface IUsableItemController : IWeaponController, IHandsController, ICompassController
{
    [Token(Token = "0x600B1C7")]
    bool ExamineWeapon();

    [Token(Token = "0x600B1C8")]
    void ToggleAim();

    [Token(Token = "0x600B1C9")]
    void SetAim(bool value);

    [Token(Token = "0x600B1CA")]
    void Hide();
}
