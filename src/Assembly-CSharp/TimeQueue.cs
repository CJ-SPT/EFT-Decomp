// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000D09")]
public class TimeQueue
{
    [Token(Token = "0x2000D0A")]
    public interface ITimeQueueItem
    {
        [Token(Token = "0x600597B")]
        void Release();
    }

    [Token(Token = "0x2000D0B")]
    private struct TimeAction
    {
        [Token(Token = "0x4004D00")]
        [FieldOffset(Offset = "0x0")]
        public double time;

        [Token(Token = "0x4004D01")]
        [FieldOffset(Offset = "0x8")]
        public ITimeQueueItem item;
    }

    [Serializable]
    [Token(Token = "0x2000D0C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004D02")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x600597C")]
        [Address(RVA = "0x1F3F5D0", Offset = "0x1F3DFD0", VA = "0x181F3F5D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600597C token=0x600597C RVA=0x1F3F5D0");
        }

        [Token(Token = "0x600597D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600597D token=0x600597D RVA=0x6C2000");
        }

        [Token(Token = "0x600597E")]
        [Address(RVA = "0x1F3F670", Offset = "0x1F3E070", VA = "0x181F3F670")]
        internal int _003C_002Ecctor_003Eb__11_0(TimeAction a, TimeAction b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600597E token=0x600597E RVA=0x1F3F670");
        }
    }

    [Token(Token = "0x2000D0D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4004D03")]
        [FieldOffset(Offset = "0x10")]
        public ITimeQueueItem queueItem;

        [Token(Token = "0x600597F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600597F token=0x600597F RVA=0x6C2000");
        }

        [Token(Token = "0x6005980")]
        [Address(RVA = "0x1F3F6D0", Offset = "0x1F3E0D0", VA = "0x181F3F6D0")]
        internal bool _003CRemove_003Eb__0(TimeAction x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005980 token=0x6005980 RVA=0x1F3F6D0");
        }
    }

    [Token(Token = "0x4004CFE")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<TimeAction> _actions;

    [Token(Token = "0x4004CFF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IComparer<TimeAction> _comparer;

    [Token(Token = "0x6005973")]
    [Address(RVA = "0x1F3EA10", Offset = "0x1F3D410", VA = "0x181F3EA10")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005973 token=0x6005973 RVA=0x1F3EA10");
    }

    [Token(Token = "0x6005974")]
    [Address(RVA = "0x1F3EA70", Offset = "0x1F3D470", VA = "0x181F3EA70")]
    private void Update(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005974 token=0x6005974 RVA=0x1F3EA70");
    }

    [Token(Token = "0x6005975")]
    [Address(RVA = "0x1F3ECE0", Offset = "0x1F3D6E0", VA = "0x181F3ECE0")]
    public void Add(double time, double keyTime, ITimeQueueItem queueItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005975 token=0x6005975 RVA=0x1F3ECE0");
    }

    [Token(Token = "0x6005976")]
    [Address(RVA = "0x1F3EED0", Offset = "0x1F3D8D0", VA = "0x181F3EED0")]
    public bool Remove(ITimeQueueItem queueItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005976 token=0x6005976 RVA=0x1F3EED0");
    }

    [Token(Token = "0x6005977")]
    [Address(RVA = "0x1F3F0E0", Offset = "0x1F3DAE0", VA = "0x181F3F0E0")]
    public void Rebase(double offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005977 token=0x6005977 RVA=0x1F3F0E0");
    }

    [Token(Token = "0x6005978")]
    [Address(RVA = "0x1F3F290", Offset = "0x1F3DC90", VA = "0x181F3F290")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005978 token=0x6005978 RVA=0x1F3F290");
    }

    [Token(Token = "0x6005979")]
    [Address(RVA = "0x1F3F2F0", Offset = "0x1F3DCF0", VA = "0x181F3F2F0")]
    public TimeQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005979 token=0x6005979 RVA=0x1F3F2F0");
    }

    [Token(Token = "0x600597A")]
    [Address(RVA = "0x1F3F3B0", Offset = "0x1F3DDB0", VA = "0x181F3F3B0")]
    static TimeQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600597A token=0x600597A RVA=0x1F3F3B0");
    }
}
