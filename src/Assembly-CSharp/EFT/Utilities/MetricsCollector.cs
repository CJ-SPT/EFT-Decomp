// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027A0")]
public abstract class MetricsCollector : IMetricsCollector
{
    [Token(Token = "0x400DDE4")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<IMetricsCollector> _metricsCollectors;

    [Token(Token = "0x400DDE5")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<BinMetricCollector> _binMetricsCollectors;

    [Token(Token = "0x400DDE6")]
    [FieldOffset(Offset = "0x20")]
    private readonly IRaidCounter _raidCounter;

    [Token(Token = "0x400DDE7")]
    [FieldOffset(Offset = "0x28")]
    private float _startTime;

    [Token(Token = "0x400DDE8")]
    [FieldOffset(Offset = "0x2C")]
    private float _timeSpan;

    [Token(Token = "0x400DDE9")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private FrameBinMetricCollector FrameBinMetricCollector__BackingField;

    [Token(Token = "0x400DDEA")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private MemoryMetricCollector MemoryMetricCollector__BackingField;

    [Token(Token = "0x400DDEB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Metrics Metrics__BackingField;

    [Token(Token = "0x400DDEC")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool Stopped__BackingField;

    [Token(Token = "0x17002423")]
    public FrameBinMetricCollector FrameBinMetricCollector
    {
        [Token(Token = "0x600F7DE")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7DE nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FrameBinMetricCollector__BackingField;
        }
        [Token(Token = "0x600F7DF")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7DF token=0x600F7DF RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17002424")]
    public MemoryMetricCollector MemoryMetricCollector
    {
        [Token(Token = "0x600F7E0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7E0 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MemoryMetricCollector__BackingField;
        }
        [Token(Token = "0x600F7E1")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7E1 token=0x600F7E1 RVA=0x72C160"); }
    }

    [Token(Token = "0x17002425")]
    public Metrics Metrics
    {
        [Token(Token = "0x600F7E2")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7E2 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Metrics__BackingField;
        }
        [Token(Token = "0x600F7E3")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7E3 token=0x600F7E3 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17002426")]
    public bool Stopped
    {
        [Token(Token = "0x600F7E4")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7E4 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stopped__BackingField;
        }
        [Token(Token = "0x600F7E5")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F7E5 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Stopped__BackingField = value;
        }
    }

    [Token(Token = "0x600F7DC")]
    [Address(RVA = "0xE42DC0", Offset = "0xE417C0", VA = "0x180E42DC0")]
    protected MetricsCollector(IRaidCounter raidCounter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7DC token=0x600F7DC RVA=0xE42DC0");
    }

    [Token(Token = "0x600F7DD")]
    [Address(RVA = "0xE42FA0", Offset = "0xE419A0", VA = "0x180E42FA0")]
    protected void Register(IMetricsCollector metricsCollector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7DD token=0x600F7DD RVA=0xE42FA0");
    }

    [Token(Token = "0x600F7E6")]
    [Address(RVA = "0xE430F0", Offset = "0xE41AF0", VA = "0x180E430F0", Slot = "5")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7E6 token=0x600F7E6 RVA=0xE430F0");
    }

    [Token(Token = "0x600F7E7")]
    [Address(RVA = "0xE433A0", Offset = "0xE41DA0", VA = "0x180E433A0", Slot = "8")]
    public virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7E7 token=0x600F7E7 RVA=0xE433A0");
    }

    [Token(Token = "0x600F7E8")]
    [Address(RVA = "0xE43A30", Offset = "0xE42430", VA = "0x180E43A30", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7E8 token=0x600F7E8 RVA=0xE43A30");
    }
}
