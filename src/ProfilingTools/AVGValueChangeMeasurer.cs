// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000004")]
public class AVGValueChangeMeasurer
{
    [Token(Token = "0x2000005")]
    public class Counter
    {
        [Token(Token = "0x4000004")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private string Name__BackingField;

        [Token(Token = "0x4000005")]
        [FieldOffset(Offset = "0x18")]
        private double _startValue;

        [Token(Token = "0x4000006")]
        [FieldOffset(Offset = "0x20")]
        private double[] _values;

        [Token(Token = "0x4000007")]
        [FieldOffset(Offset = "0x28")]
        private int _currentIndex;

        [Token(Token = "0x17000001")]
        public string Name
        {
            [Token(Token = "0x600000B")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x747140"); }
            [Token(Token = "0x600000C")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x700780"); }
        }

        [Token(Token = "0x600000D")]
        [Address(RVA = "0x49EA6B0", Offset = "0x49E90B0", VA = "0x1849EA6B0")]
        public Counter(string name, int measureForAVG)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x49EA6B0");
        }

        [Token(Token = "0x600000E")]
        [Address(RVA = "0x49EA7B0", Offset = "0x49E91B0", VA = "0x1849EA7B0")]
        public void Add(double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x49EA7B0");
        }

        [Token(Token = "0x600000F")]
        [Address(RVA = "0xD45D80", Offset = "0xD44780", VA = "0x180D45D80")]
        public void StartDiff(double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0xD45D80");
        }

        [Token(Token = "0x6000010")]
        [Address(RVA = "0x49EA7F0", Offset = "0x49E91F0", VA = "0x1849EA7F0")]
        public void FinishDiff(double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x49EA7F0");
        }

        [Token(Token = "0x6000011")]
        [Address(RVA = "0x49EA840", Offset = "0x49E9240", VA = "0x1849EA840")]
        public double AVG()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x49EA840");
        }

        [Token(Token = "0x6000012")]
        [Address(RVA = "0x49EA8B0", Offset = "0x49E92B0", VA = "0x1849EA8B0")]
        public double LastValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x49EA8B0");
        }
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x10")]
    private int _measureForAVG;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, Counter> _counters;

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x49E9C30", Offset = "0x49E8630", VA = "0x1849E9C30")]
    public AVGValueChangeMeasurer(int measureForAVG)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x49E9C30");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x49E9D00", Offset = "0x49E8700", VA = "0x1849E9D00")]
    public void StartDiff(string name, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x49E9D00");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x49E9D30", Offset = "0x49E8730", VA = "0x1849E9D30")]
    public void FinishDiff(string name, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x49E9D30");
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x49E9DA0", Offset = "0x49E87A0", VA = "0x1849E9DA0")]
    private Counter GetCounter(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x49E9DA0");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x49E9F70", Offset = "0x49E8970", VA = "0x1849E9F70")]
    public string AVGStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x49E9F70");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x49EA300", Offset = "0x49E8D00", VA = "0x1849EA300")]
    public string LastValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x49EA300");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
    public Dictionary<string, Counter> GetCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x765DD0");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x49EA660", Offset = "0x49E9060", VA = "0x1849EA660")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x49EA660");
    }
}
