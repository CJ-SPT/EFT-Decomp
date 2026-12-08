// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x20026BA")]
public class ComplementaryButton : ButtonFeedback
{
    [Serializable]
    [Token(Token = "0x20026BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D900")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D901")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string> _003C_003E9__44_0;

        [Token(Token = "0x400D902")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string> _003C_003E9__44_1;

        [Token(Token = "0x600F2AB")]
        [Address(RVA = "0xDE1160", Offset = "0xDDFB60", VA = "0x180DE1160")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2AB token=0x600F2AB RVA=0xDE1160");
        }

        [Token(Token = "0x600F2AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2AC token=0x600F2AC RVA=0x6C2000");
        }

        [Token(Token = "0x600F2AD")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0")]
        internal string _003C_002Ector_003Eb__44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2AD token=0x600F2AD RVA=0xA8D1C0");
        }

        [Token(Token = "0x600F2AE")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0")]
        internal string _003C_002Ector_003Eb__44_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2AE token=0x600F2AE RVA=0xA8D1C0");
        }
    }

    [Token(Token = "0x400D8EC")]
    private const string SECONDS_LEFT = "{0} seconds left";

    [Token(Token = "0x400D8ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x400D8EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _hoverObject;

    [Token(Token = "0x400D8EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    protected Image _icon;

    [Token(Token = "0x400D8F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Sprite _defaultBackground;

    [Token(Token = "0x400D8F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _selectedBackground;

    [Token(Token = "0x400D8F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _defaultIcon;

    [Token(Token = "0x400D8F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Sprite _selectedIcon;

    [Token(Token = "0x400D8F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x400D8F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Action<PointerEventData> _onHoverStart;

    [Token(Token = "0x400D8F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Action _onHoverEnd;

    [Token(Token = "0x400D8F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Action<bool> _onClick;

    [Token(Token = "0x400D8F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _isSelected;

    [Token(Token = "0x400D8F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    private int _refreshCooldown;

    [Token(Token = "0x400D8FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private float _timer;

    [Token(Token = "0x400D8FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private double _clickTime;

    [Token(Token = "0x400D8FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private bool _canRefresh;

    [Token(Token = "0x400D8FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Func<string> _hoverOnEnabled;

    [Token(Token = "0x400D8FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Func<string> _hoverOnDisabled;

    [Token(Token = "0x400D8FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private bool IsUnlocked__BackingField;

    [Token(Token = "0x17002332")]
    public bool IsUnlocked
    {
        [Token(Token = "0x600F296")]
        [Address(RVA = "0x776F50", Offset = "0x775950", VA = "0x180776F50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F296 nativeRVA=0x776F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsUnlocked__BackingField;
        }
        [Token(Token = "0x600F297")]
        [Address(RVA = "0xA924F0", Offset = "0xA90EF0", VA = "0x180A924F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F297 nativeRVA=0xA924F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsUnlocked__BackingField = value;
        }
    }

    [Token(Token = "0x17002333")]
    public Sprite Icon
    {
        [Token(Token = "0x600F298")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get
        {
            // Reimplemented token=0x0600F298 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._defaultIcon;
        }
    }

    [Token(Token = "0x17002334")]
    private int Cooldown
    {
        [Token(Token = "0x600F299")]
        [Address(RVA = "0xDDFE40", Offset = "0xDDE840", VA = "0x180DDFE40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F299 token=0x600F299 RVA=0xDDFE40"); }
    }

    [Token(Token = "0x17002335")]
    private string TooltipMessage
    {
        [Token(Token = "0x600F29A")]
        [Address(RVA = "0xDDFE60", Offset = "0xDDE860", VA = "0x180DDFE60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F29A token=0x600F29A RVA=0xDDFE60"); }
    }

    [Token(Token = "0x600F29B")]
    [Address(RVA = "0xDDFFE0", Offset = "0xDDE9E0", VA = "0x180DDFFE0")]
    public void Show(
        [CanBeNull] Action<bool> onClick,
        [Optional] Action<PointerEventData> onHoverStart,
        [Optional] Action onHoverEnd,
        bool unlocked = true,
        int refreshCooldown = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F29B token=0x600F29B RVA=0xDDFFE0");
    }

    [Token(Token = "0x600F29C")]
    [Address(RVA = "0xDE0180", Offset = "0xDDEB80", VA = "0x180DE0180")]
    public void SetTooltipMessages(Func<string> hoverOnEnabled, [CanBeNull] Func<string> hoverOnDisabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F29C token=0x600F29C RVA=0xDE0180");
    }

    [Token(Token = "0x600F29D")]
    [Address(RVA = "0xDE0250", Offset = "0xDDEC50", VA = "0x180DE0250")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F29D token=0x600F29D RVA=0xDE0250");
    }

    [Token(Token = "0x600F29E")]
    [Address(RVA = "0xDE0470", Offset = "0xDDEE70", VA = "0x180DE0470")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F29E token=0x600F29E RVA=0xDE0470");
    }

    [Token(Token = "0x600F29F")]
    [Address(RVA = "0xDE0480", Offset = "0xDDEE80", VA = "0x180DE0480", Slot = "26")]
    protected override void PointerEnterHandler(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F29F token=0x600F29F RVA=0xDE0480");
    }

    [Token(Token = "0x600F2A0")]
    [Address(RVA = "0xDE0500", Offset = "0xDDEF00", VA = "0x180DE0500")]
    public void HideHover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A0 token=0x600F2A0 RVA=0xDE0500");
    }

    [Token(Token = "0x600F2A1")]
    [Address(RVA = "0xDE0560", Offset = "0xDDEF60", VA = "0x180DE0560", Slot = "28")]
    protected override void PointerExitHandler(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A1 token=0x600F2A1 RVA=0xDE0560");
    }

    [Token(Token = "0x600F2A2")]
    [Address(RVA = "0xDE05D0", Offset = "0xDDEFD0", VA = "0x180DE05D0", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A2 token=0x600F2A2 RVA=0xDE05D0");
    }

    [Token(Token = "0x600F2A3")]
    [Address(RVA = "0xDE0730", Offset = "0xDDF130", VA = "0x180DE0730")]
    protected void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A3 token=0x600F2A3 RVA=0xDE0730");
    }

    [Token(Token = "0x600F2A4")]
    [Address(RVA = "0xDE0910", Offset = "0xDDF310", VA = "0x180DE0910")]
    public void CloseTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A4 token=0x600F2A4 RVA=0xDE0910");
    }

    [Token(Token = "0x600F2A5")]
    [Address(RVA = "0xDE0A70", Offset = "0xDDF470", VA = "0x180DE0A70")]
    private void HandleClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A5 token=0x600F2A5 RVA=0xDE0A70");
    }

    [Token(Token = "0x600F2A6")]
    [Address(RVA = "0xDE0B70", Offset = "0xDDF570", VA = "0x180DE0B70", Slot = "32")]
    public virtual void SetSelectedStatus(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A6 token=0x600F2A6 RVA=0xDE0B70");
    }

    [Token(Token = "0x600F2A7")]
    [Address(RVA = "0xDE0D60", Offset = "0xDDF760", VA = "0x180DE0D60")]
    protected void SetIcon(Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A7 token=0x600F2A7 RVA=0xDE0D60");
    }

    [Token(Token = "0x600F2A8")]
    [Address(RVA = "0xDE0DB0", Offset = "0xDDF7B0", VA = "0x180DE0DB0")]
    public void SetUnlockStatus(bool isUnlocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A8 token=0x600F2A8 RVA=0xDE0DB0");
    }

    [Token(Token = "0x600F2A9")]
    [Address(RVA = "0xDE0DD0", Offset = "0xDDF7D0", VA = "0x180DE0DD0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2A9 token=0x600F2A9 RVA=0xDE0DD0");
    }

    [Token(Token = "0x600F2AA")]
    [Address(RVA = "0xDE0E20", Offset = "0xDDF820", VA = "0x180DE0E20")]
    public ComplementaryButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2AA token=0x600F2AA RVA=0xDE0E20");
    }
}
