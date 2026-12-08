// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000ACB")]
public sealed class AudioPoolBudgetScheduler
{
    [Token(Token = "0x400410D")]
    [FieldOffset(Offset = "0x10")]
    private int _roundRobinIndex;

    [Token(Token = "0x400410E")]
    [FieldOffset(Offset = "0x18")]
    private readonly IStopQueue _stopQueue;

    [Token(Token = "0x6004BCD")]
    [Address(RVA = "0x1E1EED0", Offset = "0x1E1D8D0", VA = "0x181E1EED0")]
    public void EnqueueStop(PooledBetterSourceHandle poolHandle, uint generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BCD token=0x6004BCD RVA=0x1E1EED0");
    }

    [Token(Token = "0x6004BCE")]
    [Address(RVA = "0x1E1F040", Offset = "0x1E1DA40", VA = "0x181E1F040")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BCE token=0x6004BCE RVA=0x1E1F040");
    }

    [Token(Token = "0x6004BCF")]
    [Address(RVA = "0x1E1F0A0", Offset = "0x1E1DAA0", VA = "0x181E1F0A0")]
    public void TickBudget(ISourceGroup[] groups, int maxStops, int maxDeactivate, int perGroupCap, double now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BCF token=0x6004BCF RVA=0x1E1F0A0");
    }

    [Token(Token = "0x6004BD0")]
    [Address(RVA = "0x1E1F1E0", Offset = "0x1E1DBE0", VA = "0x181E1F1E0")]
    public AudioPoolBudgetScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD0 token=0x6004BD0 RVA=0x1E1F1E0");
    }
}
