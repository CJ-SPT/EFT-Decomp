// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x2002791")]
public abstract class BinMetricCollector : IMetricsCollector
{
    [Serializable]
    [Token(Token = "0x2002792")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DDDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DDDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<uint, bool> _003C_003E9__2_0;

        [Token(Token = "0x400DDDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<uint, uint> _003C_003E9__2_1;

        [Token(Token = "0x600F7AA")]
        [Address(RVA = "0xE41AB0", Offset = "0xE404B0", VA = "0x180E41AB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7AA token=0x600F7AA RVA=0xE41AB0");
        }

        [Token(Token = "0x600F7AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7AB token=0x600F7AB RVA=0x6C2000");
        }

        [Token(Token = "0x600F7AC")]
        [Address(RVA = "0xE41B50", Offset = "0xE40550", VA = "0x180E41B50")]
        internal bool _003C_002Ector_003Eb__2_0(uint value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7AC token=0x600F7AC RVA=0xE41B50");
        }

        [Token(Token = "0x600F7AD")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal uint _003C_002Ector_003Eb__2_1(uint key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7AD token=0x600F7AD RVA=0x947D40");
        }
    }

    [Token(Token = "0x400DDD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly uint[] _keys;

    [Token(Token = "0x400DDD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected ulong[] _values;

    [Token(Token = "0x400DDD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Metrics.Timing[] Timings__BackingField;

    [Token(Token = "0x400DDDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool Stopped__BackingField;

    [Token(Token = "0x400DDDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private bool Paused__BackingField;

    [Token(Token = "0x17002410")]
    public Metrics.Timing[] Timings
    {
        [Token(Token = "0x600F79C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F79C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Timings__BackingField;
        }
        [Token(Token = "0x600F79D")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F79D token=0x600F79D RVA=0x710A20"); }
    }

    [Token(Token = "0x17002411")]
    public bool Stopped
    {
        [Token(Token = "0x600F79E")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F79E nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stopped__BackingField;
        }
        [Token(Token = "0x600F79F")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F79F nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Stopped__BackingField = value;
        }
    }

    [Token(Token = "0x17002412")]
    public bool Paused
    {
        [Token(Token = "0x600F7A0")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F7A0 nativeRVA=0xD45950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Paused__BackingField;
        }
        [Token(Token = "0x600F7A1")]
        [Address(RVA = "0xD45960", Offset = "0xD44360", VA = "0x180D45960")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F7A1 nativeRVA=0xD45960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Paused__BackingField = value;
        }
    }

    [Token(Token = "0x17002413")]
    public abstract string Name
    {
        [Token(Token = "0x600F7A7")]
        get;
    }

    [Token(Token = "0x600F79B")]
    [Address(RVA = "0xE41090", Offset = "0xE3FA90", VA = "0x180E41090")]
    protected BinMetricCollector([Optional] uint[] keys)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F79B token=0x600F79B RVA=0xE41090");
    }

    [Token(Token = "0x600F7A2")]
    [Address(RVA = "0xE41670", Offset = "0xE40070", VA = "0x180E41670", Slot = "5")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7A2 token=0x600F7A2 RVA=0xE41670");
    }

    [Token(Token = "0x600F7A3")]
    [Address(RVA = "0xE41700", Offset = "0xE40100", VA = "0x180E41700", Slot = "6")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7A3 token=0x600F7A3 RVA=0xE41700");
    }

    [Token(Token = "0x600F7A4")]
    [Address(RVA = "0xE41780", Offset = "0xE40180", VA = "0x180E41780", Slot = "8")]
    public virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7A4 token=0x600F7A4 RVA=0xE41780");
    }

    [Token(Token = "0x600F7A5")]
    [Address(RVA = "0xE417D0", Offset = "0xE401D0", VA = "0x180E417D0")]
    protected void IncrementBin(uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7A5 token=0x600F7A5 RVA=0xE417D0");
    }

    [Token(Token = "0x600F7A6")]
    protected abstract uint GetCurrentValue();

    [Token(Token = "0x600F7A8")]
    [Address(RVA = "0xE418A0", Offset = "0xE402A0", VA = "0x180E418A0")]
    private static int BinarySearchBinIndex(uint[] keys, uint value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7A8 token=0x600F7A8 RVA=0xE418A0");
    }

    [Token(Token = "0x600F7A9")]
    [Address(RVA = "0xE41960", Offset = "0xE40360", VA = "0x180E41960", Slot = "11")]
    protected virtual Metrics.Timing[] GetTimings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7A9 token=0x600F7A9 RVA=0xE41960");
    }
}
