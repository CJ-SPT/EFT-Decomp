// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Collections;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003D8")]
public interface IDataGraphicsBuffer<T>
    where T : struct
{
    [Token(Token = "0x17000953")]
    T Data
    {
        [Token(Token = "0x6001A06")]
        get;
        [Token(Token = "0x6001A07")]
        set;
    }

    [Token(Token = "0x6001A08")]
    NativeArray<T> Open();

    [Token(Token = "0x6001A09")]
    void Close();
}
