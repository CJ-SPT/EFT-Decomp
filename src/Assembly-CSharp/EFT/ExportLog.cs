// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001718")]
public sealed class ExportLog : AbstractLogger
{
    [Token(Token = "0x4008A12")]
    [FieldOffset(Offset = "0x48")]
    private readonly string[] excludes;

    [Token(Token = "0x4008A13")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<LogType, StackTraceLogType> _stackTraceLogType;

    [Token(Token = "0x4008A14")]
    [FieldOffset(Offset = "0x8")]
    private static Dictionary<LogType, StackTraceLogType> _stackTraceLogTypeDefaults;

    [Token(Token = "0x4008A15")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool IsLogStopped__BackingField;

    [Token(Token = "0x17001693")]
    private bool IsLogStopped
    {
        [Token(Token = "0x6009673")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009673 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsLogStopped__BackingField;
        }
        [Token(Token = "0x6009674")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009674 nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsLogStopped__BackingField = value;
        }
    }

    [Token(Token = "0x6009670")]
    [Address(RVA = "0x24FBD30", Offset = "0x24FA730", VA = "0x1824FBD30")]
    public static void Setup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009670 token=0x6009670 RVA=0x24FBD30");
    }

    [Token(Token = "0x6009671")]
    [Address(RVA = "0x24FC070", Offset = "0x24FAA70", VA = "0x1824FC070")]
    public static void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009671 token=0x6009671 RVA=0x24FC070");
    }

    [Token(Token = "0x6009672")]
    [Address(RVA = "0x24FC0E0", Offset = "0x24FAAE0", VA = "0x1824FC0E0")]
    public static void Continue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009672 token=0x6009672 RVA=0x24FC0E0");
    }

    [Token(Token = "0x6009675")]
    [Address(RVA = "0x24FC150", Offset = "0x24FAB50", VA = "0x1824FC150")]
    private ExportLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009675 token=0x6009675 RVA=0x24FC150");
    }

    [Token(Token = "0x6009676")]
    [Address(RVA = "0x24FC330", Offset = "0x24FAD30", VA = "0x1824FC330")]
    public static void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009676 token=0x6009676 RVA=0x24FC330");
    }

    [Token(Token = "0x6009677")]
    [Address(RVA = "0x24FC650", Offset = "0x24FB050", VA = "0x1824FC650", Slot = "7")]
    protected override void LogFormat(LogType logType, string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009677 token=0x6009677 RVA=0x24FC650");
    }

    [Token(Token = "0x6009678")]
    [Address(RVA = "0x24FC760", Offset = "0x24FB160", VA = "0x1824FC760")]
    static ExportLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009678 token=0x6009678 RVA=0x24FC760");
    }
}
