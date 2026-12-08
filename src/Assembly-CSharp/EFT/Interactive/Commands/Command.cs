// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Interactive.Commands;

[Token(Token = "0x2003615")]
public class Command<T>
    where T : struct
{
    [Token(Token = "0x4011517")]
    [FieldOffset(Offset = "0x0")]
    private float _scheduleTime;

    [Token(Token = "0x4011518")]
    [FieldOffset(Offset = "0x0")]
    protected T DataValue;

    [Token(Token = "0x4011519")]
    [FieldOffset(Offset = "0x0")]
    protected bool IsScheduled;

    [Token(Token = "0x6014BF3")]
    public void Schedule(T data, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BF3 token=0x6014BF3 RVA=unavailable");
    }

    [Token(Token = "0x6014BF4")]
    protected bool Expired(float time, float lifeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BF4 token=0x6014BF4 RVA=unavailable");
    }

    [Token(Token = "0x6014BF5")]
    public Command()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BF5 token=0x6014BF5 RVA=unavailable");
    }
}
