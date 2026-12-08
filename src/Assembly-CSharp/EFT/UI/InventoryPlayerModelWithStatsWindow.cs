// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.Utilities;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CC6")]
public class InventoryPlayerModelWithStatsWindow : UIElement
{
    [Token(Token = "0x2003CC7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4013A2C")]
        [FieldOffset(Offset = "0x10")]
        public string endingId;

        [Token(Token = "0x60171BE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171BE token=0x60171BE RVA=0x6C2000");
        }

        [Token(Token = "0x60171BF")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAddEndingOptions_003Eb__0(ProfileDisplayOption option)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171BF token=0x60171BF RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2003CC8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x4013A2D")]
        [FieldOffset(Offset = "0x10")]
        public EndingInfo ending;

        [Token(Token = "0x4013A2E")]
        [FieldOffset(Offset = "0x18")]
        public string endingId;

        [Token(Token = "0x4013A2F")]
        [FieldOffset(Offset = "0x20")]
        public InventoryPlayerModelWithStatsWindow _003C_003E4__this;

        [Token(Token = "0x60171C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C0 token=0x60171C0 RVA=0x6C2000");
        }

        [Token(Token = "0x60171C1")]
        [Address(RVA = "0x176C620", Offset = "0x176B020", VA = "0x18176C620")]
        internal void _003COnEndingSelected_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C1 token=0x60171C1 RVA=0x176C620");
        }
    }

    [Token(Token = "0x2003CC9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0
    {
        [Token(Token = "0x4013A30")]
        [FieldOffset(Offset = "0x10")]
        public ProfileInfo info;

        [Token(Token = "0x4013A31")]
        [FieldOffset(Offset = "0x18")]
        public EGameMode mode;

        [Token(Token = "0x4013A32")]
        [FieldOffset(Offset = "0x20")]
        public InventoryPlayerModelWithStatsWindow _003C_003E4__this;

        [Token(Token = "0x4013A33")]
        [FieldOffset(Offset = "0x28")]
        public string id;

        [Token(Token = "0x60171C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C2 token=0x60171C2 RVA=0x6C2000");
        }

        [Token(Token = "0x60171C3")]
        [Address(RVA = "0x176C790", Offset = "0x176B190", VA = "0x18176C790")]
        internal void _003COnPrestigeOptionSelected_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C3 token=0x60171C3 RVA=0x176C790");
        }
    }

    [Token(Token = "0x2003CCA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass63_0
    {
        [Token(Token = "0x4013A34")]
        [FieldOffset(Offset = "0x10")]
        public PlayerVisualRepresentation playerVisualRepresentation;

        [Token(Token = "0x4013A35")]
        [FieldOffset(Offset = "0x18")]
        public InventoryPlayerModelWithStatsWindow _003C_003E4__this;

        [Token(Token = "0x4013A36")]
        [FieldOffset(Offset = "0x20")]
        public InventoryController inventoryController;

        [Token(Token = "0x60171C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass63_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C4 token=0x60171C4 RVA=0x6C2000");
        }

        [Token(Token = "0x60171C5")]
        [Address(RVA = "0x176C8C0", Offset = "0x176B2C0", VA = "0x18176C8C0")]
        internal void _003CShowClothingPanel_003Eb__0(CustomizationSuite suite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171C5 token=0x60171C5 RVA=0x176C8C0");
        }
    }

    [Token(Token = "0x4013A0A")]
    private const string ENDING_PROFILE_HEADER = "Ending/Profile/Header";

    [Token(Token = "0x4013A0B")]
    private const string PRESTIGE_PROFILE_HEADER = "Prestige/Profile/Header";

    [Token(Token = "0x4013A0C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _nicknameLabel;

    [Token(Token = "0x4013A0D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ChatSpecialIcon _specialIcon;

    [Token(Token = "0x4013A0E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _experienceLabel;

    [Token(Token = "0x4013A0F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private PlayerExperienceIcon _expIcon;

    [Token(Token = "0x4013A10")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x4013A11")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private XCoordRotation _rotator;

    [Token(Token = "0x4013A12")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private PlayerLevelPanel _playerLevelPanel;

    [Token(Token = "0x4013A13")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ShortStatsPanel _shortStatsPanel;

    [Token(Token = "0x4013A14")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _sideImage;

    [Token(Token = "0x4013A15")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Sprite _bearSprite;

    [Token(Token = "0x4013A16")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Sprite _usecSprite;

    [Token(Token = "0x4013A17")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _noSprite;

    [Token(Token = "0x4013A18")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _prestigeImage;

    [Token(Token = "0x4013A19")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _emptyPrestige;

    [Token(Token = "0x4013A1A")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private SeasonRankView _seasonRankView;

    [Token(Token = "0x4013A1B")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _finalImageHolder;

    [Token(Token = "0x4013A1C")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _finalImage;

    [Token(Token = "0x4013A1D")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private SlotViewHeader _endingHeader;

    [Token(Token = "0x4013A1E")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private ProfileDisplaySelector _endingSelector;

    [Token(Token = "0x4013A1F")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private HoverTooltipArea _endingHover;

    [Token(Token = "0x4013A20")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private HoverTooltipArea _prestigeHover;

    [Token(Token = "0x4013A21")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private ProfileDisplaySelector _prestigeSelector;

    [Token(Token = "0x4013A22")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private DragTrigger _dragTrigger;

    [Token(Token = "0x4013A23")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private InventoryClothingSelectionPanel _clothingPanel;

    [Token(Token = "0x4013A24")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Action<CustomizationSuite> m_OnCustomizationChanged;

    [Token(Token = "0x4013A25")]
    [FieldOffset(Offset = "0x138")]
    private PlayerVisualRepresentation _playerVisualRepresentation;

    [Token(Token = "0x4013A26")]
    [FieldOffset(Offset = "0x140")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013A27")]
    [FieldOffset(Offset = "0x148")]
    private IEftSession _session;

    [Token(Token = "0x4013A28")]
    [FieldOffset(Offset = "0x150")]
    private EMemberCategory _memberCategory;

    [Token(Token = "0x4013A29")]
    [FieldOffset(Offset = "0x154")]
    private bool _isInMatching;

    [Token(Token = "0x4013A2A")]
    [FieldOffset(Offset = "0x158")]
    private string _gameVersion;

    [Token(Token = "0x4013A2B")]
    [FieldOffset(Offset = "0x160")]
    private bool _displaySelectorsBound;

    [Token(Token = "0x140004A4")]
    public event Action<CustomizationSuite> OnCustomizationChanged
    {
        [Token(Token = "0x6017199")]
        [Address(RVA = "0x1766AE0", Offset = "0x17654E0", VA = "0x181766AE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017199 token=0x6017199 RVA=0x1766AE0"); }
        [Token(Token = "0x601719A")]
        [Address(RVA = "0x1766C00", Offset = "0x1765600", VA = "0x181766C00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601719A token=0x601719A RVA=0x1766C00"); }
    }

    [Token(Token = "0x601719B")]
    [Address(RVA = "0x1766D20", Offset = "0x1765720", VA = "0x181766D20")]
    public void Show(
        Profile profile,
        IEftSession session,
        [CanBeNull] InventoryController inventoryController,
        bool isInMatching,
        bool canSelectPrestigeDisplay = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601719B token=0x601719B RVA=0x1766D20");
    }

    [Token(Token = "0x601719C")]
    [Address(RVA = "0x1766E10", Offset = "0x1765810", VA = "0x181766E10")]
    public void Show(
        IPlayerProfileDataContainer profileDataContainer,
        IEftSession session,
        int experience,
        EMemberCategory memberCategory,
        ProfileStats stats,
        PlayerVisualRepresentation playerVisualRepresentation,
        [CanBeNull] InventoryController inventoryController,
        bool isInMatching,
        string gameVersion,
        bool canSelectPrestigeDisplay = false,
        bool ownProfile = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601719C token=0x601719C RVA=0x1766E10");
    }

    [Token(Token = "0x601719D")]
    [Address(RVA = "0x17677E0", Offset = "0x17661E0", VA = "0x1817677E0")]
    private void SetShortStatsPanel(ProfileStats stats)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601719D token=0x601719D RVA=0x17677E0");
    }

    [Token(Token = "0x601719E")]
    [Address(RVA = "0x1767F30", Offset = "0x1766930", VA = "0x181767F30")]
    private void SetImages(IPlayerProfileDataContainer profile, IEftSession session, bool canSelectPrestigeDisplay, bool ownProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601719E token=0x601719E RVA=0x1767F30");
    }

    [Token(Token = "0x601719F")]
    [Address(RVA = "0x1768650", Offset = "0x1767050", VA = "0x181768650")]
    private void BindDisplaySelectors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601719F token=0x601719F RVA=0x1768650");
    }

    [Token(Token = "0x60171A0")]
    [Address(RVA = "0x1768950", Offset = "0x1767350", VA = "0x181768950")]
    private void OnEndingSelectorOpened()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A0 token=0x60171A0 RVA=0x1768950");
    }

    [Token(Token = "0x60171A1")]
    [Address(RVA = "0x1768970", Offset = "0x1767370", VA = "0x181768970")]
    private void OnPrestigeSelectorOpened()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A1 token=0x60171A1 RVA=0x1768970");
    }

    [Token(Token = "0x60171A2")]
    [Address(RVA = "0x1768990", Offset = "0x1767390", VA = "0x181768990")]
    private void SetFinalImage(IPlayerProfileDataContainer profile, IEftSession session, bool canSelect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A2 token=0x60171A2 RVA=0x1768990");
    }

    [Token(Token = "0x60171A3")]
    [Address(RVA = "0x17691D0", Offset = "0x1767BD0", VA = "0x1817691D0")]
    private List<ProfileDisplayOption> CreateEndingOptions(EndingInfo ending, FinalsResponse finals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A3 token=0x60171A3 RVA=0x17691D0");
    }

    [Token(Token = "0x60171A4")]
    [Address(RVA = "0x1769330", Offset = "0x1767D30", VA = "0x181769330")]
    private void AddEndingOptions(List<ProfileDisplayOption> options, MongoID[] endingIds, bool isPve, FinalsResponse finals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A4 token=0x60171A4 RVA=0x1769330");
    }

    [Token(Token = "0x60171A5")]
    [Address(RVA = "0x1769620", Offset = "0x1768020", VA = "0x181769620")]
    private void OnEndingSelected(string endingId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A5 token=0x60171A5 RVA=0x1769620");
    }

    [Token(Token = "0x60171A6")]
    [Address(RVA = "0x1769860", Offset = "0x1768260", VA = "0x181769860")]
    private static bool TryGetEndingIcon(MongoID? endingId, EndingInfo ending, FinalsResponse finals, out Sprite icon, out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A6 token=0x60171A6 RVA=0x1769860");
    }

    [Token(Token = "0x60171A7")]
    [Address(RVA = "0x1769AF0", Offset = "0x17684F0", VA = "0x181769AF0")]
    private static bool TryGetEndingIcon(MongoID endingId, bool isPve, FinalsResponse finals, out Sprite icon, out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A7 token=0x60171A7 RVA=0x1769AF0");
    }

    [Token(Token = "0x60171A8")]
    [Address(RVA = "0x1769F70", Offset = "0x1768970", VA = "0x181769F70")]
    private static bool HasAvailableOption(List<ProfileDisplayOption> options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A8 token=0x60171A8 RVA=0x1769F70");
    }

    [Token(Token = "0x60171A9")]
    [Address(RVA = "0x176A020", Offset = "0x1768A20", VA = "0x18176A020")]
    private static bool ContainsEndingId(MongoID[] endingIds, MongoID endingId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171A9 token=0x60171A9 RVA=0x176A020");
    }

    [Token(Token = "0x60171AA")]
    [Address(RVA = "0x176A120", Offset = "0x1768B20", VA = "0x18176A120")]
    private static void ResolvePrestige(
        IPlayerProfileDataContainer profile,
        IEftSession session,
        bool ownProfile,
        out int level,
        out EGameMode gameMode,
        out ProfileInfo ownInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171AA token=0x60171AA RVA=0x176A120");
    }

    [Token(Token = "0x60171AB")]
    [Address(RVA = "0x176A300", Offset = "0x1768D00", VA = "0x18176A300")]
    private static ProfileInfo GetOwnPrestigeInfo(IPlayerProfileDataContainer profile, IEftSession session, bool ownProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171AB token=0x60171AB RVA=0x176A300");
    }

    [Token(Token = "0x60171AC")]
    [Address(RVA = "0x176A3E0", Offset = "0x1768DE0", VA = "0x18176A3E0")]
    private void ApplyOwnPrestigeVisuals(ProfileInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171AC token=0x60171AC RVA=0x176A3E0");
    }

    [Token(Token = "0x60171AD")]
    [Address(RVA = "0x176A600", Offset = "0x1769000", VA = "0x18176A600")]
    private void ApplyViewedPrestigeVisuals(int prestigeLevel, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171AD token=0x60171AD RVA=0x176A600");
    }

    [Token(Token = "0x60171AE")]
    [Address(RVA = "0x176A7C0", Offset = "0x17691C0", VA = "0x18176A7C0")]
    private void ApplyPrestigeIcon(int prestigeLevel, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171AE token=0x60171AE RVA=0x176A7C0");
    }

    [Token(Token = "0x60171AF")]
    [Address(RVA = "0x176ABB0", Offset = "0x17695B0", VA = "0x18176ABB0")]
    private void ShowPrestigeSelector(List<ProfileDisplayOption> options, string selectedId, bool canSelect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171AF token=0x60171AF RVA=0x176ABB0");
    }

    [Token(Token = "0x60171B0")]
    [Address(RVA = "0x176AD60", Offset = "0x1769760", VA = "0x18176AD60")]
    private List<ProfileDisplayOption> CreatePrestigeOptions(ProfileInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B0 token=0x60171B0 RVA=0x176AD60");
    }

    [Token(Token = "0x60171B1")]
    [Address(RVA = "0x176AF80", Offset = "0x1769980", VA = "0x18176AF80")]
    private List<ProfileDisplayOption> CreateViewedPrestigeOption(int level, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B1 token=0x60171B1 RVA=0x176AF80");
    }

    [Token(Token = "0x60171B2")]
    [Address(RVA = "0x176B090", Offset = "0x1769A90", VA = "0x18176B090")]
    private void AddPrestigeOption(List<ProfileDisplayOption> options, EGameMode gameMode, int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B2 token=0x60171B2 RVA=0x176B090");
    }

    [Token(Token = "0x60171B3")]
    [Address(RVA = "0x176B2C0", Offset = "0x1769CC0", VA = "0x18176B2C0")]
    private Sprite GetPrestigeIcon(int prestigeLevel, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B3 token=0x60171B3 RVA=0x176B2C0");
    }

    [Token(Token = "0x60171B4")]
    [Address(RVA = "0x176B320", Offset = "0x1769D20", VA = "0x18176B320")]
    private void OnPrestigeOptionSelected(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B4 token=0x60171B4 RVA=0x176B320");
    }

    [Token(Token = "0x60171B5")]
    [Address(RVA = "0x176B5B0", Offset = "0x1769FB0", VA = "0x18176B5B0")]
    private void AvailableCustomizationsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B5 token=0x60171B5 RVA=0x176B5B0");
    }

    [Token(Token = "0x60171B6")]
    [Address(RVA = "0x176B6C0", Offset = "0x176A0C0", VA = "0x18176B6C0")]
    private void ShowClothingPanel(
        PlayerVisualRepresentation playerVisualRepresentation,
        [CanBeNull] InventoryController inventoryController,
        bool isInMatching,
        string gameVersion
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B6 token=0x60171B6 RVA=0x176B6C0");
    }

    [Token(Token = "0x60171B7")]
    [Address(RVA = "0x176BE80", Offset = "0x176A880", VA = "0x18176BE80")]
    private void ShowPreview(PlayerVisualRepresentation playerVisualRepresentation, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B7 token=0x60171B7 RVA=0x176BE80");
    }

    [Token(Token = "0x60171B8")]
    [Address(RVA = "0x176BFF0", Offset = "0x176A9F0", VA = "0x18176BFF0")]
    private static string OnlineTimeText(long seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B8 token=0x60171B8 RVA=0x176BFF0");
    }

    [Token(Token = "0x60171B9")]
    [Address(RVA = "0x176C110", Offset = "0x176AB10", VA = "0x18176C110")]
    private void DragHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171B9 token=0x60171B9 RVA=0x176C110");
    }

    [Token(Token = "0x60171BA")]
    [Address(RVA = "0x176C150", Offset = "0x176AB50", VA = "0x18176C150", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171BA token=0x60171BA RVA=0x176C150");
    }

    [Token(Token = "0x60171BB")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public InventoryPlayerModelWithStatsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171BB token=0x60171BB RVA=0xBD6320");
    }

    [Token(Token = "0x60171BC")]
    [Address(RVA = "0x176C2E0", Offset = "0x176ACE0", VA = "0x18176C2E0")]
    [CompilerGenerated]
    private void _003CShowPreview_003Eb__64_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171BC token=0x60171BC RVA=0x176C2E0");
    }

    [Token(Token = "0x60171BD")]
    [Address(RVA = "0x176C580", Offset = "0x176AF80", VA = "0x18176C580")]
    [CompilerGenerated]
    private void _003CShowPreview_003Eb__64_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171BD token=0x60171BD RVA=0x176C580");
    }
}
