// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio;
using Audio.AudioCulling;
using Audio.AuxiliaryAudioUtils;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000ADA")]
public sealed class BetterSourceGroup<T> : ISourceGroup, IAudioEngineResetListener, ISourceReleaseListener
    where T : BetterSource
{
    [Token(Token = "0x40041A1")]
    [FieldOffset(Offset = "0x0")]
    private readonly IBetterSourcePool<T> _pool;

    [Token(Token = "0x40041A2")]
    [FieldOffset(Offset = "0x0")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x40041A3")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly AudioGroupPreset Preset__BackingField;

    [Token(Token = "0x40041A4")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private AudioMixerGroup MixerGroup__BackingField;

    [Token(Token = "0x17000BE9")]
    public AudioGroupPreset Preset
    {
        [Token(Token = "0x6004C65")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C65 token=0x6004C65 RVA=unavailable"); }
    }

    [Token(Token = "0x17000BEA")]
    public AudioMixerGroup MixerGroup
    {
        [Token(Token = "0x6004C66")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C66 token=0x6004C66 RVA=unavailable"); }
        [Token(Token = "0x6004C67")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C67 token=0x6004C67 RVA=unavailable"); }
    }

    [Token(Token = "0x6004C64")]
    public BetterSourceGroup(
        AudioMixerGroup mixerGroup,
        GameObject prefab,
        AudioGroupPreset preset,
        IBetterSourceUpdater updater,
        IBetterSourceCulling culling,
        bool spatialize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C64 token=0x6004C64 RVA=unavailable");
    }

    [Token(Token = "0x6004C68")]
    public BetterSource BorrowSource(bool activateSource = true, bool needUpdate = true, bool useHotPool = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C68 token=0x6004C68 RVA=unavailable");
    }

    [Token(Token = "0x6004C69")]
    public int CalculatePriority(float distanceToListener, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C69 token=0x6004C69 RVA=unavailable");
    }

    [Token(Token = "0x6004C6A")]
    public int CalculatePrioritySq(float sqrDistanceToListener, float sqrMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C6A token=0x6004C6A RVA=unavailable");
    }

    [Token(Token = "0x6004C6B")]
    public void Release(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C6B token=0x6004C6B RVA=unavailable");
    }

    [Token(Token = "0x6004C6C")]
    public void OnSourceReleased(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C6C token=0x6004C6C RVA=unavailable");
    }

    [Token(Token = "0x6004C6D")]
    public int DeactivatePending(int budget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C6D token=0x6004C6D RVA=unavailable");
    }

    [Token(Token = "0x6004C6E")]
    public int ExpireWarmEntries(int budget, double nowDspTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C6E token=0x6004C6E RVA=unavailable");
    }

    [Token(Token = "0x6004C6F")]
    public int TickBudget(int perGroupBudget, double nowDspTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C6F token=0x6004C6F RVA=unavailable");
    }

    [Token(Token = "0x6004C70")]
    public float GetPoolUsagePercent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C70 token=0x6004C70 RVA=unavailable");
    }

    [Token(Token = "0x6004C71")]
    public int GetPoolInUseSourcesCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C71 token=0x6004C71 RVA=unavailable");
    }

    [Token(Token = "0x6004C72")]
    public void StopAndReleaseAllActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C72 token=0x6004C72 RVA=unavailable");
    }

    [Token(Token = "0x6004C73")]
    public void ClearAllPendingAndWarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C73 token=0x6004C73 RVA=unavailable");
    }

    [Token(Token = "0x6004C74")]
    public void OnAudioEngineReset(double dspOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C74 token=0x6004C74 RVA=unavailable");
    }
}
