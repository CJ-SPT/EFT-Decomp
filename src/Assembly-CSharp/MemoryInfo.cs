// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20009C1")]
public static class MemoryInfo
{
    [Token(Token = "0x20009C2")]
    public struct ProcessMemoryCounters
    {
        [Token(Token = "0x40038A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public uint cb;

        [Token(Token = "0x40038A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public uint PageFaultCount;

        [Token(Token = "0x40038A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public ulong PeakWorkingSetSize;

        [Token(Token = "0x40038A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ulong WorkingSetSize;

        [Token(Token = "0x40038A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ulong QuotaPeakPagedPoolUsage;

        [Token(Token = "0x40038A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ulong QuotaPagedPoolUsage;

        [Token(Token = "0x40038AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ulong QuotaPeakNonPagedPoolUsage;

        [Token(Token = "0x40038AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ulong QuotaNonPagedPoolUsage;

        [Token(Token = "0x40038AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ulong PagefileUsage;

        [Token(Token = "0x40038AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ulong PeakPagefileUsage;

        [Token(Token = "0x600460B")]
        [Address(RVA = "0x1DB20D0", Offset = "0x1DB0AD0", VA = "0x181DB20D0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600460B token=0x600460B RVA=0x1DB20D0");
        }
    }

    [PreserveSig]
    [Token(Token = "0x6004607")]
    [Address(RVA = "0x1DB1CA0", Offset = "0x1DB06A0", VA = "0x181DB1CA0")]
    private static extern IntPtr GetCurrentProcess();

    [PreserveSig]
    [Token(Token = "0x6004608")]
    [Address(RVA = "0x1DB1D10", Offset = "0x1DB0710", VA = "0x181DB1D10")]
    private static extern bool GetProcessMemoryInfo(IntPtr hProcess, out ProcessMemoryCounters counters, uint size);

    [Token(Token = "0x6004609")]
    [Address(RVA = "0x1DB1DC0", Offset = "0x1DB07C0", VA = "0x181DB1DC0")]
    private static ProcessMemoryCounters GetCountersInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004609 token=0x6004609 RVA=0x1DB1DC0");
    }

    [Token(Token = "0x600460A")]
    [Address(RVA = "0x1DB2030", Offset = "0x1DB0A30", VA = "0x181DB2030")]
    public static ProcessMemoryCounters GetCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600460A token=0x600460A RVA=0x1DB2030");
    }
}
