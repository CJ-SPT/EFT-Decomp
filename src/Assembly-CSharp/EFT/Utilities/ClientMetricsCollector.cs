// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027B6")]
public sealed class ClientMetricsCollector : MetricsCollector
{
    [Token(Token = "0x400DE3C")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly RenderBinMetricCollector RenderBinMetricCollector__BackingField;

    [Token(Token = "0x400DE3D")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly GameUpdateBinMetricCollector GameUpdateBinMetricCollector__BackingField;

    [Token(Token = "0x400DE3E")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly ProfilerHelper.EPauseReason SettingsPauseReason__BackingField;

    [Token(Token = "0x400DE3F")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static ProfilerHelper.EPauseReason PauseReason__BackingField;

    [Token(Token = "0x1700243B")]
    public RenderBinMetricCollector RenderBinMetricCollector
    {
        [Token(Token = "0x600F831")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F831 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RenderBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700243C")]
    public GameUpdateBinMetricCollector GameUpdateBinMetricCollector
    {
        [Token(Token = "0x600F832")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F832 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameUpdateBinMetricCollector__BackingField;
        }
    }

    [Token(Token = "0x1700243D")]
    public ProfilerHelper.EPauseReason SettingsPauseReason
    {
        [Token(Token = "0x600F834")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F834 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SettingsPauseReason__BackingField;
        }
    }

    [Token(Token = "0x1700243E")]
    public static ProfilerHelper.EPauseReason PauseReason
    {
        [Token(Token = "0x600F835")]
        [Address(RVA = "0xE47E20", Offset = "0xE46820", VA = "0x180E47E20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F835 token=0x600F835 RVA=0xE47E20"); }
        [Token(Token = "0x600F836")]
        [Address(RVA = "0xE47E60", Offset = "0xE46860", VA = "0x180E47E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F836 token=0x600F836 RVA=0xE47E60"); }
    }

    [Token(Token = "0x1700243F")]
    public static bool Paused
    {
        [Token(Token = "0x600F837")]
        [Address(RVA = "0xE47EA0", Offset = "0xE468A0", VA = "0x180E47EA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F837 token=0x600F837 RVA=0xE47EA0"); }
    }

    [Token(Token = "0x600F833")]
    [Address(RVA = "0xE47B40", Offset = "0xE46540", VA = "0x180E47B40")]
    public ClientMetricsCollector(ClientMetricsConfig metricsConfig, IRaidCounter raidCounter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F833 token=0x600F833 RVA=0xE47B40");
    }

    [Token(Token = "0x600F838")]
    [Address(RVA = "0xE47EE0", Offset = "0xE468E0", VA = "0x180E47EE0")]
    public void TryPauseFrameRelatedMetrics(ProfilerHelper.EPauseReason pauseReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F838 token=0x600F838 RVA=0xE47EE0");
    }

    [Token(Token = "0x600F839")]
    [Address(RVA = "0xE48010", Offset = "0xE46A10", VA = "0x180E48010")]
    public void TryResumeFrameRelatedMetrics(ProfilerHelper.EPauseReason pauseReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F839 token=0x600F839 RVA=0xE48010");
    }

    [Token(Token = "0x600F83A")]
    [Address(RVA = "0xE48150", Offset = "0xE46B50", VA = "0x180E48150")]
    private void PauseFrameRelatedMetrics(bool pause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F83A token=0x600F83A RVA=0xE48150");
    }
}
