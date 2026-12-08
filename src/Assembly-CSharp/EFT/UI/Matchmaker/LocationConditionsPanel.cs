// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E67")]
public sealed class LocationConditionsPanel : UIElement
{
    [Token(Token = "0x4014270")]
    public const string DATE_TIME_FORMAT = "HH:mm:ss";

    [Token(Token = "0x4014271")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _currentPhaseTime;

    [Token(Token = "0x4014272")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _nextPhaseTime;

    [Token(Token = "0x4014273")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _weatherIcon;

    [Token(Token = "0x4014274")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4014275")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Toggle _amTimeToggle;

    [Token(Token = "0x4014276")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Toggle _pmTimeToggle;

    [Token(Token = "0x4014277")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ZombieEventLocationInfectionInfo _infectionInfo;

    [Token(Token = "0x4014278")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _expRoot;

    [Token(Token = "0x4014279")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private HoverTooltipArea _expHover;

    [Token(Token = "0x401427A")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<EDateTime> m_OnTimeChanged;

    [Token(Token = "0x401427B")]
    [FieldOffset(Offset = "0xC0")]
    private readonly ZombieEventLocationInfectionController _infectionController;

    [Token(Token = "0x401427C")]
    [FieldOffset(Offset = "0xC8")]
    private bool _needTimerUpdate;

    [Token(Token = "0x401427D")]
    [FieldOffset(Offset = "0xD0")]
    private IMatchmakerSession<RaidSettings> _session;

    [Token(Token = "0x401427E")]
    [FieldOffset(Offset = "0xD8")]
    private EDateTime _selectedDateTime;

    [Token(Token = "0x401427F")]
    [FieldOffset(Offset = "0xDC")]
    private bool _takeFromCurrent;

    [Token(Token = "0x17003BE8")]
    private static DateTime FactoryDayTime
    {
        [Token(Token = "0x6017BA2")]
        [Address(RVA = "0x18069B0", Offset = "0x18053B0", VA = "0x1818069B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA2 token=0x6017BA2 RVA=0x18069B0"); }
    }

    [Token(Token = "0x17003BE9")]
    private static DateTime FactoryNightTime
    {
        [Token(Token = "0x6017BA3")]
        [Address(RVA = "0x1806A30", Offset = "0x1805430", VA = "0x181806A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA3 token=0x6017BA3 RVA=0x1806A30"); }
    }

    [Token(Token = "0x17003BEA")]
    private static DateTime IcebreakerFixedTime
    {
        [Token(Token = "0x6017BA4")]
        [Address(RVA = "0x1806AB0", Offset = "0x18054B0", VA = "0x181806AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA4 token=0x6017BA4 RVA=0x1806AB0"); }
    }

    [Token(Token = "0x17003BEB")]
    public EDateTime SelectedDateTime
    {
        [Token(Token = "0x6017BA7")]
        [Address(RVA = "0x729A70", Offset = "0x728470", VA = "0x180729A70")]
        get
        {
            // Reimplemented token=0x06017BA7 nativeRVA=0x729A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedDateTime;
        }
        [Token(Token = "0x6017BA8")]
        [Address(RVA = "0x1806D70", Offset = "0x1805770", VA = "0x181806D70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA8 token=0x6017BA8 RVA=0x1806D70"); }
    }

    [Token(Token = "0x17003BEC")]
    private DateTime GetCurrentLocationTime
    {
        [Token(Token = "0x6017BA9")]
        [Address(RVA = "0x1806DA0", Offset = "0x18057A0", VA = "0x181806DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA9 token=0x6017BA9 RVA=0x1806DA0"); }
    }

    [Token(Token = "0x140004D7")]
    public event Action<EDateTime> OnTimeChanged
    {
        [Token(Token = "0x6017BA5")]
        [Address(RVA = "0x1806B30", Offset = "0x1805530", VA = "0x181806B30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA5 token=0x6017BA5 RVA=0x1806B30"); }
        [Token(Token = "0x6017BA6")]
        [Address(RVA = "0x1806C50", Offset = "0x1805650", VA = "0x181806C50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BA6 token=0x6017BA6 RVA=0x1806C50"); }
    }

    [Token(Token = "0x6017BAA")]
    [Address(RVA = "0x1806DF0", Offset = "0x18057F0", VA = "0x181806DF0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BAA token=0x6017BAA RVA=0x1806DF0");
    }

    [Token(Token = "0x6017BAB")]
    [Address(RVA = "0x1807050", Offset = "0x1805A50", VA = "0x181807050")]
    public void Set(
        MatchmakerPlayersController matchmakerPlayersController,
        IMatchmakerSession<RaidSettings> session,
        RaidSettings raidSettings,
        bool takeFromCurrent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BAB token=0x6017BAB RVA=0x1807050");
    }

    [Token(Token = "0x6017BAC")]
    [Address(RVA = "0x18070A0", Offset = "0x1805AA0", VA = "0x1818070A0")]
    public void Set(IMatchmakerSession<RaidSettings> session, RaidSettings raidSettings, bool takeFromCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BAC token=0x6017BAC RVA=0x18070A0");
    }

    [Token(Token = "0x6017BAD")]
    [Address(RVA = "0x1807E50", Offset = "0x1806850", VA = "0x181807E50")]
    public void UpdateTeamGroupBonusPanel(MatchmakerPlayersController mm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BAD token=0x6017BAD RVA=0x1807E50");
    }

    [Token(Token = "0x6017BAE")]
    [Address(RVA = "0x18080B0", Offset = "0x1806AB0", VA = "0x1818080B0")]
    private void SetGroupBonusPanelActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BAE token=0x6017BAE RVA=0x18080B0");
    }

    [Token(Token = "0x6017BAF")]
    [Address(RVA = "0x18081B0", Offset = "0x1806BB0", VA = "0x1818081B0")]
    private void SetupGroupBonusPanel(bool hasEditionBonus, string groupPlayerName, string gameVersion, float value, int referralPercent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BAF token=0x6017BAF RVA=0x18081B0");
    }

    [Token(Token = "0x6017BB0")]
    [Address(RVA = "0x1808300", Offset = "0x1806D00", VA = "0x181808300")]
    private void UpdateSeasonalInfectionInfo(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB0 token=0x6017BB0 RVA=0x1808300");
    }

    [Token(Token = "0x6017BB1")]
    [Address(RVA = "0x1808490", Offset = "0x1806E90", VA = "0x181808490")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB1 token=0x6017BB1 RVA=0x1808490");
    }

    [Token(Token = "0x6017BB2")]
    [Address(RVA = "0x18084A0", Offset = "0x1806EA0", VA = "0x1818084A0")]
    private void UpdateConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB2 token=0x6017BB2 RVA=0x18084A0");
    }

    [Token(Token = "0x6017BB3")]
    [Address(RVA = "0x1808890", Offset = "0x1807290", VA = "0x181808890")]
    public LocationConditionsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB3 token=0x6017BB3 RVA=0x1808890");
    }

    [Token(Token = "0x6017BB4")]
    [Address(RVA = "0x1808930", Offset = "0x1807330", VA = "0x181808930")]
    [CompilerGenerated]
    private void _003CStart_003Eb__29_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB4 token=0x6017BB4 RVA=0x1808930");
    }

    [Token(Token = "0x6017BB5")]
    [Address(RVA = "0x1808960", Offset = "0x1807360", VA = "0x181808960")]
    [CompilerGenerated]
    private void _003CStart_003Eb__29_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BB5 token=0x6017BB5 RVA=0x1808960");
    }
}
