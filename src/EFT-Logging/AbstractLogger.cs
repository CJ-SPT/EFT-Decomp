// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;
using UnityEngine;
using ZLogger;
using ZLogger.Formatters;
using ZLogger.Providers;

[Token(Token = "0x2000006")]
public abstract class AbstractLogger : IDisposable
{
    [Token(Token = "0x2000007")]
    protected enum EState
    {
        [Token(Token = "0x4000011")]
        None,

        [Token(Token = "0x4000012")]
        Configured,

        [Token(Token = "0x4000013")]
        Created,
    }

    [Serializable]
    [Token(Token = "0x2000008")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<IBufferWriter<byte>, Exception> _003C_003E9__47_5;

        [Token(Token = "0x6000028")]
        [Address(RVA = "0x286B5C0", Offset = "0x2869FC0", VA = "0x18286B5C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x286B5C0");
        }

        [Token(Token = "0x6000029")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x6C2000");
        }

        [Token(Token = "0x600002A")]
        [Address(RVA = "0x286B660", Offset = "0x286A060", VA = "0x18286B660")]
        internal void _003CCreateLoggerFactory_003Eb__47_5(IBufferWriter<byte> writer, Exception ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x286B660");
        }
    }

    [Token(Token = "0x2000009")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4000016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AbstractLogger _003C_003E4__this;

        [Token(Token = "0x4000017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TimeSpan localTimeOffset;

        [Token(Token = "0x4000018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<DateTimeOffset, int, string> _003C_003E9__2;

        [Token(Token = "0x4000019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MessageTemplateFormatter _003C_003E9__4;

        [Token(Token = "0x400001A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<PlainTextZLoggerFormatter> _003C_003E9__3;

        [Token(Token = "0x400001B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action<ZLoggerRollingFileOptions> _003C_003E9__1;

        [Token(Token = "0x600002B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x6C2000");
        }

        [Token(Token = "0x600002C")]
        [Address(RVA = "0x286B8C0", Offset = "0x286A2C0", VA = "0x18286B8C0")]
        internal void _003CCreateLoggerFactory_003Eb__0(ILoggingBuilder logging)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x286B8C0");
        }

        [Token(Token = "0x600002D")]
        [Address(RVA = "0x286BC20", Offset = "0x286A620", VA = "0x18286BC20")]
        internal void _003CCreateLoggerFactory_003Eb__1(ZLoggerRollingFileOptions options)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x286BC20");
        }

        [Token(Token = "0x600002E")]
        [Address(RVA = "0x286C010", Offset = "0x286AA10", VA = "0x18286C010")]
        internal string _003CCreateLoggerFactory_003Eb__2(DateTimeOffset _, int sequenceNumber)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x286C010");
        }

        [Token(Token = "0x600002F")]
        [Address(RVA = "0x286C2D0", Offset = "0x286ACD0", VA = "0x18286C2D0")]
        internal void _003CCreateLoggerFactory_003Eb__3(PlainTextZLoggerFormatter formatter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x286C2D0");
        }

        [Token(Token = "0x6000030")]
        [Address(RVA = "0x286C960", Offset = "0x286B360", VA = "0x18286C960")]
        internal void _003CCreateLoggerFactory_003Eb__4(in MessageTemplate template, in LogInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x286C960");
        }
    }

    [Token(Token = "0x4000004")]
    private const string UNITY_LOGGER_FILTER = "\nEFT.UnityLogger";

    [Token(Token = "0x4000005")]
    private const string NO_FREE_EVENTS_FILTER = "no free events for";

    [Token(Token = "0x4000006")]
    private const string BEHAVIOUR_SCRIPT_FILTER = "The referenced script on this Behaviour";

    [Token(Token = "0x4000007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static bool IsLogsEnabled__BackingField;

    [Token(Token = "0x4000008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EState State__BackingField;

    [Token(Token = "0x4000009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected readonly string _name;

    [Token(Token = "0x400000A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly bool _logApplicationMessages;

    [Token(Token = "0x400000B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private readonly LogLevel _minLogLevel;

    [Token(Token = "0x400000C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly LogConfiguration _config;

    [Token(Token = "0x400000D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ILogHandler _unityLogger;

    [Token(Token = "0x400000E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private ILoggerFactory _loggerFactory;

    [Token(Token = "0x400000F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected Microsoft.Extensions.Logging.ILogger _zLogger;

    [Token(Token = "0x17000001")]
    public static bool IsLogsEnabled
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x2869EB0", Offset = "0x28688B0", VA = "0x182869EB0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x2869EB0"); }
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x2869F10", Offset = "0x2868910", VA = "0x182869F10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x2869F10"); }
    }

    [Token(Token = "0x17000002")]
    protected EState State
    {
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x804E20"); }
        [Token(Token = "0x6000018")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x6C2010"); }
    }

    [Token(Token = "0x17000003")]
    protected bool Configured
    {
        [Token(Token = "0x6000019")]
        [Address(RVA = "0x2869F70", Offset = "0x2868970", VA = "0x182869F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x2869F70"); }
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x2869430", Offset = "0x2867E30", VA = "0x182869430")]
    public void LogTrace(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x2869430");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x2869460", Offset = "0x2867E60", VA = "0x182869460")]
    public void LogDebug(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x2869460");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x2869490", Offset = "0x2867E90", VA = "0x182869490")]
    public void LogInfo(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x2869490");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x28694C0", Offset = "0x2867EC0", VA = "0x1828694C0")]
    public void LogWarn(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x28694C0");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x28694F0", Offset = "0x2867EF0", VA = "0x1828694F0")]
    public void LogError(string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x28694F0");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x2869520", Offset = "0x2867F20", VA = "0x182869520")]
    public void LogException(Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x2869520");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x2869650", Offset = "0x2868050", VA = "0x182869650", Slot = "5")]
    public virtual void Log(LogLevel logLevel, string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x2869650");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x2869680", Offset = "0x2868080", VA = "0x182869680")]
    public void LogRaw(LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2869680");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x2869770", Offset = "0x2868170", VA = "0x182869770")]
    public void Log(LogEventInfo logEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x2869770");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x2869970", Offset = "0x2868370", VA = "0x182869970")]
    public void LogInfoWithColor(string color, string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x2869970");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x2869990", Offset = "0x2868390", VA = "0x182869990")]
    public string LogInfoFieldsWithColor(string color, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x2869990");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x2869A70", Offset = "0x2868470", VA = "0x182869A70")]
    public string LogWarnFields(params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2869A70");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x2869B80", Offset = "0x2868580", VA = "0x182869B80")]
    public string LogTraceFields(params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x2869B80");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x2869C90", Offset = "0x2868690", VA = "0x182869C90")]
    public string LogInfoFields(params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x2869C90");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x2869DA0", Offset = "0x28687A0", VA = "0x182869DA0")]
    public string LogErrorFields(params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x2869DA0");
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x2869F80", Offset = "0x2868980", VA = "0x182869F80")]
    protected AbstractLogger(
        string loggerName,
        bool logApplicationMessages,
        [Optional] LogConfiguration config,
        [Optional] LogLevel? minLogLevel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x2869F80");
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x286A1D0", Offset = "0x2868BD0", VA = "0x18286A1D0")]
    protected AbstractLogger(string loggerName, [Optional] LogConfiguration config, [Optional] LogLevel? minLogLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x286A1D0");
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x286A3E0", Offset = "0x2868DE0", VA = "0x18286A3E0", Slot = "6")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x286A3E0");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x286A700", Offset = "0x2869100", VA = "0x18286A700")]
    public bool IsEnabled(LogLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x286A700");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x286A710", Offset = "0x2869110", VA = "0x18286A710")]
    protected void Log(string loggerFormat, string unityFormat, LogLevel logLevel, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x286A710");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x286A9F0", Offset = "0x28693F0", VA = "0x18286A9F0")]
    private void LogApplicationMessageThreaded(string message, string stackTrace, LogType logType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x286A9F0");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x286ACC0", Offset = "0x28696C0", VA = "0x18286ACC0", Slot = "7")]
    protected virtual void LogFormat(LogType logType, string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x286ACC0");
    }

    [Token(Token = "0x6000021")]
    [Address(RVA = "0x286ADE0", Offset = "0x28697E0", VA = "0x18286ADE0")]
    private void ZLog(LogLevel logLevel, string format, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x286ADE0");
    }

    [Token(Token = "0x6000022")]
    [Address(RVA = "0x286AF40", Offset = "0x2869940", VA = "0x18286AF40")]
    private void ZLogRaw(LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x286AF40");
    }

    [Token(Token = "0x6000023")]
    [Address(RVA = "0x286AFA0", Offset = "0x28699A0", VA = "0x18286AFA0")]
    private bool EnsureLoggerCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x286AFA0");
    }

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x286AFD0", Offset = "0x28699D0", VA = "0x18286AFD0", Slot = "8")]
    protected virtual void ZLogInternal(LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x286AFD0");
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x286B0F0", Offset = "0x2869AF0", VA = "0x18286B0F0")]
    private void CreateLoggerFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x286B0F0");
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x286B4B0", Offset = "0x2869EB0", VA = "0x18286B4B0")]
    private static string PrettyLogLevel(LogLevel logLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x286B4B0");
    }

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x286B580", Offset = "0x2869F80", VA = "0x18286B580")]
    static AbstractLogger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x286B580");
    }
}
