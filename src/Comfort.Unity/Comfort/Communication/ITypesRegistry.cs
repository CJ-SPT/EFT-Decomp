// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Communication;

[Token(Token = "0x2000079")]
public interface ITypesRegistry
{
    [Token(Token = "0x17000042")]
    Type[] Categories
    {
        [Token(Token = "0x600026A")]
        get;
    }

    [Token(Token = "0x17000043")]
    int ProtocolCrc
    {
        [Token(Token = "0x600026B")]
        get;
    }

    [Token(Token = "0x17000044")]
    int ProtocolCheckSum
    {
        [Token(Token = "0x600026C")]
        get;
    }

    [Token(Token = "0x600026D")]
    long Identifier(Type type);

    [Token(Token = "0x600026E")]
    Type GetType(long id);
}
