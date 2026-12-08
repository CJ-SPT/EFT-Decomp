// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BitPacking;
using CommonAssets.NetworkPackets;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001AF4")]
public struct Client2ServerPacket
{
    [Token(Token = "0x4009D50")]
    public const int INVENTORY_COMMANDS_BITS_COUNT = 8;

    [Token(Token = "0x4009D51")]
    public const int MAX_NON_CRITICAL_PACKETS_IN_ROW = 5;

    [Token(Token = "0x4009D52")]
    public const int MAX_FRAMES_BETWEEN_CRITICAL_PACKETS = 6;

    [Token(Token = "0x4009D53")]
    public const int MAX_PACKETS_QUEUE = 127;

    [Token(Token = "0x4009D54")]
    private const int HANDS_TYPE_BITS_COUNT = 3;

    [Token(Token = "0x4009D55")]
    [FieldOffset(Offset = "0x0")]
    public static Client2ServerPacket DEFAULT_CLIENT2_SERVER_PACKET;

    [Token(Token = "0x4009D56")]
    private const int MAX_USUAL_FPS = 120;

    [Token(Token = "0x4009D57")]
    public const float LOWEST_USUAL_DELTA_TIME = 1f / 120f;

    [Token(Token = "0x4009D58")]
    private const float USUAL_DELTA_TIME_RESOLUTION = 2f / 4096f;

    [Token(Token = "0x4009D59")]
    private const float PRECISE_DELTA_TIME_RESOLUTION_MULTIPLIER = 0.1f;

    [Token(Token = "0x4009D5A")]
    [FieldOffset(Offset = "0x620")]
    private static readonly FloatQuantizer _usualDeltaTimeQuantizer;

    [Token(Token = "0x4009D5B")]
    [FieldOffset(Offset = "0x63C")]
    private static readonly FloatQuantizer _preciseDeltaTimeQuantizer;

    [Token(Token = "0x4009D5C")]
    [FieldOffset(Offset = "0x0")]
    public bool HasCriticalData;

    [Token(Token = "0x4009D5D")]
    [FieldOffset(Offset = "0x2")]
    public ushort? RTT;

    [Token(Token = "0x4009D5E")]
    [FieldOffset(Offset = "0x6")]
    public bool IsExtraPrecisionMovement;

    [Token(Token = "0x4009D5F")]
    [FieldOffset(Offset = "0x8")]
    public float TempDeltaTime;

    [Token(Token = "0x4009D60")]
    [FieldOffset(Offset = "0xC")]
    public float ClientTime;

    [Token(Token = "0x4009D61")]
    [FieldOffset(Offset = "0x10")]
    public float DeltaTimeFromLastCriticalPacket;

    [Token(Token = "0x4009D62")]
    [FieldOffset(Offset = "0x14")]
    public bool SyncSkills;

    [Token(Token = "0x4009D63")]
    [FieldOffset(Offset = "0x18")]
    public MovementInfoPacket MovementInfoPacket;

    [Token(Token = "0x4009D64")]
    [FieldOffset(Offset = "0x190")]
    public HandsChangePacket HandsChangePacket;

    [Token(Token = "0x4009D65")]
    [FieldOffset(Offset = "0x1B8")]
    public List<InventoryCommandPacket> InventoryCommandPackets;

    [Token(Token = "0x4009D66")]
    [FieldOffset(Offset = "0x1C0")]
    public LootRayInfo? LootRayInfo;

    [Token(Token = "0x4009D67")]
    [FieldOffset(Offset = "0x1DC")]
    public EHandsTypePacket HandsTypePacket;

    [Token(Token = "0x4009D68")]
    [FieldOffset(Offset = "0x1E0")]
    public FirearmPacket FirearmPacket;

    [Token(Token = "0x4009D69")]
    [FieldOffset(Offset = "0x420")]
    public GrenadePacket GrenadePacket;

    [Token(Token = "0x4009D6A")]
    [FieldOffset(Offset = "0x468")]
    public KnifePacket KnifePacket;

    [Token(Token = "0x4009D6B")]
    [FieldOffset(Offset = "0x4B8")]
    public PhraseCommandPacket PhraseCommandPacket;

    [Token(Token = "0x4009D6C")]
    [FieldOffset(Offset = "0x4C4")]
    public EmptyHandPacket EmptyHandPacket;

    [Token(Token = "0x4009D6D")]
    [FieldOffset(Offset = "0x4C9")]
    public UsableItemPacket UsableItemPacket;

    [Token(Token = "0x4009D6E")]
    [FieldOffset(Offset = "0x4D4")]
    public TripwireSoundInteractionPacket TripwireSoundInteractionPacket;

    [Token(Token = "0x4009D6F")]
    [FieldOffset(Offset = "0x4E0")]
    public Player.EVoipState VoipState;

    [Token(Token = "0x4009D70")]
    [FieldOffset(Offset = "0x4E1")]
    public bool IsTalked;

    [Token(Token = "0x4009D71")]
    [FieldOffset(Offset = "0x4E2")]
    public bool? IsVoiceMuffled;

    [Token(Token = "0x4009D72")]
    [FieldOffset(Offset = "0x4E4")]
    public bool? IsUnderRoof;

    [Token(Token = "0x4009D73")]
    [FieldOffset(Offset = "0x4E8")]
    public ViewPacket ViewPacket;

    [Token(Token = "0x4009D74")]
    [FieldOffset(Offset = "0x4EC")]
    public CancelApplyingItemPacket? CancelApplyingItemPacket;

    [Token(Token = "0x4009D75")]
    [FieldOffset(Offset = "0x4F0")]
    public StopSearchContentPacket? StopSearchContentPacket;

    [Token(Token = "0x4009D76")]
    [FieldOffset(Offset = "0x500")]
    public StopRecorderPacket? StopRecorderPacket;

    [Token(Token = "0x4009D77")]
    [FieldOffset(Offset = "0x508")]
    public RaidDialogEntryPointCommandPacket? RaidDialogEntryPointCommandPacket;

    [Token(Token = "0x4009D78")]
    [FieldOffset(Offset = "0x520")]
    public CutsceneInteractionPacket? CutsceneEndedPacket;

    [Token(Token = "0x4009D79")]
    [FieldOffset(Offset = "0x53C")]
    public DropCutscenePacket? DropCutscenePacket;

    [Token(Token = "0x4009D7A")]
    [FieldOffset(Offset = "0x540")]
    public CutsceneViewCompletePacket? CutsceneViewCompletePacket;

    [Token(Token = "0x4009D7B")]
    [FieldOffset(Offset = "0x558")]
    public HeadlightsComboPacket? HelmetLightPacket;

    [Token(Token = "0x4009D7C")]
    [FieldOffset(Offset = "0x570")]
    public DevelopHealPacket? DevelopHealPacket;

    [Token(Token = "0x4009D7D")]
    [FieldOffset(Offset = "0x57C")]
    public DevelopTeleportPacket? DevelopTeleportPacket;

    [Token(Token = "0x4009D7E")]
    [FieldOffset(Offset = "0x58C")]
    public DevelopSetDamageCoeffPacket? DevelopSetDamageCoeffPacket;

    [Token(Token = "0x4009D7F")]
    [FieldOffset(Offset = "0x598")]
    public DevelopContainerHidePacket? DevelopContainerHidePacket;

    [Token(Token = "0x4009D80")]
    [FieldOffset(Offset = "0x5B0")]
    public DevelopEnableServerHitDebuggingPacket? DevelopEnableServerHitDebuggingPacket;

    [Token(Token = "0x4009D81")]
    [FieldOffset(Offset = "0x5B4")]
    public DevelopKillMePacket? DevelopKillMePacket;

    [Token(Token = "0x4009D82")]
    [FieldOffset(Offset = "0x5C0")]
    public DevelopKillAllAIsPacket? DevelopKillAllAIs;

    [Token(Token = "0x4009D83")]
    [FieldOffset(Offset = "0x5C4")]
    public DevelopSpawnAIPacket? DevelopSpawnAI;

    [Token(Token = "0x4009D84")]
    [FieldOffset(Offset = "0x5CC")]
    public DevelopStartEvent? DevelopStartEvent;

    [Token(Token = "0x4009D85")]
    [FieldOffset(Offset = "0x5D4")]
    public DevelopSnapshotAllPlayers? DevelopSnapshotAllPlayers;

    [Token(Token = "0x4009D86")]
    [FieldOffset(Offset = "0x5D8")]
    public DevelopAirdrop? DevelopAirdrop;

    [Token(Token = "0x4009D87")]
    [FieldOffset(Offset = "0x5EC")]
    public DevelopUnlockAllDoors? DevelopUnlockAllDoors;

    [Token(Token = "0x4009D88")]
    [FieldOffset(Offset = "0x5EF")]
    public DevelopResetDiscardLimitsPacket? DevelopResetDiscardLimits;

    [Token(Token = "0x4009D89")]
    [FieldOffset(Offset = "0x5F1")]
    public DevelopResetBufferZoneUsageTimePacket? DevelopResetBufferZoneUsageTime;

    [Token(Token = "0x4009D8A")]
    [FieldOffset(Offset = "0x5F4")]
    public DevelopSetBufferZoneAccessPacket? DevelopSetBufferZoneAccess;

    [Token(Token = "0x4009D8B")]
    [FieldOffset(Offset = "0x5FC")]
    public DevelopSetEncodedRadioTransmitterPacket? DevelopSetEncodedRadioTransmitter;

    [Token(Token = "0x4009D8C")]
    [FieldOffset(Offset = "0x5FE")]
    public DevelopSetActiveLighthouseTraderZoneDebugPacket? DevelopSetActiveLighthouseTraderZoneDebug;

    [Token(Token = "0x4009D8D")]
    [FieldOffset(Offset = "0x600")]
    public DevelopLighthouseKeeperServicesPacket? DevelopLighthouseKeeperServicesDebug;

    [Token(Token = "0x4009D8E")]
    [FieldOffset(Offset = "0x604")]
    public DevelopBtrSupportServicePacket? DevelopBtrSupportServiceDebug;

    [Token(Token = "0x4009D8F")]
    [FieldOffset(Offset = "0x60C")]
    public PacketAuxiliaryData PacketAuxiliaryData;

    [Token(Token = "0x4009D90")]
    [FieldOffset(Offset = "0x618")]
    public ulong FrameId;

    [Token(Token = "0x4009D91")]
    private const int MAX_FRAMES_DIFF = 15;

    [Token(Token = "0x17001A93")]
    public bool HasImportantData
    {
        [Token(Token = "0x600B108")]
        [Address(RVA = "0x819920", Offset = "0x818320", VA = "0x180819920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B108 token=0x600B108 RVA=0x819920"); }
    }

    [Token(Token = "0x17001A94")]
    public bool HasCommandsForHands
    {
        [Token(Token = "0x600B116")]
        [Address(RVA = "0x81DBC0", Offset = "0x81C5C0", VA = "0x18081DBC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B116 token=0x600B116 RVA=0x81DBC0"); }
    }

    [Token(Token = "0x600B109")]
    [Address(RVA = "0x819CD0", Offset = "0x8186D0", VA = "0x180819CD0")]
    public static void SerializeDiffUsing(IBitWriterStream writer, ref Client2ServerPacket current, Client2ServerPacket prevFrame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B109 token=0x600B109 RVA=0x819CD0");
    }

    [Token(Token = "0x600B10A")]
    [Address(RVA = "0x81BA20", Offset = "0x81A420", VA = "0x18081BA20")]
    public static bool DeserializeDiffUsing(IBitReaderStream reader, ref Client2ServerPacket current, Client2ServerPacket prevFrame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B10A token=0x600B10A RVA=0x81BA20");
    }

    [Token(Token = "0x600B10B")]
    [Address(RVA = "0x81CDC0", Offset = "0x81B7C0", VA = "0x18081CDC0")]
    public void Set(MovementInfoPacket movementInfoPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B10B token=0x600B10B RVA=0x81CDC0");
    }

    [Token(Token = "0x600B10C")]
    [Address(RVA = "0x81CEC0", Offset = "0x81B8C0", VA = "0x18081CEC0")]
    public void AddInventoryCommand(InventoryCommandPacket inventoryCommandPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B10C token=0x600B10C RVA=0x81CEC0");
    }

    [Token(Token = "0x600B10D")]
    [Address(RVA = "0x81D040", Offset = "0x81BA40", VA = "0x18081D040")]
    public void AddInventoryCommand(InventoryCommandPacket inventoryCommandPacket, Vector3 origin, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B10D token=0x600B10D RVA=0x81D040");
    }

    [Token(Token = "0x600B10E")]
    [Address(RVA = "0x81D170", Offset = "0x81BB70", VA = "0x18081D170")]
    public void AddInventoryCommand(Vector3 origin, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B10E token=0x600B10E RVA=0x81D170");
    }

    [Token(Token = "0x600B10F")]
    [Address(RVA = "0x81D250", Offset = "0x81BC50", VA = "0x18081D250")]
    public void Set(FirearmPacket firearmPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B10F token=0x600B10F RVA=0x81D250");
    }

    [Token(Token = "0x600B110")]
    [Address(RVA = "0x81D470", Offset = "0x81BE70", VA = "0x18081D470")]
    public void Set(GrenadePacket grenadePacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B110 token=0x600B110 RVA=0x81D470");
    }

    [Token(Token = "0x600B111")]
    [Address(RVA = "0x81D5F0", Offset = "0x81BFF0", VA = "0x18081D5F0")]
    public void Set(KnifePacket knifePacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B111 token=0x600B111 RVA=0x81D5F0");
    }

    [Token(Token = "0x600B112")]
    [Address(RVA = "0x81D7C0", Offset = "0x81C1C0", VA = "0x18081D7C0")]
    public void Set(EmptyHandPacket emptyHandPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B112 token=0x600B112 RVA=0x81D7C0");
    }

    [Token(Token = "0x600B113")]
    [Address(RVA = "0x81D920", Offset = "0x81C320", VA = "0x18081D920")]
    public void Set(UsableItemPacket usableItemPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B113 token=0x600B113 RVA=0x81D920");
    }

    [Token(Token = "0x600B114")]
    [Address(RVA = "0x81DA80", Offset = "0x81C480", VA = "0x18081DA80")]
    public void Set(HandsChangePacket handsChangePacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B114 token=0x600B114 RVA=0x81DA80");
    }

    [Token(Token = "0x600B115")]
    [Address(RVA = "0x81DB00", Offset = "0x81C500", VA = "0x18081DB00")]
    public void SetPhraseCommand(EPhraseTrigger phraseCommand, int netPhraseId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B115 token=0x600B115 RVA=0x81DB00");
    }

    [Token(Token = "0x600B117")]
    [Address(RVA = "0x81DC80", Offset = "0x81C680", VA = "0x18081DC80")]
    public void ClearNonStaticData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B117 token=0x600B117 RVA=0x81DC80");
    }

    [Token(Token = "0x600B118")]
    [Address(RVA = "0x81E410", Offset = "0x81CE10", VA = "0x18081E410")]
    static Client2ServerPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B118 token=0x600B118 RVA=0x81E410");
    }
}
