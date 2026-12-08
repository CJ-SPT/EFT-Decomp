// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000014")]
public interface ICheckResult
{
    [Token(Token = "0x1700000D")]
    TimeSpan ElapsedTime
    {
        [Token(Token = "0x6000040")]
        get;
    }

    [Token(Token = "0x1700000E")]
    Exception Exception
    {
        [Token(Token = "0x6000041")]
        get;
    }
}
