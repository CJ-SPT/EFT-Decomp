// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.SpatialSystem.Data;
using EFT.DataProviding;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001148")]
public class OutdoorPortalsDataContainer : IDataContainer
{
    [Token(Token = "0x2001149")]
    public readonly struct NeighborRoomInfo
    {
        [Token(Token = "0x4006A06")]
        [FieldOffset(Offset = "0x0")]
        public readonly short roomID;

        [Token(Token = "0x4006A07")]
        [FieldOffset(Offset = "0x8")]
        public readonly BaseSpatialAudioPortal[] connectingPortals;

        [Token(Token = "0x6007212")]
        [Address(RVA = "0x21DE140", Offset = "0x21DCB40", VA = "0x1821DE140")]
        public NeighborRoomInfo(short roomID, BaseSpatialAudioPortal[] connectingPortals)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007212 token=0x6007212 RVA=0x21DE140");
        }
    }

    [Token(Token = "0x40069FF")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<int, List<BaseSpatialAudioPortal>> _outPortalsByOutRoomID;

    [Token(Token = "0x4006A00")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, Dictionary<int, BaseSpatialAudioPortal>> _outPortalsDictByOutRoomID;

    [Token(Token = "0x4006A01")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, PortalData[]> _outPortalDataByOutRoomID;

    [Token(Token = "0x4006A02")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, short[]> _indoorRoomsIdsByOutRoomID;

    [Token(Token = "0x4006A03")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<short> _containedIndoorRooms;

    [Token(Token = "0x4006A04")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<int, Dictionary<int, int>> _portalIndexesByID;

    [Token(Token = "0x4006A05")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<short, NeighborRoomInfo[]> _neighborRoomInfoByRoomID;

    [Token(Token = "0x6007202")]
    [Address(RVA = "0x21DB7B0", Offset = "0x21DA1B0", VA = "0x1821DB7B0")]
    public void FillData(List<SpatialAudioRoom> audioRooms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007202 token=0x6007202 RVA=0x21DB7B0");
    }

    [Token(Token = "0x6007203")]
    [Address(RVA = "0x21DB940", Offset = "0x21DA340", VA = "0x1821DB940")]
    public bool TryGetPortalsByRelativeOutdoorRoomID(int roomID, out List<BaseSpatialAudioPortal> portals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007203 token=0x6007203 RVA=0x21DB940");
    }

    [Token(Token = "0x6007204")]
    [Address(RVA = "0x21DB9B0", Offset = "0x21DA3B0", VA = "0x1821DB9B0")]
    public bool TryGetOutdoorPortalData(int roomID, out PortalData[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007204 token=0x6007204 RVA=0x21DB9B0");
    }

    [Token(Token = "0x6007205")]
    [Address(RVA = "0x21DBA20", Offset = "0x21DA420", VA = "0x1821DBA20")]
    public bool TryGetIndoorRoomsIdsByOutRoomID(int roomID, out short[] ids)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007205 token=0x6007205 RVA=0x21DBA20");
    }

    [Token(Token = "0x6007206")]
    [Address(RVA = "0x21DBA90", Offset = "0x21DA490", VA = "0x1821DBA90")]
    public bool FillOpenNeighborRoomIDs(short roomID, List<short> output)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007206 token=0x6007206 RVA=0x21DBA90");
    }

    [Token(Token = "0x6007207")]
    [Address(RVA = "0x21DBCD0", Offset = "0x21DA6D0", VA = "0x1821DBCD0")]
    public bool TryUpdateConcretePortalData(int portalID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007207 token=0x6007207 RVA=0x21DBCD0");
    }

    [Token(Token = "0x6007208")]
    [Address(RVA = "0x21DC040", Offset = "0x21DAA40", VA = "0x1821DC040")]
    public void FullUpdatePortalsData(int outRoomID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007208 token=0x6007208 RVA=0x21DC040");
    }

    [Token(Token = "0x6007209")]
    [Address(RVA = "0x21DC210", Offset = "0x21DAC10", VA = "0x1821DC210")]
    private void FillPortalsDataByRelativeOutdoor(SpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007209 token=0x6007209 RVA=0x21DC210");
    }

    [Token(Token = "0x600720A")]
    [Address(RVA = "0x21DC630", Offset = "0x21DB030", VA = "0x1821DC630")]
    private void ProcessConnection(int rootRoomID, SpatialAudioRoom.RoomConnection connection, ref int portalIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600720A token=0x600720A RVA=0x21DC630");
    }

    [Token(Token = "0x600720B")]
    [Address(RVA = "0x21DC710", Offset = "0x21DB110", VA = "0x1821DC710")]
    private bool TryAddPortal(int roomID, BaseSpatialAudioPortal portal, int portalIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600720B token=0x600720B RVA=0x21DC710");
    }

    [Token(Token = "0x600720C")]
    [Address(RVA = "0x21DCBD0", Offset = "0x21DB5D0", VA = "0x1821DCBD0")]
    private void FillOutdoorPortalsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600720C token=0x600720C RVA=0x21DCBD0");
    }

    [Token(Token = "0x600720D")]
    [Address(RVA = "0x21DD0F0", Offset = "0x21DBAF0", VA = "0x1821DD0F0")]
    private void FindPortalRelatedIndoorRooms(BaseSpatialAudioPortal portal, short startIndex, int outRoomID, out short indoorRoomsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600720D token=0x600720D RVA=0x21DD0F0");
    }

    [Token(Token = "0x600720E")]
    [Address(RVA = "0x21DD4E0", Offset = "0x21DBEE0", VA = "0x1821DD4E0")]
    private short[] ResizeIndoorRoomsArray(int outRoomID, int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600720E token=0x600720E RVA=0x21DD4E0");
    }

    [Token(Token = "0x600720F")]
    [Address(RVA = "0x21DD690", Offset = "0x21DC090", VA = "0x1821DD690")]
    private PortalData CreatePortalData(BaseSpatialAudioPortal portal, short startIndex, short indoorRoomsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600720F token=0x600720F RVA=0x21DD690");
    }

    [Token(Token = "0x6007210")]
    [Address(RVA = "0x21DD800", Offset = "0x21DC200", VA = "0x1821DD800")]
    private void PrecomputeRoomNeighbors(List<SpatialAudioRoom> audioRooms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007210 token=0x6007210 RVA=0x21DD800");
    }

    [Token(Token = "0x6007211")]
    [Address(RVA = "0x21DDD90", Offset = "0x21DC790", VA = "0x1821DDD90")]
    public OutdoorPortalsDataContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007211 token=0x6007211 RVA=0x21DDD90");
    }
}
