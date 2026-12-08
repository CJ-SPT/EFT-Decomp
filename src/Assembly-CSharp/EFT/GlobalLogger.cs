// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20017DD")]
public sealed class GlobalLogger : AbstractLogger
{
    [Token(Token = "0x4008EFC")]
    [FieldOffset(Offset = "0x48")]
    private long _errorsCount;

    [Token(Token = "0x1700175D")]
    public long ErrorsCount
    {
        [Token(Token = "0x600995E")]
        [Address(RVA = "0x252D3F0", Offset = "0x252BDF0", VA = "0x18252D3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600995E token=0x600995E RVA=0x252D3F0"); }
    }

    [Token(Token = "0x600995F")]
    [Address(RVA = "0x252D400", Offset = "0x252BE00", VA = "0x18252D400")]
    public GlobalLogger(string name, LogConfiguration config, LogLevel minLogLevel, bool logApplicationMessages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600995F token=0x600995F RVA=0x252D400");
    }

    [Token(Token = "0x6009960")]
    [Address(RVA = "0x252D4C0", Offset = "0x252BEC0", VA = "0x18252D4C0")]
    public GlobalLogger(string name, LogConfiguration config, LogLevel minLogLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009960 token=0x6009960 RVA=0x252D4C0");
    }

    [Token(Token = "0x6009961")]
    [Address(RVA = "0x252D580", Offset = "0x252BF80", VA = "0x18252D580")]
    public void Log(string sourceLogger, LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009961 token=0x6009961 RVA=0x252D580");
    }

    [Token(Token = "0x6009962")]
    [Address(RVA = "0x252D710", Offset = "0x252C110", VA = "0x18252D710", Slot = "8")]
    protected override void ZLogInternal(LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009962 token=0x6009962 RVA=0x252D710");
    }

    [Token(Token = "0x6009963")]
    [Address(RVA = "0x252D800", Offset = "0x252C200", VA = "0x18252D800", Slot = "7")]
    protected override void LogFormat(LogType logType, string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009963 token=0x6009963 RVA=0x252D800");
    }
}
