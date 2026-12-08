// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace BattlEye;

[Token(Token = "0x2000086")]
public struct CreateInstanceResult
{
    [Token(Token = "0x400032B")]
    [FieldOffset(Offset = "0x0")]
    public int LoadDllError;

    [Token(Token = "0x400032C")]
    [FieldOffset(Offset = "0x4")]
    public int LoadInitFuncError;

    [Token(Token = "0x400032D")]
    [FieldOffset(Offset = "0x8")]
    public int LoadGetVerFuncError;

    [Token(Token = "0x17000023")]
    public bool HasError
    {
        [Token(Token = "0x6000226")]
        [Address(RVA = "0x700240", Offset = "0x6FEC40", VA = "0x180700240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000226 token=0x6000226 RVA=0x700240"); }
    }

    [Token(Token = "0x6000227")]
    [Address(RVA = "0x700260", Offset = "0x6FEC60", VA = "0x180700260")]
    public string ToErrorString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000227 token=0x6000227 RVA=0x700260");
    }
}
