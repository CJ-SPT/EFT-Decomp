// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Map;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using TMPro;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E98")]
public sealed class MatchmakerMapPointsScreen
    : MatchmakerEftScreen<MatchmakerMapPointsScreen.MapPointScreenController, MatchmakerMapPointsScreen>
{
    [Token(Token = "0x2003E99")]
    public sealed class MapPointScreenController : EftMatchmakerScreenController<MapPointScreenController, MatchmakerMapPointsScreen>
    {
        [Token(Token = "0x4014411")]
        [FieldOffset(Offset = "0x78")]
        public readonly bool AllowSelection;

        [Token(Token = "0x4014412")]
        [FieldOffset(Offset = "0x80")]
        public readonly MapPoints MapPoints;

        [Token(Token = "0x4014413")]
        [FieldOffset(Offset = "0x88")]
        public readonly LocationSettings.Location Location;

        [Token(Token = "0x4014414")]
        [FieldOffset(Offset = "0x90")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x17003C1A")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017D29")]
            [Address(RVA = "0xF1C8F0", Offset = "0xF1B2F0", VA = "0x180F1C8F0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D29 token=0x6017D29 RVA=0xF1C8F0"); }
        }

        [Token(Token = "0x17003C1B")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017D2A")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017D2A nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6017D2B")]
        [Address(RVA = "0x182B680", Offset = "0x182A080", VA = "0x18182B680")]
        public MapPointScreenController(
            bool allowSelection,
            MapPoints mapPoints,
            LocationSettings.Location location,
            InventoryController inventoryController,
            MatchmakerPlayersController matchmakerPlayersController,
            EGameMode gameMode
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D2B token=0x6017D2B RVA=0x182B680");
        }
    }

    [Token(Token = "0x4014401")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _substring;

    [Token(Token = "0x4014402")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _warningDescription;

    [Token(Token = "0x4014403")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject[] _enableWhenNoMap;

    [Token(Token = "0x4014404")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject[] _enableWhenMap;

    [Token(Token = "0x4014405")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _mapIcon;

    [Token(Token = "0x4014406")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private SelectEntryPointPanel _entryPointPanel;

    [Token(Token = "0x4014407")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private MapPointsManager _mapPointsManager;

    [Token(Token = "0x4014408")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x4014409")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x401440A")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private DefaultUIButton _readyButton;

    [Token(Token = "0x401440B")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private SimplePocketMap _pocketMap;

    [Token(Token = "0x401440C")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private CustomToggle _legendButton;

    [Token(Token = "0x401440D")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject _legend;

    [Token(Token = "0x401440E")]
    [FieldOffset(Offset = "0x118")]
    private MapPoints _mapPoints;

    [Token(Token = "0x401440F")]
    [FieldOffset(Offset = "0x120")]
    private LocationSettings.Location _location;

    [Token(Token = "0x4014410")]
    [FieldOffset(Offset = "0x128")]
    private readonly Dictionary<string, string> _locationNames;

    [Token(Token = "0x6017D1C")]
    [Address(RVA = "0x182A330", Offset = "0x1828D30", VA = "0x18182A330")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D1C token=0x6017D1C RVA=0x182A330");
    }

    [Token(Token = "0x6017D1D")]
    [Address(RVA = "0x182A520", Offset = "0x1828F20", VA = "0x18182A520", Slot = "25")]
    public override void Show(MapPointScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D1D token=0x6017D1D RVA=0x182A520");
    }

    [Token(Token = "0x6017D1E")]
    [Address(RVA = "0x182A5B0", Offset = "0x1828FB0", VA = "0x18182A5B0")]
    private void Show(bool allowSelection, MapPoints mapPoints, LocationSettings.Location location, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D1E token=0x6017D1E RVA=0x182A5B0");
    }

    [Token(Token = "0x6017D1F")]
    [Address(RVA = "0x182ACF0", Offset = "0x18296F0", VA = "0x18182ACF0")]
    [CanBeNull]
    private MapComponent CheckForMap(IEnumerable<MapComponent> maps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D1F token=0x6017D1F RVA=0x182ACF0");
    }

    [Token(Token = "0x6017D20")]
    [Address(RVA = "0x182AE00", Offset = "0x1829800", VA = "0x18182AE00", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D20 token=0x6017D20 RVA=0x182AE00");
    }

    [Token(Token = "0x6017D21")]
    [Address(RVA = "0x182AF20", Offset = "0x1829920", VA = "0x18182AF20", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D21 token=0x6017D21 RVA=0x182AF20");
    }

    [Token(Token = "0x6017D22")]
    [Address(RVA = "0x182AFD0", Offset = "0x18299D0", VA = "0x18182AFD0")]
    public MatchmakerMapPointsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D22 token=0x6017D22 RVA=0x182AFD0");
    }

    [Token(Token = "0x6017D23")]
    [Address(RVA = "0x182B310", Offset = "0x1829D10", VA = "0x18182B310")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D23 token=0x6017D23 RVA=0x182B310");
    }

    [Token(Token = "0x6017D24")]
    [Address(RVA = "0x182B370", Offset = "0x1829D70", VA = "0x18182B370")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D24 token=0x6017D24 RVA=0x182B370");
    }

    [Token(Token = "0x6017D25")]
    [Address(RVA = "0x182B3C0", Offset = "0x1829DC0", VA = "0x18182B3C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D25 token=0x6017D25 RVA=0x182B3C0");
    }

    [Token(Token = "0x6017D26")]
    [Address(RVA = "0x182B420", Offset = "0x1829E20", VA = "0x18182B420")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_3(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D26 token=0x6017D26 RVA=0x182B420");
    }

    [Token(Token = "0x6017D27")]
    [Address(RVA = "0x182B4E0", Offset = "0x1829EE0", VA = "0x18182B4E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__19_0(EFT.UI.Map.EntryPoint arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D27 token=0x6017D27 RVA=0x182B4E0");
    }

    [Token(Token = "0x6017D28")]
    [Address(RVA = "0x182B510", Offset = "0x1829F10", VA = "0x18182B510")]
    [CompilerGenerated]
    private bool _003CCheckForMap_003Eb__20_0(MapComponent map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D28 token=0x6017D28 RVA=0x182B510");
    }
}
