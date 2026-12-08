// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Bots;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20018B9")]
public sealed class RaidSettings : IRaidSettings<RaidSettings>
{
    [Token(Token = "0x20018BA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_0
    {
        [Token(Token = "0x40092F4")]
        [FieldOffset(Offset = "0x10")]
        public RaidSettings raidSettings;

        [Token(Token = "0x6009DA9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass51_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA9 token=0x6009DA9 RVA=0x6C2000");
        }

        [Token(Token = "0x6009DAA")]
        [Address(RVA = "0x257C990", Offset = "0x257B390", VA = "0x18257C990")]
        internal bool _003CApplyFromBackend_003Eb__0(LocationSettings.Location item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DAA token=0x6009DAA RVA=0x257C990");
        }
    }

    [Token(Token = "0x40092E1")]
    [FieldOffset(Offset = "0x10")]
    [JsonIgnore]
    public Dictionary<string, bool> SelectedGameModes;

    [Token(Token = "0x40092E2")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("keyId")]
    public string KeyId;

    [Token(Token = "0x40092E3")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ESideType Side__BackingField;

    [Token(Token = "0x40092E4")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("onlinePveRaidStates")]
    private Dictionary<string, bool> _onlinePveRaidStates;

    [Token(Token = "0x40092E5")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("location")]
    public string LocationId;

    [Token(Token = "0x40092E6")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("transitionType")]
    public ELocationTransition transitionType;

    [Token(Token = "0x40092E7")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("locationPool")]
    public ELocationPool LocationPool;

    [Token(Token = "0x40092E8")]
    [FieldOffset(Offset = "0x40")]
    [JsonIgnore]
    public bool isInTransition;

    [Token(Token = "0x40092E9")]
    [FieldOffset(Offset = "0x44")]
    [JsonProperty("timeVariant")]
    public EDateTime SelectedDateTime;

    [Token(Token = "0x40092EA")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private ERaidMode RaidMode__BackingField;

    [Token(Token = "0x40092EB")]
    [FieldOffset(Offset = "0x4C")]
    [JsonProperty("metabolismDisabled")]
    public bool MetabolismDisabled;

    [Token(Token = "0x40092EC")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private EPlayersSpawnPlace PlayersSpawnPlace__BackingField;

    [Token(Token = "0x40092ED")]
    [FieldOffset(Offset = "0x54")]
    [JsonProperty("timeAndWeatherSettings")]
    public TimeAndWeatherSettings TimeAndWeatherSettings;

    [Token(Token = "0x40092EE")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("botSettings")]
    public BotControllerSettings BotSettings;

    [Token(Token = "0x40092EF")]
    [FieldOffset(Offset = "0x88")]
    [JsonProperty("wavesSettings")]
    public WavesSettings WavesSettings;

    [Token(Token = "0x40092F0")]
    [FieldOffset(Offset = "0x98")]
    [JsonProperty("timings")]
    public Dictionary<string, int> Timings;

    [Token(Token = "0x40092F1")]
    [FieldOffset(Offset = "0xA0")]
    [JsonIgnore]
    public bool IsPveOffline;

    [Token(Token = "0x40092F2")]
    [FieldOffset(Offset = "0xA8")]
    [JsonIgnore]
    private LocationSettings.Location _selectedLocation;

    [Token(Token = "0x40092F3")]
    [FieldOffset(Offset = "0xB0")]
    private readonly LocationSettings _locationSettings;

    [Token(Token = "0x17001826")]
    [JsonProperty("side")]
    public ESideType Side
    {
        [Token(Token = "0x6009D84")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D84 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side__BackingField;
        }
        [Token(Token = "0x6009D85")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009D85 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Side__BackingField = value;
        }
    }

    [Token(Token = "0x17001827")]
    [JsonIgnore]
    public LocationSettings.Location SelectedLocation
    {
        [Token(Token = "0x6009D86")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009D86 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedLocation;
        }
        [Token(Token = "0x6009D87")]
        [Address(RVA = "0x257AF70", Offset = "0x2579970", VA = "0x18257AF70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D87 token=0x6009D87 RVA=0x257AF70"); }
    }

    [Token(Token = "0x17001828")]
    [JsonIgnore]
    public bool OnlinePveRaid
    {
        [Token(Token = "0x6009D8B")]
        [Address(RVA = "0x257B480", Offset = "0x2579E80", VA = "0x18257B480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D8B token=0x6009D8B RVA=0x257B480"); }
        [Token(Token = "0x6009D8C")]
        [Address(RVA = "0x257B4D0", Offset = "0x2579ED0", VA = "0x18257B4D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D8C token=0x6009D8C RVA=0x257B4D0"); }
    }

    [Token(Token = "0x17001829")]
    [JsonProperty("raidMode")]
    public ERaidMode RaidMode
    {
        [Token(Token = "0x6009D90")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D90 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RaidMode__BackingField;
        }
        [Token(Token = "0x6009D91")]
        [Address(RVA = "0xE486C0", Offset = "0xE470C0", VA = "0x180E486C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009D91 nativeRVA=0xE486C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RaidMode__BackingField = value;
        }
    }

    [Token(Token = "0x1700182A")]
    [JsonProperty("playersSpawnPlace")]
    public EPlayersSpawnPlace PlayersSpawnPlace
    {
        [Token(Token = "0x6009D92")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D92 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersSpawnPlace__BackingField;
        }
        [Token(Token = "0x6009D93")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30", Slot = "8")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009D93 nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayersSpawnPlace__BackingField = value;
        }
    }

    [Token(Token = "0x1700182B")]
    [JsonIgnore]
    public bool Local
    {
        [Token(Token = "0x6009D94")]
        [Address(RVA = "0x257B7A0", Offset = "0x257A1A0", VA = "0x18257B7A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D94 token=0x6009D94 RVA=0x257B7A0"); }
    }

    [Token(Token = "0x1700182C")]
    [JsonIgnore]
    public bool IsPmc
    {
        [Token(Token = "0x6009D95")]
        [Address(RVA = "0xBD3C60", Offset = "0xBD2660", VA = "0x180BD3C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D95 token=0x6009D95 RVA=0xBD3C60"); }
    }

    [Token(Token = "0x1700182D")]
    [JsonIgnore]
    public bool IsScav
    {
        [Token(Token = "0x6009D96")]
        [Address(RVA = "0xBD3C80", Offset = "0xBD2680", VA = "0x180BD3C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D96 token=0x6009D96 RVA=0xBD3C80"); }
    }

    [Token(Token = "0x1700182E")]
    public bool CanShowGroupPreview
    {
        [Token(Token = "0x6009D9E")]
        [Address(RVA = "0x257C070", Offset = "0x257AA70", VA = "0x18257C070", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D9E token=0x6009D9E RVA=0x257C070"); }
    }

    [Token(Token = "0x1700182F")]
    [JsonIgnore]
    public int MaxGroupCount
    {
        [Token(Token = "0x6009D9F")]
        [Address(RVA = "0x257C090", Offset = "0x257AA90", VA = "0x18257C090", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D9F token=0x6009D9F RVA=0x257C090"); }
    }

    [Token(Token = "0x6009D88")]
    [Address(RVA = "0x257B040", Offset = "0x2579A40", VA = "0x18257B040")]
    private string GetLocationIdForPveBool(string originalLocationID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D88 token=0x6009D88 RVA=0x257B040");
    }

    [Token(Token = "0x6009D89")]
    [Address(RVA = "0x257B0A0", Offset = "0x2579AA0", VA = "0x18257B0A0")]
    private string GetLocationIdForPveBool(string originalLocationID, ESideType playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D89 token=0x6009D89 RVA=0x257B0A0");
    }

    [Token(Token = "0x6009D8A")]
    [Address(RVA = "0x257B100", Offset = "0x2579B00", VA = "0x18257B100")]
    public void UpdateOnlinePveRaidStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D8A token=0x6009D8A RVA=0x257B100");
    }

    [Token(Token = "0x6009D8D")]
    [Address(RVA = "0x257B5E0", Offset = "0x2579FE0", VA = "0x18257B5E0")]
    private bool GetOnlinePveRaidState(string locationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D8D token=0x6009D8D RVA=0x257B5E0");
    }

    [Token(Token = "0x6009D8E")]
    [Address(RVA = "0x257B750", Offset = "0x257A150", VA = "0x18257B750")]
    public void MarkAsTransit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D8E token=0x6009D8E RVA=0x257B750");
    }

    [Token(Token = "0x6009D8F")]
    [Address(RVA = "0x1F8C7B0", Offset = "0x1F8B1B0", VA = "0x181F8C7B0")]
    public void ClearTransit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D8F token=0x6009D8F RVA=0x1F8C7B0");
    }

    [Token(Token = "0x6009D97")]
    [Address(RVA = "0x257B7B0", Offset = "0x257A1B0", VA = "0x18257B7B0")]
    public RaidSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D97 token=0x6009D97 RVA=0x257B7B0");
    }

    [Token(Token = "0x6009D98")]
    [Address(RVA = "0x257B910", Offset = "0x257A310", VA = "0x18257B910")]
    public RaidSettings(ESideType side, EDateTime selectedDateTime, ERaidMode raidMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D98 token=0x6009D98 RVA=0x257B910");
    }

    [Token(Token = "0x6009D99")]
    [Address(RVA = "0x257BAA0", Offset = "0x257A4A0", VA = "0x18257BAA0")]
    public RaidSettings(
        ESideType side,
        EDateTime selectedDateTime,
        ERaidMode raidMode,
        TimeAndWeatherSettings timeAndWeatherSettings,
        LocationSettings locationSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D99 token=0x6009D99 RVA=0x257BAA0");
    }

    [Token(Token = "0x6009D9A")]
    [Address(RVA = "0x257BCB0", Offset = "0x257A6B0", VA = "0x18257BCB0", Slot = "13")]
    private RaidSettings EFT_002EIRaidSettings_003CEFT_002ERaidSettings_003E_002EClone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D9A token=0x6009D9A RVA=0x257BCB0");
    }

    [Token(Token = "0x6009D9B")]
    [Address(RVA = "0x257BCC0", Offset = "0x257A6C0", VA = "0x18257BCC0", Slot = "14")]
    private void EFT_002EIRaidSettings_003CEFT_002ERaidSettings_003E_002EApply(RaidSettings raidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D9B token=0x6009D9B RVA=0x257BCC0");
    }

    [Token(Token = "0x6009D9C")]
    [Address(RVA = "0x257BCD0", Offset = "0x257A6D0", VA = "0x18257BCD0", Slot = "15")]
    public void ApplyFromBackend(RaidSettings raidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D9C token=0x6009D9C RVA=0x257BCD0");
    }

    [Token(Token = "0x6009D9D")]
    [Address(RVA = "0x257BF10", Offset = "0x257A910", VA = "0x18257BF10")]
    public void Apply(RaidSettings raidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D9D token=0x6009D9D RVA=0x257BF10");
    }

    [Token(Token = "0x6009DA0")]
    [Address(RVA = "0x257C0E0", Offset = "0x257AAE0", VA = "0x18257C0E0")]
    public bool NeedToGoOnlineInPve(ESideType playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA0 token=0x6009DA0 RVA=0x257C0E0");
    }

    [Token(Token = "0x6009DA1")]
    [Address(RVA = "0x257C0F0", Offset = "0x257AAF0", VA = "0x18257C0F0")]
    public bool NeedToGoOnlineInPve(ESideType playerSide, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA1 token=0x6009DA1 RVA=0x257C0F0");
    }

    [Token(Token = "0x6009DA2")]
    [Address(RVA = "0x257C1C0", Offset = "0x257ABC0", VA = "0x18257C1C0")]
    public bool NeedToGoOfflineInPve(ESideType playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA2 token=0x6009DA2 RVA=0x257C1C0");
    }

    [Token(Token = "0x6009DA3")]
    [Address(RVA = "0x257C200", Offset = "0x257AC00", VA = "0x18257C200")]
    public bool NeedToGoOfflineInPve(ESideType playerSide, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA3 token=0x6009DA3 RVA=0x257C200");
    }

    [Token(Token = "0x6009DA4")]
    [Address(RVA = "0x257C240", Offset = "0x257AC40", VA = "0x18257C240")]
    public bool ShouldTransitToLocalRaidInPve(ESideType playerSide, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA4 token=0x6009DA4 RVA=0x257C240");
    }

    [Token(Token = "0x6009DA5")]
    [Address(RVA = "0x257C290", Offset = "0x257AC90", VA = "0x18257C290", Slot = "12")]
    public EMatchingStatus GetMatchingStatus(int groupCount, EMatchingType matchingType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA5 token=0x6009DA5 RVA=0x257C290");
    }

    [Token(Token = "0x6009DA6")]
    [Address(RVA = "0x257C2E0", Offset = "0x257ACE0", VA = "0x18257C2E0")]
    public RaidSettings Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA6 token=0x6009DA6 RVA=0x257C2E0");
    }

    [Token(Token = "0x6009DA7")]
    [Address(RVA = "0x257C5D0", Offset = "0x257AFD0", VA = "0x18257C5D0", Slot = "16")]
    public object GetUpdateStatusParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA7 token=0x6009DA7 RVA=0x257C5D0");
    }

    [Token(Token = "0x6009DA8")]
    [Address(RVA = "0x257C8A0", Offset = "0x257B2A0", VA = "0x18257C8A0", Slot = "17")]
    public object GetCreateRaidGroupParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009DA8 token=0x6009DA8 RVA=0x257C8A0");
    }
}
