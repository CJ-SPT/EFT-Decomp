// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Communications;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039C7")]
public sealed class AchievementNotificationView : BaseNotificationView, INotificationView<NotificationAchievement>
{
    [Token(Token = "0x4012A1F")]
    [FieldOffset(Offset = "0xE8")]
    [Space]
    [SerializeField]
    private Image _achievementIcon;

    [Token(Token = "0x4012A20")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _iconBorder;

    [Token(Token = "0x4012A21")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _iconBackground;

    [Token(Token = "0x4012A22")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _backgroundGlow;

    [Token(Token = "0x4012A23")]
    [FieldOffset(Offset = "0x108")]
    [Space]
    [SerializeField]
    private Sprite _commonIconBorder;

    [Token(Token = "0x4012A24")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Sprite _rareIconBorder;

    [Token(Token = "0x4012A25")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Sprite _legendaryIconBorder;

    [Token(Token = "0x4012A26")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Sprite _seasonalIconBorder;

    [Token(Token = "0x4012A27")]
    [FieldOffset(Offset = "0x128")]
    [Space]
    [SerializeField]
    private Sprite _commonIconBackground;

    [Token(Token = "0x4012A28")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Sprite _rareIconBackground;

    [Token(Token = "0x4012A29")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Sprite _legendaryIconBackground;

    [Token(Token = "0x4012A2A")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Sprite _seasonalIconBackground;

    [Token(Token = "0x4012A2B")]
    [FieldOffset(Offset = "0x148")]
    [Space]
    [SerializeField]
    private Sprite _commonBackgroundGlow;

    [Token(Token = "0x4012A2C")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    private Sprite _rareBackgroundGlow;

    [Token(Token = "0x4012A2D")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    private Sprite _legendaryBackgroundGlow;

    [Token(Token = "0x4012A2E")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private Sprite _seasonalBackgroundGlow;

    [Token(Token = "0x1700392E")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x60161AC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x060161AC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60161AD")]
    [Address(RVA = "0x15E1E50", Offset = "0x15E0850", VA = "0x1815E1E50", Slot = "22")]
    public void Init(NotificationAchievement notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161AD token=0x60161AD RVA=0x15E1E50");
    }

    [Token(Token = "0x60161AE")]
    [Address(RVA = "0x15E2040", Offset = "0x15E0A40", VA = "0x1815E2040")]
    public AchievementNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161AE token=0x60161AE RVA=0x15E2040");
    }
}
