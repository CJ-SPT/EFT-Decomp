// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.ArtilleryShelling;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001762")]
public sealed class ArtilleryShellingGlobalSettings
{
    [Token(Token = "0x4008BE0")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("ProjectileExplosionParams")]
    public ArtilleryProjectileExplosionParams ProjectileExplosionParams;

    [Token(Token = "0x4008BE1")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ArtilleryMapsConfigs")]
    public Dictionary<string, ArtilleryShellingMapConfiguration> ArtilleryMapsConfigs;

    [Token(Token = "0x4008BE2")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("MaxCalledShellingCount")]
    public int MaxCalledShellingCount;

    [Token(Token = "0x6009838")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ArtilleryShellingGlobalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009838 token=0x6009838 RVA=0x6C2000");
    }
}
