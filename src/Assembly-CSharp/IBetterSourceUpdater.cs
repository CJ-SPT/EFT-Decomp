// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000ADF")]
public interface IBetterSourceUpdater
{
    [Token(Token = "0x6004C93")]
    void RegisterUpdatable(BetterSource source);

    [Token(Token = "0x6004C94")]
    void UnregisterUpdatable(BetterSource source);

    [Token(Token = "0x6004C95")]
    void RegisterFader(BetterSource source);

    [Token(Token = "0x6004C96")]
    void UnregisterFader(BetterSource source);

    [Token(Token = "0x6004C97")]
    void Tick();

    [Token(Token = "0x6004C98")]
    void Clear();
}
