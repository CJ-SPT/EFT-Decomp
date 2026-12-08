// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using CommonAssets.NetworkPackets;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B60")]
public static class BitStreamExtension
{
    [Token(Token = "0x2001B61")]
    public delegate void SerializeDelegate<T>(IBitWriterStream writer, ref T? t)
        where T : struct;

    [Token(Token = "0x2001B62")]
    public delegate T? DeserializeDelegate<T>(IBitReaderStream reader)
        where T : struct;

    [Token(Token = "0x2001B63")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4009F60")]
        [FieldOffset(Offset = "0x0")]
        public static SerializeDelegate<AcceptHitDebugDataPacket> _003C0_003E__SerializePacket;

        [Token(Token = "0x4009F61")]
        [FieldOffset(Offset = "0x8")]
        public static DeserializeDelegate<AcceptHitDebugDataPacket> _003C1_003E__DeserializeAcceptHitDebugDataPacket;

        [Token(Token = "0x4009F62")]
        [FieldOffset(Offset = "0x10")]
        public static SerializeDelegate<ConditionValueChangedPacket> _003C2_003E__SerializePacket;

        [Token(Token = "0x4009F63")]
        [FieldOffset(Offset = "0x18")]
        public static DeserializeDelegate<ConditionValueChangedPacket> _003C3_003E__DeserializeConditionValueChangedPacket;

        [Token(Token = "0x4009F64")]
        [FieldOffset(Offset = "0x20")]
        public static SerializeDelegate<ShowStatNotificationPacket> _003C4_003E__SerializePacket;

        [Token(Token = "0x4009F65")]
        [FieldOffset(Offset = "0x28")]
        public static DeserializeDelegate<ShowStatNotificationPacket> _003C5_003E__DeserializeShowStatNotificationPacket;

        [Token(Token = "0x4009F66")]
        [FieldOffset(Offset = "0x30")]
        public static SerializeDelegate<ClientConfirmCallbackPacket> _003C6_003E__SerializePacket;

        [Token(Token = "0x4009F67")]
        [FieldOffset(Offset = "0x38")]
        public static DeserializeDelegate<ClientConfirmCallbackPacket> _003C7_003E__DeserializeClientConfirmCallbackPacket;

        [Token(Token = "0x4009F68")]
        [FieldOffset(Offset = "0x40")]
        public static SerializeDelegate<TriggeredPerkPacket> _003C8_003E__SerializePacket;

        [Token(Token = "0x4009F69")]
        [FieldOffset(Offset = "0x48")]
        public static DeserializeDelegate<TriggeredPerkPacket> _003C9_003E__DeserializeTriggeredPerkPacket;

        [Token(Token = "0x4009F6A")]
        [FieldOffset(Offset = "0x50")]
        public static SerializeDelegate<KeyUsagePacket> _003C10_003E__SerializePacket;

        [Token(Token = "0x4009F6B")]
        [FieldOffset(Offset = "0x58")]
        public static DeserializeDelegate<KeyUsagePacket> _003C11_003E__DeserializeKeyUsagePacket;

        [Token(Token = "0x4009F6C")]
        [FieldOffset(Offset = "0x60")]
        public static SerializeDelegate<ChangeSkillExperiencePacket> _003C12_003E__SerializePacket;

        [Token(Token = "0x4009F6D")]
        [FieldOffset(Offset = "0x68")]
        public static DeserializeDelegate<ChangeSkillExperiencePacket> _003C13_003E__DeserializeChangeSkillExperiencePacket;

        [Token(Token = "0x4009F6E")]
        [FieldOffset(Offset = "0x70")]
        public static SerializeDelegate<ChangeMasteringExperiencePacket> _003C14_003E__SerializePacket;

        [Token(Token = "0x4009F6F")]
        [FieldOffset(Offset = "0x78")]
        public static DeserializeDelegate<ChangeMasteringExperiencePacket> _003C15_003E__DeserializeChangeMasteringLevelPacket;

        [Token(Token = "0x4009F70")]
        [FieldOffset(Offset = "0x80")]
        public static SerializeDelegate<TraderInfoPacket> _003C16_003E__SerializePacket;

        [Token(Token = "0x4009F71")]
        [FieldOffset(Offset = "0x88")]
        public static DeserializeDelegate<TraderInfoPacket> _003C17_003E__DeserializeTradersInfoPacket;

        [Token(Token = "0x4009F72")]
        [FieldOffset(Offset = "0x90")]
        public static DeserializeDelegate<StringNotificationPacket> _003C18_003E__DeserializeStringNotificationPacket;
    }

    [Token(Token = "0x600B2AF")]
    public static void Serialize<T>(this IBitWriterStream writer, INestable<T> nestable, SerializeDelegate<T> serializeDelegate)
        where T : struct, INestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2AF token=0x600B2AF RVA=unavailable");
    }

    [Token(Token = "0x600B2B0")]
    public static INestable<T> Deserialize<T>(this IBitReaderStream reader, DeserializeDelegate<T> deserializeDelegate)
        where T : struct, INestable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B0 token=0x600B2B0 RVA=unavailable");
    }

    [Token(Token = "0x600B2B1")]
    [Address(RVA = "0x837E70", Offset = "0x836870", VA = "0x180837E70")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopHealPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B1 token=0x600B2B1 RVA=0x837E70");
    }

    [Token(Token = "0x600B2B2")]
    [Address(RVA = "0x837F50", Offset = "0x836950", VA = "0x180837F50")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopHealPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B2 token=0x600B2B2 RVA=0x837F50");
    }

    [Token(Token = "0x600B2B3")]
    [Address(RVA = "0x838040", Offset = "0x836A40", VA = "0x180838040")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopLighthouseKeeperServicesPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B3 token=0x600B2B3 RVA=0x838040");
    }

    [Token(Token = "0x600B2B4")]
    [Address(RVA = "0x838110", Offset = "0x836B10", VA = "0x180838110")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopBtrSupportServicePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B4 token=0x600B2B4 RVA=0x838110");
    }

    [Token(Token = "0x600B2B5")]
    [Address(RVA = "0x8381B0", Offset = "0x836BB0", VA = "0x1808381B0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSetArtilleryShellingPausePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B5 token=0x600B2B5 RVA=0x8381B0");
    }

    [Token(Token = "0x600B2B6")]
    [Address(RVA = "0x838250", Offset = "0x836C50", VA = "0x180838250")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopArtilleryImmediateShellingZonePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B6 token=0x600B2B6 RVA=0x838250");
    }

    [Token(Token = "0x600B2B7")]
    [Address(RVA = "0x8382F0", Offset = "0x836CF0", VA = "0x1808382F0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopArtilleryCalledShellingPositionPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B7 token=0x600B2B7 RVA=0x8382F0");
    }

    [Token(Token = "0x600B2B8")]
    [Address(RVA = "0x838420", Offset = "0x836E20", VA = "0x180838420")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopLighthouseKeeperServicesPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B8 token=0x600B2B8 RVA=0x838420");
    }

    [Token(Token = "0x600B2B9")]
    [Address(RVA = "0x838500", Offset = "0x836F00", VA = "0x180838500")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopBtrSupportServicePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2B9 token=0x600B2B9 RVA=0x838500");
    }

    [Token(Token = "0x600B2BA")]
    [Address(RVA = "0x8385B0", Offset = "0x836FB0", VA = "0x1808385B0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSetArtilleryShellingPausePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2BA token=0x600B2BA RVA=0x8385B0");
    }

    [Token(Token = "0x600B2BB")]
    [Address(RVA = "0x838660", Offset = "0x837060", VA = "0x180838660")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopArtilleryImmediateShellingZonePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2BB token=0x600B2BB RVA=0x838660");
    }

    [Token(Token = "0x600B2BC")]
    [Address(RVA = "0x838840", Offset = "0x837240", VA = "0x180838840")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopArtilleryCalledShellingPositionPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2BC token=0x600B2BC RVA=0x838840");
    }

    [Token(Token = "0x600B2BD")]
    [Address(RVA = "0x838900", Offset = "0x837300", VA = "0x180838900")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopTeleportPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2BD token=0x600B2BD RVA=0x838900");
    }

    [Token(Token = "0x600B2BE")]
    [Address(RVA = "0x838A30", Offset = "0x837430", VA = "0x180838A30")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopTeleportPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2BE token=0x600B2BE RVA=0x838A30");
    }

    [Token(Token = "0x600B2BF")]
    [Address(RVA = "0x838AF0", Offset = "0x8374F0", VA = "0x180838AF0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopKillAllAIsPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2BF token=0x600B2BF RVA=0x838AF0");
    }

    [Token(Token = "0x600B2C0")]
    [Address(RVA = "0x838B80", Offset = "0x837580", VA = "0x180838B80")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopStartEvent? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C0 token=0x600B2C0 RVA=0x838B80");
    }

    [Token(Token = "0x600B2C1")]
    [Address(RVA = "0x838C30", Offset = "0x837630", VA = "0x180838C30")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopStartEvent? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C1 token=0x600B2C1 RVA=0x838C30");
    }

    [Token(Token = "0x600B2C2")]
    [Address(RVA = "0x838CF0", Offset = "0x8376F0", VA = "0x180838CF0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopKillAllAIsPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C2 token=0x600B2C2 RVA=0x838CF0");
    }

    [Token(Token = "0x600B2C3")]
    [Address(RVA = "0x838D60", Offset = "0x837760", VA = "0x180838D60")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSpawnAIPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C3 token=0x600B2C3 RVA=0x838D60");
    }

    [Token(Token = "0x600B2C4")]
    [Address(RVA = "0x838E10", Offset = "0x837810", VA = "0x180838E10")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSpawnAIPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C4 token=0x600B2C4 RVA=0x838E10");
    }

    [Token(Token = "0x600B2C5")]
    [Address(RVA = "0x838EB0", Offset = "0x8378B0", VA = "0x180838EB0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopUnlockAllDoors? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C5 token=0x600B2C5 RVA=0x838EB0");
    }

    [Token(Token = "0x600B2C6")]
    [Address(RVA = "0x838F90", Offset = "0x837990", VA = "0x180838F90")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopUnlockAllDoors? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C6 token=0x600B2C6 RVA=0x838F90");
    }

    [Token(Token = "0x600B2C7")]
    [Address(RVA = "0x839060", Offset = "0x837A60", VA = "0x180839060")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSetDamageCoeffPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C7 token=0x600B2C7 RVA=0x839060");
    }

    [Token(Token = "0x600B2C8")]
    [Address(RVA = "0x839100", Offset = "0x837B00", VA = "0x180839100")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSetDamageCoeffPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C8 token=0x600B2C8 RVA=0x839100");
    }

    [Token(Token = "0x600B2C9")]
    [Address(RVA = "0x8391B0", Offset = "0x837BB0", VA = "0x1808391B0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopContainerHidePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2C9 token=0x600B2C9 RVA=0x8391B0");
    }

    [Token(Token = "0x600B2CA")]
    [Address(RVA = "0x839280", Offset = "0x837C80", VA = "0x180839280")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopContainerHidePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2CA token=0x600B2CA RVA=0x839280");
    }

    [Token(Token = "0x600B2CB")]
    [Address(RVA = "0x839490", Offset = "0x837E90", VA = "0x180839490")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSetBufferZoneAccessPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2CB token=0x600B2CB RVA=0x839490");
    }

    [Token(Token = "0x600B2CC")]
    [Address(RVA = "0x839530", Offset = "0x837F30", VA = "0x180839530")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSetBufferZoneAccessPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2CC token=0x600B2CC RVA=0x839530");
    }

    [Token(Token = "0x600B2CD")]
    [Address(RVA = "0x8395E0", Offset = "0x837FE0", VA = "0x1808395E0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopResetBufferZoneUsageTimePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2CD token=0x600B2CD RVA=0x8395E0");
    }

    [Token(Token = "0x600B2CE")]
    [Address(RVA = "0x839650", Offset = "0x838050", VA = "0x180839650")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopResetBufferZoneUsageTimePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2CE token=0x600B2CE RVA=0x839650");
    }

    [Token(Token = "0x600B2CF")]
    [Address(RVA = "0x8396E0", Offset = "0x8380E0", VA = "0x1808396E0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSnapshotAllPlayers? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2CF token=0x600B2CF RVA=0x8396E0");
    }

    [Token(Token = "0x600B2D0")]
    [Address(RVA = "0x839770", Offset = "0x838170", VA = "0x180839770")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopAirdrop? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D0 token=0x600B2D0 RVA=0x839770");
    }

    [Token(Token = "0x600B2D1")]
    [Address(RVA = "0x839870", Offset = "0x838270", VA = "0x180839870")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSnapshotAllPlayers? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D1 token=0x600B2D1 RVA=0x839870");
    }

    [Token(Token = "0x600B2D2")]
    [Address(RVA = "0x8398E0", Offset = "0x8382E0", VA = "0x1808398E0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopAirdrop? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D2 token=0x600B2D2 RVA=0x8398E0");
    }

    [Token(Token = "0x600B2D3")]
    [Address(RVA = "0x839A40", Offset = "0x838440", VA = "0x180839A40")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopEnableServerHitDebuggingPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D3 token=0x600B2D3 RVA=0x839A40");
    }

    [Token(Token = "0x600B2D4")]
    [Address(RVA = "0x839AB0", Offset = "0x8384B0", VA = "0x180839AB0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopEnableServerHitDebuggingPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D4 token=0x600B2D4 RVA=0x839AB0");
    }

    [Token(Token = "0x600B2D5")]
    [Address(RVA = "0x839B40", Offset = "0x838540", VA = "0x180839B40")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopKillMePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D5 token=0x600B2D5 RVA=0x839B40");
    }

    [Token(Token = "0x600B2D6")]
    [Address(RVA = "0x839C00", Offset = "0x838600", VA = "0x180839C00")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopKillMePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D6 token=0x600B2D6 RVA=0x839C00");
    }

    [Token(Token = "0x600B2D7")]
    [Address(RVA = "0x839CF0", Offset = "0x8386F0", VA = "0x180839CF0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopResetDiscardLimitsPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D7 token=0x600B2D7 RVA=0x839CF0");
    }

    [Token(Token = "0x600B2D8")]
    [Address(RVA = "0x839D60", Offset = "0x838760", VA = "0x180839D60")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopResetDiscardLimitsPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D8 token=0x600B2D8 RVA=0x839D60");
    }

    [Token(Token = "0x600B2D9")]
    [Address(RVA = "0x839DF0", Offset = "0x8387F0", VA = "0x180839DF0")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSetEncodedRadioTransmitterPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2D9 token=0x600B2D9 RVA=0x839DF0");
    }

    [Token(Token = "0x600B2DA")]
    [Address(RVA = "0x839E90", Offset = "0x838890", VA = "0x180839E90")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSetEncodedRadioTransmitterPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2DA token=0x600B2DA RVA=0x839E90");
    }

    [Token(Token = "0x600B2DB")]
    [Address(RVA = "0x839F40", Offset = "0x838940", VA = "0x180839F40")]
    public static void SerializePacket(this IBitWriterStream writer, ref DevelopSetActiveLighthouseTraderZoneDebugPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2DB token=0x600B2DB RVA=0x839F40");
    }

    [Token(Token = "0x600B2DC")]
    [Address(RVA = "0x839FE0", Offset = "0x8389E0", VA = "0x180839FE0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DevelopSetActiveLighthouseTraderZoneDebugPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2DC token=0x600B2DC RVA=0x839FE0");
    }

    [Token(Token = "0x600B2DD")]
    [Address(RVA = "0x83A090", Offset = "0x838A90", VA = "0x18083A090")]
    public static void SerializePacket(this IBitWriterStream writer, ref ToggleTacticalComboPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2DD token=0x600B2DD RVA=0x83A090");
    }

    [Token(Token = "0x600B2DE")]
    [Address(RVA = "0x83A250", Offset = "0x838C50", VA = "0x18083A250")]
    public static void DeserializePacket(this IBitReaderStream reader, ref ToggleTacticalComboPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2DE token=0x600B2DE RVA=0x83A250");
    }

    [Token(Token = "0x600B2DF")]
    [Address(RVA = "0x83A570", Offset = "0x838F70", VA = "0x18083A570")]
    public static void SerializePacket(this IBitWriterStream writer, ref HeadlightsComboPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2DF token=0x600B2DF RVA=0x83A570");
    }

    [Token(Token = "0x600B2E0")]
    [Address(RVA = "0x83A730", Offset = "0x839130", VA = "0x18083A730")]
    public static void SerializePacket(this IBitWriterStream writer, ref RecorderPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E0 token=0x600B2E0 RVA=0x83A730");
    }

    [Token(Token = "0x600B2E1")]
    [Address(RVA = "0x83A7F0", Offset = "0x8391F0", VA = "0x18083A7F0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref HeadlightsComboPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E1 token=0x600B2E1 RVA=0x83A7F0");
    }

    [Token(Token = "0x600B2E2")]
    [Address(RVA = "0x83AB00", Offset = "0x839500", VA = "0x18083AB00")]
    public static void DeserializePacket(this IBitReaderStream reader, ref RecorderPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E2 token=0x600B2E2 RVA=0x83AB00");
    }

    [Token(Token = "0x600B2E3")]
    [Address(RVA = "0x83ABE0", Offset = "0x8395E0", VA = "0x18083ABE0")]
    public static void SerializePacket(this IBitWriterStream writer, ref StopSearchContentPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E3 token=0x600B2E3 RVA=0x83ABE0");
    }

    [Token(Token = "0x600B2E4")]
    [Address(RVA = "0x83AC80", Offset = "0x839680", VA = "0x18083AC80")]
    public static void DeserializePacket(this IBitReaderStream reader, ref StopSearchContentPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E4 token=0x600B2E4 RVA=0x83AC80");
    }

    [Token(Token = "0x600B2E5")]
    [Address(RVA = "0x83AE60", Offset = "0x839860", VA = "0x18083AE60")]
    public static void SerializePacket(this IBitWriterStream writer, ref StopRecorderPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E5 token=0x600B2E5 RVA=0x83AE60");
    }

    [Token(Token = "0x600B2E6")]
    [Address(RVA = "0x83AF00", Offset = "0x839900", VA = "0x18083AF00")]
    public static void DeserializePacket(this IBitReaderStream reader, ref StopRecorderPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E6 token=0x600B2E6 RVA=0x83AF00");
    }

    [Token(Token = "0x600B2E7")]
    [Address(RVA = "0x83AFB0", Offset = "0x8399B0", VA = "0x18083AFB0")]
    public static void SerializePacket(this IBitWriterStream writer, ref CancelApplyingItemPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E7 token=0x600B2E7 RVA=0x83AFB0");
    }

    [Token(Token = "0x600B2E8")]
    [Address(RVA = "0x83B020", Offset = "0x839A20", VA = "0x18083B020")]
    public static void DeserializePacket(this IBitReaderStream reader, ref CancelApplyingItemPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E8 token=0x600B2E8 RVA=0x83B020");
    }

    [Token(Token = "0x600B2E9")]
    [Address(RVA = "0x83B0A0", Offset = "0x839AA0", VA = "0x18083B0A0")]
    public static void SerializePacket(this IBitWriterStream writer, ref RaidDialogEntryPointCommandPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2E9 token=0x600B2E9 RVA=0x83B0A0");
    }

    [Token(Token = "0x600B2EA")]
    [Address(RVA = "0x83B190", Offset = "0x839B90", VA = "0x18083B190")]
    public static void DeserializePacket(this IBitReaderStream reader, ref RaidDialogEntryPointCommandPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2EA token=0x600B2EA RVA=0x83B190");
    }

    [Token(Token = "0x600B2EB")]
    [Address(RVA = "0x83B3C0", Offset = "0x839DC0", VA = "0x18083B3C0")]
    public static void SerializePacket(this IBitWriterStream writer, ref RaidDialogEntryClaimResponsePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2EB token=0x600B2EB RVA=0x83B3C0");
    }

    [Token(Token = "0x600B2EC")]
    [Address(RVA = "0x83B4B0", Offset = "0x839EB0", VA = "0x18083B4B0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref RaidDialogEntryClaimResponsePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2EC token=0x600B2EC RVA=0x83B4B0");
    }

    [Token(Token = "0x600B2ED")]
    [Address(RVA = "0x83B6D0", Offset = "0x83A0D0", VA = "0x18083B6D0")]
    public static void SerializePacket(this IBitWriterStream writer, ref CutsceneViewCompletePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2ED token=0x600B2ED RVA=0x83B6D0");
    }

    [Token(Token = "0x600B2EE")]
    [Address(RVA = "0x83B7B0", Offset = "0x83A1B0", VA = "0x18083B7B0")]
    public static void DeserializePacket(this IBitReaderStream reader, ref CutsceneViewCompletePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2EE token=0x600B2EE RVA=0x83B7B0");
    }

    [Token(Token = "0x600B2EF")]
    [Address(RVA = "0x83B9F0", Offset = "0x83A3F0", VA = "0x18083B9F0")]
    public static void SerializePacket(this IBitWriterStream writer, ref CutsceneInteractionPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2EF token=0x600B2EF RVA=0x83B9F0");
    }

    [Token(Token = "0x600B2F0")]
    [Address(RVA = "0x83BB70", Offset = "0x83A570", VA = "0x18083BB70")]
    public static void DeserializePacket(this IBitReaderStream reader, ref CutsceneInteractionPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F0 token=0x600B2F0 RVA=0x83BB70");
    }

    [Token(Token = "0x600B2F1")]
    [Address(RVA = "0x83BD00", Offset = "0x83A700", VA = "0x18083BD00")]
    public static void SerializePacket(this IBitWriterStream writer, ref DropCutscenePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F1 token=0x600B2F1 RVA=0x83BD00");
    }

    [Token(Token = "0x600B2F2")]
    [Address(RVA = "0x83BD90", Offset = "0x83A790", VA = "0x18083BD90")]
    public static void DeserializePacket(this IBitReaderStream reader, ref DropCutscenePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F2 token=0x600B2F2 RVA=0x83BD90");
    }

    [Token(Token = "0x600B2F3")]
    [Address(RVA = "0x83BE40", Offset = "0x83A840", VA = "0x18083BE40")]
    public static void SerializePacket(this IBitWriterStream writer, ref LootRayInfo? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F3 token=0x600B2F3 RVA=0x83BE40");
    }

    [Token(Token = "0x600B2F4")]
    [Address(RVA = "0x83C010", Offset = "0x83AA10", VA = "0x18083C010")]
    public static void DeserializePacket(this IBitReaderStream reader, ref LootRayInfo? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F4 token=0x600B2F4 RVA=0x83C010");
    }

    [Token(Token = "0x600B2F5")]
    [Address(RVA = "0x83C160", Offset = "0x83AB60", VA = "0x18083C160")]
    public static void SerializePacket(this IBitWriterStream writer, ref SyncPositionPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F5 token=0x600B2F5 RVA=0x83C160");
    }

    [Token(Token = "0x600B2F6")]
    [Address(RVA = "0x83C2E0", Offset = "0x83ACE0", VA = "0x18083C2E0")]
    public static SyncPositionPacket? DeserializeSyncPositionPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F6 token=0x600B2F6 RVA=0x83C2E0");
    }

    [Token(Token = "0x600B2F7")]
    [Address(RVA = "0x83C450", Offset = "0x83AE50", VA = "0x18083C450")]
    public static CommonPacket DeserializeCommonPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F7 token=0x600B2F7 RVA=0x83C450");
    }

    [Token(Token = "0x600B2F8")]
    [Address(RVA = "0x83C4C0", Offset = "0x83AEC0", VA = "0x18083C4C0")]
    public static void SerializePacket(this IBitWriterStream writer, ref InventoryHashPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F8 token=0x600B2F8 RVA=0x83C4C0");
    }

    [Token(Token = "0x600B2F9")]
    [Address(RVA = "0x83C740", Offset = "0x83B140", VA = "0x18083C740")]
    public static InventoryHashPacket? DeserializeInventoryHashPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2F9 token=0x600B2F9 RVA=0x83C740");
    }

    [Token(Token = "0x600B2FA")]
    [Address(RVA = "0x83C990", Offset = "0x83B390", VA = "0x18083C990")]
    public static void SerializePacket(this IBitWriterStream writer, ref DeathInventorySyncPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2FA token=0x600B2FA RVA=0x83C990");
    }

    [Token(Token = "0x600B2FB")]
    [Address(RVA = "0x83CA30", Offset = "0x83B430", VA = "0x18083CA30")]
    public static DeathInventorySyncPacket? DeserializeDeathInventorySyncPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2FB token=0x600B2FB RVA=0x83CA30");
    }

    [Token(Token = "0x600B2FC")]
    [Address(RVA = "0x83CBC0", Offset = "0x83B5C0", VA = "0x18083CBC0")]
    public static void SerializePacket(this IBitWriterStream writer, ref AcceptHitDebugDataPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2FC token=0x600B2FC RVA=0x83CBC0");
    }

    [Token(Token = "0x600B2FD")]
    [Address(RVA = "0x83D1D0", Offset = "0x83BBD0", VA = "0x18083D1D0")]
    public static AcceptHitDebugDataPacket? DeserializeAcceptHitDebugDataPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2FD token=0x600B2FD RVA=0x83D1D0");
    }

    [Token(Token = "0x600B2FE")]
    [Address(RVA = "0x83DA90", Offset = "0x83C490", VA = "0x18083DA90")]
    public static void SerializePacket(this IBitWriterStream writer, ref ConditionValueChangedPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2FE token=0x600B2FE RVA=0x83DA90");
    }

    [Token(Token = "0x600B2FF")]
    [Address(RVA = "0x83DF80", Offset = "0x83C980", VA = "0x18083DF80")]
    public static ConditionValueChangedPacket? DeserializeConditionValueChangedPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2FF token=0x600B2FF RVA=0x83DF80");
    }

    [Token(Token = "0x600B300")]
    [Address(RVA = "0x83E650", Offset = "0x83D050", VA = "0x18083E650")]
    public static void Serialize(this IBitStream stream, ref QuestCondition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B300 token=0x600B300 RVA=0x83E650");
    }

    [Token(Token = "0x600B301")]
    [Address(RVA = "0x83E8E0", Offset = "0x83D2E0", VA = "0x18083E8E0")]
    public static void SerializePacket(this IBitWriterStream writer, ref ShowStatNotificationPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B301 token=0x600B301 RVA=0x83E8E0");
    }

    [Token(Token = "0x600B302")]
    [Address(RVA = "0x83EC10", Offset = "0x83D610", VA = "0x18083EC10")]
    public static ShowStatNotificationPacket? DeserializeShowStatNotificationPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B302 token=0x600B302 RVA=0x83EC10");
    }

    [Token(Token = "0x600B303")]
    [Address(RVA = "0x83F090", Offset = "0x83DA90", VA = "0x18083F090")]
    public static void SerializePacket(this IBitWriterStream writer, ref SyncSessionExperiencePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B303 token=0x600B303 RVA=0x83F090");
    }

    [Token(Token = "0x600B304")]
    [Address(RVA = "0x83F130", Offset = "0x83DB30", VA = "0x18083F130")]
    public static SyncSessionExperiencePacket? DeserializeSyncSessionExperiencePacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B304 token=0x600B304 RVA=0x83F130");
    }

    [Token(Token = "0x600B305")]
    [Address(RVA = "0x83F1D0", Offset = "0x83DBD0", VA = "0x18083F1D0")]
    public static void SerializePacket(this IBitWriterStream writer, ref PlayerDiedPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B305 token=0x600B305 RVA=0x83F1D0");
    }

    [Token(Token = "0x600B306")]
    [Address(RVA = "0x83F360", Offset = "0x83DD60", VA = "0x18083F360")]
    public static PlayerDiedPacket? DeserializePlayerDiedPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B306 token=0x600B306 RVA=0x83F360");
    }

    [Token(Token = "0x600B307")]
    [Address(RVA = "0x83F6A0", Offset = "0x83E0A0", VA = "0x18083F6A0")]
    public static void SerializePacket(this IBitWriterStream writer, ref ClientConfirmCallbackPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B307 token=0x600B307 RVA=0x83F6A0");
    }

    [Token(Token = "0x600B308")]
    [Address(RVA = "0x83F9B0", Offset = "0x83E3B0", VA = "0x18083F9B0")]
    public static ClientConfirmCallbackPacket? DeserializeClientConfirmCallbackPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B308 token=0x600B308 RVA=0x83F9B0");
    }

    [Token(Token = "0x600B309")]
    [Address(RVA = "0x83FE90", Offset = "0x83E890", VA = "0x18083FE90")]
    public static void SerializePacket(this IBitWriterStream writer, ref TriggeredPerkPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B309 token=0x600B309 RVA=0x83FE90");
    }

    [Token(Token = "0x600B30A")]
    [Address(RVA = "0x840210", Offset = "0x83EC10", VA = "0x180840210")]
    public static TriggeredPerkPacket? DeserializeTriggeredPerkPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B30A token=0x600B30A RVA=0x840210");
    }

    [Token(Token = "0x600B30B")]
    [Address(RVA = "0x840740", Offset = "0x83F140", VA = "0x180840740")]
    public static void SerializePacket(this IBitWriterStream writer, ref KeyUsagePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B30B token=0x600B30B RVA=0x840740");
    }

    [Token(Token = "0x600B30C")]
    [Address(RVA = "0x840A70", Offset = "0x83F470", VA = "0x180840A70")]
    public static KeyUsagePacket? DeserializeKeyUsagePacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B30C token=0x600B30C RVA=0x840A70");
    }

    [Token(Token = "0x600B30D")]
    [Address(RVA = "0x840F50", Offset = "0x83F950", VA = "0x180840F50")]
    public static void SerializePacket(this IBitWriterStream writer, ref ChangeSkillExperiencePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B30D token=0x600B30D RVA=0x840F50");
    }

    [Token(Token = "0x600B30E")]
    [Address(RVA = "0x841290", Offset = "0x83FC90", VA = "0x180841290")]
    public static ChangeSkillExperiencePacket? DeserializeChangeSkillExperiencePacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B30E token=0x600B30E RVA=0x841290");
    }

    [Token(Token = "0x600B30F")]
    [Address(RVA = "0x841720", Offset = "0x840120", VA = "0x180841720")]
    public static void SerializePacket(this IBitWriterStream writer, ref ChangeMasteringExperiencePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B30F token=0x600B30F RVA=0x841720");
    }

    [Token(Token = "0x600B310")]
    [Address(RVA = "0x841A30", Offset = "0x840430", VA = "0x180841A30")]
    public static ChangeMasteringExperiencePacket? DeserializeChangeMasteringLevelPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B310 token=0x600B310 RVA=0x841A30");
    }

    [Token(Token = "0x600B311")]
    [Address(RVA = "0x841F00", Offset = "0x840900", VA = "0x180841F00")]
    public static void SerializePacket(this IBitWriterStream writer, ref SwitchRenderersPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B311 token=0x600B311 RVA=0x841F00");
    }

    [Token(Token = "0x600B312")]
    [Address(RVA = "0x841FA0", Offset = "0x8409A0", VA = "0x180841FA0")]
    public static SwitchRenderersPacket? DeserializeSwitchRenderersPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B312 token=0x600B312 RVA=0x841FA0");
    }

    [Token(Token = "0x600B313")]
    [Address(RVA = "0x842030", Offset = "0x840A30", VA = "0x180842030")]
    public static void SerializePacket(this IBitWriterStream writer, ref TraderInfoPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B313 token=0x600B313 RVA=0x842030");
    }

    [Token(Token = "0x600B314")]
    [Address(RVA = "0x842340", Offset = "0x840D40", VA = "0x180842340")]
    public static void SerializePacket(this IBitWriterStream writer, ref StringNotificationPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B314 token=0x600B314 RVA=0x842340");
    }

    [Token(Token = "0x600B315")]
    [Address(RVA = "0x8423A0", Offset = "0x840DA0", VA = "0x1808423A0")]
    public static void SerializePacket(this IBitWriterStream writer, ref RadioTransmitterPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B315 token=0x600B315 RVA=0x8423A0");
    }

    [Token(Token = "0x600B316")]
    [Address(RVA = "0x8424A0", Offset = "0x840EA0", VA = "0x1808424A0")]
    public static void SerializePacket(this IBitWriterStream writer, ref LighthouseTraderZoneData? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B316 token=0x600B316 RVA=0x8424A0");
    }

    [Token(Token = "0x600B317")]
    [Address(RVA = "0x8428C0", Offset = "0x8412C0", VA = "0x1808428C0")]
    public static void SerializePacket(this IBitWriterStream writer, ref LighthouseTraderZoneDebugToolPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B317 token=0x600B317 RVA=0x8428C0");
    }

    [Token(Token = "0x600B318")]
    [Address(RVA = "0x842960", Offset = "0x841360", VA = "0x180842960")]
    public static TraderInfoPacket? DeserializeTradersInfoPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B318 token=0x600B318 RVA=0x842960");
    }

    [Token(Token = "0x600B319")]
    [Address(RVA = "0x842E40", Offset = "0x841840", VA = "0x180842E40")]
    public static StringNotificationPacket? DeserializeStringNotificationPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B319 token=0x600B319 RVA=0x842E40");
    }

    [Token(Token = "0x600B31A")]
    [Address(RVA = "0x843310", Offset = "0x841D10", VA = "0x180843310")]
    public static RadioTransmitterPacket? DeserializeRadioTransmitterPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B31A token=0x600B31A RVA=0x843310");
    }

    [Token(Token = "0x600B31B")]
    [Address(RVA = "0x8434C0", Offset = "0x841EC0", VA = "0x1808434C0")]
    public static LighthouseTraderZoneData? DeserializeLighthouseTraderZonePacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B31B token=0x600B31B RVA=0x8434C0");
    }

    [Token(Token = "0x600B31C")]
    [Address(RVA = "0x843BF0", Offset = "0x8425F0", VA = "0x180843BF0")]
    public static LighthouseTraderZoneDebugToolPacket? DeserializeighthouseTraderZoneDebugToolPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B31C token=0x600B31C RVA=0x843BF0");
    }

    [Token(Token = "0x600B31D")]
    [Address(RVA = "0x843D20", Offset = "0x842720", VA = "0x180843D20")]
    public static void SerializePacket(this IBitWriterStream writer, ref WeaponOverheatPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B31D token=0x600B31D RVA=0x843D20");
    }

    [Token(Token = "0x600B31E")]
    [Address(RVA = "0x843E40", Offset = "0x842840", VA = "0x180843E40")]
    public static WeaponOverheatPacket? DeserializeWeaponOverheatPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B31E token=0x600B31E RVA=0x843E40");
    }

    [Token(Token = "0x600B31F")]
    [Address(RVA = "0x844080", Offset = "0x842A80", VA = "0x180844080")]
    public static void SerializePacket(this IBitWriterStream writer, ref InteractWithBtrPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B31F token=0x600B31F RVA=0x844080");
    }

    [Token(Token = "0x600B320")]
    [Address(RVA = "0x8441A0", Offset = "0x842BA0", VA = "0x1808441A0")]
    public static InteractWithBtrPacket? DeserializeInteractWithBtrPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B320 token=0x600B320 RVA=0x8441A0");
    }

    [Token(Token = "0x600B321")]
    [Address(RVA = "0x8442E0", Offset = "0x842CE0", VA = "0x1808442E0")]
    public static void SerializePacket(this IBitWriterStream writer, ref InteractWithTripwirePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B321 token=0x600B321 RVA=0x8442E0");
    }

    [Token(Token = "0x600B322")]
    [Address(RVA = "0x8443A0", Offset = "0x842DA0", VA = "0x1808443A0")]
    public static InteractWithTripwirePacket? DeserializeInteractWithTripwirePacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B322 token=0x600B322 RVA=0x8443A0");
    }
}
