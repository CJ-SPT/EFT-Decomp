// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.Utils;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200113F")]
public sealed class AudioRoomStorage
{
    [Token(Token = "0x2001140")]
    private sealed class RoomSizeThenIdComparer : IComparer<ISpatialAudioRoom>
    {
        [Token(Token = "0x60071C3")]
        [Address(RVA = "0x21D9110", Offset = "0x21D7B10", VA = "0x1821D9110", Slot = "4")]
        public int Compare(ISpatialAudioRoom x, ISpatialAudioRoom y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071C3 token=0x60071C3 RVA=0x21D9110");
        }

        [Token(Token = "0x60071C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RoomSizeThenIdComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071C4 token=0x60071C4 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40069AD")]
    private const short ALLOWED_PROPOSED_ROOMS = 5;

    [Token(Token = "0x40069AE")]
    private const float ROOM_EXPAND_MARGIN = 0.1f;

    [Token(Token = "0x40069AF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly RoomSizeThenIdComparer _roomSizeThenIdComparer;

    [Token(Token = "0x40069B0")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<SpatialAudioRoom> _validSpatialAudioRooms;

    [Token(Token = "0x40069B1")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<SpatialAudioRoom> _outdoorAudioRooms;

    [Token(Token = "0x40069B2")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<ISpatialAudioRoom, List<ISpatialAudioRoom>> _orderedConnections;

    [Token(Token = "0x40069B3")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<ISpatialAudioRoom> _proposedRooms;

    [Token(Token = "0x40069B4")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<ISpatialAudioRoom> _listenerCurrentIndoorRooms;

    [Token(Token = "0x40069B5")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<ISpatialAudioRoom> _listenerCurrentOutdoorRooms;

    [Token(Token = "0x40069B6")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<int, List<ISpatialAudioRoom>> _playerCurrentIndoorRooms;

    [Token(Token = "0x40069B7")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<int, List<ISpatialAudioRoom>> _playerCurrentOutdoorRooms;

    [Token(Token = "0x40069B8")]
    [FieldOffset(Offset = "0x50")]
    private readonly ISpatialAudioRoom _emptyRoom;

    [Token(Token = "0x40069B9")]
    [FieldOffset(Offset = "0x58")]
    private ISpatialAudioRoom _temporaryListenerRoomOverride;

    [Token(Token = "0x40069BA")]
    [FieldOffset(Offset = "0x60")]
    private EAudioRoomTypeMask _currentPlayerRoomTypeMask;

    [Token(Token = "0x40069BB")]
    [FieldOffset(Offset = "0x68")]
    private Octree<ISpatialAudioRoom> _roomOctree;

    [Token(Token = "0x40069BC")]
    [FieldOffset(Offset = "0x70")]
    private readonly List<ISpatialAudioRoom> _octreeCandidates;

    [Token(Token = "0x40069BD")]
    [FieldOffset(Offset = "0x78")]
    private readonly Dictionary<(int emitterId, int listenerId), RoomPair> _roomPairCache;

    [Token(Token = "0x40069BE")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsTemporaryListenerOverrideActive__BackingField;

    [Token(Token = "0x17001137")]
    public bool IsTemporaryListenerOverrideActive
    {
        [Token(Token = "0x600719D")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600719D nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsTemporaryListenerOverrideActive__BackingField;
        }
        [Token(Token = "0x600719E")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600719E nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsTemporaryListenerOverrideActive__BackingField = value;
        }
    }

    [Token(Token = "0x17001138")]
    public ISpatialAudioRoom ListenerCurrentRoom
    {
        [Token(Token = "0x600719F")]
        [Address(RVA = "0x21D3FA0", Offset = "0x21D29A0", VA = "0x1821D3FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600719F token=0x600719F RVA=0x21D3FA0"); }
    }

    [Token(Token = "0x17001139")]
    public int ListenerCurrentRoomID
    {
        [Token(Token = "0x60071A0")]
        [Address(RVA = "0x21D4060", Offset = "0x21D2A60", VA = "0x1821D4060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A0 token=0x60071A0 RVA=0x21D4060"); }
    }

    [Token(Token = "0x1700113A")]
    public int ListenerCurrentOutdoorRoomID
    {
        [Token(Token = "0x60071A1")]
        [Address(RVA = "0x21D40E0", Offset = "0x21D2AE0", VA = "0x1821D40E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A1 token=0x60071A1 RVA=0x21D40E0"); }
    }

    [Token(Token = "0x60071A2")]
    [Address(RVA = "0x21D4190", Offset = "0x21D2B90", VA = "0x1821D4190")]
    public AudioRoomStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A2 token=0x60071A2 RVA=0x21D4190");
    }

    [Token(Token = "0x60071A3")]
    [Address(RVA = "0x21D48B0", Offset = "0x21D32B0", VA = "0x1821D48B0")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A3 token=0x60071A3 RVA=0x21D48B0");
    }

    [Token(Token = "0x60071A4")]
    [Address(RVA = "0x21D4CF0", Offset = "0x21D36F0", VA = "0x1821D4CF0")]
    private void BuildOctree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A4 token=0x60071A4 RVA=0x21D4CF0");
    }

    [Token(Token = "0x60071A5")]
    [Address(RVA = "0x21D5450", Offset = "0x21D3E50", VA = "0x1821D5450")]
    public void AddPlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A5 token=0x60071A5 RVA=0x21D5450");
    }

    [Token(Token = "0x60071A6")]
    [Address(RVA = "0x21D5760", Offset = "0x21D4160", VA = "0x1821D5760")]
    private void AddListenerCurrentRoom(SpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A6 token=0x60071A6 RVA=0x21D5760");
    }

    [Token(Token = "0x60071A7")]
    [Address(RVA = "0x21D5890", Offset = "0x21D4290", VA = "0x1821D5890")]
    public void RemovePlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A7 token=0x60071A7 RVA=0x21D5890");
    }

    [Token(Token = "0x60071A8")]
    [Address(RVA = "0x21D5B70", Offset = "0x21D4570", VA = "0x1821D5B70")]
    private void RemoveListenerCurrentRoom(SpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A8 token=0x60071A8 RVA=0x21D5B70");
    }

    [Token(Token = "0x60071A9")]
    [Address(RVA = "0x21D5C80", Offset = "0x21D4680", VA = "0x1821D5C80")]
    private void InvokeMyPlayerRoomChangeEvent(EPlayerRoomInteractionState targetState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071A9 token=0x60071A9 RVA=0x21D5C80");
    }

    [Token(Token = "0x60071AA")]
    [Address(RVA = "0x21D5DC0", Offset = "0x21D47C0", VA = "0x1821D5DC0")]
    public ISpatialAudioRoom GetOtherPlayerCurrentRoom(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071AA token=0x60071AA RVA=0x21D5DC0");
    }

    [Token(Token = "0x60071AB")]
    [Address(RVA = "0x21D5EE0", Offset = "0x21D48E0", VA = "0x1821D5EE0")]
    public void GetPlayerRooms(int playerId, List<ISpatialAudioRoom> rooms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071AB token=0x60071AB RVA=0x21D5EE0");
    }

    [Token(Token = "0x60071AC")]
    private ISpatialAudioRoom FindProposedRoom<T>(List<T> roomsToCheck, Vector3 position)
        where T : class, ISpatialAudioRoom
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071AC token=0x60071AC RVA=unavailable");
    }

    [Token(Token = "0x60071AD")]
    [Address(RVA = "0x21D6020", Offset = "0x21D4A20", VA = "0x1821D6020")]
    private ISpatialAudioRoom FindProposedRoom(List<SpatialAudioRoom.RoomConnection> connectionsToCheck, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071AD token=0x60071AD RVA=0x21D6020");
    }

    [Token(Token = "0x60071AE")]
    [Address(RVA = "0x21D6280", Offset = "0x21D4C80", VA = "0x1821D6280")]
    private static ISpatialAudioRoom SelectSmallestByRoomSize(List<ISpatialAudioRoom> rooms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071AE token=0x60071AE RVA=0x21D6280");
    }

    [Token(Token = "0x60071AF")]
    [Address(RVA = "0x21D64D0", Offset = "0x21D4ED0", VA = "0x1821D64D0")]
    private bool CheckPositionInsideRoom(ISpatialAudioRoom room, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071AF token=0x60071AF RVA=0x21D64D0");
    }

    [Token(Token = "0x60071B0")]
    [Address(RVA = "0x21D67C0", Offset = "0x21D51C0", VA = "0x1821D67C0")]
    public ISpatialAudioRoom FindInitialRoomOptimized(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B0 token=0x60071B0 RVA=0x21D67C0");
    }

    [Token(Token = "0x60071B1")]
    [Address(RVA = "0x21D6F60", Offset = "0x21D5960", VA = "0x1821D6F60")]
    private bool ValidateProposedRooms(Vector3 sourcePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B1 token=0x60071B1 RVA=0x21D6F60");
    }

    [Token(Token = "0x60071B2")]
    [Address(RVA = "0x21D7090", Offset = "0x21D5A90", VA = "0x1821D7090")]
    public ISpatialAudioRoom FindActualCurrentRoom(ISpatialAudioRoom previouslyKnownRoom, in SourceBoundsCache sourceCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B2 token=0x60071B2 RVA=0x21D7090");
    }

    [Token(Token = "0x60071B3")]
    [Address(RVA = "0x21D75B0", Offset = "0x21D5FB0", VA = "0x1821D75B0")]
    private static bool TryIntersectRoomUsingColliderWorldBounds(ISpatialAudioRoom room, in Bounds sourceBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B3 token=0x60071B3 RVA=0x21D75B0");
    }

    [Token(Token = "0x60071B4")]
    [Address(RVA = "0x21D7790", Offset = "0x21D6190", VA = "0x1821D7790")]
    private bool CheckBoundsIntersectRoom(ISpatialAudioRoom room, in SourceBoundsCache sourceCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B4 token=0x60071B4 RVA=0x21D7790");
    }

    [Token(Token = "0x60071B5")]
    [Address(RVA = "0x21D7AF0", Offset = "0x21D64F0", VA = "0x1821D7AF0")]
    private ISpatialAudioRoom FindSmallestRoomRecursively(IReadOnlyList<ISpatialAudioRoom> proposedRooms, int roomsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B5 token=0x60071B5 RVA=0x21D7AF0");
    }

    [Token(Token = "0x60071B6")]
    [Address(RVA = "0x21D7C30", Offset = "0x21D6630", VA = "0x1821D7C30")]
    private ISpatialAudioRoom FindMinSizeRoom(ISpatialAudioRoom roomA, ISpatialAudioRoom roomB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B6 token=0x60071B6 RVA=0x21D7C30");
    }

    [Token(Token = "0x60071B7")]
    [Address(RVA = "0x21D7CC0", Offset = "0x21D66C0", VA = "0x1821D7CC0")]
    private void InsertRoomBySize(List<ISpatialAudioRoom> rooms, ISpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B7 token=0x60071B7 RVA=0x21D7CC0");
    }

    [Token(Token = "0x60071B8")]
    [Address(RVA = "0x21D7E70", Offset = "0x21D6870", VA = "0x1821D7E70")]
    public bool TryGetMatchingRoomPair(
        ISpatialAudioRoom emitterRoom,
        ISpatialAudioRoom listenerRoom,
        out RoomPair roomPair,
        out bool isReversed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B8 token=0x60071B8 RVA=0x21D7E70");
    }

    [Token(Token = "0x60071B9")]
    [Address(RVA = "0x21D8170", Offset = "0x21D6B70", VA = "0x1821D8170")]
    private void CheckValidRooms(List<SpatialAudioRoom> audioRooms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071B9 token=0x60071B9 RVA=0x21D8170");
    }

    [Token(Token = "0x60071BA")]
    [Address(RVA = "0x21D8330", Offset = "0x21D6D30", VA = "0x1821D8330")]
    private void FillData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071BA token=0x60071BA RVA=0x21D8330");
    }

    [Token(Token = "0x60071BB")]
    [Address(RVA = "0x21D84B0", Offset = "0x21D6EB0", VA = "0x1821D84B0")]
    private void FillOrderedConnection(SpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071BB token=0x60071BB RVA=0x21D84B0");
    }

    [Token(Token = "0x60071BC")]
    [Address(RVA = "0x21D86A0", Offset = "0x21D70A0", VA = "0x1821D86A0")]
    private static List<ISpatialAudioRoom> FindAllConnectedRooms(SpatialAudioRoom startingRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071BC token=0x60071BC RVA=0x21D86A0");
    }

    [Token(Token = "0x60071BD")]
    [Address(RVA = "0x21D8A30", Offset = "0x21D7430", VA = "0x1821D8A30")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071BD token=0x60071BD RVA=0x21D8A30");
    }

    [Token(Token = "0x60071BE")]
    [Address(RVA = "0x21D8BE0", Offset = "0x21D75E0", VA = "0x1821D8BE0")]
    public void Clear(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071BE token=0x60071BE RVA=0x21D8BE0");
    }

    [Token(Token = "0x60071BF")]
    [Address(RVA = "0x21D8C50", Offset = "0x21D7650", VA = "0x1821D8C50")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071BF token=0x60071BF RVA=0x21D8C50");
    }

    [Token(Token = "0x60071C0")]
    [Address(RVA = "0x21D8CE0", Offset = "0x21D76E0", VA = "0x1821D8CE0")]
    public void SetTemporaryListenerRoom(ISpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071C0 token=0x60071C0 RVA=0x21D8CE0");
    }

    [Token(Token = "0x60071C1")]
    [Address(RVA = "0x21D8EA0", Offset = "0x21D78A0", VA = "0x1821D8EA0")]
    public void ClearTemporaryListenerRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071C1 token=0x60071C1 RVA=0x21D8EA0");
    }

    [Token(Token = "0x60071C2")]
    [Address(RVA = "0x21D9060", Offset = "0x21D7A60", VA = "0x1821D9060")]
    static AudioRoomStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071C2 token=0x60071C2 RVA=0x21D9060");
    }
}
