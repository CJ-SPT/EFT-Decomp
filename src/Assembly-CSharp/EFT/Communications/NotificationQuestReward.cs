// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x20023EC")]
public sealed class NotificationQuestReward : NotificationWithText
{
    [Token(Token = "0x400CC91")]
    [FieldOffset(Offset = "0x38")]
    public string Title;

    [Token(Token = "0x400CC92")]
    [FieldOffset(Offset = "0x40")]
    public Sprite Sprite;

    [Token(Token = "0x1700208B")]
    public override bool ShowImmediately
    {
        [Token(Token = "0x600E373")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600E373 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700208C")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E374")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E374 token=0x600E374 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x600E375")]
    [Address(RVA = "0xC9D9E0", Offset = "0xC9C3E0", VA = "0x180C9D9E0")]
    public NotificationQuestReward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E375 token=0x600E375 RVA=0xC9D9E0");
    }

    [Token(Token = "0x600E376")]
    [Address(RVA = "0xC9DB20", Offset = "0xC9C520", VA = "0x180C9DB20", Slot = "11")]
    public override BaseNotificationView CreateView(INotificationViewFactory viewFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E376 token=0x600E376 RVA=0xC9DB20");
    }
}
