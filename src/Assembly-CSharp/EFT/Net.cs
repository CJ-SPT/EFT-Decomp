// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200207A")]
public abstract class Net
{
    [Token(Token = "0x200207B")]
    public class ExceptionWithStack : Exception
    {
        [Token(Token = "0x400BC28")]
        [FieldOffset(Offset = "0x90")]
        private string _localStackTrace;

        [Token(Token = "0x17001E42")]
        public override string StackTrace
        {
            [Token(Token = "0x600D171")]
            [Address(RVA = "0xB24380", Offset = "0xB22D80", VA = "0x180B24380", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D171 token=0x600D171 RVA=0xB24380"); }
        }

        [Token(Token = "0x600D170")]
        [Address(RVA = "0xB24270", Offset = "0xB22C70", VA = "0x180B24270")]
        public ExceptionWithStack(string message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D170 token=0x600D170 RVA=0xB24270");
        }

        [Token(Token = "0x600D172")]
        [Address(RVA = "0xB243B0", Offset = "0xB22DB0", VA = "0x180B243B0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D172 token=0x600D172 RVA=0xB243B0");
        }
    }

    [Token(Token = "0x400BC26")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static NetworkConnection Connection__BackingField;

    [Token(Token = "0x400BC27")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static ENetLogsLevel LogsLevel__BackingField;

    [Token(Token = "0x17001E40")]
    internal static NetworkConnection Connection
    {
        [Token(Token = "0x600D161")]
        [Address(RVA = "0xB23210", Offset = "0xB21C10", VA = "0x180B23210")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D161 token=0x600D161 RVA=0xB23210"); }
        [Token(Token = "0x600D162")]
        [Address(RVA = "0xB23250", Offset = "0xB21C50", VA = "0x180B23250")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D162 token=0x600D162 RVA=0xB23250"); }
    }

    [Token(Token = "0x17001E41")]
    public static ENetLogsLevel LogsLevel
    {
        [Token(Token = "0x600D163")]
        [Address(RVA = "0xB232F0", Offset = "0xB21CF0", VA = "0x180B232F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D163 token=0x600D163 RVA=0xB232F0"); }
        [Token(Token = "0x600D164")]
        [Address(RVA = "0xB23330", Offset = "0xB21D30", VA = "0x180B23330")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D164 token=0x600D164 RVA=0xB23330"); }
    }

    [Token(Token = "0x600D165")]
    [Address(RVA = "0xB23370", Offset = "0xB21D70", VA = "0x180B23370")]
    public static void Trace(string message, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D165 token=0x600D165 RVA=0xB23370");
    }

    [Token(Token = "0x600D166")]
    [Address(RVA = "0xB23500", Offset = "0xB21F00", VA = "0x180B23500")]
    public static void Trace(byte tracerId, string message, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D166 token=0x600D166 RVA=0xB23500");
    }

    [Token(Token = "0x600D167")]
    [Address(RVA = "0xB236B0", Offset = "0xB220B0", VA = "0x180B236B0")]
    public static void Trace(ETraceCode code, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D167 token=0x600D167 RVA=0xB236B0");
    }

    [Token(Token = "0x600D168")]
    [Address(RVA = "0xB237F0", Offset = "0xB221F0", VA = "0x180B237F0")]
    public static void Trace(byte tracerId, ETraceCode code, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D168 token=0x600D168 RVA=0xB237F0");
    }

    [Token(Token = "0x600D169")]
    [Address(RVA = "0xB23940", Offset = "0xB22340", VA = "0x180B23940")]
    public static void TraceError(string message, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D169 token=0x600D169 RVA=0xB23940");
    }

    [Token(Token = "0x600D16A")]
    [Address(RVA = "0xB23AD0", Offset = "0xB224D0", VA = "0x180B23AD0")]
    public static void TraceError(byte tracerId, string message, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D16A token=0x600D16A RVA=0xB23AD0");
    }

    [Token(Token = "0x600D16B")]
    [Address(RVA = "0xB23C80", Offset = "0xB22680", VA = "0x180B23C80")]
    public static void TraceError(ETraceCode code, Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D16B token=0x600D16B RVA=0xB23C80");
    }

    [Token(Token = "0x600D16C")]
    [Address(RVA = "0xB23E20", Offset = "0xB22820", VA = "0x180B23E20")]
    public static void TraceError(ETraceCode code, string message, Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D16C token=0x600D16C RVA=0xB23E20");
    }

    [Token(Token = "0x600D16D")]
    [Address(RVA = "0xB23FE0", Offset = "0xB229E0", VA = "0x180B23FE0")]
    public static void TraceError(ETraceCode code, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D16D token=0x600D16D RVA=0xB23FE0");
    }

    [Token(Token = "0x600D16E")]
    [Address(RVA = "0xB24120", Offset = "0xB22B20", VA = "0x180B24120")]
    public static void TraceError(byte tracerId, ETraceCode code, params string[] context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D16E token=0x600D16E RVA=0xB24120");
    }

    [Token(Token = "0x600D16F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected Net()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D16F token=0x600D16F RVA=0x6C2000");
    }
}
