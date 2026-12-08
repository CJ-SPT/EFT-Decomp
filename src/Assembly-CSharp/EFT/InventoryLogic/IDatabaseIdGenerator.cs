// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200301B")]
public interface IDatabaseIdGenerator
{
    [Token(Token = "0x17002F2C")]
    MongoID NextId
    {
        [Token(Token = "0x60125A6")]
        get;
    }

    [Token(Token = "0x60125A7")]
    void RollBack();
}
