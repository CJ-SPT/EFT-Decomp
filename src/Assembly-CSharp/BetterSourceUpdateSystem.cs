// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AE0")]
public sealed class BetterSourceUpdateSystem : IBetterSourceUpdater
{
    [Token(Token = "0x40041B3")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<BetterSource> _updatableSourcesList;

    [Token(Token = "0x40041B4")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<EntityId, int> _updatableSourcesMap;

    [Token(Token = "0x40041B5")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<BetterSource> _fadingSourcesList;

    [Token(Token = "0x40041B6")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<EntityId, int> _fadingSourcesMap;

    [Token(Token = "0x40041B7")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<EntityId> _updatablesPendingRemove;

    [Token(Token = "0x40041B8")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<EntityId> _fadersPendingRemove;

    [Token(Token = "0x6004C99")]
    [Address(RVA = "0x1E2E120", Offset = "0x1E2CB20", VA = "0x181E2E120", Slot = "4")]
    public void RegisterUpdatable(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C99 token=0x6004C99 RVA=0x1E2E120");
    }

    [Token(Token = "0x6004C9A")]
    [Address(RVA = "0x1E2E280", Offset = "0x1E2CC80", VA = "0x181E2E280", Slot = "5")]
    public void UnregisterUpdatable(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C9A token=0x6004C9A RVA=0x1E2E280");
    }

    [Token(Token = "0x6004C9B")]
    [Address(RVA = "0x1E2E340", Offset = "0x1E2CD40", VA = "0x181E2E340", Slot = "6")]
    public void RegisterFader(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C9B token=0x6004C9B RVA=0x1E2E340");
    }

    [Token(Token = "0x6004C9C")]
    [Address(RVA = "0x1E2E4A0", Offset = "0x1E2CEA0", VA = "0x181E2E4A0", Slot = "7")]
    public void UnregisterFader(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C9C token=0x6004C9C RVA=0x1E2E4A0");
    }

    [Token(Token = "0x6004C9D")]
    [Address(RVA = "0x1E2E560", Offset = "0x1E2CF60", VA = "0x181E2E560", Slot = "8")]
    public void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C9D token=0x6004C9D RVA=0x1E2E560");
    }

    [Token(Token = "0x6004C9E")]
    [Address(RVA = "0x1E2E7D0", Offset = "0x1E2D1D0", VA = "0x181E2E7D0", Slot = "9")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C9E token=0x6004C9E RVA=0x1E2E7D0");
    }

    [Token(Token = "0x6004C9F")]
    [Address(RVA = "0x1E2E8C0", Offset = "0x1E2D2C0", VA = "0x181E2E8C0")]
    private void ProcessPendingRemovals(HashSet<EntityId> pendingIds, List<BetterSource> sourceList, Dictionary<EntityId, int> sourceMap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C9F token=0x6004C9F RVA=0x1E2E8C0");
    }

    [Token(Token = "0x6004CA0")]
    [Address(RVA = "0x1E2EC80", Offset = "0x1E2D680", VA = "0x181E2EC80")]
    public BetterSourceUpdateSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CA0 token=0x6004CA0 RVA=0x1E2EC80");
    }
}
