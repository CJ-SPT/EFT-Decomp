// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039EB")]
public class PlayerExperienceIcon : MonoBehaviour
{
    [Token(Token = "0x4012AD9")]
    public const string SINGLE_HOVER = "Lobby/PlayerBonusTooltip{0}{1}";

    [Token(Token = "0x4012ADA")]
    public const string GROUP_HOVER = "Matchmaker/GroupBonusTooltip{0}{1}{2}";

    [Token(Token = "0x4012ADB")]
    public const string GREEN_TEAM_LINE = "Lobby/GreenTeamBonusTooltip{0}";

    [Token(Token = "0x4012ADC")]
    public const string GREEN_TEAM_SECTION = "MatchEnd/GreenTeamExpBonus";

    [Token(Token = "0x4012ADD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4012ADE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private HoverTooltipArea _hover;

    [Token(Token = "0x4012ADF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Sprite _commonSprite;

    [Token(Token = "0x4012AE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Sprite _goldSprite;

    [Token(Token = "0x601628A")]
    [Address(RVA = "0x15F2D30", Offset = "0x15F1730", VA = "0x1815F2D30")]
    public void Setup(bool hasBonus, string gameVersion, int bonusValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601628A token=0x601628A RVA=0x15F2D30");
    }

    [Token(Token = "0x601628B")]
    [Address(RVA = "0x15F2D50", Offset = "0x15F1750", VA = "0x1815F2D50")]
    public void Setup(bool hasEditionBonus, string gameVersion, int editionPercent, int referralPercent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601628B token=0x601628B RVA=0x15F2D50");
    }

    [Token(Token = "0x601628C")]
    [Address(RVA = "0x15F2E60", Offset = "0x15F1860", VA = "0x1815F2E60")]
    public static string BuildTooltip(
        bool hasEditionBonus,
        string gameVersion,
        int editionPercent,
        int referralPercent,
        [Optional] string groupPlayerName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601628C token=0x601628C RVA=0x15F2E60");
    }

    [Token(Token = "0x601628D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlayerExperienceIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601628D token=0x601628D RVA=0x6C3700");
    }
}
