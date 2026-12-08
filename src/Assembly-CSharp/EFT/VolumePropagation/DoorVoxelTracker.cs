// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x200276D")]
public sealed class DoorVoxelTracker
{
    [Token(Token = "0x400DD3C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Door, HashSet<long>> _doorVoxels;

    [Token(Token = "0x400DD3D")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<Door, HashSet<long>> _doorMasks;

    [Token(Token = "0x400DD3E")]
    [FieldOffset(Offset = "0x20")]
    private readonly Queue<DoorStateChange> _events;

    [Token(Token = "0x400DD3F")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<Door> _subscribed;

    [Token(Token = "0x170023CB")]
    public bool HasEvents
    {
        [Token(Token = "0x600F680")]
        [Address(RVA = "0xE2D730", Offset = "0xE2C130", VA = "0x180E2D730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F680 token=0x600F680 RVA=0xE2D730"); }
    }

    [Token(Token = "0x170023CC")]
    public IReadOnlyDictionary<Door, HashSet<long>> Masks
    {
        [Token(Token = "0x600F681")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F681 token=0x600F681 RVA=0x765DD0"); }
    }

    [Token(Token = "0x600F682")]
    [Address(RVA = "0xE2D780", Offset = "0xE2C180", VA = "0x180E2D780")]
    public bool TryRegisterIfInsideAnyDoor(int x, int y, int z, Door candidateDoor, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F682 token=0x600F682 RVA=0xE2D780");
    }

    [Token(Token = "0x600F683")]
    [Address(RVA = "0xE2D950", Offset = "0xE2C350", VA = "0x180E2D950")]
    public HashSet<long> CollectVoxelsInsideMask(Door door, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F683 token=0x600F683 RVA=0xE2D950");
    }

    [Token(Token = "0x600F684")]
    [Address(RVA = "0xE2DA80", Offset = "0xE2C480", VA = "0x180E2DA80")]
    public void RegisterVoxel(Door door, long packedPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F684 token=0x600F684 RVA=0xE2DA80");
    }

    [Token(Token = "0x600F685")]
    [Address(RVA = "0xE2DC70", Offset = "0xE2C670", VA = "0x180E2DC70")]
    public HashSet<long> GetVoxelsFor(Door door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F685 token=0x600F685 RVA=0xE2DC70");
    }

    [Token(Token = "0x600F686")]
    [Address(RVA = "0xE2DCF0", Offset = "0xE2C6F0", VA = "0x180E2DCF0")]
    public void EnsureTracked(Door door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F686 token=0x600F686 RVA=0xE2DCF0");
    }

    [Token(Token = "0x600F687")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
    public Queue<DoorStateChange> DequeueEvents()
    {
        // Reimplemented token=0x0600F687 nativeRVA=0x710A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._events;
    }

    [Token(Token = "0x600F688")]
    [Address(RVA = "0xE2DEA0", Offset = "0xE2C8A0", VA = "0x180E2DEA0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F688 token=0x600F688 RVA=0xE2DEA0");
    }

    [Token(Token = "0x600F689")]
    [Address(RVA = "0xE2E210", Offset = "0xE2CC10", VA = "0x180E2E210")]
    private void HandleDoorStateChanged(WorldInteractiveObject obj, EDoorState prev, EDoorState next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F689 token=0x600F689 RVA=0xE2E210");
    }

    [Token(Token = "0x600F68A")]
    [Address(RVA = "0xE2E390", Offset = "0xE2CD90", VA = "0x180E2E390")]
    private HashSet<long> GetOrBuildMask(Door door, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F68A token=0x600F68A RVA=0xE2E390");
    }

    [Token(Token = "0x600F68B")]
    [Address(RVA = "0xE2E4F0", Offset = "0xE2CEF0", VA = "0x180E2E4F0")]
    private static bool TryComputeClosedBounds(Door door, out Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F68B token=0x600F68B RVA=0xE2E4F0");
    }

    [Token(Token = "0x600F68C")]
    [Address(RVA = "0xE2ED70", Offset = "0xE2D770", VA = "0x180E2ED70")]
    public DoorVoxelTracker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F68C token=0x600F68C RVA=0xE2ED70");
    }
}
