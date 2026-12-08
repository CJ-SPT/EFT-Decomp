// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002785")]
public sealed class WindowBreakerTracker
{
    [Token(Token = "0x400DDB7")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<WindowBreaker, HashSet<long>> _windowVoxels;

    [Token(Token = "0x400DDB8")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<WindowBreaker, HashSet<long>> _windowMasks;

    [Token(Token = "0x400DDB9")]
    [FieldOffset(Offset = "0x20")]
    private readonly Queue<WindowBreaker> _events;

    [Token(Token = "0x400DDBA")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<WindowBreaker> _subscribed;

    [Token(Token = "0x1700240B")]
    public bool HasEvents
    {
        [Token(Token = "0x600F75F")]
        [Address(RVA = "0xE3DC00", Offset = "0xE3C600", VA = "0x180E3DC00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F75F token=0x600F75F RVA=0xE3DC00"); }
    }

    [Token(Token = "0x1700240C")]
    public IReadOnlyDictionary<WindowBreaker, HashSet<long>> Masks
    {
        [Token(Token = "0x600F760")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F760 token=0x600F760 RVA=0x765DD0"); }
    }

    [Token(Token = "0x600F761")]
    [Address(RVA = "0xE3DC50", Offset = "0xE3C650", VA = "0x180E3DC50")]
    public bool TryRegisterIfInsideWindow(int x, int y, int z, WindowBreaker candidate, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F761 token=0x600F761 RVA=0xE3DC50");
    }

    [Token(Token = "0x600F762")]
    [Address(RVA = "0xE3DF10", Offset = "0xE3C910", VA = "0x180E3DF10")]
    public HashSet<long> GetVoxelsFor(WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F762 token=0x600F762 RVA=0xE3DF10");
    }

    [Token(Token = "0x600F763")]
    [Address(RVA = "0xE3DF90", Offset = "0xE3C990", VA = "0x180E3DF90")]
    public bool IsInsideMask(WindowBreaker window, int x, int y, int z, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F763 token=0x600F763 RVA=0xE3DF90");
    }

    [Token(Token = "0x600F764")]
    [Address(RVA = "0xE3E120", Offset = "0xE3CB20", VA = "0x180E3E120")]
    public void EnsureTracked(WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F764 token=0x600F764 RVA=0xE3E120");
    }

    [Token(Token = "0x600F765")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
    public Queue<WindowBreaker> DequeueEvents()
    {
        // Reimplemented token=0x0600F765 nativeRVA=0x710A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._events;
    }

    [Token(Token = "0x600F766")]
    [Address(RVA = "0xE3E3B0", Offset = "0xE3CDB0", VA = "0x180E3E3B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F766 token=0x600F766 RVA=0xE3E3B0");
    }

    [Token(Token = "0x600F767")]
    [Address(RVA = "0xE3E720", Offset = "0xE3D120", VA = "0x180E3E720")]
    private void HandleBroken(WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F767 token=0x600F767 RVA=0xE3E720");
    }

    [Token(Token = "0x600F768")]
    [Address(RVA = "0xE3E780", Offset = "0xE3D180", VA = "0x180E3E780")]
    private HashSet<long> GetOrBuildMask(WindowBreaker window, Vector3 sourcePosition, float unitSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F768 token=0x600F768 RVA=0xE3E780");
    }

    [Token(Token = "0x600F769")]
    [Address(RVA = "0xE3E930", Offset = "0xE3D330", VA = "0x180E3E930")]
    private static bool TryGetWindowBounds(WindowBreaker window, out Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F769 token=0x600F769 RVA=0xE3E930");
    }

    [Token(Token = "0x600F76A")]
    [Address(RVA = "0xE3E990", Offset = "0xE3D390", VA = "0x180E3E990")]
    public WindowBreakerTracker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F76A token=0x600F76A RVA=0xE3E990");
    }
}
