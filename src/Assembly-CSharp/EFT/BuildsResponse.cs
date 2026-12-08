// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Builds;
using EFT.UI.Builds;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F3B")]
public sealed class BuildsResponse
{
    [Token(Token = "0x400B6DA")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("weaponBuilds")]
    public List<WeaponBuild> WeaponBuilds;

    [Token(Token = "0x400B6DB")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("equipmentBuilds")]
    public List<EquipmentBuild> EquipmentBuilds;

    [Token(Token = "0x400B6DC")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("magazineBuilds")]
    public List<MagPreset> MagBuilds;

    [Token(Token = "0x600CA54")]
    [Address(RVA = "0xA97850", Offset = "0xA96250", VA = "0x180A97850")]
    public BuildsResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA54 token=0x600CA54 RVA=0xA97850");
    }
}
