// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001147")]
[Flags]
public enum EAudioRoomTypeMask
{
    [Token(Token = "0x40069EA")]
    None = 0,

    [Token(Token = "0x40069EB")]
    OutdoorGeneric = 1,

    [Token(Token = "0x40069EC")]
    OutdoorVehicle = 2,

    [Token(Token = "0x40069ED")]
    IndoorGeneric = 4,

    [Token(Token = "0x40069EE")]
    IndoorIsolated = 8,

    [Token(Token = "0x40069EF")]
    IndoorVehicle = 0x10,

    [Token(Token = "0x40069F0")]
    IndoorStairs = 0x20,

    [Token(Token = "0x40069F1")]
    OutdoorCommon = 0x40,

    [Token(Token = "0x40069F2")]
    IndoorBasement = 0x80,

    [Token(Token = "0x40069F3")]
    IndoorTransparent = 0x100,

    [Token(Token = "0x40069F4")]
    IndoorMetalThin = 0x200,

    [Token(Token = "0x40069F5")]
    IndoorWoodThick = 0x400,

    [Token(Token = "0x40069F6")]
    IndoorBrick = 0x800,

    [Token(Token = "0x40069F7")]
    IndoorConcrete = 0x1000,

    [Token(Token = "0x40069F8")]
    IndoorPlasterBoard = 0x2000,

    [Token(Token = "0x40069F9")]
    IndoorWoodThin = 0x4000,

    [Token(Token = "0x40069FA")]
    IndoorFabric = 0x8000,

    [Token(Token = "0x40069FB")]
    IndoorMetalThick = 0x10000,

    [Token(Token = "0x40069FC")]
    Outdoor = OutdoorGeneric | OutdoorVehicle | OutdoorCommon,

    [Token(Token = "0x40069FD")]
    Indoor =
        IndoorGeneric
        | IndoorIsolated
        | IndoorVehicle
        | IndoorStairs
        | IndoorBasement
        | IndoorTransparent
        | IndoorMetalThin
        | IndoorWoodThick
        | IndoorBrick
        | IndoorConcrete
        | IndoorPlasterBoard
        | IndoorWoodThin
        | IndoorFabric
        | IndoorMetalThick,

    [Token(Token = "0x40069FE")]
    Isolated = 0x88,
}
