// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B07")]
public interface IEmptyHandsController : IHandsController, ICompassController
{
    [Token(Token = "0x17001AA8")]
    new EmptyHands Item
    {
        [Token(Token = "0x600B180")]
        get;
    }

    [Token(Token = "0x600B181")]
    void ExamineWeapon();
}
