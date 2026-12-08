// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Comfort.Logs;
using Il2CppDummyDll;

namespace Comfort.Net.Monitoring;

[Token(Token = "0x2000029")]
public sealed class NetClientMonitor : INetClientMonitor
{
    [Token(Token = "0x400004E")]
    public const string LogDefaultFileName = "NetLog";

    [Token(Token = "0x400004F")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ConnectionPerformance _E000;

    [Token(Token = "0x4000050")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private NetClientPerformance _E001;

    [Token(Token = "0x4000051")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private NetLog _E002;

    [Token(Token = "0x1700001F")]
    public ConnectionPerformance ConnectionPerformance
    {
        [Token(Token = "0x60000AA")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AA token=0x60000AA RVA=0x747140"); }
        [Token(Token = "0x60000AB")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AB token=0x60000AB RVA=0x700780"); }
    }

    [Token(Token = "0x17000020")]
    public NetClientPerformance Performance
    {
        [Token(Token = "0x60000AC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AC token=0x60000AC RVA=0x765DD0"); }
        [Token(Token = "0x60000AD")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AD token=0x60000AD RVA=0x759C30"); }
    }

    [Token(Token = "0x17000021")]
    public NetLog NetLog
    {
        [Token(Token = "0x60000AE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AE token=0x60000AE RVA=0x710A10"); }
        [Token(Token = "0x60000AF")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AF token=0x60000AF RVA=0x710A20"); }
    }

    [Token(Token = "0x60000A6")]
    [Address(RVA = "0x2778DC0", Offset = "0x27777C0", VA = "0x182778DC0")]
    public static NetClientMonitor Default(IPerformanceCountersRegistry registry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A6 token=0x60000A6 RVA=0x2778DC0");
    }

    [Token(Token = "0x60000A7")]
    [Address(RVA = "0x2778F40", Offset = "0x2777940", VA = "0x182778F40")]
    public static NetClientMonitor Create(IPerformanceCountersRegistry registry, ILog log)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A7 token=0x60000A7 RVA=0x2778F40");
    }

    [Token(Token = "0x60000A8")]
    [Address(RVA = "0x2778FB0", Offset = "0x27779B0", VA = "0x182778FB0")]
    public static NetClientMonitor None()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A8 token=0x60000A8 RVA=0x2778FB0");
    }

    [Token(Token = "0x60000A9")]
    [Address(RVA = "0x2779000", Offset = "0x2777A00", VA = "0x182779000")]
    private NetClientMonitor(IPerformanceCountersRegistry _E000, ILog _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A9 token=0x60000A9 RVA=0x2779000");
    }
}
