// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityDiagnostics;
using UnityEngine;
using UnityEngine.Profiling;

[Token(Token = "0x2000AB0")]
public class ApplicationConfig
{
    [Serializable]
    [Token(Token = "0x2000AB1")]
    public class PoolsSettings
    {
        [Token(Token = "0x400407F")]
        [FieldOffset(Offset = "0x10")]
        public int AmmoPoolSize;

        [Token(Token = "0x4004080")]
        [FieldOffset(Offset = "0x14")]
        public int WeaponsPoolSize;

        [Token(Token = "0x4004081")]
        [FieldOffset(Offset = "0x18")]
        public int MagsPoolSize;

        [Token(Token = "0x4004082")]
        [FieldOffset(Offset = "0x1C")]
        public int ItemsPoolSize;

        [Token(Token = "0x4004083")]
        [FieldOffset(Offset = "0x20")]
        public int PlayersPoolSize;

        [Token(Token = "0x4004084")]
        [FieldOffset(Offset = "0x28")]
        public Dictionary<ResourceType, int> AutoMaintainMinPoolSize;

        [Token(Token = "0x4004085")]
        [FieldOffset(Offset = "0x30")]
        public int FreeFrameTimeWindow;

        [Token(Token = "0x4004086")]
        [FieldOffset(Offset = "0x34")]
        public int AvgTimeBufferSize;

        [Token(Token = "0x4004087")]
        [FieldOffset(Offset = "0x38")]
        public float MaxAvgFrameLoad;

        [Token(Token = "0x4004088")]
        [FieldOffset(Offset = "0x3C")]
        public bool ContinuationProfilerEnabled;

        [Token(Token = "0x6004B46")]
        [Address(RVA = "0x1E14020", Offset = "0x1E12A20", VA = "0x181E14020")]
        public PoolsSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B46 token=0x6004B46 RVA=0x1E14020");
        }
    }

    [Serializable]
    [Token(Token = "0x2000AB2")]
    public class ProfilingSettings
    {
        [Token(Token = "0x4004089")]
        [FieldOffset(Offset = "0x10")]
        public bool EnableInGameSpikeAnalyzer;

        [Token(Token = "0x400408A")]
        [FieldOffset(Offset = "0x11")]
        public ProfilerHelper.EPauseReason PauseReason;

        [Token(Token = "0x400408B")]
        [FieldOffset(Offset = "0x14")]
        public ProfilerHelper.DetectType DetectType;

        [Token(Token = "0x400408C")]
        [FieldOffset(Offset = "0x18")]
        public float TriggerTime;

        [Token(Token = "0x400408D")]
        [FieldOffset(Offset = "0x1C")]
        public int FramesCountPerFile;

        [Token(Token = "0x400408E")]
        [FieldOffset(Offset = "0x20")]
        public string WorkingDirectory;

        [Token(Token = "0x400408F")]
        [FieldOffset(Offset = "0x28")]
        public ProfilerArea[] ProfilingAreas;

        [Token(Token = "0x6004B47")]
        [Address(RVA = "0x1E14230", Offset = "0x1E12C30", VA = "0x181E14230")]
        public ProfilingSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B47 token=0x6004B47 RVA=0x1E14230");
        }
    }

    [Serializable]
    [Token(Token = "0x2000AB3")]
    public class CharacterControllerSettings
    {
        [Token(Token = "0x4004090")]
        [FieldOffset(Offset = "0x10")]
        public CharacterControllerSpawner.Mode ObservedPlayerMode;

        [Token(Token = "0x4004091")]
        [FieldOffset(Offset = "0x18")]
        public CharacterControllerSpawner.Mode ClientPlayerMode;

        [Token(Token = "0x4004092")]
        [FieldOffset(Offset = "0x20")]
        public CharacterControllerSpawner.Mode BotPlayerMode;

        [Token(Token = "0x6004B48")]
        [Address(RVA = "0x1E142D0", Offset = "0x1E12CD0", VA = "0x181E142D0")]
        public CharacterControllerSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B48 token=0x6004B48 RVA=0x1E142D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000AB4")]
    public class PhysicsSettings
    {
        [Token(Token = "0x4004093")]
        [FieldOffset(Offset = "0x10")]
        public bool OverrideMBPSettings;

        [Token(Token = "0x4004094")]
        [FieldOffset(Offset = "0x14")]
        public Bounds OverrideMBPBounds;

        [Token(Token = "0x4004095")]
        [FieldOffset(Offset = "0x2C")]
        public int OverrideMBPSubdivisions;

        [Token(Token = "0x4004096")]
        [FieldOffset(Offset = "0x30")]
        public bool ManualUpdate;

        [Token(Token = "0x4004097")]
        [FieldOffset(Offset = "0x34")]
        public ObjectVisibility.Settings CullingForLoot;

        [Token(Token = "0x4004098")]
        [FieldOffset(Offset = "0x3C")]
        public ObjectVisibility.Settings CullingForGrenade;

        [Token(Token = "0x6004B49")]
        [Address(RVA = "0x1E14470", Offset = "0x1E12E70", VA = "0x181E14470")]
        public PhysicsSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B49 token=0x6004B49 RVA=0x1E14470");
        }
    }

    [Serializable]
    [Token(Token = "0x2000AB5")]
    public class NetworkConfig
    {
        [Token(Token = "0x4004099")]
        [FieldOffset(Offset = "0x10")]
        public int FrameDiffForCorruptedTrigger;

        [Token(Token = "0x6004B4A")]
        [Address(RVA = "0x1E144B0", Offset = "0x1E12EB0", VA = "0x181E144B0")]
        public NetworkConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B4A token=0x6004B4A RVA=0x1E144B0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000AB6")]
    public class LogConfig
    {
        [Token(Token = "0x400409A")]
        [FieldOffset(Offset = "0x10")]
        public bool DisableAllLogs;

        [Token(Token = "0x400409B")]
        [FieldOffset(Offset = "0x14")]
        public float UpdateMetricsInterval;

        [Token(Token = "0x400409C")]
        [FieldOffset(Offset = "0x18")]
        public FrameMeasurer.FrameMeasurerLogger.Config FrameMeasurerLoggerConfig;

        [Token(Token = "0x400409D")]
        [FieldOffset(Offset = "0x20")]
        public int FramesCountForAvgForTimeMeasurers;

        [Token(Token = "0x400409E")]
        [FieldOffset(Offset = "0x24")]
        public int FramesCountForAvgForIncrementMeasurers;

        [Token(Token = "0x6004B4B")]
        [Address(RVA = "0x1E144C0", Offset = "0x1E12EC0", VA = "0x181E144C0")]
        public LogConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B4B token=0x6004B4B RVA=0x1E144C0");
        }
    }

    [Token(Token = "0x4004061")]
    [FieldOffset(Offset = "0x10")]
    public string BackendUrl;

    [Token(Token = "0x4004062")]
    [FieldOffset(Offset = "0x18")]
    public string MatchingVersion;

    [Token(Token = "0x4004063")]
    [FieldOffset(Offset = "0x20")]
    public string BuildVersion;

    [Token(Token = "0x4004064")]
    [FieldOffset(Offset = "0x28")]
    public ERaidMode RaidMode;

    [Token(Token = "0x4004065")]
    [FieldOffset(Offset = "0x30")]
    public PoolsSettings Pools;

    [Token(Token = "0x4004066")]
    [FieldOffset(Offset = "0x38")]
    public int TargetFrameRate;

    [Token(Token = "0x4004067")]
    [FieldOffset(Offset = "0x3C")]
    public bool ResetSettings;

    [Token(Token = "0x4004068")]
    [FieldOffset(Offset = "0x3D")]
    public bool UseSpiritPlayer;

    [Token(Token = "0x4004069")]
    [FieldOffset(Offset = "0x3E")]
    public bool UseSpiritFastAnimator;

    [Token(Token = "0x400406A")]
    [FieldOffset(Offset = "0x3F")]
    public bool UseBodyFastAnimator;

    [Token(Token = "0x400406B")]
    [FieldOffset(Offset = "0x40")]
    public bool UseHandsFastAnimator;

    [Token(Token = "0x400406C")]
    [FieldOffset(Offset = "0x41")]
    public bool DevelopMode;

    [Token(Token = "0x400406D")]
    [FieldOffset(Offset = "0x44")]
    public float FixedFrameRate;

    [Token(Token = "0x400406E")]
    [FieldOffset(Offset = "0x48")]
    public int QualitySettingsAsyncUploadTimeSlice;

    [Token(Token = "0x400406F")]
    [FieldOffset(Offset = "0x4C")]
    public int QualitySettingsAsyncUploadBufferSize;

    [Token(Token = "0x4004070")]
    [FieldOffset(Offset = "0x50")]
    public bool LogWhenShaderIsCompiled;

    [Token(Token = "0x4004071")]
    [FieldOffset(Offset = "0x51")]
    public bool ShowSpiritImage;

    [Token(Token = "0x4004072")]
    [FieldOffset(Offset = "0x52")]
    public bool UseSpiritHack;

    [Token(Token = "0x4004073")]
    [FieldOffset(Offset = "0x58")]
    public ProfilingSettings Profiling;

    [Token(Token = "0x4004074")]
    [FieldOffset(Offset = "0x60")]
    public float MaximumDeltaTime;

    [Token(Token = "0x4004075")]
    [FieldOffset(Offset = "0x64")]
    public int SingleFixedUpdatesMeasurerCountForAVG;

    [Token(Token = "0x4004076")]
    [FieldOffset(Offset = "0x68")]
    public CharacterControllerSettings CharacterController;

    [Token(Token = "0x4004077")]
    [FieldOffset(Offset = "0x70")]
    public PhysicsSettings Physics;

    [Token(Token = "0x4004078")]
    [FieldOffset(Offset = "0x78")]
    public NetworkConfig Network;

    [Token(Token = "0x4004079")]
    [FieldOffset(Offset = "0x80")]
    public float CorpseSyncThreshold;

    [Token(Token = "0x400407A")]
    [FieldOffset(Offset = "0x84")]
    public float DelayToOpenContainer;

    [Token(Token = "0x400407B")]
    [FieldOffset(Offset = "0x88")]
    public bool NoLootForLocalGame;

    [Token(Token = "0x400407C")]
    [FieldOffset(Offset = "0x8C")]
    public int IconSaverScaleFactor;

    [Token(Token = "0x400407D")]
    [FieldOffset(Offset = "0x90")]
    public float LoadForceModeMultiplier;

    [Token(Token = "0x400407E")]
    [FieldOffset(Offset = "0x98")]
    public LogConfig Log;

    [Token(Token = "0x6004B44")]
    [Address(RVA = "0x1E137D0", Offset = "0x1E121D0", VA = "0x181E137D0")]
    public bool PatchConfig(string json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B44 token=0x6004B44 RVA=0x1E137D0");
    }

    [Token(Token = "0x6004B45")]
    [Address(RVA = "0x1E13970", Offset = "0x1E12370", VA = "0x181E13970")]
    public ApplicationConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B45 token=0x6004B45 RVA=0x1E13970");
    }
}
