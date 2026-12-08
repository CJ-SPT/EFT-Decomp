// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001176")]
public class InteractiveObjectOccluder : IDisposable
{
    [Token(Token = "0x4006B22")]
    [FieldOffset(Offset = "0x10")]
    private readonly SpatialAudioSystem _audioSystem;

    [Token(Token = "0x4006B23")]
    [FieldOffset(Offset = "0x18")]
    private Action _unsubOnDispose;

    [Token(Token = "0x6007329")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public InteractiveObjectOccluder(SpatialAudioSystem audioSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007329 token=0x6007329 RVA=0x700780");
    }

    [Token(Token = "0x600732A")]
    [Address(RVA = "0x21F7410", Offset = "0x21F5E10", VA = "0x1821F7410")]
    private void OcclusionRequestEventHandler(AudioOcclusionRequestEvent requestEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600732A token=0x600732A RVA=0x21F7410");
    }

    [Token(Token = "0x600732B")]
    [Address(RVA = "0x21F79B0", Offset = "0x21F63B0", VA = "0x1821F79B0")]
    public bool CheckOcclusion(string targetID, BetterSource source, Vector3 position, EOcclusionTest test)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600732B token=0x600732B RVA=0x21F79B0");
    }

    [Token(Token = "0x600732C")]
    [Address(RVA = "0x17737B0", Offset = "0x17721B0", VA = "0x1817737B0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600732C token=0x600732C RVA=0x17737B0");
    }
}
