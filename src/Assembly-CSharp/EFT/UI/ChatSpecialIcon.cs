// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using ChatShared;
using Il2CppDummyDll;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003723")]
public sealed class ChatSpecialIcon : UIElement
{
    [Token(Token = "0x4011A9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _specialLabel;

    [Token(Token = "0x4011AA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _accountLevelLabel;

    [Token(Token = "0x4011AA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private string _accountLevelMask;

    [Token(Token = "0x4011AA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4011AA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _iconPrestige;

    [Token(Token = "0x4011AA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private ChatSpecialIconSettings _iconsSettings;

    [Token(Token = "0x6015217")]
    [Address(RVA = "0x1477F20", Offset = "0x1476920", VA = "0x181477F20")]
    public void Show(PlayerInfo playerInfo, bool isNameColored = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015217 token=0x6015217 RVA=0x1477F20");
    }

    [Token(Token = "0x6015218")]
    [Address(RVA = "0x1477F70", Offset = "0x1476970", VA = "0x181477F70")]
    public void Show(
        PlayerInfo playerInfo,
        string playerName,
        [Optional] [DefaultParameterValue(true)] bool isNameColored,
        [Optional] EMemberCategory? category
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015218 token=0x6015218 RVA=0x1477F70");
    }

    [Token(Token = "0x6015219")]
    [Address(RVA = "0x1478030", Offset = "0x1476A30", VA = "0x181478030")]
    public void Show(UpdatableChatMember.UpdatableChatMemberInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015219 token=0x6015219 RVA=0x1478030");
    }

    [Token(Token = "0x601521A")]
    [Address(RVA = "0x1478070", Offset = "0x1476A70", VA = "0x181478070")]
    public void Show(
        EMemberCategory category,
        [Optional] string playerName,
        bool isNameColored = true,
        int prestigeLevel = 0,
        int accountLevel = 0,
        EGameMode prestigeGameMode = EGameMode.Regular
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601521A token=0x601521A RVA=0x1478070");
    }

    [Token(Token = "0x601521B")]
    [Address(RVA = "0x1478700", Offset = "0x1477100", VA = "0x181478700", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601521B token=0x601521B RVA=0x1478700");
    }

    [Token(Token = "0x601521C")]
    [Address(RVA = "0x1478830", Offset = "0x1477230", VA = "0x181478830")]
    public ChatSpecialIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601521C token=0x601521C RVA=0x1478830");
    }
}
