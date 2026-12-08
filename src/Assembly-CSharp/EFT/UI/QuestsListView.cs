// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B9F")]
[Obfuscation(Exclude = true)]
public sealed class QuestsListView : UIElement
{
    [Token(Token = "0x2003BA0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4013409")]
        [FieldOffset(Offset = "0x10")]
        public InventoryController inventoryController;

        [Token(Token = "0x401340A")]
        [FieldOffset(Offset = "0x18")]
        public QuestsListView _003C_003E4__this;

        [Token(Token = "0x6016B25")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B25 token=0x6016B25 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B26")]
        [Address(RVA = "0x16B4800", Offset = "0x16B3200", VA = "0x1816B4800")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B26 token=0x6016B26 RVA=0x16B4800");
        }
    }

    [Token(Token = "0x40133F1")]
    private const string TIERED_DISPLAY_MODE_TOOLTIP = "UI/Quests/DisplayMode/Tiered";

    [Token(Token = "0x40133F2")]
    private const string FLAT_DISPLAY_MODE_TOOLTIP = "UI/Quests/DisplayMode/Flat";

    [Token(Token = "0x40133F3")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _displayContainer;

    [Token(Token = "0x40133F4")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private FlatQuestListDisplayView _flatDisplayPrefab;

    [Token(Token = "0x40133F5")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TieredQuestListDisplayView _tieredDisplayPrefab;

    [Token(Token = "0x40133F6")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _questsCounterText;

    [Token(Token = "0x40133F7")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Toggle _toggleShowCompleted;

    [Token(Token = "0x40133F8")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Toggle _toggleShowLocked;

    [Token(Token = "0x40133F9")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ToggleGroupEFT _displayModeToggleGroup;

    [Token(Token = "0x40133FA")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ToggleEFT _tieredDisplayToggle;

    [Token(Token = "0x40133FB")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ToggleEFT _flatDisplayToggle;

    [Token(Token = "0x40133FC")]
    [FieldOffset(Offset = "0xB8")]
    private QuestController _questController;

    [Token(Token = "0x40133FD")]
    [FieldOffset(Offset = "0xC0")]
    private QuestView _questView;

    [Token(Token = "0x40133FE")]
    [FieldOffset(Offset = "0xC8")]
    private IEftSession _backendSession;

    [Token(Token = "0x40133FF")]
    [FieldOffset(Offset = "0xD0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013400")]
    [FieldOffset(Offset = "0xD8")]
    private Trader _trader;

    [Token(Token = "0x4013401")]
    [FieldOffset(Offset = "0xE0")]
    private BaseQuestListDisplayView _activeDisplay;

    [Token(Token = "0x4013402")]
    [FieldOffset(Offset = "0xE8")]
    private QuestListItemView _selectedQuestView;

    [Token(Token = "0x4013403")]
    [FieldOffset(Offset = "0xF0")]
    private readonly List<EQuestStatus> _questListExcludeFilter;

    [Token(Token = "0x4013404")]
    [FieldOffset(Offset = "0xF8")]
    private bool _questStatusRefreshPending;

    [Token(Token = "0x4013405")]
    [FieldOffset(Offset = "0xF9")]
    private bool _listShowCompleted;

    [Token(Token = "0x4013406")]
    [FieldOffset(Offset = "0x0")]
    private static bool? _listShowLocked;

    [Token(Token = "0x4013407")]
    [FieldOffset(Offset = "0x2")]
    private static bool? _listShowOldDisplay;

    [Token(Token = "0x4013408")]
    [FieldOffset(Offset = "0x8")]
    private static readonly ETierAccessoryType[] FallbackCategoryOrder;

    [Token(Token = "0x170039E6")]
    private bool ListShowOldDisplay
    {
        [Token(Token = "0x6016AFD")]
        [Address(RVA = "0x16B0BC0", Offset = "0x16AF5C0", VA = "0x1816B0BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AFD token=0x6016AFD RVA=0x16B0BC0"); }
        [Token(Token = "0x6016AFE")]
        [Address(RVA = "0x16B0D00", Offset = "0x16AF700", VA = "0x1816B0D00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AFE token=0x6016AFE RVA=0x16B0D00"); }
    }

    [Token(Token = "0x170039E7")]
    private bool ListShowLocked
    {
        [Token(Token = "0x6016AFF")]
        [Address(RVA = "0x16B0E30", Offset = "0x16AF830", VA = "0x1816B0E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AFF token=0x6016AFF RVA=0x16B0E30"); }
        [Token(Token = "0x6016B00")]
        [Address(RVA = "0x16B0F70", Offset = "0x16AF970", VA = "0x1816B0F70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B00 token=0x6016B00 RVA=0x16B0F70"); }
    }

    [Token(Token = "0x6016B01")]
    [Address(RVA = "0x16B10A0", Offset = "0x16AFAA0", VA = "0x1816B10A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B01 token=0x6016B01 RVA=0x16B10A0");
    }

    [Token(Token = "0x6016B02")]
    [Address(RVA = "0x16B11C0", Offset = "0x16AFBC0", VA = "0x1816B11C0")]
    public void Show(
        IEftSession backendSession,
        InventoryController inventoryController,
        QuestController questController,
        Trader trader,
        QuestView questView
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B02 token=0x6016B02 RVA=0x16B11C0");
    }

    [Token(Token = "0x6016B03")]
    [Address(RVA = "0x16B1750", Offset = "0x16B0150", VA = "0x1816B1750")]
    private void InitDisplayModeToggles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B03 token=0x6016B03 RVA=0x16B1750");
    }

    [Token(Token = "0x6016B04")]
    [Address(RVA = "0x16B19A0", Offset = "0x16B03A0", VA = "0x1816B19A0")]
    private void SetupDisplayModeToggleTooltip(ToggleEFT toggle, string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B04 token=0x6016B04 RVA=0x16B19A0");
    }

    [Token(Token = "0x6016B05")]
    [Address(RVA = "0x16B1B00", Offset = "0x16B0500", VA = "0x1816B1B00")]
    private void SpawnDisplay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B05 token=0x6016B05 RVA=0x16B1B00");
    }

    [Token(Token = "0x6016B06")]
    [Address(RVA = "0x16B1C60", Offset = "0x16B0660", VA = "0x1816B1C60")]
    private QuestListDisplayContext CreateDisplayContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B06 token=0x6016B06 RVA=0x16B1C60");
    }

    [Token(Token = "0x6016B07")]
    [Address(RVA = "0x16B2090", Offset = "0x16B0A90", VA = "0x1816B2090")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B07 token=0x6016B07 RVA=0x16B2090");
    }

    [Token(Token = "0x6016B08")]
    [Address(RVA = "0x16B20D0", Offset = "0x16B0AD0", VA = "0x1816B20D0")]
    private void OnInventoryItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B08 token=0x6016B08 RVA=0x16B20D0");
    }

    [Token(Token = "0x6016B09")]
    [Address(RVA = "0x16B20D0", Offset = "0x16B0AD0", VA = "0x1816B20D0")]
    private void OnInventoryItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B09 token=0x6016B09 RVA=0x16B20D0");
    }

    [Token(Token = "0x6016B0A")]
    [Address(RVA = "0x16B2100", Offset = "0x16B0B00", VA = "0x1816B2100")]
    private void OnInventoryItemRefreshed(RefreshItemEventArgs _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B0A token=0x6016B0A RVA=0x16B2100");
    }

    [Token(Token = "0x6016B0B")]
    [Address(RVA = "0x16B2110", Offset = "0x16B0B10", VA = "0x1816B2110")]
    private void UpdateCounterText(int successCount, int totalCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B0B token=0x6016B0B RVA=0x16B2110");
    }

    [Token(Token = "0x6016B0C")]
    [Address(RVA = "0x16B2210", Offset = "0x16B0C10", VA = "0x1816B2210")]
    private void OnQuestRemovedFromList(Quest removedQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B0C token=0x6016B0C RVA=0x16B2210");
    }

    [Token(Token = "0x6016B0D")]
    [Address(RVA = "0x16B2390", Offset = "0x16B0D90", VA = "0x1816B2390")]
    private void AutoSelectQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B0D token=0x6016B0D RVA=0x16B2390");
    }

    [Token(Token = "0x6016B0E")]
    [Address(RVA = "0x16B2780", Offset = "0x16B1180", VA = "0x1816B2780")]
    private bool IsCurrentSelectionVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B0E token=0x6016B0E RVA=0x16B2780");
    }

    [Token(Token = "0x6016B0F")]
    [Address(RVA = "0x16B2940", Offset = "0x16B1340", VA = "0x1816B2940")]
    private void ClearQuestSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B0F token=0x6016B0F RVA=0x16B2940");
    }

    [Token(Token = "0x6016B10")]
    [Address(RVA = "0x16B2AC0", Offset = "0x16B14C0", VA = "0x1816B2AC0")]
    private bool TrySelectLastSelectedQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B10 token=0x6016B10 RVA=0x16B2AC0");
    }

    [Token(Token = "0x6016B11")]
    [Address(RVA = "0x16B2E70", Offset = "0x16B1870", VA = "0x1816B2E70")]
    private bool TrySelectFallbackQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B11 token=0x6016B11 RVA=0x16B2E70");
    }

    [Token(Token = "0x6016B12")]
    [Address(RVA = "0x16B3080", Offset = "0x16B1A80", VA = "0x1816B3080")]
    private bool TrySelectFirstInCategory(ETierAccessoryType category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B12 token=0x6016B12 RVA=0x16B3080");
    }

    [Token(Token = "0x6016B13")]
    [Address(RVA = "0x16B31A0", Offset = "0x16B1BA0", VA = "0x1816B31A0")]
    private static ETierAccessoryType GetQuestCategory(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B13 token=0x6016B13 RVA=0x16B31A0");
    }

    [Token(Token = "0x6016B14")]
    [Address(RVA = "0x16B3210", Offset = "0x16B1C10", VA = "0x1816B3210")]
    private Quest FindTraderQuest(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B14 token=0x6016B14 RVA=0x16B3210");
    }

    [Token(Token = "0x6016B15")]
    [Address(RVA = "0x16B3470", Offset = "0x16B1E70", VA = "0x1816B3470")]
    private void OnQuestSelected(QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B15 token=0x6016B15 RVA=0x16B3470");
    }

    [Token(Token = "0x6016B16")]
    [Address(RVA = "0x16B3480", Offset = "0x16B1E80", VA = "0x1816B3480")]
    private void SelectQuestView(QuestListItemView view, bool savePreference)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B16 token=0x6016B16 RVA=0x16B3480");
    }

    [Token(Token = "0x6016B17")]
    [Address(RVA = "0x16B3B40", Offset = "0x16B2540", VA = "0x1816B3B40")]
    private static string GetLastSelectedQuestKey(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B17 token=0x6016B17 RVA=0x16B3B40");
    }

    [Token(Token = "0x6016B18")]
    [Address(RVA = "0x16B3B90", Offset = "0x16B2590", VA = "0x1816B3B90")]
    private static string GetLastSelectedQuestId(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B18 token=0x6016B18 RVA=0x16B3B90");
    }

    [Token(Token = "0x6016B19")]
    [Address(RVA = "0x16B3C60", Offset = "0x16B2660", VA = "0x1816B3C60")]
    private static void SetLastSelectedQuestId(string traderId, string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B19 token=0x6016B19 RVA=0x16B3C60");
    }

    [Token(Token = "0x6016B1A")]
    [Address(RVA = "0x16B3D20", Offset = "0x16B2720", VA = "0x1816B3D20")]
    private static void ClearLastSelectedQuestId(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B1A token=0x6016B1A RVA=0x16B3D20");
    }

    [Token(Token = "0x6016B1B")]
    [Address(RVA = "0x16B3DF0", Offset = "0x16B27F0", VA = "0x1816B3DF0")]
    private void OnToggleShowCompleted(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B1B token=0x6016B1B RVA=0x16B3DF0");
    }

    [Token(Token = "0x6016B1C")]
    [Address(RVA = "0x16B3E50", Offset = "0x16B2850", VA = "0x1816B3E50")]
    private void OnToggleShowLocked(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B1C token=0x6016B1C RVA=0x16B3E50");
    }

    [Token(Token = "0x6016B1D")]
    [Address(RVA = "0x16B3FD0", Offset = "0x16B29D0", VA = "0x1816B3FD0")]
    private void SyncExcludeFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B1D token=0x6016B1D RVA=0x16B3FD0");
    }

    [Token(Token = "0x6016B1E")]
    [Address(RVA = "0x16B4180", Offset = "0x16B2B80", VA = "0x1816B4180")]
    private void OnTieredDisplayToggle(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B1E token=0x6016B1E RVA=0x16B4180");
    }

    [Token(Token = "0x6016B1F")]
    [Address(RVA = "0x16B4190", Offset = "0x16B2B90", VA = "0x1816B4190")]
    private void OnFlatDisplayToggle(bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B1F token=0x6016B1F RVA=0x16B4190");
    }

    [Token(Token = "0x6016B20")]
    [Address(RVA = "0x16B41A0", Offset = "0x16B2BA0", VA = "0x1816B41A0")]
    private void SetDisplayMode(bool useOldDisplay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B20 token=0x6016B20 RVA=0x16B41A0");
    }

    [Token(Token = "0x6016B21")]
    [Address(RVA = "0x16B4370", Offset = "0x16B2D70", VA = "0x1816B4370")]
    private void ClearDisplay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B21 token=0x6016B21 RVA=0x16B4370");
    }

    [Token(Token = "0x6016B22")]
    [Address(RVA = "0x16B4580", Offset = "0x16B2F80", VA = "0x1816B4580", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B22 token=0x6016B22 RVA=0x16B4580");
    }

    [Token(Token = "0x6016B23")]
    [Address(RVA = "0x16B4650", Offset = "0x16B3050", VA = "0x1816B4650")]
    public QuestsListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B23 token=0x6016B23 RVA=0x16B4650");
    }

    [Token(Token = "0x6016B24")]
    [Address(RVA = "0x16B4720", Offset = "0x16B3120", VA = "0x1816B4720")]
    static QuestsListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B24 token=0x6016B24 RVA=0x16B4720");
    }
}
