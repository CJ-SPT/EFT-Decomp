// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace LibraryLoader;

[Token(Token = "0x2000006")]
public readonly struct GetFuncResult<T>
    where T : class
{
    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x0")]
    public readonly int ErrorCode;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x0")]
    public readonly T FuncDelegate;

    [Token(Token = "0x17000003")]
    public bool HasError
    {
        [Token(Token = "0x6000008")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=unavailable"); }
    }

    [Token(Token = "0x6000007")]
    public GetFuncResult(Delegate funcDelegate, int errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=unavailable");
    }
}
