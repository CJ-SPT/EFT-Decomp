// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x2002797")]
public interface IMetricsCollector
{
    [Token(Token = "0x17002418")]
    bool Stopped
    {
        [Token(Token = "0x600F7BA")]
        get;
    }

    [Token(Token = "0x600F7BB")]
    void Start();

    [Token(Token = "0x600F7BC")]
    void Stop();

    [Token(Token = "0x600F7BD")]
    void LateUpdate();
}
