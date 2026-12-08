// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D4F")]
internal static class NetworkConnectionExtension
{
    [Token(Token = "0x2001D50")]
    private delegate void LogDelegate(string format, params object[] args);

    [Token(Token = "0x2001D51")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400ABCD")]
        [FieldOffset(Offset = "0x0")]
        public static LogDelegate _003C0_003E__LogErrorFormat;

        [Token(Token = "0x400ABCE")]
        [FieldOffset(Offset = "0x8")]
        public static LogDelegate _003C1_003E__LogFormat;
    }

    [Token(Token = "0x400ABCC")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static AbstractLogger Logger__BackingField;

    [Token(Token = "0x17001CCF")]
    internal static AbstractLogger Logger
    {
        [Token(Token = "0x600C0D7")]
        [Address(RVA = "0x968270", Offset = "0x966C70", VA = "0x180968270")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0D7 token=0x600C0D7 RVA=0x968270"); }
        [Token(Token = "0x600C0D8")]
        [Address(RVA = "0x9682B0", Offset = "0x966CB0", VA = "0x1809682B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0D8 token=0x600C0D8 RVA=0x9682B0"); }
    }

    [Token(Token = "0x600C0D9")]
    [Address(RVA = "0x968350", Offset = "0x966D50", VA = "0x180968350")]
    internal static void Close(this NetworkConnection connection, string reason, bool isError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0D9 token=0x600C0D9 RVA=0x968350");
    }

    [Token(Token = "0x600C0DA")]
    [Address(RVA = "0x968760", Offset = "0x967160", VA = "0x180968760")]
    internal static long TransportId(this NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0DA token=0x600C0DA RVA=0x968760");
    }

    [Token(Token = "0x600C0DB")]
    [Address(RVA = "0x968780", Offset = "0x967180", VA = "0x180968780")]
    public static int HostId(this long transportId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0DB token=0x600C0DB RVA=0x968780");
    }

    [Token(Token = "0x600C0DC")]
    [Address(RVA = "0x968790", Offset = "0x967190", VA = "0x180968790")]
    public static int ConnectionId(this long transportId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0DC token=0x600C0DC RVA=0x968790");
    }
}
