// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Audio.AudioCulling;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AD8")]
public sealed class BetterSourceFactory<T> : IPooledBetterSourceFactory<T>
    where T : BetterSource
{
    [Token(Token = "0x400419B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly AudioGroupPreset _preset;

    [Token(Token = "0x400419C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly GameObject _sourcePrefab;

    [Token(Token = "0x400419D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly AudioMixerGroup _mixerGroup;

    [Token(Token = "0x400419E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IBetterSourceUpdater _updater;

    [Token(Token = "0x400419F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IBetterSourceCulling _culling;

    [Token(Token = "0x40041A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly ISourceReleaseListener _sourceListener;

    [Token(Token = "0x6004C54")]
    public BetterSourceFactory(
        AudioGroupPreset preset,
        GameObject sourcePrefab,
        AudioMixerGroup mixerGroup,
        IBetterSourceUpdater updater,
        IBetterSourceCulling culling,
        [Optional] ISourceReleaseListener sourceListener
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C54 token=0x6004C54 RVA=unavailable");
    }

    [Token(Token = "0x6004C55")]
    public T InstantiateNewSource(bool spatialization = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C55 token=0x6004C55 RVA=unavailable");
    }
}
