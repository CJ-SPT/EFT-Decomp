// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CCC")]
public interface IMedEffect : IHealthEffect, IInitializable, IStackable, IDesirable
{
    [Token(Token = "0x17002AA8")]
    Item MedItem
    {
        [Token(Token = "0x601159D")]
        get;
    }

    [Token(Token = "0x17002AA9")]
    float Amount
    {
        [Token(Token = "0x601159E")]
        get;
    }

    [Token(Token = "0x17002AAA")]
    bool NoMove
    {
        [Token(Token = "0x601159F")]
        get;
    }
}
