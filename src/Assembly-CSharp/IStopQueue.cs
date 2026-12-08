// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000AC8")]
public interface IStopQueue
{
    [Token(Token = "0x6004BC6")]
    void Enqueue(PooledBetterSourceHandle poolHandle, uint generation);

    [Token(Token = "0x6004BC7")]
    int Process(int maxStops);

    [Token(Token = "0x6004BC8")]
    void Clear();
}
