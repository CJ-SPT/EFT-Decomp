// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x2000019")]
public static class StatusChangedEventArgsExtension
{
    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x0")]
    public static readonly ErrorCode[] ConnectAllowedCodes;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x8")]
    public static readonly ErrorCode[] ReconnectAllowedCodes;

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x10")]
    public static readonly ErrorCode[] DisconnectedCodes;

    [Token(Token = "0x600005B")]
    [Address(RVA = "0x2774B30", Offset = "0x2773530", VA = "0x182774B30")]
    public static bool IsContain(this Status[] statuses, Status status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x2774B30");
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x2774B30", Offset = "0x2773530", VA = "0x182774B30")]
    public static bool IsContain(this ErrorCode[] codes, ErrorCode error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x2774B30");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x2774B80", Offset = "0x2773580", VA = "0x182774B80")]
    public static bool IsConnectAllowed(this IPeer peer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x2774B80");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x2774C90", Offset = "0x2773690", VA = "0x182774C90")]
    public static bool IsReconnectAllowed(this IPeer peer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x2774C90");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x2774DC0", Offset = "0x27737C0", VA = "0x182774DC0")]
    public static bool IsDisconnectedErrorCode(this ErrorCode errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x2774DC0");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x2774E60", Offset = "0x2773860", VA = "0x182774E60")]
    public static bool IsConnectedEvent(this StatusChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x2774E60");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x2774E90", Offset = "0x2773890", VA = "0x182774E90")]
    public static bool IsReconnectingEvent(this StatusChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x2774E90");
    }

    [Token(Token = "0x6000062")]
    [Address(RVA = "0x2774EB0", Offset = "0x27738B0", VA = "0x182774EB0")]
    public static bool IsReconnectedEvent(this StatusChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x2774EB0");
    }

    [Token(Token = "0x6000063")]
    [Address(RVA = "0x2774EE0", Offset = "0x27738E0", VA = "0x182774EE0")]
    public static bool IsReconnectingFailedEvent(this StatusChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=0x2774EE0");
    }

    [Token(Token = "0x6000064")]
    [Address(RVA = "0x2774F10", Offset = "0x2773910", VA = "0x182774F10")]
    public static bool IsReconnectingTimeoutEvent(this StatusChangedEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=0x2774F10");
    }

    [Token(Token = "0x6000065")]
    [Address(RVA = "0x2774F30", Offset = "0x2773930", VA = "0x182774F30")]
    static StatusChangedEventArgsExtension()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=0x2774F30");
    }
}
