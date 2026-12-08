// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001C9C")]
public struct SelfPlayerInfo
{
    [Token(Token = "0x400A72E")]
    public const int PROCESSED_CRITICAL_PACKETS_COMMON_MAX_COUNT = 7;

    [Token(Token = "0x400A72F")]
    private const int PROCESSED_CRITICAL_PACKETS_MAX_COUNT = 2047;

    [Token(Token = "0x400A730")]
    private const int OPERATIONS_MAX_SIZE = 320;

    [Token(Token = "0x400A731")]
    private const int STATUS_MAX_SIZE = 64;

    [Token(Token = "0x400A732")]
    private const int DEFAULT_MAX_SIZE = 16;

    [Token(Token = "0x400A733")]
    private const int RTT_MAX_VALUE = 512;

    [Token(Token = "0x400A734")]
    private const int ARMOR_UPDATE_MAX_SIZE = 32;

    [Token(Token = "0x400A735")]
    [FieldOffset(Offset = "0x0")]
    public ushort? RTT;

    [Token(Token = "0x400A736")]
    [FieldOffset(Offset = "0x4")]
    public int ServerFixedUpdate;

    [Token(Token = "0x400A737")]
    [FieldOffset(Offset = "0x8")]
    public int ServerTime;

    [Token(Token = "0x400A738")]
    [FieldOffset(Offset = "0xC")]
    public float ServerWorldTime;

    [Token(Token = "0x400A739")]
    [FieldOffset(Offset = "0x10")]
    public List<HitInfo> HitInfos;

    [Token(Token = "0x400A73A")]
    [FieldOffset(Offset = "0x18")]
    public List<DetailedHitInfo> DetailedHitInfo;

    [Token(Token = "0x400A73B")]
    [FieldOffset(Offset = "0x20")]
    public List<ArmorUpdate> ArmorUpdates;

    [Token(Token = "0x400A73C")]
    [FieldOffset(Offset = "0x28")]
    public List<SideEffectUpdate> PoisonUpdates;

    [Token(Token = "0x400A73D")]
    [FieldOffset(Offset = "0x30")]
    public List<InventoryOperationStatus> OperationStatuses;

    [Token(Token = "0x400A73E")]
    [FieldOffset(Offset = "0x38")]
    public List<ObservedPlayerInventoryOperationDescriptor> GlobalOperations;

    [Token(Token = "0x400A73F")]
    [FieldOffset(Offset = "0x40")]
    public CommonPacket CommonPacket;

    [Token(Token = "0x400A740")]
    [FieldOffset(Offset = "0x48")]
    public SyncHealthPacket? SyncHealthPacket;

    [Token(Token = "0x400A741")]
    [FieldOffset(Offset = "0xA0")]
    public AcceptHitDebugDataPacket? AcceptHitDebugDataPacket;

    [Token(Token = "0x400A742")]
    [FieldOffset(Offset = "0xB8")]
    public ConditionValueChangedPacket? QuestConditionValueChangedPacket;

    [Token(Token = "0x400A743")]
    [FieldOffset(Offset = "0x118")]
    public ConditionValueChangedPacket? AchievementConditionValueChangedPacket;

    [Token(Token = "0x400A744")]
    [FieldOffset(Offset = "0x178")]
    public ConditionValueChangedPacket? PrestigeConditionValueChangedPacket;

    [Token(Token = "0x400A745")]
    [FieldOffset(Offset = "0x1D8")]
    public ShowStatNotificationPacket? ShowStatNotificationPacket;

    [Token(Token = "0x400A746")]
    [FieldOffset(Offset = "0x1F8")]
    public SyncSessionExperiencePacket? SyncSessionExperiencePacket;

    [Token(Token = "0x400A747")]
    [FieldOffset(Offset = "0x200")]
    public PlayerDiedPacket? PlayerDiedPacket;

    [Token(Token = "0x400A748")]
    [FieldOffset(Offset = "0x238")]
    public ClientConfirmCallbackPacket? ClientConfirmCallbackPacket;

    [Token(Token = "0x400A749")]
    [FieldOffset(Offset = "0x258")]
    public WeaponOverheatPacket? WeaponOverheatPacket;

    [Token(Token = "0x400A74A")]
    [FieldOffset(Offset = "0x280")]
    public ChangeSkillExperiencePacket? ChangeSkillExperiencePacket;

    [Token(Token = "0x400A74B")]
    [FieldOffset(Offset = "0x2A0")]
    public ChangeMasteringExperiencePacket? ChangeMasteringExperiencePacket;

    [Token(Token = "0x400A74C")]
    [FieldOffset(Offset = "0x2C0")]
    public TraderInfoPacket? TradersInfoPacket;

    [Token(Token = "0x400A74D")]
    [FieldOffset(Offset = "0x2E0")]
    public TriggeredPerkPacket? TriggeredPerkPacket;

    [Token(Token = "0x400A74E")]
    [FieldOffset(Offset = "0x308")]
    public KeyUsagePacket? KeyUsagePacket;

    [Token(Token = "0x400A74F")]
    [FieldOffset(Offset = "0x328")]
    public StringNotificationPacket? StringNotificationPacket;

    [Token(Token = "0x400A750")]
    [FieldOffset(Offset = "0x340")]
    public RadioTransmitterPacket? RadioTransmitterPacket;

    [Token(Token = "0x400A751")]
    [FieldOffset(Offset = "0x360")]
    public LighthouseTraderZoneData? LighthouseTraderZoneDataPacket;

    [Token(Token = "0x400A752")]
    [FieldOffset(Offset = "0x378")]
    public LighthouseTraderZoneDebugToolPacket? LighthouseTraderZoneDebugToolPacket;

    [Token(Token = "0x400A753")]
    [FieldOffset(Offset = "0x390")]
    public InteractWithBtrPacket? InteractWithBtrPacket;

    [Token(Token = "0x400A754")]
    [FieldOffset(Offset = "0x3A0")]
    public InteractWithTripwirePacket? InteractWithTripwirePacket;

    [Token(Token = "0x400A755")]
    [FieldOffset(Offset = "0x3B0")]
    public RaidDialogEntryClaimResponsePacket? RaidDialogEntryClaimResponsePacket;

    [Token(Token = "0x400A756")]
    [FieldOffset(Offset = "0x3C8")]
    public bool TalkDetected;

    [Token(Token = "0x400A757")]
    [FieldOffset(Offset = "0x3CC")]
    public int CriticalPacketsProcessed;

    [Token(Token = "0x400A758")]
    [FieldOffset(Offset = "0x3D0")]
    private bool _hasData;

    [Token(Token = "0x600BD5D")]
    [Address(RVA = "0x90CB40", Offset = "0x90B540", VA = "0x18090CB40", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD5D token=0x600BD5D RVA=0x90CB40");
    }

    [Token(Token = "0x600BD5E")]
    [Address(RVA = "0x90DF40", Offset = "0x90C940", VA = "0x18090DF40")]
    public bool HasData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD5E token=0x600BD5E RVA=0x90DF40");
    }

    [Token(Token = "0x600BD5F")]
    [Address(RVA = "0x90E1B0", Offset = "0x90CBB0", VA = "0x18090E1B0")]
    public void FlushSkills()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD5F token=0x600BD5F RVA=0x90E1B0");
    }

    [Token(Token = "0x600BD60")]
    [Address(RVA = "0x90E230", Offset = "0x90CC30", VA = "0x18090E230")]
    public void AddChangeSkillExperiencePacket(byte skillId, float value, float effectiveness, float pointsEarned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD60 token=0x600BD60 RVA=0x90E230");
    }

    [Token(Token = "0x600BD61")]
    [Address(RVA = "0x90E2F0", Offset = "0x90CCF0", VA = "0x18090E2F0")]
    public void AddChangeMasteringExperiencePacket(string groupName, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD61 token=0x600BD61 RVA=0x90E2F0");
    }

    [Token(Token = "0x600BD62")]
    [Address(RVA = "0x90E3E0", Offset = "0x90CDE0", VA = "0x18090E3E0")]
    public void AddTraderInfoPacket(string traderId, double standing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD62 token=0x600BD62 RVA=0x90E3E0");
    }

    [Token(Token = "0x600BD63")]
    [Address(RVA = "0x90E4C0", Offset = "0x90CEC0", VA = "0x18090E4C0")]
    public void AddStringNotificationPacket(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD63 token=0x600BD63 RVA=0x90E4C0");
    }

    [Token(Token = "0x600BD64")]
    [Address(RVA = "0x90E570", Offset = "0x90CF70", VA = "0x18090E570")]
    public void AddTriggeredPerkPacket(string perkId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD64 token=0x600BD64 RVA=0x90E570");
    }

    [Token(Token = "0x600BD65")]
    [Address(RVA = "0x90E690", Offset = "0x90D090", VA = "0x18090E690")]
    public void AddKeyUsagePacket(string itemId, int numberOfUsages, bool removed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD65 token=0x600BD65 RVA=0x90E690");
    }

    [Token(Token = "0x600BD66")]
    [Address(RVA = "0x90E780", Offset = "0x90D180", VA = "0x18090E780")]
    public void AddClientRadioTransmitterPacket(bool isEncoded, RadioTransmitterStatus status, bool isAgressor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD66 token=0x600BD66 RVA=0x90E780");
    }

    [Token(Token = "0x600BD67")]
    [Address(RVA = "0x90E830", Offset = "0x90D230", VA = "0x18090E830")]
    public void AddLighthouseTraderZoneDebugToolPacket(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD67 token=0x600BD67 RVA=0x90E830");
    }

    [Token(Token = "0x600BD68")]
    [Address(RVA = "0x90E8A0", Offset = "0x90D2A0", VA = "0x18090E8A0")]
    public void AddAcceptHitDebugDataPacket(NetworkPlayer.ClientShot[] clientShots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD68 token=0x600BD68 RVA=0x90E8A0");
    }

    [Token(Token = "0x600BD69")]
    [Address(RVA = "0x90E950", Offset = "0x90D350", VA = "0x18090E950")]
    public void AddQuestConditionValueChangedPacket(ConditionalProgressData conditionalData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD69 token=0x600BD69 RVA=0x90E950");
    }

    [Token(Token = "0x600BD6A")]
    [Address(RVA = "0x90EA60", Offset = "0x90D460", VA = "0x18090EA60")]
    public void AddAchievementConditionValueChangedPacket(ConditionalProgressData conditionalData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD6A token=0x600BD6A RVA=0x90EA60");
    }

    [Token(Token = "0x600BD6B")]
    [Address(RVA = "0x90EB70", Offset = "0x90D570", VA = "0x18090EB70")]
    public void AddPrestigeConditionValueChangedPacket(ConditionalProgressData conditionalData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD6B token=0x600BD6B RVA=0x90EB70");
    }

    [Token(Token = "0x600BD6C")]
    [Address(RVA = "0x90EC80", Offset = "0x90D680", VA = "0x18090EC80")]
    public void AddShowStatNotificationPacket(uint localizationKey1, uint localizationKey2, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD6C token=0x600BD6C RVA=0x90EC80");
    }

    [Token(Token = "0x600BD6D")]
    [Address(RVA = "0x90ED20", Offset = "0x90D720", VA = "0x18090ED20")]
    public void AddSyncSessionExperiencePacket(int experience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD6D token=0x600BD6D RVA=0x90ED20");
    }

    [Token(Token = "0x600BD6E")]
    [Address(RVA = "0x90ED80", Offset = "0x90D780", VA = "0x18090ED80")]
    public void AddPlayerDiedPacket(
        string aggressor,
        EPlayerSide aggressorSide,
        EBodyPartColliderType colliderType,
        string weaponName,
        EMemberCategory memberCategory,
        string aggressorMainCharacterName,
        WildSpawnType role,
        int prestigeLevel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD6E token=0x600BD6E RVA=0x90ED80");
    }

    [Token(Token = "0x600BD6F")]
    [Address(RVA = "0x90F010", Offset = "0x90DA10", VA = "0x18090F010")]
    public void AddClientConfirmCallbackPacket(uint callbackId, [CanBeNull] string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD6F token=0x600BD6F RVA=0x90F010");
    }

    [Token(Token = "0x600BD70")]
    [Address(RVA = "0x90F0E0", Offset = "0x90DAE0", VA = "0x18090F0E0")]
    public void AddWeaponOverheatPacket(string weaponId, float lastShotTime, float lastOverheat, bool slideReached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD70 token=0x600BD70 RVA=0x90F0E0");
    }

    [Token(Token = "0x600BD71")]
    [Address(RVA = "0x90F1F0", Offset = "0x90DBF0", VA = "0x18090F1F0")]
    public void AddSyncHealthPacket(SyncHealthPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD71 token=0x600BD71 RVA=0x90F1F0");
    }

    [Token(Token = "0x600BD72")]
    [Address(RVA = "0x90F270", Offset = "0x90DC70", VA = "0x18090F270")]
    public void AddHitInfo(HitInfo hitInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD72 token=0x600BD72 RVA=0x90F270");
    }

    [Token(Token = "0x600BD73")]
    [Address(RVA = "0x90F470", Offset = "0x90DE70", VA = "0x18090F470")]
    public void AddDetailedHitInfo(EDamageType damageType, int damage, int absorbed, int staminaLoss, EBodyPart part, MaterialType special)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD73 token=0x600BD73 RVA=0x90F470");
    }

    [Token(Token = "0x600BD74")]
    [Address(RVA = "0x90F500", Offset = "0x90DF00", VA = "0x18090F500")]
    private void AddDetailedHitInfo(DetailedHitInfo hitInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD74 token=0x600BD74 RVA=0x90F500");
    }

    [Token(Token = "0x600BD75")]
    [Address(RVA = "0x90F6E0", Offset = "0x90E0E0", VA = "0x18090F6E0")]
    public void UpdateArmor(ArmorUpdate a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD75 token=0x600BD75 RVA=0x90F6E0");
    }

    [Token(Token = "0x600BD76")]
    [Address(RVA = "0x90F960", Offset = "0x90E360", VA = "0x18090F960")]
    public void UpdateSideEffectResource(SideEffectUpdate update)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD76 token=0x600BD76 RVA=0x90F960");
    }

    [Token(Token = "0x600BD77")]
    [Address(RVA = "0x90FBE0", Offset = "0x90E5E0", VA = "0x18090FBE0")]
    public void AddOperationStatus(InventoryOperationStatus operationStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD77 token=0x600BD77 RVA=0x90FBE0");
    }

    [Token(Token = "0x600BD78")]
    [Address(RVA = "0x90FD70", Offset = "0x90E770", VA = "0x18090FD70")]
    public void AddGlobalOperation(InventoryOperationDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD78 token=0x600BD78 RVA=0x90FD70");
    }

    [Token(Token = "0x600BD79")]
    [Address(RVA = "0x90FEC0", Offset = "0x90E8C0", VA = "0x18090FEC0")]
    public void AddGlobalOperation(ObservedPlayerInventoryOperationDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD79 token=0x600BD79 RVA=0x90FEC0");
    }

    [Token(Token = "0x600BD7A")]
    [Address(RVA = "0x910080", Offset = "0x90EA80", VA = "0x180910080")]
    public static void Deserialize(IBitReaderStream reader, ref SelfPlayerInfo selfPlayerInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD7A token=0x600BD7A RVA=0x910080");
    }
}
