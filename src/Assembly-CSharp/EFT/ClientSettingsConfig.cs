// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x200170D")]
public class ClientSettingsConfig
{
    [Token(Token = "0x200170E")]
    public class ReleaseProfilerSettings
    {
        [Token(Token = "0x40089A1")]
        [FieldOffset(Offset = "0x10")]
        public bool Enabled;

        [Token(Token = "0x40089A2")]
        [FieldOffset(Offset = "0x18")]
        public double RecordTriggerValue;

        [Token(Token = "0x40089A3")]
        [FieldOffset(Offset = "0x20")]
        public int MaxRecords;

        [Token(Token = "0x6009664")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ReleaseProfilerSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009664 token=0x6009664 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200170F")]
    public class FramerateLimitSettings
    {
        [Token(Token = "0x40089A4")]
        [FieldOffset(Offset = "0x10")]
        public int MinFramerateLimit;

        [Token(Token = "0x40089A5")]
        [FieldOffset(Offset = "0x14")]
        public int MaxFramerateLobbyLimit;

        [Token(Token = "0x40089A6")]
        [FieldOffset(Offset = "0x18")]
        public int MaxFramerateGameLimit;

        [Token(Token = "0x6009665")]
        [Address(RVA = "0x24FAF10", Offset = "0x24F9910", VA = "0x1824FAF10")]
        public FramerateLimitSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009665 token=0x6009665 RVA=0x24FAF10");
        }
    }

    [Token(Token = "0x2001710")]
    public class NetworkStateViewSettings
    {
        [Token(Token = "0x40089A7")]
        [FieldOffset(Offset = "0x10")]
        public int LossThreshold;

        [Token(Token = "0x40089A8")]
        [FieldOffset(Offset = "0x14")]
        public int RttThreshold;

        [Token(Token = "0x6009666")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public NetworkStateViewSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009666 token=0x6009666 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001711")]
    public class GraphicsSettingsData
    {
        [Token(Token = "0x40089A9")]
        [FieldOffset(Offset = "0x10")]
        public bool HBAOShowMode;

        [Token(Token = "0x6009667")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GraphicsSettingsData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009667 token=0x6009667 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4008976")]
    public const int DEFAULT_SEND_RATE_LIMIT = 100;

    [Token(Token = "0x4008977")]
    public const int DEFAULT_KEEP_ALIVE_LIMIT = 60;

    [Token(Token = "0x4008978")]
    public const int DEFAULT_GROUP_STATUS_LIMIT = 20;

    [Token(Token = "0x4008979")]
    public const int DEFAULT_GROUP_STATUS_BUTTON_UPDATE_LIMIT = 7;

    [Token(Token = "0x400897A")]
    public const int DEFAULT_PING_SERVER_RESULT_SEND_INTERVAL = 20;

    [Token(Token = "0x400897B")]
    public const int DEFAULT_PING_SERVERS_INTERVAL = 5;

    [Token(Token = "0x400897C")]
    public const float DEFAULT_MATCHING_SINGLE_START_MAP_LOADING_PERCENT = 0.2f;

    [Token(Token = "0x400897D")]
    [FieldOffset(Offset = "0x10")]
    public bool TurnOffLogging;

    [Token(Token = "0x400897E")]
    [FieldOffset(Offset = "0x11")]
    public bool CollectLoadTimeMetrics;

    [Token(Token = "0x400897F")]
    [FieldOffset(Offset = "0x14")]
    public int ClientSendRateLimit;

    [Token(Token = "0x4008980")]
    [FieldOffset(Offset = "0x18")]
    public int KeepAliveInterval;

    [Token(Token = "0x4008981")]
    [FieldOffset(Offset = "0x1C")]
    public bool KeepAliveStaticInterval;

    [Token(Token = "0x4008982")]
    [FieldOffset(Offset = "0x20")]
    public int GroupStatusInterval;

    [Token(Token = "0x4008983")]
    [FieldOffset(Offset = "0x24")]
    public int GroupStatusButtonInterval;

    [Token(Token = "0x4008984")]
    [FieldOffset(Offset = "0x28")]
    public int PingServerResultSendInterval;

    [Token(Token = "0x4008985")]
    [FieldOffset(Offset = "0x2C")]
    public int PingServersInterval;

    [Token(Token = "0x4008986")]
    [FieldOffset(Offset = "0x30")]
    public int FirstCycleDelaySeconds;

    [Token(Token = "0x4008987")]
    [FieldOffset(Offset = "0x34")]
    public int SecondCycleDelaySeconds;

    [Token(Token = "0x4008988")]
    [FieldOffset(Offset = "0x38")]
    public int NextCycleDelaySeconds;

    [Token(Token = "0x4008989")]
    [FieldOffset(Offset = "0x3C")]
    public int AdditionalRandomDelaySeconds;

    [Token(Token = "0x400898A")]
    [FieldOffset(Offset = "0x40")]
    public int DefaultRetriesCount;

    [Token(Token = "0x400898B")]
    [FieldOffset(Offset = "0x44")]
    public int CriticalRetriesCount;

    [Token(Token = "0x400898C")]
    [FieldOffset(Offset = "0x48")]
    public bool Mark502and504AsNonImportant;

    [Token(Token = "0x400898D")]
    [FieldOffset(Offset = "0x4C")]
    public int SteamSyncCooldownSeconds;

    [Token(Token = "0x400898E")]
    [FieldOffset(Offset = "0x50")]
    public bool DisablePrewarmsSoundsForObservers;

    [Token(Token = "0x400898F")]
    [FieldOffset(Offset = "0x58")]
    public FramerateLimitSettings FramerateLimit;

    [Token(Token = "0x4008990")]
    [FieldOffset(Offset = "0x60")]
    public NetworkStateViewSettings NetworkStateView;

    [Token(Token = "0x4008991")]
    [FieldOffset(Offset = "0x68")]
    public GraphicsSettingsData GraphicsSettings;

    [Token(Token = "0x4008992")]
    [FieldOffset(Offset = "0x70")]
    public InGameMemoryManagement.MemoryManagementSettings MemoryManagementSettings;

    [Token(Token = "0x4008993")]
    [FieldOffset(Offset = "0x84")]
    public bool NVidiaHighlights;

    [Token(Token = "0x4008994")]
    [FieldOffset(Offset = "0x88")]
    public ReleaseProfilerSettings ReleaseProfiler;

    [Token(Token = "0x4008995")]
    [FieldOffset(Offset = "0x90")]
    public bool WebDiagnosticsEnabled;

    [Token(Token = "0x4008996")]
    [FieldOffset(Offset = "0x94")]
    public float WeaponOverlapDistanceCulling;

    [Token(Token = "0x4008997")]
    [FieldOffset(Offset = "0x98")]
    public float AFKTimeoutSeconds;

    [Token(Token = "0x4008998")]
    [FieldOffset(Offset = "0xA0")]
    public string[] RequestsMadeThroughLobby;

    [Token(Token = "0x4008999")]
    [FieldOffset(Offset = "0xA8")]
    public float LobbyKeepAliveInterval;

    [Token(Token = "0x400899A")]
    [FieldOffset(Offset = "0xB0")]
    public float[] RequestConfirmationTimeouts;

    [Token(Token = "0x400899B")]
    [FieldOffset(Offset = "0xB8")]
    public bool ShouldEstablishLobbyConnection;

    [Token(Token = "0x400899C")]
    [FieldOffset(Offset = "0xB9")]
    public bool ShowLobbyReconnectionWindow;

    [Token(Token = "0x400899D")]
    [FieldOffset(Offset = "0xBC")]
    public float LobbyReconnectionWindowDelaySeconds;

    [Token(Token = "0x400899E")]
    [FieldOffset(Offset = "0xC0")]
    public bool ShouldEstablishLegacyConnection;

    [Token(Token = "0x400899F")]
    [FieldOffset(Offset = "0xC4")]
    public float MatchingSingleStartMapLoadingPercent;

    [Token(Token = "0x40089A0")]
    [FieldOffset(Offset = "0xC8")]
    [JsonProperty("AudioSettings")]
    public ClientAudioSettings AudioSettings;

    [Token(Token = "0x6009663")]
    [Address(RVA = "0x24FAC90", Offset = "0x24F9690", VA = "0x1824FAC90")]
    public ClientSettingsConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009663 token=0x6009663 RVA=0x24FAC90");
    }
}
