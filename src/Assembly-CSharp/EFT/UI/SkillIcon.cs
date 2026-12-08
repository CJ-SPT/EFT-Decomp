// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B29")]
public sealed class SkillIcon : UIElement
{
    [Serializable]
    [Token(Token = "0x2003B2A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401315D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401315E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IStimulatorBuff, bool> _003C_003E9__13_2;

        [Token(Token = "0x601685C")]
        [Address(RVA = "0x1678590", Offset = "0x1676F90", VA = "0x181678590")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601685C token=0x601685C RVA=0x1678590");
        }

        [Token(Token = "0x601685D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601685D token=0x601685D RVA=0x6C2000");
        }

        [Token(Token = "0x601685E")]
        [Address(RVA = "0x1678630", Offset = "0x1677030", VA = "0x181678630")]
        internal bool _003CShow_003Eb__13_2(IStimulatorBuff x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601685E token=0x601685E RVA=0x1678630");
        }
    }

    [Token(Token = "0x2003B2B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x401315F")]
        [FieldOffset(Offset = "0x10")]
        public IHealthController healthController;

        [Token(Token = "0x4013160")]
        [FieldOffset(Offset = "0x18")]
        public SkillIcon _003C_003E4__this;

        [Token(Token = "0x4013161")]
        [FieldOffset(Offset = "0x20")]
        public Skill skill;

        [Token(Token = "0x601685F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601685F token=0x601685F RVA=0x6C2000");
        }

        [Token(Token = "0x6016860")]
        [Address(RVA = "0x1678680", Offset = "0x1677080", VA = "0x181678680")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016860 token=0x6016860 RVA=0x1678680");
        }

        [Token(Token = "0x6016861")]
        [Address(RVA = "0x1678730", Offset = "0x1677130", VA = "0x181678730")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016861 token=0x6016861 RVA=0x1678730");
        }
    }

    [Token(Token = "0x4013152")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _border;

    [Token(Token = "0x4013153")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _progress;

    [Token(Token = "0x4013154")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4013155")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SkillLevelPanel _levelPanel;

    [Token(Token = "0x4013156")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private SkillClassIcon _classIcon;

    [Token(Token = "0x4013157")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HoverTooltipArea _alphaBlockedSkill;

    [Token(Token = "0x4013158")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SkillBuffIcon _skillBuffIcon;

    [Token(Token = "0x4013159")]
    [FieldOffset(Offset = "0xA8")]
    private Skill _skill;

    [Token(Token = "0x401315A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color EliteBorderColor;

    [Token(Token = "0x401315B")]
    [FieldOffset(Offset = "0xB0")]
    private Action<bool, PointerEventData> _onHover;

    [Token(Token = "0x401315C")]
    [FieldOffset(Offset = "0xB8")]
    private bool _skillUnlocked;

    [Token(Token = "0x6016854")]
    [Address(RVA = "0x16776B0", Offset = "0x16760B0", VA = "0x1816776B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016854 token=0x6016854 RVA=0x16776B0");
    }

    [Token(Token = "0x6016855")]
    [Address(RVA = "0x16777C0", Offset = "0x16761C0", VA = "0x1816777C0")]
    [CanBeNull]
    private static Sprite LoadSkillIcon(Skill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016855 token=0x6016855 RVA=0x16777C0");
    }

    [Token(Token = "0x6016856")]
    [Address(RVA = "0x1677860", Offset = "0x1676260", VA = "0x181677860")]
    public void Show(Skill skill, [CanBeNull] IHealthController healthController, Action<bool, PointerEventData> onHover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016856 token=0x6016856 RVA=0x1677860");
    }

    [Token(Token = "0x6016857")]
    [Address(RVA = "0x1678160", Offset = "0x1676B60", VA = "0x181678160")]
    private void OnStimulatorBuffEvent(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016857 token=0x6016857 RVA=0x1678160");
    }

    [Token(Token = "0x6016858")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SkillIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016858 token=0x6016858 RVA=0xBD6320");
    }

    [Token(Token = "0x6016859")]
    [Address(RVA = "0x1678450", Offset = "0x1676E50", VA = "0x181678450")]
    static SkillIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016859 token=0x6016859 RVA=0x1678450");
    }

    [Token(Token = "0x601685A")]
    [Address(RVA = "0x1678510", Offset = "0x1676F10", VA = "0x181678510")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_0(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601685A token=0x601685A RVA=0x1678510");
    }

    [Token(Token = "0x601685B")]
    [Address(RVA = "0x1678550", Offset = "0x1676F50", VA = "0x181678550")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_1(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601685B token=0x601685B RVA=0x1678550");
    }
}
