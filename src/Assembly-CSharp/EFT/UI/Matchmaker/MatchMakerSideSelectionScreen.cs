// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Health;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E7C")]
public sealed class MatchMakerSideSelectionScreen
    : MatchmakerEftScreen<MatchMakerSideSelectionScreen.RaidSideSelectionScreenController, MatchMakerSideSelectionScreen>
{
    [Token(Token = "0x2003E7D")]
    private enum EScavLockReason
    {
        [Token(Token = "0x4014329")]
        None,

        [Token(Token = "0x401432A")]
        ScavNotReadySolo,

        [Token(Token = "0x401432B")]
        ScavNotReadyGroup,

        [Token(Token = "0x401432C")]
        OnlineBan,

        [Token(Token = "0x401432D")]
        GroupTooBig,
    }

    [Token(Token = "0x2003E7E")]
    public sealed class RaidSideSelectionScreenController
        : EftMatchmakerScreenController<RaidSideSelectionScreenController, MatchMakerSideSelectionScreen>
    {
        [Token(Token = "0x401432E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly IEftSession Session;

        [Token(Token = "0x401432F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly RaidSettings RaidSettings;

        [Token(Token = "0x4014330")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x4014331")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x17003BFF")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017C73")]
            [Address(RVA = "0xF1D880", Offset = "0xF1C280", VA = "0x180F1D880", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C73 token=0x6017C73 RVA=0xF1D880"); }
        }

        [Token(Token = "0x17003C00")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017C74")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017C74 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x6017C75")]
        [Address(RVA = "0x181BA10", Offset = "0x181A410", VA = "0x18181BA10")]
        public RaidSideSelectionScreenController(
            IEftSession session,
            ref RaidSettings raidSettings,
            IHealthController healthController,
            InventoryController inventoryController,
            MatchmakerPlayersController matchmakerController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C75 token=0x6017C75 RVA=0x181BA10");
        }

        [Token(Token = "0x6017C76")]
        [Address(RVA = "0x181BCA0", Offset = "0x181A6A0", VA = "0x18181BCA0")]
        public void UpdateSideSelection(ESideType side)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C76 token=0x6017C76 RVA=0x181BCA0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003E7F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014332")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014333")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RaidPlayer, double> _003C_003E9__41_0;

        [Token(Token = "0x4014334")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__44_0;

        [Token(Token = "0x4014335")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action _003C_003E9__44_1;

        [Token(Token = "0x6017C77")]
        [Address(RVA = "0x181BCC0", Offset = "0x181A6C0", VA = "0x18181BCC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C77 token=0x6017C77 RVA=0x181BCC0");
        }

        [Token(Token = "0x6017C78")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C78 token=0x6017C78 RVA=0x6C2000");
        }

        [Token(Token = "0x6017C79")]
        [Address(RVA = "0x181BD60", Offset = "0x181A760", VA = "0x18181BD60")]
        internal double _003Cget_GroupScavsLastTime_003Eb__41_0(RaidPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C79 token=0x6017C79 RVA=0x181BD60");
        }

        [Token(Token = "0x6017C7A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShow_003Eb__44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C7A token=0x6017C7A RVA=0x6C2000");
        }

        [Token(Token = "0x6017C7B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShow_003Eb__44_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C7B token=0x6017C7B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4014308")]
    private const float CALL_DELAY = 0.25f;

    [Token(Token = "0x4014309")]
    private const float WARNING_FADE_SPEED = 0.3f;

    [Token(Token = "0x401430A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x401430B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x401430C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TMP_Text _savageBlockMessage;

    [Token(Token = "0x401430D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _sideDescriptionText;

    [Token(Token = "0x401430E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _savageBlocker;

    [Token(Token = "0x401430F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CanvasGroup _lowHealthWarning;

    [Token(Token = "0x4014310")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CanvasGroup _notFullHealthWarning;

    [Token(Token = "0x4014311")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _randomButton;

    [Token(Token = "0x4014312")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _savagesButton;

    [Token(Token = "0x4014313")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _pmcButton;

    [Token(Token = "0x4014314")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Button _savagesBigButton;

    [Token(Token = "0x4014315")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Button _pmcBigButton;

    [Token(Token = "0x4014316")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private PlayerModelView _pmcModelView;

    [Token(Token = "0x4014317")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private PlayerModelView _savageModelView;

    [Token(Token = "0x4014318")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private InventoryScreenHealthPanel _healthPanel;

    [Token(Token = "0x4014319")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Image _randomIcon;

    [Token(Token = "0x401431A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Light _mainLight;

    [Token(Token = "0x401431B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Light _hairLight;

    [Token(Token = "0x401431C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private Light _downLight;

    [Token(Token = "0x401431D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private DateTime _lastUpdate;

    [Token(Token = "0x401431E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private Profile _profile;

    [Token(Token = "0x401431F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Profile _savageProfile;

    [Token(Token = "0x4014320")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private ESideType _sideType;

    [Token(Token = "0x4014321")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private IHealthController _healthController;

    [Token(Token = "0x4014322")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4014323")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private bool _healthIsLow;

    [Token(Token = "0x4014324")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x179")]
    private bool _healthPanelVisibility;

    [Token(Token = "0x4014325")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private CanvasGroup _healthPanelCanvasGroup;

    [Token(Token = "0x4014326")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private bool _scavDisabled;

    [Token(Token = "0x4014327")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private readonly Dictionary<CanvasGroup, bool> _visibilityTargets;

    [Token(Token = "0x17003BFB")]
    private static Color32 DefaultHairLightColor
    {
        [Token(Token = "0x6017C56")]
        [Address(RVA = "0x18189C0", Offset = "0x18173C0", VA = "0x1818189C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C56 token=0x6017C56 RVA=0x18189C0"); }
    }

    [Token(Token = "0x17003BFC")]
    private double ScavLockTime
    {
        [Token(Token = "0x6017C57")]
        [Address(RVA = "0x18189D0", Offset = "0x18173D0", VA = "0x1818189D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C57 token=0x6017C57 RVA=0x18189D0"); }
    }

    [Token(Token = "0x17003BFD")]
    private bool ScavAvailable
    {
        [Token(Token = "0x6017C58")]
        [Address(RVA = "0x1818AB0", Offset = "0x18174B0", VA = "0x181818AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C58 token=0x6017C58 RVA=0x1818AB0"); }
    }

    [Token(Token = "0x17003BFE")]
    private double GroupScavsLastTime
    {
        [Token(Token = "0x6017C59")]
        [Address(RVA = "0x1818C00", Offset = "0x1817600", VA = "0x181818C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C59 token=0x6017C59 RVA=0x1818C00"); }
    }

    [Token(Token = "0x6017C5A")]
    [Address(RVA = "0x1818DA0", Offset = "0x18177A0", VA = "0x181818DA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C5A token=0x6017C5A RVA=0x1818DA0");
    }

    [Token(Token = "0x6017C5B")]
    [Address(RVA = "0x1819420", Offset = "0x1817E20", VA = "0x181819420", Slot = "25")]
    public override void Show(RaidSideSelectionScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C5B token=0x6017C5B RVA=0x1819420");
    }

    [Token(Token = "0x6017C5C")]
    [Address(RVA = "0x18194B0", Offset = "0x1817EB0", VA = "0x1818194B0")]
    private void Show(
        IEftSession session,
        RaidSettings raidSettings,
        IHealthController healthController,
        InventoryController inventoryController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C5C token=0x6017C5C RVA=0x18194B0");
    }

    [Token(Token = "0x6017C5D")]
    [Address(RVA = "0x1819E50", Offset = "0x1818850", VA = "0x181819E50")]
    private void BanChangedHandler(EBanType banType = EBanType.Online)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C5D token=0x6017C5D RVA=0x1819E50");
    }

    [Token(Token = "0x6017C5E")]
    [Address(RVA = "0x1819EA0", Offset = "0x18188A0", VA = "0x181819EA0")]
    private void OnPMCPointerEnter([Optional] BaseEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C5E token=0x6017C5E RVA=0x1819EA0");
    }

    [Token(Token = "0x6017C5F")]
    [Address(RVA = "0x1819EF0", Offset = "0x18188F0", VA = "0x181819EF0")]
    private void OnPMCPointerExit([Optional] BaseEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C5F token=0x6017C5F RVA=0x1819EF0");
    }

    [Token(Token = "0x6017C60")]
    [Address(RVA = "0x1819F20", Offset = "0x1818920", VA = "0x181819F20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C60 token=0x6017C60 RVA=0x1819F20");
    }

    [Token(Token = "0x6017C61")]
    [Address(RVA = "0x181A3D0", Offset = "0x1818DD0", VA = "0x18181A3D0")]
    private void SetHealthPanelVisibility(bool visibility, bool instantly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C61 token=0x6017C61 RVA=0x181A3D0");
    }

    [Token(Token = "0x6017C62")]
    [Address(RVA = "0x181A400", Offset = "0x1818E00", VA = "0x18181A400")]
    private void SetObjectVisibility(CanvasGroup warning, bool visibility, bool instantly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C62 token=0x6017C62 RVA=0x181A400");
    }

    [Token(Token = "0x6017C63")]
    [Address(RVA = "0x181A6C0", Offset = "0x18190C0", VA = "0x18181A6C0")]
    private EScavLockReason GetScavBlockReason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C63 token=0x6017C63 RVA=0x181A6C0");
    }

    [Token(Token = "0x6017C64")]
    [Address(RVA = "0x181A7F0", Offset = "0x18191F0", VA = "0x18181A7F0")]
    private void SetScavAvailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C64 token=0x6017C64 RVA=0x181A7F0");
    }

    [Token(Token = "0x6017C65")]
    [Address(RVA = "0x181B100", Offset = "0x1819B00", VA = "0x18181B100")]
    private void SetSelectedSide(ESideType side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C65 token=0x6017C65 RVA=0x181B100");
    }

    [Token(Token = "0x6017C66")]
    [Address(RVA = "0x181B340", Offset = "0x1819D40", VA = "0x18181B340", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C66 token=0x6017C66 RVA=0x181B340");
    }

    [Token(Token = "0x6017C67")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C67 token=0x6017C67 RVA=0x142C8A0");
    }

    [Token(Token = "0x6017C68")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C68 token=0x6017C68 RVA=0x90B070");
    }

    [Token(Token = "0x6017C69")]
    [Address(RVA = "0x181B460", Offset = "0x1819E60", VA = "0x18181B460", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C69 token=0x6017C69 RVA=0x181B460");
    }

    [Token(Token = "0x6017C6A")]
    [Address(RVA = "0x181B510", Offset = "0x1819F10", VA = "0x18181B510")]
    public MatchMakerSideSelectionScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C6A token=0x6017C6A RVA=0x181B510");
    }

    [Token(Token = "0x6017C6B")]
    [Address(RVA = "0x181B690", Offset = "0x181A090", VA = "0x18181B690")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C6B token=0x6017C6B RVA=0x181B690");
    }

    [Token(Token = "0x6017C6C")]
    [Address(RVA = "0x181B6A0", Offset = "0x181A0A0", VA = "0x18181B6A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C6C token=0x6017C6C RVA=0x181B6A0");
    }

    [Token(Token = "0x6017C6D")]
    [Address(RVA = "0x181B6C0", Offset = "0x181A0C0", VA = "0x18181B6C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_2(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C6D token=0x6017C6D RVA=0x181B6C0");
    }

    [Token(Token = "0x6017C6E")]
    [Address(RVA = "0x181B750", Offset = "0x181A150", VA = "0x18181B750")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C6E token=0x6017C6E RVA=0x181B750");
    }

    [Token(Token = "0x6017C6F")]
    [Address(RVA = "0x181B7F0", Offset = "0x181A1F0", VA = "0x18181B7F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C6F token=0x6017C6F RVA=0x181B7F0");
    }

    [Token(Token = "0x6017C70")]
    [Address(RVA = "0x181B890", Offset = "0x181A290", VA = "0x18181B890")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C70 token=0x6017C70 RVA=0x181B890");
    }

    [Token(Token = "0x6017C71")]
    [Address(RVA = "0x181B910", Offset = "0x181A310", VA = "0x18181B910")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__42_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C71 token=0x6017C71 RVA=0x181B910");
    }

    [Token(Token = "0x6017C72")]
    [Address(RVA = "0x181B960", Offset = "0x181A360", VA = "0x18181B960")]
    [CompilerGenerated]
    private void _003CShow_003Eb__44_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C72 token=0x6017C72 RVA=0x181B960");
    }
}
