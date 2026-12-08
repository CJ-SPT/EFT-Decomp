// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Communications;
using EFT.Expansions;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039CC")]
public sealed class ExpansionsNotificationView : BaseNotificationView, INotificationView<NotificationExpansions>
{
    [Token(Token = "0x4012A42")]
    private const string LOCALE_PREFIX = "Expansions/Notification";

    [Token(Token = "0x4012A43")]
    [FieldOffset(Offset = "0xE8")]
    [Space]
    [SerializeField]
    private CustomTextMeshProUGUI _title;

    [Token(Token = "0x4012A44")]
    [FieldOffset(Offset = "0xF0")]
    [Space]
    [SerializeField]
    private Sprite _defaultBackgroundSprite;

    [Token(Token = "0x4012A45")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Sprite _defaultIconSprite;

    [Token(Token = "0x4012A46")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private ExpansionsNotificationVisualSettingsDictionary _visualSettings;

    [Token(Token = "0x4012A47")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private ExpansionsNotificationBrowserIconDictionary _browserIcons;

    [Token(Token = "0x17003931")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x60161C5")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x060161C5 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60161C6")]
    [Address(RVA = "0x15E35D0", Offset = "0x15E1FD0", VA = "0x1815E35D0", Slot = "22")]
    public void Init(NotificationExpansions notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161C6 token=0x60161C6 RVA=0x15E35D0");
    }

    [Token(Token = "0x60161C7")]
    [Address(RVA = "0x15E3790", Offset = "0x15E2190", VA = "0x1815E3790")]
    private void ApplyVisualSettings(ExpansionsShopNotificationData shopData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161C7 token=0x60161C7 RVA=0x15E3790");
    }

    [Token(Token = "0x60161C8")]
    [Address(RVA = "0x15E3C60", Offset = "0x15E2660", VA = "0x1815E3C60")]
    private void ApplyVisualSettings(Sprite background, Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161C8 token=0x60161C8 RVA=0x15E3C60");
    }

    [Token(Token = "0x60161C9")]
    [Address(RVA = "0x15E3E00", Offset = "0x15E2800", VA = "0x1815E3E00")]
    private Sprite GetIcon(ExpansionsShopNotificationData shopData, ExpansionsNotificationVisualSettings visualSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161C9 token=0x60161C9 RVA=0x15E3E00");
    }

    [Token(Token = "0x60161CA")]
    [Address(RVA = "0x15E4040", Offset = "0x15E2A40", VA = "0x1815E4040")]
    internal static string GetDescription(NotificationExpansions notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161CA token=0x60161CA RVA=0x15E4040");
    }

    [Token(Token = "0x60161CB")]
    [Address(RVA = "0x15E41F0", Offset = "0x15E2BF0", VA = "0x1815E41F0")]
    private static string GetTitle(ExpansionsShopNotificationData shopData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161CB token=0x60161CB RVA=0x15E41F0");
    }

    [Token(Token = "0x60161CC")]
    [Address(RVA = "0x15E4350", Offset = "0x15E2D50", VA = "0x1815E4350")]
    private static string GetLocalizedTitle(ExpansionsShopNotificationData shopData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161CC token=0x60161CC RVA=0x15E4350");
    }

    [Token(Token = "0x60161CD")]
    [Address(RVA = "0x15E4480", Offset = "0x15E2E80", VA = "0x1815E4480")]
    private static string GetLocalizedDescription(ExpansionsShopNotificationData shopData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161CD token=0x60161CD RVA=0x15E4480");
    }

    [Token(Token = "0x60161CE")]
    [Address(RVA = "0x15E45E0", Offset = "0x15E2FE0", VA = "0x1815E45E0", Slot = "21")]
    protected override float GetHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161CE token=0x60161CE RVA=0x15E45E0");
    }

    [Token(Token = "0x60161CF")]
    [Address(RVA = "0x15E45F0", Offset = "0x15E2FF0", VA = "0x1815E45F0")]
    public ExpansionsNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161CF token=0x60161CF RVA=0x15E45F0");
    }
}
