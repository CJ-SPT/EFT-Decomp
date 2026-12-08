// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Weapons;

[Token(Token = "0x20010E0")]
public interface IBetterSourceCustomPool : IDisposable
{
    [Token(Token = "0x170010ED")]
    int PoolSize
    {
        [Token(Token = "0x6006F3E")]
        get;
    }

    [Token(Token = "0x6006F3F")]
    void Resize(int newSize);

    [Token(Token = "0x6006F40")]
    BetterSource Borrow();

    [Token(Token = "0x6006F41")]
    void Release(bool softStop = true);

    [Token(Token = "0x6006F42")]
    void TrackPosition(Transform parent);

    [Token(Token = "0x6006F43")]
    void RegisterOcclusionPlayer(BaseSoundPlayer.IObserverToPlayerBridge playerBridge);

    [Token(Token = "0x6006F44")]
    void ProcessOcclusion(BetterSource source);
}
