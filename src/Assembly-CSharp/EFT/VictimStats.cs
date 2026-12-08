// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C46")]
[GenerateBinarySerialization]
public sealed class VictimStats : IUpdatable<VictimStats>, IProfileDataContainer
{
    [Token(Token = "0x400A52F")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("AccountId")]
    public string AccountId;

    [Token(Token = "0x400A530")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ProfileId")]
    public string ProfileId;

    [Token(Token = "0x400A531")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("Name")]
    public string Name;

    [Token(Token = "0x400A532")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Side")]
    public EPlayerSide Side;

    [Token(Token = "0x400A533")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("Time")]
    public TimeSpan Time;

    [Token(Token = "0x400A534")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("Level")]
    public int Level;

    [Token(Token = "0x400A535")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("PrestigeLevel")]
    public int PrestigeLevel;

    [Token(Token = "0x400A536")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("BodyPart")]
    public EBodyPart BodyPart;

    [Token(Token = "0x400A537")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("Weapon")]
    public string Weapon;

    [Token(Token = "0x400A538")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("Distance")]
    public float Distance;

    [Token(Token = "0x400A539")]
    [FieldOffset(Offset = "0x54")]
    [JsonProperty("Role")]
    public WildSpawnType Role;

    [Token(Token = "0x400A53A")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("Location")]
    public string Location;

    [Token(Token = "0x17001C15")]
    private string EFT_002EIProfileDataContainer_002EProfileId
    {
        [Token(Token = "0x600BB53")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600BB53 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId;
        }
    }

    [Token(Token = "0x17001C16")]
    private string EFT_002EIProfileDataContainer_002ENickname
    {
        [Token(Token = "0x600BB54")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600BB54 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name;
        }
    }

    [Token(Token = "0x17001C17")]
    private EPlayerSide EFT_002EIProfileDataContainer_002ESide
    {
        [Token(Token = "0x600BB55")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600BB55 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side;
        }
    }

    [Token(Token = "0x17001C18")]
    private int EFT_002EIProfileDataContainer_002EPrestigeLevel
    {
        [Token(Token = "0x600BB56")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600BB56 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrestigeLevel;
        }
    }

    [Token(Token = "0x600BB57")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VictimStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB57 token=0x600BB57 RVA=0x6C2000");
    }

    [Token(Token = "0x600BB58")]
    [Address(RVA = "0x8E9880", Offset = "0x8E8280", VA = "0x1808E9880")]
    public VictimStats(
        string accountId,
        string profileId,
        string name,
        EPlayerSide side,
        TimeSpan time,
        int level,
        EBodyPart part,
        string weapon,
        EDamageType damageType,
        float distance,
        WildSpawnType role,
        bool isAI
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB58 token=0x600BB58 RVA=0x8E9880");
    }

    [Token(Token = "0x600BB59")]
    [Address(RVA = "0x8E9B40", Offset = "0x8E8540", VA = "0x1808E9B40", Slot = "4")]
    public bool Compare(VictimStats other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB59 token=0x600BB59 RVA=0x8E9B40");
    }

    [Token(Token = "0x600BB5A")]
    [Address(RVA = "0x8E9B50", Offset = "0x8E8550", VA = "0x1808E9B50", Slot = "5")]
    public void UpdateFromAnotherItem(VictimStats other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB5A token=0x600BB5A RVA=0x8E9B50");
    }
}
