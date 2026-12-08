// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039EC")]
public class PlayerExperiencePanel : UIElement
{
    [Token(Token = "0x4012AE1")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PlayerLevelPanel _currentLevel;

    [Token(Token = "0x4012AE2")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private PlayerLevelPanel _nextLevel;

    [Token(Token = "0x4012AE3")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _currentExperience;

    [Token(Token = "0x4012AE4")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _remainingExperience;

    [Token(Token = "0x4012AE5")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _newExperience;

    [Token(Token = "0x4012AE6")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TwoValueBar _experienceBar;

    [Token(Token = "0x4012AE7")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private PlayerExperienceIcon _expIcon;

    [Token(Token = "0x601628E")]
    [Address(RVA = "0x15F30D0", Offset = "0x15F1AD0", VA = "0x1815F30D0")]
    public void Set(Profile profile, int baseTotal, int targetExperience, bool showMyGameEditionBonus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601628E token=0x601628E RVA=0x15F30D0");
    }

    [Token(Token = "0x601628F")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public PlayerExperiencePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601628F token=0x601628F RVA=0xBD6320");
    }
}
