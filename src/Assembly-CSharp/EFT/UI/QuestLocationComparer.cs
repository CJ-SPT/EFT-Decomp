// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Quests;
using Il2CppDummyDll;
using JsonType;

namespace EFT.UI;

[Token(Token = "0x2003B1A")]
public sealed class QuestLocationComparer : IComparer<Quest>
{
    [Token(Token = "0x401311F")]
    private const string ANY_LOCATION_KEY = "any";

    [Token(Token = "0x4013120")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _locationId;

    [Token(Token = "0x4013121")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, LocationSettings.Location> _allLocations;

    [Token(Token = "0x4013122")]
    [FieldOffset(Offset = "0x20")]
    private readonly bool _checkNull;

    [Token(Token = "0x6016828")]
    [Address(RVA = "0x1168F90", Offset = "0x1167990", VA = "0x181168F90")]
    public QuestLocationComparer(string locationId, Dictionary<string, LocationSettings.Location> locations, bool checkNull = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016828 token=0x6016828 RVA=0x1168F90");
    }

    [Token(Token = "0x6016829")]
    [Address(RVA = "0x1673E20", Offset = "0x1672820", VA = "0x181673E20", Slot = "4")]
    public int Compare(Quest x, Quest y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016829 token=0x6016829 RVA=0x1673E20");
    }
}
