// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Collections;

[Token(Token = "0x2000E5F")]
public interface IDataGraphicsBuffer<T>
    where T : struct
{
    [Token(Token = "0x17000F03")]
    T Data
    {
        [Token(Token = "0x600619A")]
        get;
        [Token(Token = "0x600619B")]
        set;
    }

    [Token(Token = "0x600619C")]
    NativeArray<T> Open();

    [Token(Token = "0x600619D")]
    void Close();
}
