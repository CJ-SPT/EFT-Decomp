// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023A7")]
internal sealed class NotificationMessageProcessor
{
    [Token(Token = "0x20023A8")]
    public enum EProcessError
    {
        [Token(Token = "0x400CC4B")]
        None,

        [Token(Token = "0x400CC4C")]
        ParseError,

        [Token(Token = "0x400CC4D")]
        ChannelDeleted,

        [Token(Token = "0x400CC4E")]
        NotificationCreateFailed,
    }

    [Token(Token = "0x400CC45")]
    private const char MESSAGES_DELIMITER = '\n';

    [Token(Token = "0x400CC46")]
    private const string DEFAULT_CHANNEL_DELETED_MESSAGE = "channel deleted";

    [Token(Token = "0x400CC47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly ENotificationType[] _serviceNotifications;

    [Token(Token = "0x400CC48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly ENotificationType[] _beforeProfileNotifications;

    [Token(Token = "0x400CC49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly NotificationInbox _inbox;

    [Token(Token = "0x600E2C1")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public NotificationMessageProcessor(NotificationInbox inbox)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2C1 token=0x600E2C1 RVA=0x700780");
    }

    [Token(Token = "0x600E2C2")]
    [Address(RVA = "0xC98080", Offset = "0xC96A80", VA = "0x180C98080")]
    public void ProcessBatch(
        string[] messages,
        Action<NotificationProcessResult> onProcessed,
        bool hasProfile,
        [Optional] ENotificationType? notificationType,
        [Optional] string eventId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2C2 token=0x600E2C2 RVA=0xC98080");
    }

    [Token(Token = "0x600E2C3")]
    [Address(RVA = "0xC98160", Offset = "0xC96B60", VA = "0x180C98160")]
    public void ProcessPayload(byte[] bytes, Action<string, NotificationProcessResult> onProcessed, bool hasProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2C3 token=0x600E2C3 RVA=0xC98160");
    }

    [Token(Token = "0x600E2C4")]
    [Address(RVA = "0xC983B0", Offset = "0xC96DB0", VA = "0x180C983B0")]
    public NotificationProcessResult ProcessMessage(
        string message,
        bool hasProfile,
        [Optional] ENotificationType? notificationType,
        [Optional] string eventId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2C4 token=0x600E2C4 RVA=0xC983B0");
    }

    [Token(Token = "0x600E2C5")]
    [Address(RVA = "0xC98DB0", Offset = "0xC977B0", VA = "0x180C98DB0")]
    static NotificationMessageProcessor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2C5 token=0x600E2C5 RVA=0xC98DB0");
    }
}
