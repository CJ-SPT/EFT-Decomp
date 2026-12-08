// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Trading;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Game;

[Token(Token = "0x200156E")]
public sealed class RaidDialogEntryController : IDisposable
{
    [Token(Token = "0x4008207")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, int> _occupantByPointId;

    [Token(Token = "0x4008208")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<string> m_PointOccupancyChanged;

    [Token(Token = "0x1700143E")]
    public static RaidDialogEntryController Instance
    {
        [Token(Token = "0x6008AC4")]
        [Address(RVA = "0x241FEF0", Offset = "0x241E8F0", VA = "0x18241FEF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AC4 token=0x6008AC4 RVA=0x241FEF0"); }
    }

    [Token(Token = "0x14000161")]
    public event Action<string> PointOccupancyChanged
    {
        [Token(Token = "0x6008AC5")]
        [Address(RVA = "0x241FF60", Offset = "0x241E960", VA = "0x18241FF60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AC5 token=0x6008AC5 RVA=0x241FF60"); }
        [Token(Token = "0x6008AC6")]
        [Address(RVA = "0x2420070", Offset = "0x241EA70", VA = "0x182420070")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AC6 token=0x6008AC6 RVA=0x2420070"); }
    }

    [Token(Token = "0x6008AC7")]
    [Address(RVA = "0x2420180", Offset = "0x241EB80", VA = "0x182420180")]
    public bool IsOccupiedByOther(string pointId, int myPlayerRaidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AC7 token=0x6008AC7 RVA=0x2420180");
    }

    [Token(Token = "0x6008AC8")]
    [Address(RVA = "0x2420240", Offset = "0x241EC40", VA = "0x182420240")]
    public void ApplyOccupancyState(string pointId, int occupantRaidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AC8 token=0x6008AC8 RVA=0x2420240");
    }

    [Token(Token = "0x6008AC9")]
    [Address(RVA = "0x2420310", Offset = "0x241ED10", VA = "0x182420310")]
    public void ApplyFullReconnectState(IReadOnlyList<(string pointId, int occupant)> entries)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008AC9 token=0x6008AC9 RVA=0x2420310");
    }

    [Token(Token = "0x6008ACA")]
    [Address(RVA = "0x24206A0", Offset = "0x241F0A0", VA = "0x1824206A0")]
    public bool TryClaimOffline(string pointId, int raidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ACA token=0x6008ACA RVA=0x24206A0");
    }

    [Token(Token = "0x6008ACB")]
    [Address(RVA = "0x24207D0", Offset = "0x241F1D0", VA = "0x1824207D0")]
    public void ReleaseOffline(string pointId, int raidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ACB token=0x6008ACB RVA=0x24207D0");
    }

    [Token(Token = "0x6008ACC")]
    [Address(RVA = "0x24208D0", Offset = "0x241F2D0", VA = "0x1824208D0")]
    public void InitAllEntryPointsOnLocation(IEnumerable<Trader> traders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ACC token=0x6008ACC RVA=0x24208D0");
    }

    [Token(Token = "0x6008ACD")]
    [Address(RVA = "0x2420B20", Offset = "0x241F520", VA = "0x182420B20", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ACD token=0x6008ACD RVA=0x2420B20");
    }

    [Token(Token = "0x6008ACE")]
    [Address(RVA = "0x2420BC0", Offset = "0x241F5C0", VA = "0x182420BC0")]
    public RaidDialogEntryController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008ACE token=0x6008ACE RVA=0x2420BC0");
    }
}
