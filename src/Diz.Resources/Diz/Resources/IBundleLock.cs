// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Diz.Resources;

[Token(Token = "0x2000005")]
public interface IBundleLock
{
    [Token(Token = "0x17000003")]
    bool IsLocked
    {
        [Token(Token = "0x6000005")]
        get;
    }

    [Token(Token = "0x6000006")]
    void Lock();

    [Token(Token = "0x6000007")]
    void Unlock();
}
