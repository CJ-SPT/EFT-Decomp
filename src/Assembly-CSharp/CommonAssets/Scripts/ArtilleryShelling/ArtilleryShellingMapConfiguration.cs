// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling;

[Serializable]
[Token(Token = "0x2001620")]
public struct ArtilleryShellingMapConfiguration
{
    [Token(Token = "0x40084B2")]
    [FieldOffset(Offset = "0x0")]
    public bool PlanedShellingOn;

    [Token(Token = "0x40084B3")]
    [FieldOffset(Offset = "0x4")]
    public float InitShellingTimer;

    [Token(Token = "0x40084B4")]
    [FieldOffset(Offset = "0x8")]
    public float InitCalledShellingTime;

    [Token(Token = "0x40084B5")]
    [FieldOffset(Offset = "0xC")]
    public float BeforeShellingSignalTime;

    [Token(Token = "0x40084B6")]
    [FieldOffset(Offset = "0x10")]
    public int ShellingCount;

    [Token(Token = "0x40084B7")]
    [FieldOffset(Offset = "0x14")]
    public int ZonesInShelling;

    [Token(Token = "0x40084B8")]
    [FieldOffset(Offset = "0x18")]
    public bool NewZonesForEachShelling;

    [Token(Token = "0x40084B9")]
    [FieldOffset(Offset = "0x20")]
    public ArtilleryShellingZone[] ShellingZones;

    [Token(Token = "0x40084BA")]
    [FieldOffset(Offset = "0x28")]
    public ArtilleryBrigade[] Brigades;

    [Token(Token = "0x40084BB")]
    [FieldOffset(Offset = "0x30")]
    public Vector2 PauseBetweenShellings;

    [Token(Token = "0x40084BC")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("ArtilleryShellingAirDropSettings")]
    public ArtilleryShellingAirDropSettings ArtilleryShellingAirDropSettings;
}
