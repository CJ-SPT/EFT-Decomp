// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Expansions;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002416")]
public sealed class NotificationExpansions : Notification
{
    [Token(Token = "0x400CCCD")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly ExpansionsShopNotificationData ShopData__BackingField;

    [Token(Token = "0x170020CF")]
    public ExpansionsShopNotificationData ShopData
    {
        [Token(Token = "0x600E402")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E402 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShopData__BackingField;
        }
    }

    [Token(Token = "0x170020D0")]
    public override bool ShowImmediately
    {
        [Token(Token = "0x600E404")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600E404 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170020D1")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E405")]
        [Address(RVA = "0xCA1F70", Offset = "0xCA0970", VA = "0x180CA1F70", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E405 token=0x600E405 RVA=0xCA1F70"); }
    }

    [Token(Token = "0x170020D2")]
    public override string Description
    {
        [Token(Token = "0x600E406")]
        [Address(RVA = "0xCA2040", Offset = "0xCA0A40", VA = "0x180CA2040", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E406 token=0x600E406 RVA=0xCA2040"); }
    }

    [Token(Token = "0x600E403")]
    [Address(RVA = "0xCA1EF0", Offset = "0xCA08F0", VA = "0x180CA1EF0")]
    public NotificationExpansions(ExpansionsShopNotificationData shopData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E403 token=0x600E403 RVA=0xCA1EF0");
    }

    [Token(Token = "0x600E407")]
    [Address(RVA = "0xCA2050", Offset = "0xCA0A50", VA = "0x180CA2050", Slot = "11")]
    public override BaseNotificationView CreateView(INotificationViewFactory viewFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E407 token=0x600E407 RVA=0xCA2050");
    }
}
