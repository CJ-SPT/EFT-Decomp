// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x200231B")]
public interface IInputTree
{
    [Token(Token = "0x600E068")]
    void AddWithLowPriority(InputNode node);

    [Token(Token = "0x600E069")]
    void Add(InputNode node);

    [Token(Token = "0x600E06A")]
    void Remove(InputNode node);

    [Token(Token = "0x600E06B")]
    bool Contains(InputNode node);
}
