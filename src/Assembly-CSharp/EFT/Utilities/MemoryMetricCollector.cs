// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x200279E")]
public sealed class MemoryMetricCollector : IMetricsCollector
{
    [Token(Token = "0x400DDDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly float? _memoryMeasureInterval;

    [Token(Token = "0x400DDE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _memoryMeasureTime;

    [Token(Token = "0x400DDE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private List<ulong> _memoryList;

    [Token(Token = "0x400DDE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ulong[] Memory__BackingField;

    [Token(Token = "0x400DDE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Stopped__BackingField;

    [Token(Token = "0x1700241F")]
    public ulong[] Memory
    {
        [Token(Token = "0x600F7D3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7D3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Memory__BackingField;
        }
        [Token(Token = "0x600F7D4")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7D4 token=0x600F7D4 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002420")]
    public bool Stopped
    {
        [Token(Token = "0x600F7D5")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7D5 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stopped__BackingField;
        }
        [Token(Token = "0x600F7D6")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F7D6 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Stopped__BackingField = value;
        }
    }

    [Token(Token = "0x600F7D2")]
    [Address(RVA = "0xE42940", Offset = "0xE41340", VA = "0x180E42940")]
    public MemoryMetricCollector([Optional] float? memoryMeasureInterval, float minimalMemoryMeasureInterval = 30f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7D2 token=0x600F7D2 RVA=0xE42940");
    }

    [Token(Token = "0x600F7D7")]
    [Address(RVA = "0xE42A00", Offset = "0xE41400", VA = "0x180E42A00", Slot = "5")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7D7 token=0x600F7D7 RVA=0xE42A00");
    }

    [Token(Token = "0x600F7D8")]
    [Address(RVA = "0xE42B60", Offset = "0xE41560", VA = "0x180E42B60", Slot = "6")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7D8 token=0x600F7D8 RVA=0xE42B60");
    }

    [Token(Token = "0x600F7D9")]
    [Address(RVA = "0xE42C80", Offset = "0xE41680", VA = "0x180E42C80", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7D9 token=0x600F7D9 RVA=0xE42C80");
    }
}
