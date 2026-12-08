// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000AC9")]
public sealed class AudioStopQueue : IStopQueue
{
    [Token(Token = "0x2000ACA")]
    private struct StopRequest
    {
        [Token(Token = "0x400410B")]
        [FieldOffset(Offset = "0x0")]
        public PooledBetterSourceHandle poolHandle;

        [Token(Token = "0x400410C")]
        [FieldOffset(Offset = "0x8")]
        public uint generation;
    }

    [Token(Token = "0x400410A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Queue<StopRequest> _queue;

    [Token(Token = "0x6004BC9")]
    [Address(RVA = "0x1E1E6B0", Offset = "0x1E1D0B0", VA = "0x181E1E6B0", Slot = "4")]
    public void Enqueue(PooledBetterSourceHandle poolHandle, uint generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BC9 token=0x6004BC9 RVA=0x1E1E6B0");
    }

    [Token(Token = "0x6004BCA")]
    [Address(RVA = "0x1E1E820", Offset = "0x1E1D220", VA = "0x181E1E820", Slot = "5")]
    public int Process(int maxStops)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BCA token=0x6004BCA RVA=0x1E1E820");
    }

    [Token(Token = "0x6004BCB")]
    [Address(RVA = "0x1E1EB00", Offset = "0x1E1D500", VA = "0x181E1EB00", Slot = "6")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BCB token=0x6004BCB RVA=0x1E1EB00");
    }

    [Token(Token = "0x6004BCC")]
    [Address(RVA = "0x1E1EDA0", Offset = "0x1E1D7A0", VA = "0x181E1EDA0")]
    public AudioStopQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BCC token=0x6004BCC RVA=0x1E1EDA0");
    }
}
