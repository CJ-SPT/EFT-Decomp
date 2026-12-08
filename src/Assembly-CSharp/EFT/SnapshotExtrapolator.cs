// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x2001ACE")]
public class SnapshotExtrapolator<T>
    where T : Snapshot
{
    [Token(Token = "0x4009C7F")]
    private const float MAXIMUM_DURATION = 0.25f;

    [Token(Token = "0x4009C80")]
    private const float MINIMUM_REMOTE_DURATION = 0.01f;

    [Token(Token = "0x4009C81")]
    [FieldOffset(Offset = "0x0")]
    private T[] _snapshots;

    [Token(Token = "0x4009C82")]
    [FieldOffset(Offset = "0x0")]
    private int _snapshotCount;

    [Token(Token = "0x600AF91")]
    public SnapshotExtrapolator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF91 token=0x600AF91 RVA=unavailable");
    }

    [Token(Token = "0x600AF92")]
    public void Add(T message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF92 token=0x600AF92 RVA=unavailable");
    }

    [Token(Token = "0x600AF93")]
    public bool TryExtrapolate(float localTime, Func<T, T, float, T> interpolateFunc, out T snapshot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF93 token=0x600AF93 RVA=unavailable");
    }
}
