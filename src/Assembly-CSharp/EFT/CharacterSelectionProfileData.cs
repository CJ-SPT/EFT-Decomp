// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20021D4")]
public sealed class CharacterSelectionProfileData
{
    [Token(Token = "0x400C2F4")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("PlayerVisualRepresentation")]
    private PlayerVisualRepresentationDescriptor _playerVisualRepresentation;

    [Token(Token = "0x400C2F5")]
    [FieldOffset(Offset = "0x18")]
    [JsonIgnore]
    public PlayerVisualRepresentation PlayerVisualRepresentation;

    [Token(Token = "0x400C2F6")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("status")]
    public ECharacterSelectionProfileStatus Status;

    [Token(Token = "0x400C2F7")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("SeasonalInfo")]
    public CharacterSelectionSeasonInfo SeasonalInfo;

    [Token(Token = "0x400C2F8")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("accountType")]
    public int AccountType;

    [Token(Token = "0x400C2F9")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("aid")]
    public long AccountId;

    [Token(Token = "0x400C2FA")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("gameVersion")]
    public string GameVersion;

    [Token(Token = "0x400C2FB")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("level")]
    public int Level;

    [Token(Token = "0x400C2FC")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("lowerNickname")]
    public string LowerNickname;

    [Token(Token = "0x400C2FD")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("memberCategory")]
    public EMemberCategory MemberCategory;

    [Token(Token = "0x400C2FE")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("nickname")]
    public string Nickname;

    [Token(Token = "0x400C2FF")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("nicknamePref")]
    public string NicknamePrefix;

    [Token(Token = "0x400C300")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("prestigeLevel")]
    public int PrestigeLevel;

    [Token(Token = "0x400C301")]
    [FieldOffset(Offset = "0x74")]
    [JsonProperty("side")]
    public EPlayerSide Side;

    [Token(Token = "0x400C302")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("uid")]
    public string ProfileId;

    [Token(Token = "0x400C303")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("unlockedProductionRecipe")]
    public List<MongoID> UnlockedProductionRecipe;

    [Token(Token = "0x400C304")]
    [FieldOffset(Offset = "0x88")]
    [JsonProperty("unlockedRules")]
    public List<string> UnlockedRules;

    [Token(Token = "0x400C305")]
    [FieldOffset(Offset = "0x90")]
    [JsonProperty("unlockedTraderDialogues")]
    public List<string> UnlockedTraderDialogues;

    [Token(Token = "0x400C306")]
    [FieldOffset(Offset = "0x98")]
    [JsonProperty("unlockedTraders")]
    public List<MongoID> UnlockedTraders;

    [Token(Token = "0x17001F21")]
    [JsonIgnore]
    public bool HasProfile
    {
        [Token(Token = "0x600DA84")]
        [Address(RVA = "0xBD3C20", Offset = "0xBD2620", VA = "0x180BD3C20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA84 token=0x600DA84 RVA=0xBD3C20"); }
    }

    [Token(Token = "0x17001F22")]
    [JsonIgnore]
    public bool IsSelectable
    {
        [Token(Token = "0x600DA85")]
        [Address(RVA = "0xBD3C40", Offset = "0xBD2640", VA = "0x180BD3C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA85 token=0x600DA85 RVA=0xBD3C40"); }
    }

    [Token(Token = "0x17001F23")]
    [JsonIgnore]
    public bool IsLocked
    {
        [Token(Token = "0x600DA86")]
        [Address(RVA = "0xBD3C60", Offset = "0xBD2660", VA = "0x180BD3C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA86 token=0x600DA86 RVA=0xBD3C60"); }
    }

    [Token(Token = "0x17001F24")]
    [JsonIgnore]
    public bool IsAvailableForPurchase
    {
        [Token(Token = "0x600DA87")]
        [Address(RVA = "0xBD3C70", Offset = "0xBD2670", VA = "0x180BD3C70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA87 token=0x600DA87 RVA=0xBD3C70"); }
    }

    [Token(Token = "0x17001F25")]
    [JsonIgnore]
    public bool IsEmpty
    {
        [Token(Token = "0x600DA88")]
        [Address(RVA = "0xBD3C80", Offset = "0xBD2680", VA = "0x180BD3C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA88 token=0x600DA88 RVA=0xBD3C80"); }
    }

    [Token(Token = "0x600DA89")]
    [Address(RVA = "0xBD3C90", Offset = "0xBD2690", VA = "0x180BD3C90")]
    [OnDeserialized]
    private void OnJsonDeserialize(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA89 token=0x600DA89 RVA=0xBD3C90");
    }

    [Token(Token = "0x600DA8A")]
    [Address(RVA = "0xBD3D60", Offset = "0xBD2760", VA = "0x180BD3D60")]
    public bool IsCurrent(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA8A token=0x600DA8A RVA=0xBD3D60");
    }

    [Token(Token = "0x600DA8B")]
    [Address(RVA = "0xBD3DD0", Offset = "0xBD27D0", VA = "0x180BD3DD0")]
    public CharacterSelectionProfileData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA8B token=0x600DA8B RVA=0xBD3DD0");
    }
}
