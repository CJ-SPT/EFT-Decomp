// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20018AC")]
public sealed class GameTimer
{
    [Token(Token = "0x20018AD")]
    public enum EGameTimerStatus
    {
        [Token(Token = "0x40092CA")]
        Unknown,

        [Token(Token = "0x40092CB")]
        Started,

        [Token(Token = "0x40092CC")]
        Stopped,
    }

    [Token(Token = "0x40092C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private DateTime? _start;

    [Token(Token = "0x40092C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private DateTime? _escape;

    [Token(Token = "0x40092C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private DateTime? _stop;

    [Token(Token = "0x40092C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private EGameTimerStatus Status__BackingField;

    [Token(Token = "0x40092C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private TimeSpan? SessionTime__BackingField;

    [Token(Token = "0x40092C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_StartedEvent;

    [Token(Token = "0x40092C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_StoppedEvent;

    [Token(Token = "0x40092C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_SessionTimeChanged;

    [Token(Token = "0x17001816")]
    public EGameTimerStatus Status
    {
        [Token(Token = "0x6009D42")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009D42 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x6009D43")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009D43 nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x17001817")]
    public TimeSpan? SessionTime
    {
        [Token(Token = "0x6009D44")]
        [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D44 token=0x6009D44 RVA=0x1254FC0"); }
        [Token(Token = "0x6009D45")]
        [Address(RVA = "0x1345510", Offset = "0x1343F10", VA = "0x181345510")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D45 token=0x6009D45 RVA=0x1345510"); }
    }

    [Token(Token = "0x17001818")]
    public DateTime? StartDateTime
    {
        [Token(Token = "0x6009D46")]
        [Address(RVA = "0x1044D40", Offset = "0x1043740", VA = "0x181044D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D46 token=0x6009D46 RVA=0x1044D40"); }
    }

    [Token(Token = "0x17001819")]
    public DateTime? EscapeDateTime
    {
        [Token(Token = "0x6009D47")]
        [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D47 token=0x6009D47 RVA=0x1167500"); }
    }

    [Token(Token = "0x1700181A")]
    public TimeSpan PastTime
    {
        [Token(Token = "0x6009D48")]
        [Address(RVA = "0x2576EA0", Offset = "0x25758A0", VA = "0x182576EA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D48 token=0x6009D48 RVA=0x2576EA0"); }
    }

    [Token(Token = "0x1700181B")]
    public DateTime StopDateTime
    {
        [Token(Token = "0x6009D49")]
        [Address(RVA = "0x2576EB0", Offset = "0x25758B0", VA = "0x182576EB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D49 token=0x6009D49 RVA=0x2576EB0"); }
    }

    [Token(Token = "0x140001A6")]
    public event Action StartedEvent
    {
        [Token(Token = "0x6009D4A")]
        [Address(RVA = "0x2576EF0", Offset = "0x25758F0", VA = "0x182576EF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D4A token=0x6009D4A RVA=0x2576EF0"); }
        [Token(Token = "0x6009D4B")]
        [Address(RVA = "0x2576FE0", Offset = "0x25759E0", VA = "0x182576FE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D4B token=0x6009D4B RVA=0x2576FE0"); }
    }

    [Token(Token = "0x140001A7")]
    public event Action StoppedEvent
    {
        [Token(Token = "0x6009D4C")]
        [Address(RVA = "0x25770D0", Offset = "0x2575AD0", VA = "0x1825770D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D4C token=0x6009D4C RVA=0x25770D0"); }
        [Token(Token = "0x6009D4D")]
        [Address(RVA = "0x25771C0", Offset = "0x2575BC0", VA = "0x1825771C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D4D token=0x6009D4D RVA=0x25771C0"); }
    }

    [Token(Token = "0x140001A8")]
    public event Action SessionTimeChanged
    {
        [Token(Token = "0x6009D4E")]
        [Address(RVA = "0x25772B0", Offset = "0x2575CB0", VA = "0x1825772B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D4E token=0x6009D4E RVA=0x25772B0"); }
        [Token(Token = "0x6009D4F")]
        [Address(RVA = "0x25773A0", Offset = "0x2575DA0", VA = "0x1825773A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D4F token=0x6009D4F RVA=0x25773A0"); }
    }

    [Token(Token = "0x6009D41")]
    [Address(RVA = "0x2576E90", Offset = "0x2575890", VA = "0x182576E90")]
    public GameTimer(TimeSpan? sessionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D41 token=0x6009D41 RVA=0x2576E90");
    }

    [Token(Token = "0x6009D50")]
    [Address(RVA = "0x2577490", Offset = "0x2575E90", VA = "0x182577490")]
    public void Start([Optional] DateTime? startTime, [Optional] TimeSpan? sessionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D50 token=0x6009D50 RVA=0x2577490");
    }

    [Token(Token = "0x6009D51")]
    [Address(RVA = "0x2577AA0", Offset = "0x25764A0", VA = "0x182577AA0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D51 token=0x6009D51 RVA=0x2577AA0");
    }

    [Token(Token = "0x6009D52")]
    [Address(RVA = "0x2577BA0", Offset = "0x25765A0", VA = "0x182577BA0")]
    public void ChangeSessionTime(TimeSpan sessionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D52 token=0x6009D52 RVA=0x2577BA0");
    }

    [Token(Token = "0x6009D53")]
    [Address(RVA = "0x2577EE0", Offset = "0x25768E0", VA = "0x182577EE0")]
    private TimeSpan GetPastTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D53 token=0x6009D53 RVA=0x2577EE0");
    }
}
