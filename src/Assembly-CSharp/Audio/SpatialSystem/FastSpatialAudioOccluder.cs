// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001173")]
public class FastSpatialAudioOccluder : SpatialAudioOccluder
{
    [Token(Token = "0x4006B21")]
    [FieldOffset(Offset = "0x70")]
    private readonly AbstractSpatialAudioCalculator _obstructionCalculator;

    [Token(Token = "0x6007320")]
    [Address(RVA = "0x21F7050", Offset = "0x21F5A50", VA = "0x1821F7050")]
    public FastSpatialAudioOccluder(
        SpatialAudioSystem audioSystem,
        Transform listenerTransform,
        AbstractSpatialAudioCalculator obstructionCalculator,
        AbstractLogger logger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007320 token=0x6007320 RVA=0x21F7050");
    }

    [Token(Token = "0x6007321")]
    [Address(RVA = "0x21F70D0", Offset = "0x21F5AD0", VA = "0x1821F70D0", Slot = "13")]
    protected override void OnUpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007321 token=0x6007321 RVA=0x21F70D0");
    }

    [Token(Token = "0x6007322")]
    [Address(RVA = "0x21F7380", Offset = "0x21F5D80", VA = "0x1821F7380", Slot = "19")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007322 token=0x6007322 RVA=0x21F7380");
    }
}
