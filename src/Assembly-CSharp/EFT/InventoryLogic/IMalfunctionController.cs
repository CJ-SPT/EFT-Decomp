// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FBB")]
public interface IMalfunctionController
{
    [Token(Token = "0x140003AC")]
    event Action<Weapon> ExamineMalfunctionEvent;

    [Token(Token = "0x60123F0")]
    void ExamineMalfunction(Weapon weapon, bool clearRest = false);

    [Token(Token = "0x60123F1")]
    void ExamineMalfunctionType(Weapon weapon);

    [Token(Token = "0x60123F2")]
    void CallUnknownMalfunctionStartRepair(Weapon weapon);

    [Token(Token = "0x60123F3")]
    void CallMalfunctionRepaired(Weapon weapon);

    [Token(Token = "0x60123F4")]
    bool HasKnownMalfunction(Weapon weapon);

    [Token(Token = "0x60123F5")]
    bool HasKnownMalfType(Weapon weapon);
}
