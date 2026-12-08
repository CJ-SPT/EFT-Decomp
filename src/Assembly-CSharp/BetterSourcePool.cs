// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio;
using CommonAssets.Scripts.Utils;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000ADE")]
public class BetterSourcePool<TSource> : IBetterSourcePool<TSource>, IAudioEngineResetListener
    where TSource : BetterSource
{
    [Token(Token = "0x40041A9")]
    [FieldOffset(Offset = "0x0")]
    private readonly AudioGroupPreset.AudioGroupPoolSettings _poolSettings;

    [Token(Token = "0x40041AA")]
    [FieldOffset(Offset = "0x0")]
    private readonly AudioGroupPreset _preset;

    [Token(Token = "0x40041AB")]
    [FieldOffset(Offset = "0x0")]
    private readonly IPooledBetterSourceFactory<TSource> _sourceFactory;

    [Token(Token = "0x40041AC")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _createSpatialization;

    [Token(Token = "0x40041AD")]
    [FieldOffset(Offset = "0x0")]
    private readonly Stack<TSource> _cold;

    [Token(Token = "0x40041AE")]
    [FieldOffset(Offset = "0x0")]
    private readonly Stack<TSource> _hot;

    [Token(Token = "0x40041AF")]
    [FieldOffset(Offset = "0x0")]
    private readonly ExpiringRingBuffer<TSource> _warmBuffer;

    [Token(Token = "0x40041B0")]
    [FieldOffset(Offset = "0x0")]
    private readonly Queue<TSource> _pendingDeactivate;

    [Token(Token = "0x40041B1")]
    [FieldOffset(Offset = "0x0")]
    private int _inUseCount;

    [Token(Token = "0x40041B2")]
    [FieldOffset(Offset = "0x0")]
    private readonly HashSet<TSource> _activeSources;

    [Token(Token = "0x6004C81")]
    public BetterSourcePool(AudioGroupPreset preset, IPooledBetterSourceFactory<TSource> sourceFactory, bool createSpatialization = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C81 token=0x6004C81 RVA=unavailable");
    }

    [Token(Token = "0x6004C82")]
    private void PushCold(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C82 token=0x6004C82 RVA=unavailable");
    }

    [Token(Token = "0x6004C83")]
    private void PushHot(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C83 token=0x6004C83 RVA=unavailable");
    }

    [Token(Token = "0x6004C84")]
    public void Prewarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C84 token=0x6004C84 RVA=unavailable");
    }

    [Token(Token = "0x6004C85")]
    public BetterSource Borrow(bool activate, bool needUpdate, bool useHotPool = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C85 token=0x6004C85 RVA=unavailable");
    }

    [Token(Token = "0x6004C86")]
    public void Release(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C86 token=0x6004C86 RVA=unavailable");
    }

    [Token(Token = "0x6004C87")]
    public int ExpireWarmEntries(int budget, double now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C87 token=0x6004C87 RVA=unavailable");
    }

    [Token(Token = "0x6004C88")]
    public int DeactivatePending(int budget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C88 token=0x6004C88 RVA=unavailable");
    }

    [Token(Token = "0x6004C89")]
    public int TickBudget(int perGroupBudget, double now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C89 token=0x6004C89 RVA=unavailable");
    }

    [Token(Token = "0x6004C8A")]
    public int GetInUseCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C8A token=0x6004C8A RVA=unavailable");
    }

    [Token(Token = "0x6004C8B")]
    private void CleanupAndMoveToCold(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C8B token=0x6004C8B RVA=unavailable");
    }

    [Token(Token = "0x6004C8C")]
    public void ClearAllPendingAndWarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C8C token=0x6004C8C RVA=unavailable");
    }

    [Token(Token = "0x6004C8D")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C8D token=0x6004C8D RVA=unavailable");
    }

    [Token(Token = "0x6004C8E")]
    public void StopAndReleaseAllActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C8E token=0x6004C8E RVA=unavailable");
    }

    [Token(Token = "0x6004C8F")]
    private bool TryPutToHotPool(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C8F token=0x6004C8F RVA=unavailable");
    }

    [Token(Token = "0x6004C90")]
    private void PutToWarmBuffer(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C90 token=0x6004C90 RVA=unavailable");
    }

    [Token(Token = "0x6004C91")]
    private void PutToColdPool(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C91 token=0x6004C91 RVA=unavailable");
    }

    [Token(Token = "0x6004C92")]
    private void ResetTransform(TSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C92 token=0x6004C92 RVA=unavailable");
    }
}
