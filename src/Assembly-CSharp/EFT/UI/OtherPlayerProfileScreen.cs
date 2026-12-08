// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AchievementsSystem;
using EFT.Achievements;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20039DA")]
public sealed class OtherPlayerProfileScreen
    : EftScreen<OtherPlayerProfileScreen.OtherPlayerProfileScreenController, OtherPlayerProfileScreen>
{
    [Token(Token = "0x20039DB")]
    public class RaidOtherPlayerProfileScreenController : OtherPlayerProfileScreenController
    {
        [Token(Token = "0x17003937")]
        public override bool IsVisitHideoutAvailable
        {
            [Token(Token = "0x6016217")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "51")]
            get
            {
                // Reimplemented token=0x06016217 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x6016218")]
        [Address(RVA = "0x15EA3B0", Offset = "0x15E8DB0", VA = "0x1815EA3B0")]
        public RaidOtherPlayerProfileScreenController(
            OtherPlayerProfile profile,
            InventoryController inventoryController,
            EItemViewType viewType,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016218 token=0x6016218 RVA=0x15EA3B0");
        }
    }

    [Token(Token = "0x20039DC")]
    public class OtherPlayerProfileScreenController
        : EftScreenManager.EftScreenController<OtherPlayerProfileScreenController, OtherPlayerProfileScreen>
    {
        [Token(Token = "0x20039DD")]
        public delegate void OnCloseDelegate(bool moveForward);

        [Token(Token = "0x4012A8C")]
        [FieldOffset(Offset = "0x58")]
        public readonly OtherPlayerProfile Profile;

        [Token(Token = "0x4012A8D")]
        [FieldOffset(Offset = "0x60")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4012A8E")]
        [FieldOffset(Offset = "0x68")]
        public readonly EItemViewType ViewType;

        [Token(Token = "0x4012A8F")]
        [FieldOffset(Offset = "0x70")]
        public readonly IEftSession Session;

        [Token(Token = "0x4012A90")]
        [FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private new OnCloseDelegate m_OnClose;

        [Token(Token = "0x17003938")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601621B")]
            [Address(RVA = "0xF0EE30", Offset = "0xF0D830", VA = "0x180F0EE30", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601621B token=0x601621B RVA=0xF0EE30"); }
        }

        [Token(Token = "0x17003939")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601621C")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601621C token=0x601621C RVA=0x6C36F0"); }
        }

        [Token(Token = "0x1700393A")]
        public virtual bool IsVisitHideoutAvailable
        {
            [Token(Token = "0x601621D")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "51")]
            get
            {
                // Reimplemented token=0x0601621D nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x1400046F")]
        public new event OnCloseDelegate OnClose
        {
            [Token(Token = "0x6016219")]
            [Address(RVA = "0x15EA3C0", Offset = "0x15E8DC0", VA = "0x1815EA3C0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016219 token=0x6016219 RVA=0x15EA3C0"); }
            [Token(Token = "0x601621A")]
            [Address(RVA = "0x15EA4B0", Offset = "0x15E8EB0", VA = "0x1815EA4B0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601621A token=0x601621A RVA=0x15EA4B0"); }
        }

        [Token(Token = "0x601621E")]
        [Address(RVA = "0x15EA5A0", Offset = "0x15E8FA0", VA = "0x1815EA5A0")]
        public OtherPlayerProfileScreenController(
            OtherPlayerProfile profile,
            InventoryController inventoryController,
            EItemViewType viewType,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601621E token=0x601621E RVA=0x15EA5A0");
        }

        [Token(Token = "0x601621F")]
        [Address(RVA = "0x15EA700", Offset = "0x15E9100", VA = "0x1815EA700", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601621F token=0x601621F RVA=0x15EA700");
        }
    }

    [Serializable]
    [Token(Token = "0x20039DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012A91")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012A92")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__31_0;

        [Token(Token = "0x4012A93")]
        [FieldOffset(Offset = "0x10")]
        public static Func<AchievementTemplate, float> _003C_003E9__34_0;

        [Token(Token = "0x6016224")]
        [Address(RVA = "0x15EA890", Offset = "0x15E9290", VA = "0x1815EA890")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016224 token=0x6016224 RVA=0x15EA890");
        }

        [Token(Token = "0x6016225")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016225 token=0x6016225 RVA=0x6C2000");
        }

        [Token(Token = "0x6016226")]
        [Address(RVA = "0x15EA930", Offset = "0x15E9330", VA = "0x1815EA930")]
        internal bool _003CShow_003Eb__31_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016226 token=0x6016226 RVA=0x15EA930");
        }

        [Token(Token = "0x6016227")]
        [Address(RVA = "0x15EA9B0", Offset = "0x15E93B0", VA = "0x1815EA9B0")]
        internal float _003CUpdateAchievementsBlock_003Eb__34_0(AchievementTemplate a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016227 token=0x6016227 RVA=0x15EA9B0");
        }
    }

    [Token(Token = "0x20039DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x4012A94")]
        [FieldOffset(Offset = "0x10")]
        public OtherPlayerProfileScreen _003C_003E4__this;

        [Token(Token = "0x4012A95")]
        [FieldOffset(Offset = "0x18")]
        public ItemController itemController;

        [Token(Token = "0x4012A96")]
        [FieldOffset(Offset = "0x20")]
        public GridLayoutGroup container;

        [Token(Token = "0x6016228")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016228 token=0x6016228 RVA=0x6C2000");
        }

        [Token(Token = "0x6016229")]
        [Address(RVA = "0x15EA9D0", Offset = "0x15E93D0", VA = "0x1815EA9D0")]
        internal ItemView _003CCreateItemViews_003Eb__0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016229 token=0x6016229 RVA=0x15EA9D0");
        }

        [Token(Token = "0x601622A")]
        [Address(RVA = "0x15EABA0", Offset = "0x15E95A0", VA = "0x1815EABA0")]
        internal void _003CCreateItemViews_003Eb__1(Item item, ItemView itemView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601622A token=0x601622A RVA=0x15EABA0");
        }
    }

    [Token(Token = "0x20039E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x4012A97")]
        [FieldOffset(Offset = "0x10")]
        public KeyValuePair<MongoID, int> unlockedAchievement;

        [Token(Token = "0x601622B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601622B token=0x601622B RVA=0x6C2000");
        }

        [Token(Token = "0x601622C")]
        [Address(RVA = "0x15EAC40", Offset = "0x15E9640", VA = "0x1815EAC40")]
        internal bool _003CUpdateAchievementsBlock_003Eb__1(AchievementTemplate a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601622C token=0x601622C RVA=0x15EAC40");
        }
    }

    [Token(Token = "0x20039E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_1
    {
        [Token(Token = "0x4012A98")]
        [FieldOffset(Offset = "0x10")]
        public AchievementTemplate template;

        [Token(Token = "0x4012A99")]
        [FieldOffset(Offset = "0x18")]
        public OtherPlayerProfileScreen _003C_003E4__this;

        [Token(Token = "0x601622D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601622D token=0x601622D RVA=0x6C2000");
        }

        [Token(Token = "0x601622E")]
        [Address(RVA = "0x15EAD50", Offset = "0x15E9750", VA = "0x1815EAD50")]
        internal void _003CUpdateAchievementsBlock_003Eb__2(PointerEventData e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601622E token=0x601622E RVA=0x15EAD50");
        }
    }

    [Token(Token = "0x4012A71")]
    [FieldOffset(Offset = "0xA0")]
    private OtherPlayerProfile _profile;

    [Token(Token = "0x4012A72")]
    [FieldOffset(Offset = "0xA8")]
    private IEftSession _session;

    [Token(Token = "0x4012A73")]
    [FieldOffset(Offset = "0xB0")]
    private EItemViewType _viewType;

    [Token(Token = "0x4012A74")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012A75")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private UIAnimatedToggleSpawner _arenaToggle;

    [Token(Token = "0x4012A76")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private UIAnimatedToggleSpawner _eftToggle;

    [Token(Token = "0x4012A77")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private InventoryPlayerModelWithStatsWindow _playerModelWithStatsWindow;

    [Token(Token = "0x4012A78")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private OverallStatsPanel _overallStatsPanel;

    [Token(Token = "0x4012A79")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private List<AchievementIconView> _achievementViews;

    [Token(Token = "0x4012A7A")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private LocalizedText _achievementsProgressLabelText;

    [Token(Token = "0x4012A7B")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TMP_Text _achievementsProgressValueText;

    [Token(Token = "0x4012A7C")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _achievementsProgressBarImage;

    [Token(Token = "0x4012A7D")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _achievementsProgressBlock;

    [Token(Token = "0x4012A7E")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _achievementsBlockPlaceholder;

    [Token(Token = "0x4012A7F")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject _weaponsBlockPlaceholder;

    [Token(Token = "0x4012A80")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private GameObject _nonWeaponItemsBlockPlaceholder;

    [Token(Token = "0x4012A81")]
    [FieldOffset(Offset = "0x120")]
    [Space]
    [SerializeField]
    private GameObject _seasonalModifiersPanel;

    [Token(Token = "0x4012A82")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private SeasonalModifiersList _seasonalModifiersList;

    [Token(Token = "0x4012A83")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _seasonalModifiersListPlaceHolder;

    [Token(Token = "0x4012A84")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private SeasonWidget _seasonWidget;

    [Token(Token = "0x4012A85")]
    [FieldOffset(Offset = "0x140")]
    [Space]
    [SerializeField]
    private GridLayoutGroup _weaponsGridLayoutGroup;

    [Token(Token = "0x4012A86")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private GridLayoutGroup _nonWeaponItemsGridLayoutGroup;

    [Token(Token = "0x4012A87")]
    [FieldOffset(Offset = "0x150")]
    [Space]
    [SerializeField]
    private ReportPanel _reportPanel;

    [Token(Token = "0x4012A88")]
    [FieldOffset(Offset = "0x158")]
    [Space]
    [SerializeField]
    private DefaultUiButtonNewStyle _hideoutButton;

    [Token(Token = "0x4012A89")]
    [FieldOffset(Offset = "0x160")]
    private ViewList<Item, ItemView> _weaponsViewList;

    [Token(Token = "0x4012A8A")]
    [FieldOffset(Offset = "0x168")]
    private ViewList<Item, ItemView> _nonWeaponItemsViewList;

    [Token(Token = "0x4012A8B")]
    [FieldOffset(Offset = "0x170")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x6016206")]
    [Address(RVA = "0x15E76B0", Offset = "0x15E60B0", VA = "0x1815E76B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016206 token=0x6016206 RVA=0x15E76B0");
    }

    [Token(Token = "0x6016207")]
    [Address(RVA = "0x15E7880", Offset = "0x15E6280", VA = "0x1815E7880", Slot = "25")]
    public override void Show(OtherPlayerProfileScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016207 token=0x6016207 RVA=0x15E7880");
    }

    [Token(Token = "0x6016208")]
    [Address(RVA = "0x15E7910", Offset = "0x15E6310", VA = "0x1815E7910")]
    private void Show(
        OtherPlayerProfile profile,
        InventoryController inventoryController,
        EItemViewType viewType,
        IEftSession session,
        bool visitHideoutAvailable
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016208 token=0x6016208 RVA=0x15E7910");
    }

    [Token(Token = "0x6016209")]
    [Address(RVA = "0x15E8700", Offset = "0x15E7100", VA = "0x1815E8700")]
    private void SetupSeasonalPanels(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016209 token=0x6016209 RVA=0x15E8700");
    }

    [Token(Token = "0x601620A")]
    [Address(RVA = "0x15E88F0", Offset = "0x15E72F0", VA = "0x1815E88F0")]
    private void CreateItemViews(
        IEnumerable<Item> items,
        ItemController itemController,
        ref ViewList<Item, ItemView> viewList,
        GridLayoutGroup container
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601620A token=0x601620A RVA=0x15E88F0");
    }

    [Token(Token = "0x601620B")]
    [Address(RVA = "0x15E8C20", Offset = "0x15E7620", VA = "0x1815E8C20")]
    private void UpdateAchievementsBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601620B token=0x601620B RVA=0x15E8C20");
    }

    [Token(Token = "0x601620C")]
    [Address(RVA = "0x15E9C40", Offset = "0x15E8640", VA = "0x1815E9C40")]
    private void UpdateWeaponsBlock(IEnumerable<Item> favoriteItems, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601620C token=0x601620C RVA=0x15E9C40");
    }

    [Token(Token = "0x601620D")]
    [Address(RVA = "0x15E9D60", Offset = "0x15E8760", VA = "0x1815E9D60")]
    private void UpdateNonWeaponItemsBlock(IEnumerable<Item> favoriteItems, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601620D token=0x601620D RVA=0x15E9D60");
    }

    [Token(Token = "0x601620E")]
    [Address(RVA = "0x15E9E80", Offset = "0x15E8880", VA = "0x1815E9E80")]
    public void ShowAchievementTooltip(PointerEventData eventData, AchievementTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601620E token=0x601620E RVA=0x15E9E80");
    }

    [Token(Token = "0x601620F")]
    [Address(RVA = "0x15E9F10", Offset = "0x15E8910", VA = "0x1815E9F10")]
    public void HideAchievementTooltip(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601620F token=0x601620F RVA=0x15E9F10");
    }

    [Token(Token = "0x6016210")]
    [Address(RVA = "0x15E9F80", Offset = "0x15E8980", VA = "0x1815E9F80")]
    private void LoadHideout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016210 token=0x6016210 RVA=0x15E9F80");
    }

    [Token(Token = "0x6016211")]
    [Address(RVA = "0x15EA150", Offset = "0x15E8B50", VA = "0x1815EA150", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016211 token=0x6016211 RVA=0x15EA150");
    }

    [Token(Token = "0x6016212")]
    [Address(RVA = "0x15EA1F0", Offset = "0x15E8BF0", VA = "0x1815EA1F0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016212 token=0x6016212 RVA=0x15EA1F0");
    }

    [Token(Token = "0x6016213")]
    [Address(RVA = "0x15EA2E0", Offset = "0x15E8CE0", VA = "0x1815EA2E0")]
    public OtherPlayerProfileScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016213 token=0x6016213 RVA=0x15EA2E0");
    }

    [Token(Token = "0x6016214")]
    [Address(RVA = "0x15EA320", Offset = "0x15E8D20", VA = "0x1815EA320")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_0(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016214 token=0x6016214 RVA=0x15EA320");
    }

    [Token(Token = "0x6016215")]
    [Address(RVA = "0x15EA320", Offset = "0x15E8D20", VA = "0x1815EA320")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_1(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016215 token=0x6016215 RVA=0x15EA320");
    }

    [Token(Token = "0x6016216")]
    [Address(RVA = "0x15EA360", Offset = "0x15E8D60", VA = "0x1815EA360")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016216 token=0x6016216 RVA=0x15EA360");
    }
}
