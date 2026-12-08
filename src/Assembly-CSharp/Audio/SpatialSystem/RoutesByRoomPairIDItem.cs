// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x2001143")]
public struct RoutesByRoomPairIDItem
{
	[Token(Token = "0x40069C3")]
	[FieldOffset(Offset = "0x0")]
	public uint roomPairID;

	[Token(Token = "0x40069C4")]
	[FieldOffset(Offset = "0x8")]
	public AudioRouteData[] routesData;
}
