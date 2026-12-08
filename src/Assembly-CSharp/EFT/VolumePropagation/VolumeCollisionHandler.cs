// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002778")]
public class VolumeCollisionHandler
{
    [Token(Token = "0x400DD58")]
    private const int COLLIDER_BUFFER_SIZE = 8;

    [Token(Token = "0x400DD59")]
    private const int RAYCAST_BUFFER_SIZE = 8;

    [Token(Token = "0x400DD5A")]
    private const int DOOR_DISCOVERY_BUFFER_SIZE = 128;

    [Token(Token = "0x400DD5B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Collider[] _buffer;

    [Token(Token = "0x400DD5C")]
    [FieldOffset(Offset = "0x18")]
    private readonly Collider[] _doorDiscoveryBuffer;

    [Token(Token = "0x400DD5D")]
    [FieldOffset(Offset = "0x20")]
    private readonly RaycastHit[] _raycastHits;

    [Token(Token = "0x400DD5E")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Collider, Door> _doorCache;

    [Token(Token = "0x400DD5F")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<Collider, WindowBreaker> _windowCache;

    [Token(Token = "0x400DD60")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<Door> _doorDiscoveryDedup;

    [Token(Token = "0x400DD61")]
    [FieldOffset(Offset = "0x40")]
    private readonly LayerMask _doorLayerMask;

    [Token(Token = "0x400DD62")]
    [FieldOffset(Offset = "0x44")]
    private readonly LayerMask _geometryLayerMask;

    [Token(Token = "0x600F6D7")]
    [Address(RVA = "0xE2FF40", Offset = "0xE2E940", VA = "0x180E2FF40")]
    public bool Evaluate(
        Vector3 childWorldCenter,
        Vector3 parentWorldCenter,
        int gridX,
        int gridY,
        int gridZ,
        Vector3 sourcePosition,
        float unitSize,
        DoorVoxelTracker doorTracker,
        WindowBreakerTracker windowTracker,
        out Door doorHit,
        out WindowBreaker windowHit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6D7 token=0x600F6D7 RVA=0xE2FF40");
    }

    [Token(Token = "0x600F6D8")]
    [Address(RVA = "0xE30AC0", Offset = "0xE2F4C0", VA = "0x180E30AC0")]
    public void DiscoverDoorsInRadius(Vector3 center, float radius, DoorVoxelTracker doorTracker, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6D8 token=0x600F6D8 RVA=0xE30AC0");
    }

    [Token(Token = "0x600F6D9")]
    [Address(RVA = "0xE30E30", Offset = "0xE2F830", VA = "0x180E30E30")]
    private bool IsRayBlocked(
        Vector3 from,
        Vector3 to,
        float unitSize,
        int gridX,
        int gridY,
        int gridZ,
        Vector3 sourcePosition,
        DoorVoxelTracker doorTracker,
        WindowBreakerTracker windowTracker,
        out Door doorHit,
        out WindowBreaker windowHit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6D9 token=0x600F6D9 RVA=0xE30E30");
    }

    [Token(Token = "0x600F6DA")]
    [Address(RVA = "0xE315B0", Offset = "0xE2FFB0", VA = "0x180E315B0")]
    private void TryResolveDoorOrWindow(Collider col, ref Door door, ref WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6DA token=0x600F6DA RVA=0xE315B0");
    }

    [Token(Token = "0x600F6DB")]
    [Address(RVA = "0xE316D0", Offset = "0xE300D0", VA = "0x180E316D0")]
    private static bool IsDoorInMask(
        Door door,
        int gridX,
        int gridY,
        int gridZ,
        Vector3 sourcePosition,
        float unitSize,
        DoorVoxelTracker doorTracker
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6DB token=0x600F6DB RVA=0xE316D0");
    }

    [Token(Token = "0x600F6DC")]
    [Address(RVA = "0xE317D0", Offset = "0xE301D0", VA = "0x180E317D0")]
    private static bool IsWindowInMask(
        WindowBreaker window,
        int gridX,
        int gridY,
        int gridZ,
        Vector3 sourcePosition,
        float unitSize,
        WindowBreakerTracker windowTracker
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6DC token=0x600F6DC RVA=0xE317D0");
    }

    [Token(Token = "0x600F6DD")]
    [Address(RVA = "0xE31990", Offset = "0xE30390", VA = "0x180E31990")]
    private bool TryResolveDoor(Collider collider, out Door door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6DD token=0x600F6DD RVA=0xE31990");
    }

    [Token(Token = "0x600F6DE")]
    [Address(RVA = "0xE31C40", Offset = "0xE30640", VA = "0x180E31C40")]
    private bool TryResolveWindow(Collider collider, out WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6DE token=0x600F6DE RVA=0xE31C40");
    }

    [Token(Token = "0x600F6DF")]
    [Address(RVA = "0xE31ED0", Offset = "0xE308D0", VA = "0x180E31ED0")]
    private static bool IsDoorOpen(Door door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6DF token=0x600F6DF RVA=0xE31ED0");
    }

    [Token(Token = "0x600F6E0")]
    [Address(RVA = "0xE31F00", Offset = "0xE30900", VA = "0x180E31F00")]
    public VolumeCollisionHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6E0 token=0x600F6E0 RVA=0xE31F00");
    }
}
