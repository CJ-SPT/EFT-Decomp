// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x20037B0")]
public sealed class SeasonalPersonalPerkView : ToggleButtonFeedback
{
    [Token(Token = "0x20037B1")]
    public enum ESelectionStatus : byte
    {
        [Token(Token = "0x4011E9F")]
        Default,

        [Token(Token = "0x4011EA0")]
        Selected,

        [Token(Token = "0x4011EA1")]
        Locked,
    }

    [Token(Token = "0x20037B2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x4011EA2")]
        [FieldOffset(Offset = "0x10")]
        public PersonalPerk selectedPerk;

        [Token(Token = "0x60155CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155CE token=0x60155CE RVA=0x6C2000");
        }

        [Token(Token = "0x60155CF")]
        [Address(RVA = "0x14C0380", Offset = "0x14BED80", VA = "0x1814C0380")]
        internal bool _003CShow_003Eb__0(PersonalPerkData conflictingData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155CF token=0x60155CF RVA=0x14C0380");
        }
    }

    [Token(Token = "0x4011E81")]
    private const string PERSONAL_LOCK_TOOLTIP = "Perks/Season/Personal/Tooltip/LockedBy";

    [Token(Token = "0x4011E82")]
    private const float LOCKED_CONTENT_ALPHA = 0.35f;

    [Token(Token = "0x4011E83")]
    private const int MAX_TOOLTIP_WIDTH = 400;

    [Token(Token = "0x4011E84")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private NetworkImageView _icon;

    [Token(Token = "0x4011E85")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _name;

    [Token(Token = "0x4011E86")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4011E87")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _points;

    [Token(Token = "0x4011E88")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _idlePositiveBackground;

    [Token(Token = "0x4011E89")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _idleNegativeBackground;

    [Token(Token = "0x4011E8A")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _selectedPositiveBackground;

    [Token(Token = "0x4011E8B")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _selectedNegativeBackground;

    [Token(Token = "0x4011E8C")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _hoverBackground;

    [Token(Token = "0x4011E8D")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _lockedBackground;

    [Token(Token = "0x4011E8E")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _lockedFrameObject;

    [Token(Token = "0x4011E8F")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _notSelectedStatusObject;

    [Token(Token = "0x4011E90")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject _selectedStatusObject;

    [Token(Token = "0x4011E91")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private GameObject _lockedStatusObject;

    [Token(Token = "0x4011E92")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private CanvasGroup _contentCanvasGroup;

    [Token(Token = "0x4011E93")]
    [FieldOffset(Offset = "0x128")]
    private PersonalPerk _perk;

    [Token(Token = "0x4011E94")]
    [FieldOffset(Offset = "0x130")]
    private string _lockedTooltipText;

    [Token(Token = "0x4011E95")]
    [FieldOffset(Offset = "0x138")]
    private ESelectionStatus _status;

    [Token(Token = "0x4011E96")]
    [FieldOffset(Offset = "0x139")]
    private bool _hovered;

    [Token(Token = "0x4011E97")]
    [FieldOffset(Offset = "0x13A")]
    private bool _readOnly;

    [Token(Token = "0x4011E98")]
    [FieldOffset(Offset = "0x13B")]
    private bool _isGoodPerk;

    [Token(Token = "0x4011E99")]
    [FieldOffset(Offset = "0x13C")]
    private bool _hasDisplayedPerk;

    [Token(Token = "0x4011E9A")]
    [FieldOffset(Offset = "0x140")]
    private MongoID _displayedPerkId;

    [Token(Token = "0x4011E9B")]
    [FieldOffset(Offset = "0x158")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4011E9C")]
    [FieldOffset(Offset = "0x160")]
    private readonly HashSet<PersonalPerk> _conflictsCache;

    [Token(Token = "0x4011E9D")]
    [FieldOffset(Offset = "0x168")]
    private readonly BindableEvent<PersonalPerk> _onToggle;

    [Token(Token = "0x170037C7")]
    public IBindableEvent<PersonalPerk> OnToggle
    {
        [Token(Token = "0x60155C3")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C3 token=0x60155C3 RVA=0x809770"); }
    }

    [Token(Token = "0x170037C8")]
    protected override bool IsToggledOn
    {
        [Token(Token = "0x60155C7")]
        [Address(RVA = "0x14BF330", Offset = "0x14BDD30", VA = "0x1814BF330", Slot = "32")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C7 token=0x60155C7 RVA=0x14BF330"); }
    }

    [Token(Token = "0x60155C4")]
    [Address(RVA = "0x14BE7F0", Offset = "0x14BD1F0", VA = "0x1814BE7F0")]
    public void Show(PersonalPerk perk, IReadOnlyCollection<PersonalPerk> selectedPerks, IImageLoader imageLoader, bool readOnly)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C4 token=0x60155C4 RVA=0x14BE7F0");
    }

    [Token(Token = "0x60155C5")]
    [Address(RVA = "0x14BF050", Offset = "0x14BDA50", VA = "0x1814BF050", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C5 token=0x60155C5 RVA=0x14BF050");
    }

    [Token(Token = "0x60155C6")]
    [Address(RVA = "0x14BF1F0", Offset = "0x14BDBF0", VA = "0x1814BF1F0", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C6 token=0x60155C6 RVA=0x14BF1F0");
    }

    [Token(Token = "0x60155C8")]
    [Address(RVA = "0x14BF340", Offset = "0x14BDD40", VA = "0x1814BF340", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C8 token=0x60155C8 RVA=0x14BF340");
    }

    [Token(Token = "0x60155C9")]
    [Address(RVA = "0x14BF400", Offset = "0x14BDE00", VA = "0x1814BF400")]
    private void ShowPerk(PersonalPerk perk, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155C9 token=0x60155C9 RVA=0x14BF400");
    }

    [Token(Token = "0x60155CA")]
    [Address(RVA = "0x14BF790", Offset = "0x14BE190", VA = "0x1814BF790")]
    private void ApplyVisualState(ESelectionStatus state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155CA token=0x60155CA RVA=0x14BF790");
    }

    [Token(Token = "0x60155CB")]
    [Address(RVA = "0x14BFDD0", Offset = "0x14BE7D0", VA = "0x1814BFDD0")]
    private void UpdateStatusObjects(ESelectionStatus state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155CB token=0x60155CB RVA=0x14BFDD0");
    }

    [Token(Token = "0x60155CC")]
    [Address(RVA = "0x14C0060", Offset = "0x14BEA60", VA = "0x1814C0060", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155CC token=0x60155CC RVA=0x14C0060");
    }

    [Token(Token = "0x60155CD")]
    [Address(RVA = "0x14C0200", Offset = "0x14BEC00", VA = "0x1814C0200")]
    public SeasonalPersonalPerkView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155CD token=0x60155CD RVA=0x14C0200");
    }
}
