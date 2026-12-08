// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

[Token(Token = "0x2000958")]
[GenerateBinarySerialization]
public sealed class AggressorStats : IProfileDataContainer
{
    [Token(Token = "0x4003721")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("AccountId")]
    public string AccountId;

    [Token(Token = "0x4003722")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ProfileId")]
    public string ProfileId;

    [Token(Token = "0x4003723")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("MainProfileNickname")]
    public string MainProfileNickname;

    [Token(Token = "0x4003724")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Name")]
    public string Name;

    [Token(Token = "0x4003725")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("Side")]
    public EPlayerSide Side;

    [Token(Token = "0x4003726")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("PrestigeLevel")]
    public int PrestigeLevel;

    [Token(Token = "0x4003727")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("ColliderType")]
    public EBodyPartColliderType ColliderType;

    [Token(Token = "0x4003728")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("WeaponName")]
    public string WeaponName;

    [Token(Token = "0x4003729")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("Category")]
    public EMemberCategory Category;

    [Token(Token = "0x400372A")]
    [FieldOffset(Offset = "0x4C")]
    [JsonProperty("Role")]
    public WildSpawnType Role;

    [Token(Token = "0x17000AE6")]
    private string EFT_002EIProfileDataContainer_002EProfileId
    {
        [Token(Token = "0x60043DA")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060043DA nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId;
        }
    }

    [Token(Token = "0x17000AE7")]
    private string EFT_002EIProfileDataContainer_002ENickname
    {
        [Token(Token = "0x60043DB")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
        get
        {
            // Reimplemented token=0x060043DB nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name;
        }
    }

    [Token(Token = "0x17000AE8")]
    private EPlayerSide EFT_002EIProfileDataContainer_002ESide
    {
        [Token(Token = "0x60043DC")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "6")]
        get
        {
            // Reimplemented token=0x060043DC nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side;
        }
    }

    [Token(Token = "0x17000AE9")]
    private int EFT_002EIProfileDataContainer_002EPrestigeLevel
    {
        [Token(Token = "0x60043DD")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0", Slot = "7")]
        get
        {
            // Reimplemented token=0x060043DD nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrestigeLevel;
        }
    }

    [Token(Token = "0x60043DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AggressorStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043DE token=0x60043DE RVA=0x6C2000");
    }

    [Token(Token = "0x60043DF")]
    [Address(RVA = "0x1D746B0", Offset = "0x1D730B0", VA = "0x181D746B0")]
    public AggressorStats(
        string accountId,
        string profileId,
        string name,
        string mainCharacterNickName,
        EPlayerSide side,
        EBodyPartColliderType colliderType,
        string weaponName,
        EMemberCategory memberCategory,
        WildSpawnType role,
        int prestigeLevel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043DF token=0x60043DF RVA=0x1D746B0");
    }

    [Token(Token = "0x60043E0")]
    [Address(RVA = "0x1D74880", Offset = "0x1D73280", VA = "0x181D74880", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043E0 token=0x60043E0 RVA=0x1D74880");
    }
}
