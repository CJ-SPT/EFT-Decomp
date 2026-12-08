// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000015")]
public class BadValueLogTracker<T> : IDisposable
    where T : IComparable<T>
{
    [Token(Token = "0x4000044")]
    [FieldOffset(Offset = "0x0")]
    private AbstractLogger _logger;

    [Token(Token = "0x4000045")]
    [FieldOffset(Offset = "0x0")]
    private string _logType;

    [Token(Token = "0x4000046")]
    [FieldOffset(Offset = "0x0")]
    private string _logTypeValue;

    [Token(Token = "0x4000047")]
    [FieldOffset(Offset = "0x0")]
    private T _badValue;

    [Token(Token = "0x4000048")]
    [FieldOffset(Offset = "0x0")]
    private int _count;

    [Token(Token = "0x4000049")]
    [FieldOffset(Offset = "0x0")]
    private float _startTime;

    [Token(Token = "0x400004A")]
    [FieldOffset(Offset = "0x0")]
    private T _maxBadValue;

    [Token(Token = "0x6000068")]
    public BadValueLogTracker(AbstractLogger logger, string logType, string logTypeValue, T badValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000068 token=0x6000068 RVA=unavailable");
    }

    [Token(Token = "0x6000069")]
    public void Check(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=unavailable");
    }

    [Token(Token = "0x600006A")]
    private void TryToPrintLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=unavailable");
    }

    [Token(Token = "0x600006B")]
    private void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=unavailable");
    }

    [Token(Token = "0x600006C")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=unavailable");
    }
}
