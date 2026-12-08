// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E78")]
public sealed class MatchMakerSelectionLocationScreen
    : MatchmakerEftScreen<MatchMakerSelectionLocationScreen.SelectionLocationScreenController, MatchMakerSelectionLocationScreen>
{
    [Token(Token = "0x2003E79")]
    public sealed class SelectionLocationScreenController
        : EftMatchmakerScreenController<SelectionLocationScreenController, MatchMakerSelectionLocationScreen>
    {
        [Token(Token = "0x40142F4")]
        [FieldOffset(Offset = "0x78")]
        public readonly IEftSession Session;

        [Token(Token = "0x40142F5")]
        [FieldOffset(Offset = "0x80")]
        public readonly RaidSettings RaidSettings;

        [Token(Token = "0x40142F6")]
        [FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private Action m_OnShowPocketMapScreen;

        [Token(Token = "0x17003BF9")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017C3D")]
            [Address(RVA = "0xF38120", Offset = "0xF36B20", VA = "0x180F38120", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C3D token=0x6017C3D RVA=0xF38120"); }
        }

        [Token(Token = "0x17003BFA")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017C40")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017C40 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x140004D9")]
        public event Action OnShowPocketMapScreen
        {
            [Token(Token = "0x6017C3E")]
            [Address(RVA = "0x1817E30", Offset = "0x1816830", VA = "0x181817E30")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C3E token=0x6017C3E RVA=0x1817E30"); }
            [Token(Token = "0x6017C3F")]
            [Address(RVA = "0x1817F30", Offset = "0x1816930", VA = "0x181817F30")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C3F token=0x6017C3F RVA=0x1817F30"); }
        }

        [Token(Token = "0x6017C41")]
        [Address(RVA = "0x1818030", Offset = "0x1816A30", VA = "0x181818030")]
        public SelectionLocationScreenController(
            IEftSession session,
            ref RaidSettings raidSettings,
            MatchmakerPlayersController matchmakerPlayersController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C41 token=0x6017C41 RVA=0x1818030");
        }

        [Token(Token = "0x6017C42")]
        [Address(RVA = "0x1488860", Offset = "0x1487260", VA = "0x181488860")]
        internal void ShowPocketMapScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C42 token=0x6017C42 RVA=0x1488860");
        }

        [Token(Token = "0x6017C43")]
        [Address(RVA = "0x1818210", Offset = "0x1816C10", VA = "0x181818210")]
        public void UpdateSelectedDateTime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C43 token=0x6017C43 RVA=0x1818210");
        }
    }

    [Serializable]
    [Token(Token = "0x2003E7A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40142F7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40142F8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<RaidPlayer, int> _003C_003E9__31_0;

        [Token(Token = "0x40142F9")]
        [FieldOffset(Offset = "0x10")]
        public static Func<RaidPlayer, int> _003C_003E9__31_1;

        [Token(Token = "0x40142FA")]
        [FieldOffset(Offset = "0x18")]
        public static Action<LocationSettings.Location, LocationLabel> _003C_003E9__38_1;

        [Token(Token = "0x40142FB")]
        [FieldOffset(Offset = "0x20")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__39_0;

        [Token(Token = "0x40142FC")]
        [FieldOffset(Offset = "0x28")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__39_1;

        [Token(Token = "0x40142FD")]
        [FieldOffset(Offset = "0x30")]
        public static Func<RaidPlayer, int> _003C_003E9__41_0;

        [Token(Token = "0x40142FE")]
        [FieldOffset(Offset = "0x38")]
        public static Func<RaidPlayer, int> _003C_003E9__41_1;

        [Token(Token = "0x40142FF")]
        [FieldOffset(Offset = "0x40")]
        public static Func<LocationSettings.Location, bool> _003C_003E9__47_0;

        [Token(Token = "0x4014300")]
        [FieldOffset(Offset = "0x48")]
        public static Func<LocationSettings.Location, bool> _003C_003E9__47_1;

        [Token(Token = "0x4014301")]
        [FieldOffset(Offset = "0x50")]
        public static Func<RaidPlayer, int> _003C_003E9__48_0;

        [Token(Token = "0x6017C44")]
        [Address(RVA = "0x18182F0", Offset = "0x1816CF0", VA = "0x1818182F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C44 token=0x6017C44 RVA=0x18182F0");
        }

        [Token(Token = "0x6017C45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C45 token=0x6017C45 RVA=0x6C2000");
        }

        [Token(Token = "0x6017C46")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003Cset_SelectedLocation_003Eb__31_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C46 token=0x6017C46 RVA=0x9C76D0");
        }

        [Token(Token = "0x6017C47")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003Cset_SelectedLocation_003Eb__31_1(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C47 token=0x6017C47 RVA=0x9C76D0");
        }

        [Token(Token = "0x6017C48")]
        [Address(RVA = "0x1818390", Offset = "0x1816D90", VA = "0x181818390")]
        internal void _003CRebuildLocationViews_003Eb__38_1(LocationSettings.Location location, LocationLabel locationButton)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C48 token=0x6017C48 RVA=0x1818390");
        }

        [Token(Token = "0x6017C49")]
        [Address(RVA = "0x15C01F0", Offset = "0x15BEBF0", VA = "0x1815C01F0")]
        internal bool _003CShowLocationButton_003Eb__39_0(BossLocationSpawn x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C49 token=0x6017C49 RVA=0x15C01F0");
        }

        [Token(Token = "0x6017C4A")]
        [Address(RVA = "0x15C0210", Offset = "0x15BEC10", VA = "0x1815C0210")]
        internal bool _003CShowLocationButton_003Eb__39_1(BossLocationSpawn x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C4A token=0x6017C4A RVA=0x15C0210");
        }

        [Token(Token = "0x6017C4B")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CIsAvailableByLevel_003Eb__41_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C4B token=0x6017C4B RVA=0x9C76D0");
        }

        [Token(Token = "0x6017C4C")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CIsAvailableByLevel_003Eb__41_1(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C4C token=0x6017C4C RVA=0x9C76D0");
        }

        [Token(Token = "0x6017C4D")]
        [Address(RVA = "0x18183C0", Offset = "0x1816DC0", VA = "0x1818183C0")]
        internal bool _003CGetLocationByTime_003Eb__47_0(LocationSettings.Location x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C4D token=0x6017C4D RVA=0x18183C0");
        }

        [Token(Token = "0x6017C4E")]
        [Address(RVA = "0x1818450", Offset = "0x1816E50", VA = "0x181818450")]
        internal bool _003CGetLocationByTime_003Eb__47_1(LocationSettings.Location x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C4E token=0x6017C4E RVA=0x1818450");
        }

        [Token(Token = "0x6017C4F")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CGetLocationByLevel_003Eb__48_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C4F token=0x6017C4F RVA=0x9C76D0");
        }
    }

    [Token(Token = "0x2003E7B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x4014302")]
        [FieldOffset(Offset = "0x10")]
        public MatchMakerSelectionLocationScreen _003C_003E4__this;

        [Token(Token = "0x4014303")]
        [FieldOffset(Offset = "0x18")]
        public LocationSettings locations;

        [Token(Token = "0x4014304")]
        [FieldOffset(Offset = "0x20")]
        public bool seasonalPoolSelected;

        [Token(Token = "0x4014305")]
        [FieldOffset(Offset = "0x28")]
        public HashSet<LocationSettings.Location> displayedLocationSet;

        [Token(Token = "0x4014306")]
        [FieldOffset(Offset = "0x30")]
        public bool transitionEvent;

        [Token(Token = "0x4014307")]
        [FieldOffset(Offset = "0x38")]
        public LocationSettings.Location selectedLocation;

        [Token(Token = "0x6017C50")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C50 token=0x6017C50 RVA=0x6C2000");
        }

        [Token(Token = "0x6017C51")]
        [Address(RVA = "0x18184E0", Offset = "0x1816EE0", VA = "0x1818184E0")]
        internal bool _003CRebuildLocationViews_003Eb__0(LocationSettings.Location location)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C51 token=0x6017C51 RVA=0x18184E0");
        }

        [Token(Token = "0x6017C52")]
        [Address(RVA = "0x1818580", Offset = "0x1816F80", VA = "0x181818580")]
        internal bool _003CRebuildLocationViews_003Eb__2(LocationSettings.LocationPath x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C52 token=0x6017C52 RVA=0x1818580");
        }

        [Token(Token = "0x6017C53")]
        [Address(RVA = "0x18186D0", Offset = "0x18170D0", VA = "0x1818186D0")]
        internal _003C_003Ef__AnonymousType96<LocationSettings.Location, LocationSettings.Location> _003CRebuildLocationViews_003Eb__3(
            LocationSettings.LocationPath x
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C53 token=0x6017C53 RVA=0x18186D0");
        }

        [Token(Token = "0x6017C54")]
        [Address(RVA = "0x1818870", Offset = "0x1817270", VA = "0x181818870")]
        internal void _003CRebuildLocationViews_003Eb__4(
            _003C_003Ef__AnonymousType96<LocationSettings.Location, LocationSettings.Location> path,
            LocationPath pathView
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C54 token=0x6017C54 RVA=0x1818870");
        }

        [Token(Token = "0x6017C55")]
        [Address(RVA = "0x1818900", Offset = "0x1817300", VA = "0x181818900")]
        internal void _003CRebuildLocationViews_003Eb__5(LocationSettings.Location location, LocationButton locationButton)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C55 token=0x6017C55 RVA=0x1818900");
        }
    }

    [Token(Token = "0x40142D8")]
    private const string MAP_POINT_PATH = "MapPointConfigs/";

    [Token(Token = "0x40142D9")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _mainCapture;

    [Token(Token = "0x40142DA")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _marathonCapture;

    [Token(Token = "0x40142DB")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x40142DC")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x40142DD")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _readyButton;

    [Token(Token = "0x40142DE")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private DefaultUIButton _pocketMapButton;

    [Token(Token = "0x40142DF")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private LocationButton _locationButtonTemplate;

    [Token(Token = "0x40142E0")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private LocationLabel _locationLabelTemplate;

    [Token(Token = "0x40142E1")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private LocationPath _locationPathTemplate;

    [Token(Token = "0x40142E2")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Transform _locationButtonsContainer;

    [Token(Token = "0x40142E3")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Transform _locationPathsContainer;

    [Token(Token = "0x40142E4")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private MarathonButton _marathonButton;

    [Token(Token = "0x40142E5")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private LocationPoolHeroButton _locationPoolButton;

    [Token(Token = "0x40142E6")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private LocationInfoPanel _infoPanel;

    [Token(Token = "0x40142E7")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private LocationConditionsPanel _conditions;

    [Token(Token = "0x40142E8")]
    [FieldOffset(Offset = "0x128")]
    private LocationSettings.Location _selectedLocation;

    [Token(Token = "0x40142E9")]
    [FieldOffset(Offset = "0x130")]
    private Profile _profile;

    [Token(Token = "0x40142EA")]
    [FieldOffset(Offset = "0x138")]
    private ESideType _chosenSideType;

    [Token(Token = "0x40142EB")]
    [FieldOffset(Offset = "0x13C")]
    private EDateTime _selectedDateTime;

    [Token(Token = "0x40142EC")]
    [FieldOffset(Offset = "0x140")]
    private IEftSession _session;

    [Token(Token = "0x40142ED")]
    [FieldOffset(Offset = "0x148")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x40142EE")]
    [FieldOffset(Offset = "0x150")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x40142EF")]
    [FieldOffset(Offset = "0x158")]
    private Dictionary<LocationSettings.Location, LocationButton> _locationButtonDict;

    [Token(Token = "0x40142F0")]
    [FieldOffset(Offset = "0x160")]
    private LocationBlockedForPlayersTooltip _locationBlockedForPlayersTooltip;

    [Token(Token = "0x40142F1")]
    [FieldOffset(Offset = "0x168")]
    private List<GroupPlayer> _lockedForPlayersList;

    [Token(Token = "0x40142F2")]
    [FieldOffset(Offset = "0x170")]
    private readonly UIParent _locationViews;

    [Token(Token = "0x40142F3")]
    [FieldOffset(Offset = "0x178")]
    private bool _mapSubscriptionsBound;

    [Token(Token = "0x17003BF8")]
    private LocationSettings.Location SelectedLocation
    {
        [Token(Token = "0x6017C17")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        get
        {
            // Reimplemented token=0x06017C17 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedLocation;
        }
        [Token(Token = "0x6017C18")]
        [Address(RVA = "0x1812940", Offset = "0x1811340", VA = "0x181812940")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C18 token=0x6017C18 RVA=0x1812940"); }
    }

    [Token(Token = "0x6017C19")]
    [Address(RVA = "0x1813430", Offset = "0x1811E30", VA = "0x181813430")]
    private bool CanDisplayAcceptButton(LocationSettings.Location selectedLocation, ESideType chosenSideType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C19 token=0x6017C19 RVA=0x1813430");
    }

    [Token(Token = "0x6017C1A")]
    [Address(RVA = "0x1813530", Offset = "0x1811F30", VA = "0x181813530")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C1A token=0x6017C1A RVA=0x1813530");
    }

    [Token(Token = "0x6017C1B")]
    [Address(RVA = "0x1813890", Offset = "0x1812290", VA = "0x181813890", Slot = "25")]
    public override void Show(SelectionLocationScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C1B token=0x6017C1B RVA=0x1813890");
    }

    [Token(Token = "0x6017C1C")]
    [Address(RVA = "0x1813920", Offset = "0x1812320", VA = "0x181813920")]
    private void Show(IEftSession session, RaidSettings raidSettings, MatchmakerPlayersController matchmaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C1C token=0x6017C1C RVA=0x1813920");
    }

    [Token(Token = "0x6017C1D")]
    [Address(RVA = "0x1813B20", Offset = "0x1812520", VA = "0x181813B20")]
    private void ShowInternal(RaidSettings raidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C1D token=0x6017C1D RVA=0x1813B20");
    }

    [Token(Token = "0x6017C1E")]
    [Address(RVA = "0x18141F0", Offset = "0x1812BF0", VA = "0x1818141F0")]
    private void BindMapSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C1E token=0x6017C1E RVA=0x18141F0");
    }

    [Token(Token = "0x6017C1F")]
    [Address(RVA = "0x1814590", Offset = "0x1812F90", VA = "0x181814590")]
    private void RebuildLocationViews(
        LocationSettings locations,
        LocationSettings.Location selectedLocation,
        bool seasonalPoolSelected,
        bool transitionEvent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C1F token=0x6017C1F RVA=0x1814590");
    }

    [Token(Token = "0x6017C20")]
    [Address(RVA = "0x1814E10", Offset = "0x1813810", VA = "0x181814E10")]
    private void ShowLocationButton(
        LocationSettings.Location location,
        LocationButton locationButton,
        LocationSettings.Location selectedLocation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C20 token=0x6017C20 RVA=0x1814E10");
    }

    [Token(Token = "0x6017C21")]
    [Address(RVA = "0x1815350", Offset = "0x1813D50", VA = "0x181815350")]
    private void UpdateLocationButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C21 token=0x6017C21 RVA=0x1815350");
    }

    [Token(Token = "0x6017C22")]
    [Address(RVA = "0x1815BC0", Offset = "0x18145C0", VA = "0x181815BC0")]
    private bool IsAvailableByLevel(ESideType sideType, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C22 token=0x6017C22 RVA=0x1815BC0");
    }

    [Token(Token = "0x6017C23")]
    [Address(RVA = "0x18160F0", Offset = "0x1814AF0", VA = "0x1818160F0")]
    private bool AvailableBySide(ESideType sideType, bool disabledForScav)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C23 token=0x6017C23 RVA=0x18160F0");
    }

    [Token(Token = "0x6017C24")]
    [Address(RVA = "0x1816110", Offset = "0x1814B10", VA = "0x181816110")]
    private List<GroupPlayer> AvailableForPlayers(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C24 token=0x6017C24 RVA=0x1816110");
    }

    [Token(Token = "0x6017C25")]
    [Address(RVA = "0x1816760", Offset = "0x1815160", VA = "0x181816760")]
    private LocationSettings.Location ResolveSelectedLocationForPool(
        LocationSettings.Location selectedLocation,
        bool seasonalPoolSelected,
        bool transitionEvent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C25 token=0x6017C25 RVA=0x1816760");
    }

    [Token(Token = "0x6017C26")]
    [Address(RVA = "0x18168D0", Offset = "0x18152D0", VA = "0x1818168D0")]
    private void OnLocationSelected(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C26 token=0x6017C26 RVA=0x18168D0");
    }

    [Token(Token = "0x6017C27")]
    [Address(RVA = "0x1816A30", Offset = "0x1815430", VA = "0x181816A30")]
    private void UpdateSelectedTime(EDateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C27 token=0x6017C27 RVA=0x1816A30");
    }

    [Token(Token = "0x6017C28")]
    [Address(RVA = "0x1816AA0", Offset = "0x18154A0", VA = "0x181816AA0")]
    private LocationSettings.Location GetLocationByTime(LocationSettings.Location location, EDateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C28 token=0x6017C28 RVA=0x1816AA0");
    }

    [Token(Token = "0x6017C29")]
    [Address(RVA = "0x1816E80", Offset = "0x1815880", VA = "0x181816E80")]
    private LocationSettings.Location GetLocationByLevel(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C29 token=0x6017C29 RVA=0x1816E80");
    }

    [Token(Token = "0x6017C2A")]
    [Address(RVA = "0x1817150", Offset = "0x1815B50", VA = "0x181817150")]
    private bool DisplayLocation(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C2A token=0x6017C2A RVA=0x1817150");
    }

    [Token(Token = "0x6017C2B")]
    [Address(RVA = "0x1817240", Offset = "0x1815C40", VA = "0x181817240")]
    private bool NotEventLocation(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C2B token=0x6017C2B RVA=0x1817240");
    }

    [Token(Token = "0x6017C2C")]
    [Address(RVA = "0x1817290", Offset = "0x1815C90", VA = "0x181817290")]
    private bool SeasonalPoolLocation(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C2C token=0x6017C2C RVA=0x1817290");
    }

    [Token(Token = "0x6017C2D")]
    [Address(RVA = "0x1817390", Offset = "0x1815D90", VA = "0x181817390")]
    private bool EventLocation(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C2D token=0x6017C2D RVA=0x1817390");
    }

    [Token(Token = "0x6017C2E")]
    [Address(RVA = "0x1817440", Offset = "0x1815E40", VA = "0x181817440")]
    private bool ShouldHideLocationButton(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C2E token=0x6017C2E RVA=0x1817440");
    }

    [Token(Token = "0x6017C2F")]
    [Address(RVA = "0x18174D0", Offset = "0x1815ED0", VA = "0x1818174D0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C2F token=0x6017C2F RVA=0x18174D0");
    }

    [Token(Token = "0x6017C30")]
    [Address(RVA = "0x18175F0", Offset = "0x1815FF0", VA = "0x1818175F0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C30 token=0x6017C30 RVA=0x18175F0");
    }

    [Token(Token = "0x6017C31")]
    [Address(RVA = "0x1817680", Offset = "0x1816080", VA = "0x181817680")]
    public MatchMakerSelectionLocationScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C31 token=0x6017C31 RVA=0x1817680");
    }

    [Token(Token = "0x6017C32")]
    [Address(RVA = "0x1817820", Offset = "0x1816220", VA = "0x181817820")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C32 token=0x6017C32 RVA=0x1817820");
    }

    [Token(Token = "0x6017C33")]
    [Address(RVA = "0x1817880", Offset = "0x1816280", VA = "0x181817880")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C33 token=0x6017C33 RVA=0x1817880");
    }

    [Token(Token = "0x6017C34")]
    [Address(RVA = "0x18178D0", Offset = "0x18162D0", VA = "0x1818178D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C34 token=0x6017C34 RVA=0x18178D0");
    }

    [Token(Token = "0x6017C35")]
    [Address(RVA = "0x1817930", Offset = "0x1816330", VA = "0x181817930")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C35 token=0x6017C35 RVA=0x1817930");
    }

    [Token(Token = "0x6017C36")]
    [Address(RVA = "0x1817970", Offset = "0x1816370", VA = "0x181817970")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C36 token=0x6017C36 RVA=0x1817970");
    }

    [Token(Token = "0x6017C37")]
    [Address(RVA = "0x1817A40", Offset = "0x1816440", VA = "0x181817A40")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C37 token=0x6017C37 RVA=0x1817A40");
    }

    [Token(Token = "0x6017C38")]
    [Address(RVA = "0x180E020", Offset = "0x180CA20", VA = "0x18180E020")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C38 token=0x6017C38 RVA=0x180E020");
    }

    [Token(Token = "0x6017C39")]
    [Address(RVA = "0x180E020", Offset = "0x180CA20", VA = "0x18180E020")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C39 token=0x6017C39 RVA=0x180E020");
    }

    [Token(Token = "0x6017C3A")]
    [Address(RVA = "0x1817B10", Offset = "0x1816510", VA = "0x181817B10")]
    [CompilerGenerated]
    private void _003CBindMapSubscriptions_003Eb__37_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C3A token=0x6017C3A RVA=0x1817B10");
    }

    [Token(Token = "0x6017C3B")]
    [Address(RVA = "0x1817CA0", Offset = "0x18166A0", VA = "0x181817CA0")]
    [CompilerGenerated]
    private void _003CBindMapSubscriptions_003Eb__37_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C3B token=0x6017C3B RVA=0x1817CA0");
    }

    [Token(Token = "0x6017C3C")]
    [Address(RVA = "0x1817DB0", Offset = "0x18167B0", VA = "0x181817DB0")]
    [CompilerGenerated]
    private void _003CBindMapSubscriptions_003Eb__37_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C3C token=0x6017C3C RVA=0x1817DB0");
    }
}
