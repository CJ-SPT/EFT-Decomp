// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x200277C")]
public sealed class VolumeNetSink : IVolumeNetSink
{
    [Token(Token = "0x200277D")]
    private struct DeltaSlice
    {
        [Token(Token = "0x400DD6E")]
        [FieldOffset(Offset = "0x0")]
        public int SourceId;

        [Token(Token = "0x400DD6F")]
        [FieldOffset(Offset = "0x8")]
        public IReadOnlyList<VoxelUnit> Source;

        [Token(Token = "0x400DD70")]
        [FieldOffset(Offset = "0x10")]
        public int FromIndex;

        [Token(Token = "0x400DD71")]
        [FieldOffset(Offset = "0x14")]
        public int Count;
    }

    [Token(Token = "0x400DD6A")]
    public const int MAX_VOXELS_PER_DRAIN = 256;

    [Token(Token = "0x400DD6B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Queue<VolumetricSystemSourceSpawnPacket> _spawnQueue;

    [Token(Token = "0x400DD6C")]
    [FieldOffset(Offset = "0x18")]
    private readonly Queue<VolumetricSystemSourceRemovePacket> _removeQueue;

    [Token(Token = "0x400DD6D")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<DeltaSlice> _pendingDeltas;

    [Token(Token = "0x600F6E3")]
    [Address(RVA = "0xE32A60", Offset = "0xE31460", VA = "0x180E32A60", Slot = "4")]
    public void EnqueueSpawn(int sourceId, Vector3 position, byte presetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E3 token=0x600F6E3 RVA=0xE32A60");
    }

    [Token(Token = "0x600F6E4")]
    [Address(RVA = "0xE32B30", Offset = "0xE31530", VA = "0x180E32B30", Slot = "5")]
    public void EnqueueRemove(int sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E4 token=0x600F6E4 RVA=0xE32B30");
    }

    [Token(Token = "0x600F6E5")]
    [Address(RVA = "0xE32B90", Offset = "0xE31590", VA = "0x180E32B90", Slot = "6")]
    public void EnqueueDelta(int sourceId, IReadOnlyList<VoxelUnit> renderable, int fromIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E5 token=0x600F6E5 RVA=0xE32B90");
    }

    [Token(Token = "0x600F6E6")]
    [Address(RVA = "0xE32CA0", Offset = "0xE316A0", VA = "0x180E32CA0")]
    public void DrainInto(ref GameWorldPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E6 token=0x600F6E6 RVA=0xE32CA0");
    }

    [Token(Token = "0x600F6E7")]
    [Address(RVA = "0xE33310", Offset = "0xE31D10", VA = "0x180E33310")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E7 token=0x600F6E7 RVA=0xE33310");
    }

    [Token(Token = "0x600F6E8")]
    [Address(RVA = "0xE333D0", Offset = "0xE31DD0", VA = "0x180E333D0")]
    public VolumeNetSink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E8 token=0x600F6E8 RVA=0xE333D0");
    }
}
