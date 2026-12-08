// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B96")]
public class QuestRequirementView : UIElement
{
    [Token(Token = "0x40133A3")]
    private const string DELAYED_QUEST_LOCALE = "Quest will be available later";

    [Token(Token = "0x40133A4")]
    private const string STANDING_CONDITION_LOCALE = "UI/Quests/Conditions/TraderStanding{0}{1}";

    [Token(Token = "0x40133A5")]
    private const string LOYALTY_CONDITION_LOCALE = "UI/Quests/Conditions/TraderLoyalty{0}{1}";

    [Token(Token = "0x40133A6")]
    private const string SKILL_CONDITION_LOCALE = "UI/Quests/Conditions/SkillLevel{0}{1}";

    [Token(Token = "0x40133A7")]
    private const string LEVEL_CONDITION_LOCALE = "UI/Quests/Conditions/ProfileLevel{0}";

    [Token(Token = "0x40133A8")]
    private const string PRESTIGE_LEVEL_CONDITION_LOCALE = "UI/Quests/Conditions/PrestigeLevel{0}";

    [Token(Token = "0x40133A9")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x40133AA")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _text;

    [Token(Token = "0x40133AB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Graphic _checkMarkBorder;

    [Token(Token = "0x40133AC")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Graphic _checkMark;

    [Token(Token = "0x40133AD")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private SpriteMap _icons;

    [Token(Token = "0x40133AE")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ColorMap _colors;

    [Token(Token = "0x6016ABF")]
    [Address(RVA = "0x16A8F20", Offset = "0x16A7920", VA = "0x1816A8F20")]
    public void Show(QuestBook questBook, Quest quest, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ABF token=0x6016ABF RVA=0x16A8F20");
    }

    [Token(Token = "0x6016AC0")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public QuestRequirementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AC0 token=0x6016AC0 RVA=0xBD6320");
    }
}
