// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x20023ED")]
public sealed class NotificationAchievement : NotificationWithText
{
    [Token(Token = "0x400CC93")]
    [FieldOffset(Offset = "0x38")]
    public EAchievementRarity Rarity;

    [Token(Token = "0x400CC94")]
    [FieldOffset(Offset = "0x40")]
    public Sprite Sprite;

    [Token(Token = "0x1700208D")]
    public override Color? BackgroundColor
    {
        [Token(Token = "0x600E377")]
        [Address(RVA = "0xC9DC40", Offset = "0xC9C640", VA = "0x180C9DC40", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E377 token=0x600E377 RVA=0xC9DC40"); }
    }

    [Token(Token = "0x1700208E")]
    public override bool ShowImmediately
    {
        [Token(Token = "0x600E378")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600E378 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700208F")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E379")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E379 token=0x600E379 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x600E37A")]
    [Address(RVA = "0xC9D9E0", Offset = "0xC9C3E0", VA = "0x180C9D9E0")]
    public NotificationAchievement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E37A token=0x600E37A RVA=0xC9D9E0");
    }

    [Token(Token = "0x600E37B")]
    [Address(RVA = "0xC9DCF0", Offset = "0xC9C6F0", VA = "0x180C9DCF0", Slot = "11")]
    public override BaseNotificationView CreateView(INotificationViewFactory viewFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E37B token=0x600E37B RVA=0xC9DCF0");
    }
}
