// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem.Data;
using EFT.DataProviding;
using Il2CppDummyDll;
using Unity.Collections;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001168")]
public class SpatialAudioDataContainer : IDataContainer, IDisposable
{
    [Token(Token = "0x2001169")]
    private struct RouteRange
    {
        [Token(Token = "0x4006AE8")]
        [FieldOffset(Offset = "0x0")]
        public int startIndex;

        [Token(Token = "0x4006AE9")]
        [FieldOffset(Offset = "0x4")]
        public int endExclusive;

        [Token(Token = "0x17001171")]
        public int Count
        {
            [Token(Token = "0x60072F2")]
            [Address(RVA = "0x21F2120", Offset = "0x21F0B20", VA = "0x1821F2120")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F2 token=0x60072F2 RVA=0x21F2120"); }
        }
    }

    [Token(Token = "0x200116A")]
    private struct PendingRoutes
    {
        [Token(Token = "0x4006AEA")]
        [FieldOffset(Offset = "0x0")]
        public uint roomPairID;

        [Token(Token = "0x4006AEB")]
        [FieldOffset(Offset = "0x8")]
        public AudioRouteData[] data;
    }

    [Token(Token = "0x4006AD5")]
    [FieldOffset(Offset = "0x10")]
    public LocationBakeSettings bakeSettings;

    [Token(Token = "0x4006AD6")]
    [FieldOffset(Offset = "0x18")]
    public uint roomPairMaxRoutesCapacity;

    [Token(Token = "0x4006AD7")]
    [FieldOffset(Offset = "0x1C")]
    public uint roomPairMaxPortalsCapacity;

    [Token(Token = "0x4006AD8")]
    [FieldOffset(Offset = "0x20")]
    private readonly PortalDataBufferService _portalDataBufferService;

    [Token(Token = "0x4006AD9")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<PendingRoutes> _pendingRoutes;

    [Token(Token = "0x4006ADA")]
    [FieldOffset(Offset = "0x30")]
    private NativeArray<AudioRouteData> _allRoutesData;

    [Token(Token = "0x4006ADB")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<uint, RouteRange> _routesRangesByPair;

    [Token(Token = "0x4006ADC")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<short, RoomPair.AudioPortalData> _portalsDataByID;

    [Token(Token = "0x4006ADD")]
    [FieldOffset(Offset = "0x50")]
    private NativeArray<int> _allRoutesPortalIndices;

    [Token(Token = "0x4006ADE")]
    [FieldOffset(Offset = "0x60")]
    private readonly Dictionary<uint, RouteRange> _portalRangesByPair;

    [Token(Token = "0x4006ADF")]
    [FieldOffset(Offset = "0x68")]
    private Dictionary<(short emitterId, short listenerId), RoomPair> _roomPairIndex;

    [Token(Token = "0x4006AE0")]
    [FieldOffset(Offset = "0x70")]
    private bool _isDisposed;

    [Token(Token = "0x4006AE1")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly Dictionary<short, BaseSpatialAudioPortal> PortalsByID__BackingField;

    [Token(Token = "0x4006AE2")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly Dictionary<string, BaseSpatialAudioPortal> InteractivePortalsByID__BackingField;

    [Token(Token = "0x4006AE3")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly Dictionary<short, SpatialAudioRoom> RoomsByID__BackingField;

    [Token(Token = "0x4006AE4")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private BaseSpatialAudioPortal[] ScenePortals__BackingField;

    [Token(Token = "0x4006AE5")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private SpatialAudioRoom[] SceneRooms__BackingField;

    [Token(Token = "0x4006AE6")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly Dictionary<uint, RoomPair> RoomPairsByID__BackingField;

    [Token(Token = "0x4006AE7")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly Dictionary<short, RoomPair[]> RelevantRoomPairsByRoomID__BackingField;

    [Token(Token = "0x17001165")]
    public bool IsDisposed
    {
        [Token(Token = "0x60072D0")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        get
        {
            // Reimplemented token=0x060072D0 nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isDisposed;
        }
    }

    [Token(Token = "0x17001166")]
    public Dictionary<short, BaseSpatialAudioPortal> PortalsByID
    {
        [Token(Token = "0x60072D1")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D1 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PortalsByID__BackingField;
        }
    }

    [Token(Token = "0x17001167")]
    public Dictionary<string, BaseSpatialAudioPortal> InteractivePortalsByID
    {
        [Token(Token = "0x60072D2")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D2 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractivePortalsByID__BackingField;
        }
    }

    [Token(Token = "0x17001168")]
    public Dictionary<short, SpatialAudioRoom> RoomsByID
    {
        [Token(Token = "0x60072D3")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D3 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RoomsByID__BackingField;
        }
    }

    [Token(Token = "0x17001169")]
    public BaseSpatialAudioPortal[] ScenePortals
    {
        [Token(Token = "0x60072D4")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D4 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScenePortals__BackingField;
        }
        [Token(Token = "0x60072D5")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072D5 token=0x60072D5 RVA=0x722A40"); }
    }

    [Token(Token = "0x1700116A")]
    public SpatialAudioRoom[] SceneRooms
    {
        [Token(Token = "0x60072D6")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D6 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SceneRooms__BackingField;
        }
        [Token(Token = "0x60072D7")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072D7 token=0x60072D7 RVA=0x722AA0"); }
    }

    [Token(Token = "0x1700116B")]
    public Dictionary<uint, RoomPair> RoomPairsByID
    {
        [Token(Token = "0x60072D8")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D8 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RoomPairsByID__BackingField;
        }
    }

    [Token(Token = "0x1700116C")]
    public Dictionary<short, RoomPair[]> RelevantRoomPairsByRoomID
    {
        [Token(Token = "0x60072D9")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060072D9 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RelevantRoomPairsByRoomID__BackingField;
        }
    }

    [Token(Token = "0x1700116D")]
    public int RoutesDataCount
    {
        [Token(Token = "0x60072DA")]
        [Address(RVA = "0x21EE400", Offset = "0x21ECE00", VA = "0x1821EE400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072DA token=0x60072DA RVA=0x21EE400"); }
    }

    [Token(Token = "0x1700116E")]
    public NativeList<RoomPair.AudioPortalData> StaticPortalDataList
    {
        [Token(Token = "0x60072DB")]
        [Address(RVA = "0x21EE450", Offset = "0x21ECE50", VA = "0x1821EE450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072DB token=0x60072DB RVA=0x21EE450"); }
    }

    [Token(Token = "0x1700116F")]
    public bool HasPendingPortalUpdates
    {
        [Token(Token = "0x60072DC")]
        [Address(RVA = "0x21EE480", Offset = "0x21ECE80", VA = "0x1821EE480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072DC token=0x60072DC RVA=0x21EE480"); }
    }

    [Token(Token = "0x17001170")]
    public IReadOnlyDictionary<(short emitterId, short listenerId), RoomPair> RoomPairIndex
    {
        [Token(Token = "0x60072DD")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072DD token=0x60072DD RVA=0x722830"); }
    }

    [Token(Token = "0x60072DE")]
    [Address(RVA = "0x21EE4F0", Offset = "0x21ECEF0", VA = "0x1821EE4F0")]
    public void LoadSceneObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072DE token=0x60072DE RVA=0x21EE4F0");
    }

    [Token(Token = "0x60072DF")]
    [Address(RVA = "0x21EEC10", Offset = "0x21ED610", VA = "0x1821EEC10")]
    public bool TryAddStaticPortalData(BaseSpatialAudioPortal portal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072DF token=0x60072DF RVA=0x21EEC10");
    }

    [Token(Token = "0x60072E0")]
    [Address(RVA = "0x21EEDF0", Offset = "0x21ED7F0", VA = "0x1821EEDF0")]
    public void AddStaticPortalData(BaseSpatialAudioPortal portal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E0 token=0x60072E0 RVA=0x21EEDF0");
    }

    [Token(Token = "0x60072E1")]
    [Address(RVA = "0x21EEE00", Offset = "0x21ED800", VA = "0x1821EEE00")]
    public bool TryGetPortalById(short id, out BaseSpatialAudioPortal portal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E1 token=0x60072E1 RVA=0x21EEE00");
    }

    [Token(Token = "0x60072E2")]
    [Address(RVA = "0x21EEE70", Offset = "0x21ED870", VA = "0x1821EEE70")]
    public bool TryGetInteractivePortalById(string id, out BaseSpatialAudioPortal portal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E2 token=0x60072E2 RVA=0x21EEE70");
    }

    [Token(Token = "0x60072E3")]
    [Address(RVA = "0x21EEEE0", Offset = "0x21ED8E0", VA = "0x1821EEEE0")]
    public bool TryGetRoutesData(uint roomPairID, out NativeArray<AudioRouteData> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E3 token=0x60072E3 RVA=0x21EEEE0");
    }

    [Token(Token = "0x60072E4")]
    [Address(RVA = "0x21EF020", Offset = "0x21EDA20", VA = "0x1821EF020")]
    public void AddRoutesData(uint roomPairID, AudioRouteData[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E4 token=0x60072E4 RVA=0x21EF020");
    }

    [Token(Token = "0x60072E5")]
    [Address(RVA = "0x21EF0F0", Offset = "0x21EDAF0", VA = "0x1821EF0F0")]
    public void UpdatePortalData(
        short portalID,
        BaseSpatialAudioPortal.PortalState portalState,
        float closureLevel,
        float depth,
        float traversalCost
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E5 token=0x60072E5 RVA=0x21EF0F0");
    }

    [Token(Token = "0x60072E6")]
    [Address(RVA = "0x21EF120", Offset = "0x21EDB20", VA = "0x1821EF120")]
    public void UpdateInitialPortalsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E6 token=0x60072E6 RVA=0x21EF120");
    }

    [Token(Token = "0x60072E7")]
    [Address(RVA = "0x21EF420", Offset = "0x21EDE20", VA = "0x1821EF420")]
    private bool TryCreatePortalData(BaseSpatialAudioPortal portal, out RoomPair.AudioPortalData portalData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E7 token=0x60072E7 RVA=0x21EF420");
    }

    [Token(Token = "0x60072E8")]
    [Address(RVA = "0x21EFD10", Offset = "0x21EE710", VA = "0x1821EFD10")]
    private void UpdatePortalDataInternal(short portalID, float closureLevel, float depth, float traversalCost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E8 token=0x60072E8 RVA=0x21EFD10");
    }

    [Token(Token = "0x60072E9")]
    [Address(RVA = "0x21F0100", Offset = "0x21EEB00", VA = "0x1821F0100")]
    public void FinalizeRoutesData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072E9 token=0x60072E9 RVA=0x21F0100");
    }

    [Token(Token = "0x60072EA")]
    [Address(RVA = "0x21F06C0", Offset = "0x21EF0C0", VA = "0x1821F06C0")]
    public void FinalizePortalIndicesData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072EA token=0x60072EA RVA=0x21F06C0");
    }

    [Token(Token = "0x60072EB")]
    [Address(RVA = "0x21F0DA0", Offset = "0x21EF7A0", VA = "0x1821F0DA0")]
    public bool TryGetPortalIndicesData(uint roomPairID, out NativeArray<int> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072EB token=0x60072EB RVA=0x21F0DA0");
    }

    [Token(Token = "0x60072EC")]
    [Address(RVA = "0x21F0EE0", Offset = "0x21EF8E0", VA = "0x1821F0EE0")]
    public void SwapPortalBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072EC token=0x60072EC RVA=0x21F0EE0");
    }

    [Token(Token = "0x60072ED")]
    [Address(RVA = "0x21F0F50", Offset = "0x21EF950", VA = "0x1821F0F50")]
    public void ClearBakeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072ED token=0x60072ED RVA=0x21F0F50");
    }

    [Token(Token = "0x60072EE")]
    [Address(RVA = "0x21F1180", Offset = "0x21EFB80", VA = "0x1821F1180")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072EE token=0x60072EE RVA=0x21F1180");
    }

    [Token(Token = "0x60072EF")]
    [Address(RVA = "0x21F1550", Offset = "0x21EFF50", VA = "0x1821F1550")]
    public void BuildRoomPairIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072EF token=0x60072EF RVA=0x21F1550");
    }

    [Token(Token = "0x60072F0")]
    [Address(RVA = "0x21F19E0", Offset = "0x21F03E0", VA = "0x1821F19E0", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F0 token=0x60072F0 RVA=0x21F19E0");
    }

    [Token(Token = "0x60072F1")]
    [Address(RVA = "0x21F1A80", Offset = "0x21F0480", VA = "0x1821F1A80")]
    public SpatialAudioDataContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F1 token=0x60072F1 RVA=0x21F1A80");
    }
}
