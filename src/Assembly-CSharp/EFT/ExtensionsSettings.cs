// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001779")]
public sealed class ExtensionsSettings
{
    [Token(Token = "0x4008C56")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Enabled")]
    public readonly bool Enabled;

    [Token(Token = "0x4008C57")]
    [FieldOffset(Offset = "0x11")]
    [JsonProperty("Maintenance")]
    public readonly bool Maintenance;

    [Token(Token = "0x4008C58")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ApparelUrl")]
    public readonly string ApparelUrl;

    [Token(Token = "0x4008C59")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("PveUrl")]
    public readonly string PveUrl;

    [Token(Token = "0x4008C5A")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("BattlePassUrl")]
    public readonly string BattlePassUrl;

    [Token(Token = "0x4008C5B")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("StashRowsUrl")]
    public readonly string StashRowsUrl;

    [Token(Token = "0x4008C5C")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("MaxStashRows")]
    public readonly int MaxStashRows;

    [Token(Token = "0x4008C5D")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("steamGameStoreUrl")]
    public readonly string SteamGameStoreUrl;

    [Token(Token = "0x1700172A")]
    public bool IsShopEnabled
    {
        [Token(Token = "0x6009882")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        get
        {
            // Reimplemented token=0x06009882 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled;
        }
    }

    [Token(Token = "0x1700172B")]
    public bool IsShopAvailable
    {
        [Token(Token = "0x6009883")]
        [Address(RVA = "0x25259B0", Offset = "0x25243B0", VA = "0x1825259B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009883 token=0x6009883 RVA=0x25259B0"); }
    }

    [Token(Token = "0x6009884")]
    [Address(RVA = "0x25259D0", Offset = "0x25243D0", VA = "0x1825259D0")]
    public ExtensionsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009884 token=0x6009884 RVA=0x25259D0");
    }
}
