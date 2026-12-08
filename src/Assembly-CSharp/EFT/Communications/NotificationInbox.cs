// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x200239A")]
internal sealed class NotificationInbox
{
    [Token(Token = "0x400CC16")]
    private const int MAX_MESSAGES_COUNT = 100;

    [Token(Token = "0x400CC17")]
    [FieldOffset(Offset = "0x10")]
    public readonly List<ProfileChangeEventNotification> ProfileChangeNotifications;

    [Token(Token = "0x400CC18")]
    [FieldOffset(Offset = "0x18")]
    public readonly List<Notification> Notifications;

    [Token(Token = "0x400CC19")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Notification> m_OnNotificationReceived;

    [Token(Token = "0x1400028B")]
    public event Action<Notification> OnNotificationReceived
    {
        [Token(Token = "0x600E289")]
        [Address(RVA = "0xC933C0", Offset = "0xC91DC0", VA = "0x180C933C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E289 token=0x600E289 RVA=0xC933C0"); }
        [Token(Token = "0x600E28A")]
        [Address(RVA = "0xC934D0", Offset = "0xC91ED0", VA = "0x180C934D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E28A token=0x600E28A RVA=0xC934D0"); }
    }

    [Token(Token = "0x600E28B")]
    [Address(RVA = "0xC935E0", Offset = "0xC91FE0", VA = "0x180C935E0")]
    public void Add(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E28B token=0x600E28B RVA=0xC935E0");
    }

    [Token(Token = "0x600E28C")]
    [Address(RVA = "0xC93820", Offset = "0xC92220", VA = "0x180C93820")]
    public NotificationInbox()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E28C token=0x600E28C RVA=0xC93820");
    }
}
