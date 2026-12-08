// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;

[Token(Token = "0x2000006")]
public class ValueChangeMeasurer
{
    [Token(Token = "0x2000007")]
    public class Counter
    {
        [Token(Token = "0x400000B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x400000C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double Result;

        [Token(Token = "0x400000D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Counter Parent;

        [Token(Token = "0x400000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private double _startValue;

        [Token(Token = "0x400000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool IsInProgress;

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
        public bool IsValidResultValue;

        [Token(Token = "0x600001B")]
        [Address(RVA = "0x49EB590", Offset = "0x49E9F90", VA = "0x1849EB590")]
        public void Init(string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x49EB590");
        }

        [Token(Token = "0x600001C")]
        [Address(RVA = "0x49EB660", Offset = "0x49EA060", VA = "0x1849EB660")]
        public void StartDiff(double value, [Optional] Counter parent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x49EB660");
        }

        [Token(Token = "0x600001D")]
        [Address(RVA = "0x49EB6D0", Offset = "0x49EA0D0", VA = "0x1849EB6D0")]
        public void FinishDiff(double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x49EB6D0");
        }

        [Token(Token = "0x600001E")]
        [Address(RVA = "0x49EB6F0", Offset = "0x49EA0F0", VA = "0x1849EB6F0")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x49EB6F0");
        }

        [Token(Token = "0x600001F")]
        [Address(RVA = "0x49EB750", Offset = "0x49EA150", VA = "0x1849EB750")]
        public string GetFullName()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x49EB750");
        }

        [Token(Token = "0x6000020")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Counter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000008")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Counter> _003C_003E9__11_0;

        [Token(Token = "0x6000021")]
        [Address(RVA = "0x49EB840", Offset = "0x49EA240", VA = "0x1849EB840")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x49EB840");
        }

        [Token(Token = "0x6000022")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x6C2000");
        }

        [Token(Token = "0x6000023")]
        [Address(RVA = "0x49EB8E0", Offset = "0x49EA2E0", VA = "0x1849EB8E0")]
        internal Counter _003C_002Ector_003Eb__11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x49EB8E0");
        }
    }

    [Token(Token = "0x4000008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private ObjectPool<Counter> _countersPool;

    [Token(Token = "0x4000009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Dictionary<string, Counter> _counters;

    [Token(Token = "0x400000A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private StringBuilder _stringBuilder;

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x49EA8E0", Offset = "0x49E92E0", VA = "0x1849EA8E0")]
    public Counter StartDiff(string name, double value, [Optional] Counter parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x49EA8E0");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x49EA970", Offset = "0x49E9370", VA = "0x1849EA970")]
    public void FinishDiff(string name, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x49EA970");
    }

    [Token(Token = "0x6000015")]
    [Address(RVA = "0x49EA9B0", Offset = "0x49E93B0", VA = "0x1849EA9B0")]
    public Counter GetCounter(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x49EA9B0");
    }

    [Token(Token = "0x6000016")]
    [Address(RVA = "0x49EABC0", Offset = "0x49E95C0", VA = "0x1849EABC0")]
    public string GetReport(bool fullName = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x49EABC0");
    }

    [Token(Token = "0x6000017")]
    [Address(RVA = "0x49EAEE0", Offset = "0x49E98E0", VA = "0x1849EAEE0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x49EAEE0");
    }

    [Token(Token = "0x6000018")]
    [Address(RVA = "0x49EB0B0", Offset = "0x49E9AB0", VA = "0x1849EB0B0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x49EB0B0");
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
    public Dictionary<string, Counter> GetCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x765DD0");
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x49EB250", Offset = "0x49E9C50", VA = "0x1849EB250")]
    public ValueChangeMeasurer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x49EB250");
    }
}
