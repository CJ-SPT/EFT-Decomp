// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024D2")]
public class ConsumptionTimer
{
    [Token(Token = "0x400CFC7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int TimerStart__BackingField;

    [Token(Token = "0x400CFC8")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int TimeLeftFromStart__BackingField;

    [Token(Token = "0x400CFC9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsRunning__BackingField;

    [Token(Token = "0x1700216E")]
    public int TimerStart
    {
        [Token(Token = "0x600E79F")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E79F nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimerStart__BackingField;
        }
        [Token(Token = "0x600E7A0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E7A0 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimerStart__BackingField = value;
        }
    }

    [Token(Token = "0x1700216F")]
    public int TimeLeftFromStart
    {
        [Token(Token = "0x600E7A1")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7A1 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimeLeftFromStart__BackingField;
        }
        [Token(Token = "0x600E7A2")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E7A2 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TimeLeftFromStart__BackingField = value;
        }
    }

    [Token(Token = "0x17002170")]
    public bool IsRunning
    {
        [Token(Token = "0x600E7A3")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7A3 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRunning__BackingField;
        }
        [Token(Token = "0x600E7A4")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E7A4 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsRunning__BackingField = value;
        }
    }

    [Token(Token = "0x17002171")]
    public int TimeLeft
    {
        [Token(Token = "0x600E7A5")]
        [Address(RVA = "0xCE4EC0", Offset = "0xCE38C0", VA = "0x180CE4EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7A5 token=0x600E7A5 RVA=0xCE4EC0"); }
    }

    [Token(Token = "0x17002172")]
    private int CurrentTimeLeft
    {
        [Token(Token = "0x600E7A6")]
        [Address(RVA = "0xCE4EE0", Offset = "0xCE38E0", VA = "0x180CE4EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7A6 token=0x600E7A6 RVA=0xCE4EE0"); }
    }

    [Token(Token = "0x600E7A7")]
    [Address(RVA = "0xCE4F90", Offset = "0xCE3990", VA = "0x180CE4F90")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7A7 token=0x600E7A7 RVA=0xCE4F90");
    }

    [Token(Token = "0x600E7A8")]
    [Address(RVA = "0xCE5040", Offset = "0xCE3A40", VA = "0x180CE5040")]
    public void Start(int timeLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7A8 token=0x600E7A8 RVA=0xCE5040");
    }

    [Token(Token = "0x600E7A9")]
    [Address(RVA = "0xCE50F0", Offset = "0xCE3AF0", VA = "0x180CE50F0")]
    private void SetupTimer(int startTime, int timeLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7A9 token=0x600E7A9 RVA=0xCE50F0");
    }

    [Token(Token = "0x600E7AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ConsumptionTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7AA token=0x600E7AA RVA=0x6C2000");
    }
}
