// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001FDE")]
public interface IInventoryWarning
{
    [Token(Token = "0x17001DCC")]
    int ErrorCode
    {
        [Token(Token = "0x600CD7E")]
        get;
    }

    [Token(Token = "0x600CD7F")]
    bool TryGetMessage(out string header, out string description);
}
