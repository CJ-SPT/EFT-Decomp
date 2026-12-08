// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.BackendSettings;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Weapons;

[Token(Token = "0x20010DF")]
public sealed class DynamicBetterSourcePool : IBetterSourceCustomPool, IDisposable
{
    [Token(Token = "0x40067C5")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<BetterSource> _sources;

    [Token(Token = "0x40067C6")]
    [FieldOffset(Offset = "0x18")]
    private readonly BetterAudio.AudioSourceGroupType _targetGroupType;

    [Token(Token = "0x40067C7")]
    [FieldOffset(Offset = "0x20")]
    private readonly IAudioSourceFactory _factory;

    [Token(Token = "0x40067C8")]
    [FieldOffset(Offset = "0x28")]
    private readonly IOcclusionService _occlusionService;

    [Token(Token = "0x40067C9")]
    [FieldOffset(Offset = "0x30")]
    private readonly int _maxPoolSize;

    [Token(Token = "0x40067CA")]
    [FieldOffset(Offset = "0x34")]
    private readonly int _minPoolSize;

    [Token(Token = "0x40067CB")]
    [FieldOffset(Offset = "0x38")]
    private int _currentIndex;

    [Token(Token = "0x40067CC")]
    [FieldOffset(Offset = "0x3C")]
    private bool _isDisposed;

    [Token(Token = "0x40067CD")]
    [FieldOffset(Offset = "0x3D")]
    private readonly bool _isFirstPerson;

    [Token(Token = "0x170010EC")]
    public int PoolSize
    {
        [Token(Token = "0x6006F34")]
        [Address(RVA = "0x21B1490", Offset = "0x21AFE90", VA = "0x1821B1490", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F34 token=0x6006F34 RVA=0x21B1490"); }
    }

    [Token(Token = "0x6006F33")]
    [Address(RVA = "0x21B12B0", Offset = "0x21AFCB0", VA = "0x1821B12B0")]
    public DynamicBetterSourcePool(
        BetterAudio.AudioSourceGroupType sourceGroupType,
        ClientAudioWeaponSettings.WeaponPoolSettings poolSettings,
        IAudioSourceFactory factory,
        IOcclusionService occlusionService,
        bool isFirstPerson
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F33 token=0x6006F33 RVA=0x21B12B0");
    }

    [Token(Token = "0x6006F35")]
    [Address(RVA = "0x21B14E0", Offset = "0x21AFEE0", VA = "0x1821B14E0", Slot = "5")]
    public void Resize(int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F35 token=0x6006F35 RVA=0x21B14E0");
    }

    [Token(Token = "0x6006F36")]
    [Address(RVA = "0x21B1810", Offset = "0x21B0210", VA = "0x1821B1810", Slot = "6")]
    public BetterSource Borrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F36 token=0x6006F36 RVA=0x21B1810");
    }

    [Token(Token = "0x6006F37")]
    [Address(RVA = "0x21B1B20", Offset = "0x21B0520", VA = "0x1821B1B20", Slot = "8")]
    public void TrackPosition(Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F37 token=0x6006F37 RVA=0x21B1B20");
    }

    [Token(Token = "0x6006F38")]
    [Address(RVA = "0x21B1CC0", Offset = "0x21B06C0", VA = "0x1821B1CC0", Slot = "9")]
    public void RegisterOcclusionPlayer(BaseSoundPlayer.IObserverToPlayerBridge playerBridge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F38 token=0x6006F38 RVA=0x21B1CC0");
    }

    [Token(Token = "0x6006F39")]
    [Address(RVA = "0x21B1D20", Offset = "0x21B0720", VA = "0x1821B1D20", Slot = "10")]
    public void ProcessOcclusion(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F39 token=0x6006F39 RVA=0x21B1D20");
    }

    [Token(Token = "0x6006F3A")]
    [Address(RVA = "0x21B1E20", Offset = "0x21B0820", VA = "0x1821B1E20")]
    private static void PrepareBorrowedSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F3A token=0x6006F3A RVA=0x21B1E20");
    }

    [Token(Token = "0x6006F3B")]
    [Address(RVA = "0x21B1EB0", Offset = "0x21B08B0", VA = "0x1821B1EB0", Slot = "7")]
    public void Release(bool softStop = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F3B token=0x6006F3B RVA=0x21B1EB0");
    }

    [Token(Token = "0x6006F3C")]
    [Address(RVA = "0x21B2180", Offset = "0x21B0B80", VA = "0x1821B2180")]
    private void ReleaseSource(BetterSource source, double dspTime, bool softStop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F3C token=0x6006F3C RVA=0x21B2180");
    }

    [Token(Token = "0x6006F3D")]
    [Address(RVA = "0x21B22E0", Offset = "0x21B0CE0", VA = "0x1821B22E0", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F3D token=0x6006F3D RVA=0x21B22E0");
    }
}
