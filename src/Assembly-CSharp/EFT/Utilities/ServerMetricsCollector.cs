// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027A5")]
public sealed class ServerMetricsCollector : MetricsCollector
{
    [Token(Token = "0x400DDFE")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly RenderBinMetricCollector RenderBinMetricCollector__BackingField;

    [Token(Token = "0x400DDFF")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly GameUpdateBinMetricCollector GameUpdateBinMetricCollector__BackingField;

    [Token(Token = "0x400DE00")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly MaxRttBinMetricCollector MaxRttBinMetricCollector__BackingField;

    [Token(Token = "0x400DE01")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly MaxLossBinMetricCollector MaxLossBinMetricCollector__BackingField;

    [Token(Token = "0x400DE02")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly MaxClientServerTimeDiffBinMetricCollector MaxClientServerTimeDiffBinMetricCollector__BackingField;

    [Token(Token = "0x400DE03")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly MaxClientServerTimeDiffByPlayerBinMetricCollector MaxClientServerTimeDiffByPlayerBinMetricCollector__BackingField;

    [Token(Token = "0x400DE04")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly MaxPacketsQueueCountBinMetricCollector MaxPacketsQueueCountBinMetricCollector__BackingField;

    [Token(Token = "0x400DE05")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly MaxPacketsQueueTimeBinMetricCollector MaxPacketsQueueTimeBinMetricCollector__BackingField;

    [Token(Token = "0x400DE06")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly FixedUpdateBinMetricCollector FixedUpdateBinMetricCollector__BackingField;

    [Token(Token = "0x400DE07")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private readonly FrameWithoutFixedUpdatesBinMetricCollector FrameWithoutFixedUpdatesBinMetricCollector__BackingField;

    [Token(Token = "0x400DE08")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly ReceivedPacketsCountBinMetricCollector ReceivedPacketsCountBinMetricCollector__BackingField;

    [Token(Token = "0x400DE09")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly UnprocessedPacketsCountBinMetricCollector UnprocessedPacketsCountBinMetricCollector__BackingField;

    [Token(Token = "0x17002429")]
    public RenderBinMetricCollector RenderBinMetricCollector
    {
        [Token(Token = "0x600F7F1")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F1 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RenderBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700242A")]
    public GameUpdateBinMetricCollector GameUpdateBinMetricCollector
    {
        [Token(Token = "0x600F7F2")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F2 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameUpdateBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700242B")]
    public MaxRttBinMetricCollector MaxRttBinMetricCollector
    {
        [Token(Token = "0x600F7F3")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F3 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRttBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700242C")]
    public MaxLossBinMetricCollector MaxLossBinMetricCollector
    {
        [Token(Token = "0x600F7F4")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F4 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxLossBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700242D")]
    public MaxClientServerTimeDiffBinMetricCollector MaxClientServerTimeDiffBinMetricCollector
    {
        [Token(Token = "0x600F7F5")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F5 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClientServerTimeDiffBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700242E")]
    public MaxClientServerTimeDiffByPlayerBinMetricCollector MaxClientServerTimeDiffByPlayerBinMetricCollector
    {
        [Token(Token = "0x600F7F6")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F6 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClientServerTimeDiffByPlayerBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700242F")]
    public MaxPacketsQueueCountBinMetricCollector MaxPacketsQueueCountBinMetricCollector
    {
        [Token(Token = "0x600F7F7")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F7 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxPacketsQueueCountBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x17002430")]
    public MaxPacketsQueueTimeBinMetricCollector MaxPacketsQueueTimeBinMetricCollector
    {
        [Token(Token = "0x600F7F8")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F8 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxPacketsQueueTimeBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x17002431")]
    public FixedUpdateBinMetricCollector FixedUpdateBinMetricCollector
    {
        [Token(Token = "0x600F7F9")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7F9 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FixedUpdateBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x17002432")]
    public FrameWithoutFixedUpdatesBinMetricCollector FrameWithoutFixedUpdatesBinMetricCollector
    {
        [Token(Token = "0x600F7FA")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7FA nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FrameWithoutFixedUpdatesBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x17002433")]
    public ReceivedPacketsCountBinMetricCollector ReceivedPacketsCountBinMetricCollector
    {
        [Token(Token = "0x600F7FB")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7FB nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReceivedPacketsCountBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x17002434")]
    public UnprocessedPacketsCountBinMetricCollector UnprocessedPacketsCountBinMetricCollector
    {
        [Token(Token = "0x600F7FC")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7FC nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnprocessedPacketsCountBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x600F7FD")]
    [Address(RVA = "0xE43E30", Offset = "0xE42830", VA = "0x180E43E30")]
    public ServerMetricsCollector(ServerMetricsConfig metricsConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7FD token=0x600F7FD RVA=0xE43E30");
    }
}
