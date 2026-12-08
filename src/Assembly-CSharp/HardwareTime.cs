// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20009BD")]
public class HardwareTime
{
    [Token(Token = "0x400386C")]
    private const long STOP_WATCH_RESTART_LIMIT_MS = 10800000L;

    [Token(Token = "0x400386D")]
    [FieldOffset(Offset = "0x10")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x400386E")]
    [FieldOffset(Offset = "0x18")]
    private long _previousTime;

    [Token(Token = "0x400386F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float DeltaTime__BackingField;

    [Token(Token = "0x17000B0A")]
    public float DeltaTime
    {
        [Token(Token = "0x60045E8")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060045E8 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeltaTime__BackingField;
        }
        [Token(Token = "0x60045E9")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060045E9 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DeltaTime__BackingField = value;
        }
    }

    [Token(Token = "0x60045EA")]
    [Address(RVA = "0x1DAE550", Offset = "0x1DACF50", VA = "0x181DAE550")]
    public void RecordDeltaTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045EA token=0x60045EA RVA=0x1DAE550");
    }

    [Token(Token = "0x60045EB")]
    [Address(RVA = "0x1DAE6A0", Offset = "0x1DAD0A0", VA = "0x181DAE6A0")]
    public HardwareTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045EB token=0x60045EB RVA=0x1DAE6A0");
    }
}
