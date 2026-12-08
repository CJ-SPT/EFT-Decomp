// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x2001144")]
public class SerializableAudioRoutesBakeData
{
    [Token(Token = "0x40069C5")]
    [FieldOffset(Offset = "0x10")]
    public RoomPairItem[] RoomPairsItems;

    [Token(Token = "0x40069C6")]
    [FieldOffset(Offset = "0x18")]
    public RoutesAwareRoomItem[] RoutesAwareRoomItems;

    [Token(Token = "0x40069C7")]
    [FieldOffset(Offset = "0x20")]
    public RoutesByRoomPairIDItem[] RoutesByRoomPairIDItems;

    [Token(Token = "0x40069C8")]
    [FieldOffset(Offset = "0x28")]
    public LocationBakeSettings BakeSettings;

    [Token(Token = "0x40069C9")]
    [FieldOffset(Offset = "0x30")]
    public uint RoomPairMaxRoutesCapacity;

    [Token(Token = "0x40069CA")]
    [FieldOffset(Offset = "0x34")]
    public uint RoomPairMaxPortalsCapacity;

    [Token(Token = "0x60071C5")]
    [Address(RVA = "0x21D9230", Offset = "0x21D7C30", VA = "0x1821D9230")]
    public SerializableAudioRoutesBakeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060071C5 token=0x60071C5 RVA=0x21D9230");
    }
}
