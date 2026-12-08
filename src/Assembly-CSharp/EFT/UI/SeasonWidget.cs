// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.ConfiguredAudioPlayer;
using Diz.Binding;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200376F")]
public sealed class SeasonWidget : ButtonFeedback
{
    [Serializable]
    [Token(Token = "0x2003770")]
    private struct EnvironmentOverride
    {
        [Token(Token = "0x4011CC3")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private EEnvironmentUIType _environmentUiType;

        [Token(Token = "0x4011CC4")]
        [FieldOffset(Offset = "0x4")]
        [SerializeField]
        private bool _overrideHoverTextColor;

        [Token(Token = "0x4011CC5")]
        [FieldOffset(Offset = "0x8")]
        [SerializeField]
        private Color _hoverTextColor;

        [Token(Token = "0x4011CC6")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private bool _overrideLineColor;

        [Token(Token = "0x4011CC7")]
        [FieldOffset(Offset = "0x1C")]
        [SerializeField]
        private Color _lineColor;

        [Token(Token = "0x4011CC8")]
        [FieldOffset(Offset = "0x2C")]
        [SerializeField]
        private bool _overrideArrowColor;

        [Token(Token = "0x4011CC9")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private Color _arrowColor;

        [Token(Token = "0x4011CCA")]
        [FieldOffset(Offset = "0x40")]
        [SerializeField]
        private bool _overrideHoverBackgroundColor;

        [Token(Token = "0x4011CCB")]
        [FieldOffset(Offset = "0x44")]
        [SerializeField]
        private Color _hoverBackgroundColor;

        [Token(Token = "0x1700377B")]
        public EEnvironmentUIType EnvironmentUiType
        {
            [Token(Token = "0x60153EB")]
            [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153EB token=0x60153EB RVA=0xC34760"); }
        }

        [Token(Token = "0x60153EC")]
        [Address(RVA = "0x149F260", Offset = "0x149DC60", VA = "0x18149F260")]
        public bool TryGetHoverTextColor(out Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153EC token=0x60153EC RVA=0x149F260");
        }

        [Token(Token = "0x60153ED")]
        [Address(RVA = "0x149F270", Offset = "0x149DC70", VA = "0x18149F270")]
        public bool TryGetLineColor(out Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153ED token=0x60153ED RVA=0x149F270");
        }

        [Token(Token = "0x60153EE")]
        [Address(RVA = "0x149F280", Offset = "0x149DC80", VA = "0x18149F280")]
        public bool TryGetArrowColor(out Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153EE token=0x60153EE RVA=0x149F280");
        }

        [Token(Token = "0x60153EF")]
        [Address(RVA = "0x149F290", Offset = "0x149DC90", VA = "0x18149F290")]
        public bool TryGetHoverBackgroundColor(out Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153EF token=0x60153EF RVA=0x149F290");
        }
    }

    [Token(Token = "0x4011C9D")]
    private const string TIME_LEFT_KEY = "UI/TimeLeft/DHM{0}{1}{2}";

    [Token(Token = "0x4011C9E")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SpriteAnimationPlayer[] _spriteAnimationPlayers;

    [Token(Token = "0x4011C9F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private StreamingVideoPlayer _logoVideoPlayer;

    [Token(Token = "0x4011CA0")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _backgroundImage;

    [Token(Token = "0x4011CA1")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _backgroundHoverImage;

    [Token(Token = "0x4011CA2")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _darkBackgroundSprite;

    [Token(Token = "0x4011CA3")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _darkHoverBackgroundSprite;

    [Token(Token = "0x4011CA4")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Sprite _lightBackgroundSprite;

    [Token(Token = "0x4011CA5")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Sprite _lightHoverBackgroundSprite;

    [Token(Token = "0x4011CA6")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private EEnvironmentUIType[] _darkBackgroundEnvironments;

    [Token(Token = "0x4011CA7")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TextMeshProUGUI _hoverText;

    [Token(Token = "0x4011CA8")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _battlePassActionLine;

    [Token(Token = "0x4011CA9")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _battlePassActionArrows;

    [Token(Token = "0x4011CAA")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Image _hoverBlockBackgroundImage;

    [Token(Token = "0x4011CAB")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private EnvironmentOverride[] _environmentOverrides;

    [Token(Token = "0x4011CAC")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private TextMeshProUGUI _battlePassRewardsLabel;

    [Token(Token = "0x4011CAD")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private CanvasGroup _battlePassAction;

    [Token(Token = "0x4011CAE")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _availableRewardsBlock;

    [Token(Token = "0x4011CAF")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private TextMeshProUGUI _availableRewardsLabel;

    [Token(Token = "0x4011CB0")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private GameObject _timerBlock;

    [Token(Token = "0x4011CB1")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private TextMeshProUGUI _timerLabel;

    [Token(Token = "0x4011CB2")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private Color _timerNormalColor;

    [Token(Token = "0x4011CB3")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    private Color _timerCriticalColor;

    [Token(Token = "0x4011CB4")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    private int _criticalTimeThresholdMinutes;

    [Token(Token = "0x4011CB5")]
    [FieldOffset(Offset = "0x16C")]
    [SerializeField]
    private bool _showTimerBlock;

    [Token(Token = "0x4011CB6")]
    [FieldOffset(Offset = "0x16D")]
    [SerializeField]
    private bool _showAvailableRewardsBlock;

    [Token(Token = "0x4011CB7")]
    [FieldOffset(Offset = "0x16E")]
    [SerializeField]
    private bool _handleClick;

    [Token(Token = "0x4011CB8")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private AudioClipConfig _hoverLoopConfig;

    [Token(Token = "0x4011CB9")]
    [FieldOffset(Offset = "0x178")]
    private SeasonWidgetData _data;

    [Token(Token = "0x4011CBA")]
    [FieldOffset(Offset = "0x184")]
    private int _endTimestamp;

    [Token(Token = "0x4011CBB")]
    [FieldOffset(Offset = "0x188")]
    private DateTime _lastTimerUpdateUtc;

    [Token(Token = "0x4011CBC")]
    [FieldOffset(Offset = "0x190")]
    private bool _timerActive;

    [Token(Token = "0x4011CBD")]
    [FieldOffset(Offset = "0x194")]
    private Color? _defaultHoverTextColor;

    [Token(Token = "0x4011CBE")]
    [FieldOffset(Offset = "0x1A8")]
    private Color? _defaultLineColor;

    [Token(Token = "0x4011CBF")]
    [FieldOffset(Offset = "0x1BC")]
    private Color? _defaultArrowColor;

    [Token(Token = "0x4011CC0")]
    [FieldOffset(Offset = "0x1D0")]
    private Color? _defaultHoverBlockBackgroundColor;

    [Token(Token = "0x4011CC1")]
    [FieldOffset(Offset = "0x1E8")]
    private readonly CompositeDisposable _environmentDisposable;

    [Token(Token = "0x4011CC2")]
    [FieldOffset(Offset = "0x1F0")]
    private readonly BindableEvent _onClick;

    [Token(Token = "0x1700377A")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x60153CF")]
        [Address(RVA = "0x809DD0", Offset = "0x8087D0", VA = "0x180809DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153CF token=0x60153CF RVA=0x809DD0"); }
    }

    [Token(Token = "0x60153D0")]
    [Address(RVA = "0x149C4B0", Offset = "0x149AEB0", VA = "0x18149C4B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D0 token=0x60153D0 RVA=0x149C4B0");
    }

    [Token(Token = "0x60153D1")]
    [Address(RVA = "0x149C660", Offset = "0x149B060", VA = "0x18149C660")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D1 token=0x60153D1 RVA=0x149C660");
    }

    [Token(Token = "0x60153D2")]
    [Address(RVA = "0x149C670", Offset = "0x149B070", VA = "0x18149C670")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D2 token=0x60153D2 RVA=0x149C670");
    }

    [Token(Token = "0x60153D3")]
    [Address(RVA = "0x149C6B0", Offset = "0x149B0B0", VA = "0x18149C6B0")]
    public void Show(SeasonWidgetData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D3 token=0x60153D3 RVA=0x149C6B0");
    }

    [Token(Token = "0x60153D4")]
    [Address(RVA = "0x149C950", Offset = "0x149B350", VA = "0x18149C950", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D4 token=0x60153D4 RVA=0x149C950");
    }

    [Token(Token = "0x60153D5")]
    [Address(RVA = "0x149C9D0", Offset = "0x149B3D0", VA = "0x18149C9D0")]
    public void UpdateData(SeasonWidgetData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D5 token=0x60153D5 RVA=0x149C9D0");
    }

    [Token(Token = "0x60153D6")]
    [Address(RVA = "0x149C9F0", Offset = "0x149B3F0", VA = "0x18149C9F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D6 token=0x60153D6 RVA=0x149C9F0");
    }

    [Token(Token = "0x60153D7")]
    [Address(RVA = "0x149CBD0", Offset = "0x149B5D0", VA = "0x18149CBD0")]
    private void RefreshContent(bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D7 token=0x60153D7 RVA=0x149CBD0");
    }

    [Token(Token = "0x60153D8")]
    [Address(RVA = "0x149CDB0", Offset = "0x149B7B0", VA = "0x18149CDB0")]
    private void ApplyBlocksVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D8 token=0x60153D8 RVA=0x149CDB0");
    }

    [Token(Token = "0x60153D9")]
    [Address(RVA = "0x149D040", Offset = "0x149BA40", VA = "0x18149D040")]
    private void UpdateBattlePassRewards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153D9 token=0x60153D9 RVA=0x149D040");
    }

    [Token(Token = "0x60153DA")]
    [Address(RVA = "0x149D200", Offset = "0x149BC00", VA = "0x18149D200")]
    private void UpdateAvailableRewards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153DA token=0x60153DA RVA=0x149D200");
    }

    [Token(Token = "0x60153DB")]
    [Address(RVA = "0x149D490", Offset = "0x149BE90", VA = "0x18149D490")]
    private void UpdateTimer(bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153DB token=0x60153DB RVA=0x149D490");
    }

    [Token(Token = "0x60153DC")]
    [Address(RVA = "0x149D800", Offset = "0x149C200", VA = "0x18149D800")]
    private string GetTimeLeftText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153DC token=0x60153DC RVA=0x149D800");
    }

    [Token(Token = "0x60153DD")]
    [Address(RVA = "0x149D850", Offset = "0x149C250", VA = "0x18149D850")]
    private bool IsTimeCritical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153DD token=0x60153DD RVA=0x149D850");
    }

    [Token(Token = "0x60153DE")]
    [Address(RVA = "0x149D920", Offset = "0x149C320", VA = "0x18149D920")]
    private TimeSpan GetTimeLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153DE token=0x60153DE RVA=0x149D920");
    }

    [Token(Token = "0x60153DF")]
    [Address(RVA = "0x149DA20", Offset = "0x149C420", VA = "0x18149DA20")]
    private string FormatTimeLeft(TimeSpan timeLeft)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153DF token=0x60153DF RVA=0x149DA20");
    }

    [Token(Token = "0x60153E0")]
    [Address(RVA = "0x149DC40", Offset = "0x149C640", VA = "0x18149DC40")]
    private void ApplyBackgroundTheme(EEnvironmentUIType environmentUiType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E0 token=0x60153E0 RVA=0x149DC40");
    }

    [Token(Token = "0x60153E1")]
    [Address(RVA = "0x149DF10", Offset = "0x149C910", VA = "0x18149DF10")]
    private void ApplyEnvironmentOverride(EEnvironmentUIType environmentUiType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E1 token=0x60153E1 RVA=0x149DF10");
    }

    [Token(Token = "0x60153E2")]
    [Address(RVA = "0x149E950", Offset = "0x149D350", VA = "0x18149E950")]
    private bool IsDarkBackgroundEnvironment(EEnvironmentUIType environmentUiType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E2 token=0x60153E2 RVA=0x149E950");
    }

    [Token(Token = "0x60153E3")]
    [Address(RVA = "0x149E9C0", Offset = "0x149D3C0", VA = "0x18149E9C0", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E3 token=0x60153E3 RVA=0x149E9C0");
    }

    [Token(Token = "0x60153E4")]
    [Address(RVA = "0x149EA50", Offset = "0x149D450", VA = "0x18149EA50", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E4 token=0x60153E4 RVA=0x149EA50");
    }

    [Token(Token = "0x60153E5")]
    [Address(RVA = "0x149EAD0", Offset = "0x149D4D0", VA = "0x18149EAD0", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E5 token=0x60153E5 RVA=0x149EAD0");
    }

    [Token(Token = "0x60153E6")]
    [Address(RVA = "0x149EB70", Offset = "0x149D570", VA = "0x18149EB70")]
    private void StopHoverLoop(bool allowFadeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E6 token=0x60153E6 RVA=0x149EB70");
    }

    [Token(Token = "0x60153E7")]
    [Address(RVA = "0x149EC00", Offset = "0x149D600", VA = "0x18149EC00")]
    private void SetHoverState(bool hoverState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E7 token=0x60153E7 RVA=0x149EC00");
    }

    [Token(Token = "0x60153E8")]
    [Address(RVA = "0x149ED90", Offset = "0x149D790", VA = "0x18149ED90")]
    private void SetSpriteAnimationPlayersHover(bool hoverState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E8 token=0x60153E8 RVA=0x149ED90");
    }

    [Token(Token = "0x60153E9")]
    [Address(RVA = "0x149EF10", Offset = "0x149D910", VA = "0x18149EF10")]
    private void SetLogoVideoPlaying(bool playing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153E9 token=0x60153E9 RVA=0x149EF10");
    }

    [Token(Token = "0x60153EA")]
    [Address(RVA = "0x149F020", Offset = "0x149DA20", VA = "0x18149F020")]
    public SeasonWidget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060153EA token=0x60153EA RVA=0x149F020");
    }
}
