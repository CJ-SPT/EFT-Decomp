// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x20025F4")]
public sealed class BonusPanel : UIElement
{
    [Token(Token = "0x20025F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400D543")]
        [FieldOffset(Offset = "0x10")]
        public BonusPanel _003C_003E4__this;

        [Token(Token = "0x400D544")]
        [FieldOffset(Offset = "0x18")]
        public HoverTrigger hoverTrigger;

        [Token(Token = "0x600EEAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEAB token=0x600EEAB RVA=0x6C2000");
        }

        [Token(Token = "0x600EEAC")]
        [Address(RVA = "0xD6EEE0", Offset = "0xD6D8E0", VA = "0x180D6EEE0")]
        internal void _003CShow_003Eg__HoverStartHandler_007C0(PointerEventData eventData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEAC token=0x600EEAC RVA=0xD6EEE0");
        }

        [Token(Token = "0x600EEAD")]
        [Address(RVA = "0xD6F020", Offset = "0xD6DA20", VA = "0x180D6F020")]
        internal void _003CShow_003Eg__HoverEndHandler_007C1(PointerEventData eventData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEAD token=0x600EEAD RVA=0xD6F020");
        }

        [Token(Token = "0x600EEAE")]
        [Address(RVA = "0xD6F060", Offset = "0xD6DA60", VA = "0x180D6F060")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEAE token=0x600EEAE RVA=0xD6F060");
        }

        [Token(Token = "0x600EEAF")]
        [Address(RVA = "0xD6F100", Offset = "0xD6DB00", VA = "0x180D6F100")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEAF token=0x600EEAF RVA=0xD6F100");
        }
    }

    [Token(Token = "0x400D53B")]
    private const string INACTIVE_ENERGY_BONUS_TEXT = "hideout/bonus_is_inactive_due_to_energy";

    [Token(Token = "0x400D53C")]
    private const string INACTIVE_PRODUCTION_BONUS_TEXT = "hideout/bonus_is_inactive_due_to_production_state";

    [Token(Token = "0x400D53D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x400D53E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x400D53F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _effect;

    [Token(Token = "0x400D540")]
    [FieldOffset(Offset = "0x88")]
    private Bonus _bonus;

    [Token(Token = "0x400D541")]
    [FieldOffset(Offset = "0x90")]
    private string _hint;

    [Token(Token = "0x400D542")]
    [FieldOffset(Offset = "0x98")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x600EEA6")]
    [Address(RVA = "0xD6E380", Offset = "0xD6CD80", VA = "0x180D6E380")]
    public void Show(Bonus bonus, Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEA6 token=0x600EEA6 RVA=0xD6E380");
    }

    [Token(Token = "0x600EEA7")]
    [Address(RVA = "0xD6E780", Offset = "0xD6D180", VA = "0x180D6E780")]
    public void UpdateView(ELightStatus lightStatus, bool activeProduction, ELevelType levelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEA7 token=0x600EEA7 RVA=0xD6E780");
    }

    [Token(Token = "0x600EEA8")]
    [Address(RVA = "0xD6EB80", Offset = "0xD6D580", VA = "0x180D6EB80")]
    public void UpdateIcon([CanBeNull] Texture2D resultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEA8 token=0x600EEA8 RVA=0xD6EB80");
    }

    [Token(Token = "0x600EEA9")]
    [Address(RVA = "0xD6EE80", Offset = "0xD6D880", VA = "0x180D6EE80", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEA9 token=0x600EEA9 RVA=0xD6EE80");
    }

    [Token(Token = "0x600EEAA")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BonusPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEAA token=0x600EEAA RVA=0xBD6320");
    }
}
