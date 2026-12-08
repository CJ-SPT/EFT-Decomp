// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039EE")]
public class PlayerNamePanel : MonoBehaviour
{
    [Token(Token = "0x4012AEB")]
    public const string MAIN_CHARACTER_DESCRIPTION = "YOUR MAIN CHARACTER";

    [Token(Token = "0x4012AEC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CustomTextMeshProUGUI _name;

    [Token(Token = "0x4012AED")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomTextMeshProUGUI _description;

    [Token(Token = "0x4012AEE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ChatSpecialIcon _icon;

    [Token(Token = "0x6016293")]
    [Address(RVA = "0x15F3800", Offset = "0x15F2200", VA = "0x1815F3800")]
    public void Set(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016293 token=0x6016293 RVA=0x15F3800");
    }

    [Token(Token = "0x6016294")]
    [Address(RVA = "0x15F38B0", Offset = "0x15F22B0", VA = "0x1815F38B0")]
    public void Set(
        bool showDetails,
        EMemberCategory category,
        string nickname,
        int textSize = 23,
        int prestigeLevel = 0,
        EGameMode prestigeGameMode = EGameMode.Regular
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016294 token=0x6016294 RVA=0x15F38B0");
    }

    [Token(Token = "0x6016295")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlayerNamePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016295 token=0x6016295 RVA=0x6C3700");
    }
}
