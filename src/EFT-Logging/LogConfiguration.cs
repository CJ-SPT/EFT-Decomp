// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;

[Token(Token = "0x200000B")]
public abstract class LogConfiguration : IDisposable
{
    [Serializable]
    [Token(Token = "0x200000C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000029")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400002A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<LoggingRule, string> _003C_003E9__24_0;

        [Token(Token = "0x400002B")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IGrouping<string, LoggingRule>, string> _003C_003E9__24_1;

        [Token(Token = "0x400002C")]
        [FieldOffset(Offset = "0x18")]
        public static Func<IGrouping<string, LoggingRule>, LogLevel> _003C_003E9__24_2;

        [Token(Token = "0x400002D")]
        [FieldOffset(Offset = "0x20")]
        public static Func<LoggingRule, bool> _003C_003E9__29_0;

        [Token(Token = "0x400002E")]
        [FieldOffset(Offset = "0x28")]
        public static Func<LoggingRule, string> _003C_003E9__29_1;

        [Token(Token = "0x400002F")]
        [FieldOffset(Offset = "0x30")]
        public static Func<IGrouping<string, LoggingRule>, LoggingRule> _003C_003E9__29_2;

        [Token(Token = "0x6000043")]
        [Address(RVA = "0x286F3B0", Offset = "0x286DDB0", VA = "0x18286F3B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x286F3B0");
        }

        [Token(Token = "0x6000044")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x6C2000");
        }

        [Token(Token = "0x6000045")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003C_002Ector_003Eb__24_0(LoggingRule r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x9381A0");
        }

        [Token(Token = "0x6000046")]
        [Address(RVA = "0x286F450", Offset = "0x286DE50", VA = "0x18286F450")]
        internal string _003C_002Ector_003Eb__24_1(IGrouping<string, LoggingRule> g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x286F450");
        }

        [Token(Token = "0x6000047")]
        [Address(RVA = "0x286F4A0", Offset = "0x286DEA0", VA = "0x18286F4A0")]
        internal LogLevel _003C_002Ector_003Eb__24_2(IGrouping<string, LoggingRule> g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x286F4A0");
        }

        [Token(Token = "0x6000048")]
        [Address(RVA = "0x286F4F0", Offset = "0x286DEF0", VA = "0x18286F4F0")]
        internal bool _003CValidateAndFilterRules_003Eb__29_0(LoggingRule rule)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x286F4F0");
        }

        [Token(Token = "0x6000049")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CValidateAndFilterRules_003Eb__29_1(LoggingRule r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x9381A0");
        }

        [Token(Token = "0x600004A")]
        [Address(RVA = "0x286F590", Offset = "0x286DF90", VA = "0x18286F590")]
        internal LoggingRule _003CValidateAndFilterRules_003Eb__29_2(IGrouping<string, LoggingRule> g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x286F590");
        }
    }

    [Token(Token = "0x400001C")]
    [FieldOffset(Offset = "0x0")]
    public static readonly string info;

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x8")]
    public static readonly string baseDir;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x10")]
    public static readonly string configPath;

    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x18")]
    public static readonly int maxFileSizeKB;

    [Token(Token = "0x4000020")]
    [FieldOffset(Offset = "0x20")]
    private static readonly object _fileLock;

    [Token(Token = "0x4000021")]
    [FieldOffset(Offset = "0x28")]
    private static DateTime _lastFileWriteTime;

    [Token(Token = "0x4000022")]
    [FieldOffset(Offset = "0x30")]
    private static List<LoggingRule> _cachedRules;

    [Token(Token = "0x4000023")]
    [FieldOffset(Offset = "0x38")]
    private static readonly Dictionary<string, LogLevel> _cachedLoggingRules;

    [Token(Token = "0x4000024")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string logsDir__BackingField;

    [Token(Token = "0x4000025")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string loggerId__BackingField;

    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string gameVersion__BackingField;

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private IReadOnlyDictionary<string, LogLevel> loggingRules__BackingField;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x30")]
    private readonly ConcurrentBag<IDisposable> _disposables;

    [Token(Token = "0x17000004")]
    public string logsDir
    {
        [Token(Token = "0x6000032")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x747140"); }
        [Token(Token = "0x6000033")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x700780"); }
    }

    [Token(Token = "0x17000005")]
    public string loggerId
    {
        [Token(Token = "0x6000034")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x765DD0"); }
        [Token(Token = "0x6000035")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x759C30"); }
    }

    [Token(Token = "0x17000006")]
    public string gameVersion
    {
        [Token(Token = "0x6000036")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x710A10"); }
        [Token(Token = "0x6000037")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x710A20"); }
    }

    [Token(Token = "0x17000007")]
    public IReadOnlyDictionary<string, LogLevel> loggingRules
    {
        [Token(Token = "0x6000038")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x7246A0"); }
        [Token(Token = "0x6000039")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x7246B0"); }
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x286CEB0", Offset = "0x286B8B0", VA = "0x18286CEB0")]
    protected LogConfiguration(bool ignoreErrors = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x286CEB0");
    }

    [Token(Token = "0x600003B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void GlobalLog(string sourceLogger, LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x6C2000");
    }

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x286D4E0", Offset = "0x286BEE0", VA = "0x18286D4E0")]
    private static List<LoggingRule> LoadRulesWithCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x286D4E0");
    }

    [Token(Token = "0x600003D")]
    [Address(RVA = "0x286DCE0", Offset = "0x286C6E0", VA = "0x18286DCE0")]
    public static void WriteRules(IReadOnlyCollection<LoggingRule> newRules)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x286DCE0");
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x286E3A0", Offset = "0x286CDA0", VA = "0x18286E3A0")]
    public static List<LoggingRule> LoadRulesFromFile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x286E3A0");
    }

    [Token(Token = "0x600003F")]
    [Address(RVA = "0x286E700", Offset = "0x286D100", VA = "0x18286E700")]
    private static List<LoggingRule> ValidateAndFilterRules(IReadOnlyCollection<LoggingRule> rules)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x286E700");
    }

    [Token(Token = "0x6000040")]
    [Address(RVA = "0x286ECD0", Offset = "0x286D6D0", VA = "0x18286ECD0")]
    public void AddDisposable(IDisposable disposable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x286ECD0");
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x286ED30", Offset = "0x286D730", VA = "0x18286ED30", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x286ED30");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x286EF20", Offset = "0x286D920", VA = "0x18286EF20")]
    static LogConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x286EF20");
    }
}
