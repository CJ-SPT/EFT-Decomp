// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003015")]
public interface IHealable
{
    [Token(Token = "0x17002F2B")]
    int Health
    {
        [Token(Token = "0x6012597")]
        get;
    }

    [Token(Token = "0x6012598")]
    void RemoveBleeding();

    [Token(Token = "0x6012599")]
    void RestoreHealth(int restoreHealthAmount);
}
