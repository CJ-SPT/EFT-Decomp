// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027BC")]
public static class CpuAffinityHelper
{
    [Token(Token = "0x20027BD")]
    private struct PROCESSORCORE
    {
        [Token(Token = "0x400DE69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public byte Flags;
    }

    [Token(Token = "0x20027BE")]
    private struct NUMANODE
    {
        [Token(Token = "0x400DE6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public uint NodeNumber;
    }

    [Token(Token = "0x20027BF")]
    private enum PROCESSOR_CACHE_TYPE
    {
        [Token(Token = "0x400DE6C")]
        CacheUnified,

        [Token(Token = "0x400DE6D")]
        CacheInstruction,

        [Token(Token = "0x400DE6E")]
        CacheData,

        [Token(Token = "0x400DE6F")]
        CacheTrace,
    }

    [Token(Token = "0x20027C0")]
    private struct CACHE_DESCRIPTOR
    {
        [Token(Token = "0x400DE70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public byte Level;

        [Token(Token = "0x400DE71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1")]
        public byte Associativity;

        [Token(Token = "0x400DE72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2")]
        public ushort LineSize;

        [Token(Token = "0x400DE73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public uint Size;

        [Token(Token = "0x400DE74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public PROCESSOR_CACHE_TYPE Type;
    }

    [StructLayout(LayoutKind.Explicit)]
    [Token(Token = "0x20027C1")]
    private struct SYSTEM_LOGICAL_PROCESSOR_INFORMATION_UNION
    {
        [Token(Token = "0x400DE75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public PROCESSORCORE ProcessorCore;

        [Token(Token = "0x400DE76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NUMANODE NumaNode;

        [Token(Token = "0x400DE77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CACHE_DESCRIPTOR Cache;

        [Token(Token = "0x400DE78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ulong Reserved1;

        [Token(Token = "0x400DE79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        private ulong Reserved2;
    }

    [Token(Token = "0x20027C2")]
    public enum LOGICAL_PROCESSOR_RELATIONSHIP
    {
        [Token(Token = "0x400DE7B")]
        RelationProcessorCore = 0,

        [Token(Token = "0x400DE7C")]
        RelationNumaNode = 1,

        [Token(Token = "0x400DE7D")]
        RelationCache = 2,

        [Token(Token = "0x400DE7E")]
        RelationProcessorPackage = 3,

        [Token(Token = "0x400DE7F")]
        RelationGroup = 4,

        [Token(Token = "0x400DE80")]
        RelationAll = 65535,
    }

    [Token(Token = "0x20027C3")]
    private struct SYSTEM_LOGICAL_PROCESSOR_INFORMATION
    {
        [Token(Token = "0x400DE81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public UIntPtr ProcessorMask;

        [Token(Token = "0x400DE82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public LOGICAL_PROCESSOR_RELATIONSHIP Relationship;

        [Token(Token = "0x400DE83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SYSTEM_LOGICAL_PROCESSOR_INFORMATION_UNION ProcessorInformation;
    }

    [Serializable]
    [Token(Token = "0x20027C4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DE84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DE85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<SYSTEM_LOGICAL_PROCESSOR_INFORMATION, bool> _003C_003E9__11_0;

        [Token(Token = "0x600F86A")]
        [Address(RVA = "0xE4B300", Offset = "0xE49D00", VA = "0x180E4B300")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F86A token=0x600F86A RVA=0xE4B300");
        }

        [Token(Token = "0x600F86B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F86B token=0x600F86B RVA=0x6C2000");
        }

        [Token(Token = "0x600F86C")]
        [Address(RVA = "0xE4B3A0", Offset = "0xE49DA0", VA = "0x180E4B3A0")]
        internal bool _003CSetAffinityToLogicalCoresEnabled_003Eb__11_0(SYSTEM_LOGICAL_PROCESSOR_INFORMATION information)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F86C token=0x600F86C RVA=0xE4B3A0");
        }
    }

    [Token(Token = "0x400DE68")]
    private const int ERROR_INSUFFICIENT_BUFFER = 122;

    [PreserveSig]
    [Token(Token = "0x600F865")]
    [Address(RVA = "0xE4A850", Offset = "0xE49250", VA = "0x180E4A850")]
    private static extern bool GetLogicalProcessorInformation(IntPtr buffer, ref uint returnLength);

    [PreserveSig]
    [Token(Token = "0x600F866")]
    [Address(RVA = "0xE4A8F0", Offset = "0xE492F0", VA = "0x180E4A8F0")]
    private static extern bool SetProcessAffinityMask(IntPtr hProcess, UIntPtr dwProcessAffinityMask);

    [PreserveSig]
    [Token(Token = "0x600F867")]
    [Address(RVA = "0xE4A980", Offset = "0xE49380", VA = "0x180E4A980")]
    private static extern int GetProcessAffinityMask(int hProcess, ref int lpProcessAffinityMask, ref int systemAffinityMask);

    [Token(Token = "0x600F868")]
    [Address(RVA = "0xE4AA30", Offset = "0xE49430", VA = "0x180E4AA30")]
    public static void SetAffinityToLogicalCoresEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F868 token=0x600F868 RVA=0xE4AA30");
    }

    [Token(Token = "0x600F869")]
    [Address(RVA = "0xE4AEA0", Offset = "0xE498A0", VA = "0x180E4AEA0")]
    private static SYSTEM_LOGICAL_PROCESSOR_INFORMATION[] GetLogicalProcessorInformationBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F869 token=0x600F869 RVA=0xE4AEA0");
    }
}
