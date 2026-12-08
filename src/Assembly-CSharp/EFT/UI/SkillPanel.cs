// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B2F")]
public sealed class SkillPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x2003B30")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401317B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401317C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<SkillManager.Buff, bool> _003C_003E9__22_1;

        [Token(Token = "0x401317D")]
        [FieldOffset(Offset = "0x10")]
        public static Func<SkillManager.Buff, SkillManager.EBuffType> _003C_003E9__22_2;

        [Token(Token = "0x401317E")]
        [FieldOffset(Offset = "0x18")]
        public static Func<IStimulatorBuff, bool> _003C_003E9__22_6;

        [Token(Token = "0x401317F")]
        [FieldOffset(Offset = "0x20")]
        public static Func<IStimulator, IEnumerable<IStimulatorBuff>> _003C_003E9__22_5;

        [Token(Token = "0x4013180")]
        [FieldOffset(Offset = "0x28")]
        public static Action<BuffIcon> _003C_003E9__24_0;

        [Token(Token = "0x601686F")]
        [Address(RVA = "0x167A7A0", Offset = "0x16791A0", VA = "0x18167A7A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601686F token=0x601686F RVA=0x167A7A0");
        }

        [Token(Token = "0x6016870")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016870 token=0x6016870 RVA=0x6C2000");
        }

        [Token(Token = "0x6016871")]
        [Address(RVA = "0x14243F0", Offset = "0x1422DF0", VA = "0x1814243F0")]
        internal bool _003CShow_003Eb__22_1(SkillManager.Buff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016871 token=0x6016871 RVA=0x14243F0");
        }

        [Token(Token = "0x6016872")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal SkillManager.EBuffType _003CShow_003Eb__22_2(SkillManager.Buff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016872 token=0x6016872 RVA=0xAB4E10");
        }

        [Token(Token = "0x6016873")]
        [Address(RVA = "0x167A840", Offset = "0x1679240", VA = "0x18167A840")]
        internal IEnumerable<IStimulatorBuff> _003CShow_003Eb__22_5(IStimulator effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016873 token=0x6016873 RVA=0x167A840");
        }

        [Token(Token = "0x6016874")]
        [Address(RVA = "0x167A9E0", Offset = "0x16793E0", VA = "0x18167A9E0")]
        internal bool _003CShow_003Eb__22_6(IStimulatorBuff x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016874 token=0x6016874 RVA=0x167A9E0");
        }

        [Token(Token = "0x6016875")]
        [Address(RVA = "0x167AA30", Offset = "0x1679430", VA = "0x18167AA30")]
        internal void _003COnSkillLevelChanged_003Eb__24_0(BuffIcon buffIcon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016875 token=0x6016875 RVA=0x167AA30");
        }
    }

    [Token(Token = "0x4013165")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _level;

    [Token(Token = "0x4013166")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _name;

    [Token(Token = "0x4013167")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private BuffIcon _buffIconTemplate;

    [Token(Token = "0x4013168")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Transform _buffsContainer;

    [Token(Token = "0x4013169")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _currentProgressFill;

    [Token(Token = "0x401316A")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _baseProgressFill;

    [Token(Token = "0x401316B")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _currentProgressValueTransform;

    [Token(Token = "0x401316C")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _currentProgressValueText;

    [Token(Token = "0x401316D")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _currentProgressValueGameObject;

    [Token(Token = "0x401316E")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SkillIcon _skillIcon;

    [Token(Token = "0x401316F")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Sprite _normalFillSprite;

    [Token(Token = "0x4013170")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _eliteFillSprite;

    [Token(Token = "0x4013171")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _alphaBlockedSkill;

    [Token(Token = "0x4013172")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _effectivenessUp;

    [Token(Token = "0x4013173")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _effectivenessDown;

    [Token(Token = "0x4013174")]
    private const string SKILL_CURRENT_LEVEL = "UI/Skills/CurrentLevel";

    [Token(Token = "0x4013175")]
    private const string SKILL_BONUSES = "UI/Skills/Bonuses";

    [Token(Token = "0x4013176")]
    private const string SKILL_BONUSES_ELITE = "UI/Skills/EliteBonuses";

    [Token(Token = "0x4013177")]
    [FieldOffset(Offset = "0xE8")]
    private SkillTooltip _tooltip;

    [Token(Token = "0x4013178")]
    [FieldOffset(Offset = "0xF0")]
    private ViewList<SkillManager.Buff, BuffIcon> _buffIcons;

    [Token(Token = "0x4013179")]
    [FieldOffset(Offset = "0xF8")]
    private Skill _skill;

    [Token(Token = "0x401317A")]
    [FieldOffset(Offset = "0x100")]
    private IHealthController _healthController;

    [Token(Token = "0x6016868")]
    [Address(RVA = "0x1678F90", Offset = "0x1677990", VA = "0x181678F90")]
    public void Show(Skill skill, IHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016868 token=0x6016868 RVA=0x1678F90");
    }

    [Token(Token = "0x6016869")]
    [Address(RVA = "0x1679BE0", Offset = "0x16785E0", VA = "0x181679BE0")]
    private void OnStimulatorBuffEvent(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016869 token=0x6016869 RVA=0x1679BE0");
    }

    [Token(Token = "0x601686A")]
    [Address(RVA = "0x1679CE0", Offset = "0x16786E0", VA = "0x181679CE0")]
    private void OnSkillLevelChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601686A token=0x601686A RVA=0x1679CE0");
    }

    [Token(Token = "0x601686B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SkillPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601686B token=0x601686B RVA=0xBD6320");
    }

    [Token(Token = "0x601686C")]
    [Address(RVA = "0x167A670", Offset = "0x1679070", VA = "0x18167A670")]
    [CompilerGenerated]
    private void _003CShow_003Eb__22_0(bool hover, PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601686C token=0x601686C RVA=0x167A670");
    }

    [Token(Token = "0x601686D")]
    [Address(RVA = "0x167A6C0", Offset = "0x16790C0", VA = "0x18167A6C0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__22_3(SkillManager.Buff buff, BuffIcon buffIcon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601686D token=0x601686D RVA=0x167A6C0");
    }

    [Token(Token = "0x601686E")]
    [Address(RVA = "0x167A6F0", Offset = "0x16790F0", VA = "0x18167A6F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__22_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601686E token=0x601686E RVA=0x167A6F0");
    }
}
