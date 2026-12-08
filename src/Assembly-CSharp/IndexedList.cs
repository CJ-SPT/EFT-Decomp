// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000EDF")]
public class IndexedList<T> : IDisposable
{
    [Token(Token = "0x4005C53")]
    [FieldOffset(Offset = "0x0")]
    private T[] _data;

    [Token(Token = "0x4005C54")]
    [FieldOffset(Offset = "0x0")]
    private int _used;

    [Token(Token = "0x4005C55")]
    [FieldOffset(Offset = "0x0")]
    private Queue<int> _freeIndices;

    [Token(Token = "0x4005C56")]
    [FieldOffset(Offset = "0x0")]
    private List<int> _activeSpheresIndices;

    [Token(Token = "0x17000F9A")]
    public int Count
    {
        [Token(Token = "0x6006528")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006528 token=0x6006528 RVA=unavailable"); }
    }

    [Token(Token = "0x17000F9B")]
    public T[] Data
    {
        [Token(Token = "0x600652A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600652A token=0x600652A RVA=unavailable"); }
    }

    [Token(Token = "0x17000F9C")]
    public int Used
    {
        [Token(Token = "0x600652B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600652B token=0x600652B RVA=unavailable"); }
    }

    [Token(Token = "0x17000F9D")]
    public List<int> ActiveIndexes
    {
        [Token(Token = "0x600652C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600652C token=0x600652C RVA=unavailable"); }
    }

    [Token(Token = "0x17000F9E")]
    public T this[int index]
    {
        [Token(Token = "0x600652D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600652D token=0x600652D RVA=unavailable"); }
        [Token(Token = "0x600652E")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600652E token=0x600652E RVA=unavailable"); }
    }

    [Token(Token = "0x6006526")]
    public IndexedList(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006526 token=0x6006526 RVA=unavailable");
    }

    [Token(Token = "0x6006527")]
    public int Add(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006527 token=0x6006527 RVA=unavailable");
    }

    [Token(Token = "0x6006529")]
    public int Index(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006529 token=0x6006529 RVA=unavailable");
    }

    [Token(Token = "0x600652F")]
    public T GetDataByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600652F token=0x600652F RVA=unavailable");
    }

    [Token(Token = "0x6006530")]
    public void SetDataByIndex(int index, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006530 token=0x6006530 RVA=unavailable");
    }

    [Token(Token = "0x6006531")]
    public void Remove(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006531 token=0x6006531 RVA=unavailable");
    }

    [Token(Token = "0x6006532")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006532 token=0x6006532 RVA=unavailable");
    }
}
