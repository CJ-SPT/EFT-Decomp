// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030D3")]
public interface ICommand
{
    [Token(Token = "0x17002FE1")]
    ECommandResult Result
    {
        [Token(Token = "0x6012A1D")]
        get;
    }

    [Token(Token = "0x6012A1E")]
    void Execute();

    [Token(Token = "0x6012A1F")]
    void Revert();
}
