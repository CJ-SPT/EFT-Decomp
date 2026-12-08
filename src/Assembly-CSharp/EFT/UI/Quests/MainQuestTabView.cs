// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Dialogs;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DE4")]
public sealed class MainQuestTabView : UIElement, IChaptersViewController
{
    [Token(Token = "0x4013F9C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private MainQuestChapterListView _chaptersListView;

    [Token(Token = "0x4013F9D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestChapterDescriptionView _chapterDescriptionView;

    [Token(Token = "0x4013F9E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private MainQuestLinkedItemsListView _linkedItemsView;

    [Token(Token = "0x4013F9F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private MainQuestNotesListView _historyView;

    [Token(Token = "0x4013FA0")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private MainQuestNoteView _shortHistoryView;

    [Token(Token = "0x4013FA1")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private MainQuestUnreadWarning _unreadHistoryWarning;

    [Token(Token = "0x4013FA2")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _expandHistoryButton;

    [Token(Token = "0x4013FA3")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private MainQuestChapterTasksView _tasksView;

    [Token(Token = "0x4013FA4")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _noTasksWarning;

    [Token(Token = "0x4013FA5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Button _expandTasksButton;

    [Token(Token = "0x4013FA6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private List<GameObject> _objectsToActivate;

    [Token(Token = "0x4013FA7")]
    [FieldOffset(Offset = "0xC8")]
    private readonly BindableEvent<QuestChapter> _onChapterSelected;

    [Token(Token = "0x4013FA8")]
    [FieldOffset(Offset = "0xD0")]
    private QuestChapter _selectedChapter;

    [Token(Token = "0x4013FA9")]
    [FieldOffset(Offset = "0xD8")]
    private QuestController _questController;

    [Token(Token = "0x4013FAA")]
    [FieldOffset(Offset = "0xE0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013FAB")]
    [FieldOffset(Offset = "0xE8")]
    private Profile _profile;

    [Token(Token = "0x4013FAC")]
    [FieldOffset(Offset = "0xF0")]
    private IImageLoader _imageLoader;

    [Token(Token = "0x4013FAD")]
    [FieldOffset(Offset = "0xF8")]
    private bool _showUnread;

    [Token(Token = "0x4013FAE")]
    [FieldOffset(Offset = "0x100")]
    private ItemContext _sourceContext;

    [Token(Token = "0x4013FAF")]
    [FieldOffset(Offset = "0x108")]
    private bool _showFullHistory;

    [Token(Token = "0x4013FB0")]
    [FieldOffset(Offset = "0x109")]
    private bool _showExpandedTasks;

    [Token(Token = "0x4013FB1")]
    [FieldOffset(Offset = "0x110")]
    private double? _showChapterTime;

    [Token(Token = "0x4013FB2")]
    [FieldOffset(Offset = "0x120")]
    private InventoryScreen.InventoryScreenController _screenController;

    [Token(Token = "0x17003B75")]
    private IBindableEvent<QuestChapter> EFT_002EUI_002EQuests_002EIChaptersViewController_002EOnChapterSelected
    {
        [Token(Token = "0x6017827")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017827 token=0x6017827 RVA=0x722D10"); }
    }

    [Token(Token = "0x17003B76")]
    private QuestChapter EFT_002EUI_002EQuests_002EIChaptersViewController_002ESelectedChapter
    {
        [Token(Token = "0x6017828")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "20")]
        get
        {
            // Reimplemented token=0x06017828 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedChapter;
        }
    }

    [Token(Token = "0x17003B77")]
    private QuestController EFT_002EUI_002EQuests_002EIChaptersViewController_002EQuestController
    {
        [Token(Token = "0x6017829")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06017829 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._questController;
        }
    }

    [Token(Token = "0x17003B78")]
    private ItemController EFT_002EUI_002EQuests_002EIChaptersViewController_002EItemController
    {
        [Token(Token = "0x601782A")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601782A token=0x601782A RVA=0x722E50"); }
    }

    [Token(Token = "0x17003B79")]
    private Profile EFT_002EUI_002EQuests_002EIChaptersViewController_002EProfile
    {
        [Token(Token = "0x601782B")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0", Slot = "23")]
        get
        {
            // Reimplemented token=0x0601782B nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x17003B7A")]
    private IImageLoader EFT_002EUI_002EQuests_002EIChaptersViewController_002EImageLoader
    {
        [Token(Token = "0x601782C")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30", Slot = "24")]
        get
        {
            // Reimplemented token=0x0601782C nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._imageLoader;
        }
    }

    [Token(Token = "0x17003B7B")]
    private ItemContext EFT_002EUI_002EQuests_002EIChaptersViewController_002ESourceContext
    {
        [Token(Token = "0x601782D")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010", Slot = "26")]
        get
        {
            // Reimplemented token=0x0601782D nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sourceContext;
        }
    }

    [Token(Token = "0x17003B7C")]
    private bool EFT_002EUI_002EQuests_002EIChaptersViewController_002EShowUnread
    {
        [Token(Token = "0x6017837")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450", Slot = "25")]
        get
        {
            // Reimplemented token=0x06017837 nativeRVA=0x777450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._showUnread;
        }
    }

    [Token(Token = "0x17003B7D")]
    private InventoryScreen.InventoryScreenController EFT_002EUI_002EQuests_002EIChaptersViewController_002EScreenController
    {
        [Token(Token = "0x6017838")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0", Slot = "27")]
        get
        {
            // Reimplemented token=0x06017838 nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._screenController;
        }
    }

    [Token(Token = "0x601782E")]
    [Address(RVA = "0x17D1D20", Offset = "0x17D0720", VA = "0x1817D1D20")]
    public void Show(
        QuestController questController,
        InventoryController itemController,
        IImageLoader imageLoader,
        bool showUnread,
        InventoryScreen.InventoryScreenController screenController,
        ItemContext sourceContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601782E token=0x601782E RVA=0x17D1D20");
    }

    [Token(Token = "0x601782F")]
    [Address(RVA = "0x17D23F0", Offset = "0x17D0DF0", VA = "0x1817D23F0")]
    private void ExpandTasksHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601782F token=0x601782F RVA=0x17D23F0");
    }

    [Token(Token = "0x6017830")]
    [Address(RVA = "0x17D24B0", Offset = "0x17D0EB0", VA = "0x1817D24B0")]
    private void ExpandHistoryHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017830 token=0x6017830 RVA=0x17D24B0");
    }

    [Token(Token = "0x6017831")]
    [Address(RVA = "0x17D2500", Offset = "0x17D0F00", VA = "0x1817D2500")]
    private void ShowHistory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017831 token=0x6017831 RVA=0x17D2500");
    }

    [Token(Token = "0x6017832")]
    [Address(RVA = "0x17D2680", Offset = "0x17D1080", VA = "0x1817D2680")]
    private void ReadAllNotesHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017832 token=0x6017832 RVA=0x17D2680");
    }

    [Token(Token = "0x6017833")]
    [Address(RVA = "0x17D2A60", Offset = "0x17D1460", VA = "0x1817D2A60")]
    private void SelectFirstChapter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017833 token=0x6017833 RVA=0x17D2A60");
    }

    [Token(Token = "0x6017834")]
    [Address(RVA = "0x17D3540", Offset = "0x17D1F40", VA = "0x1817D3540")]
    private void SelectChapter(QuestChapter chapter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017834 token=0x6017834 RVA=0x17D3540");
    }

    [Token(Token = "0x6017835")]
    [Address(RVA = "0x17D3820", Offset = "0x17D2220", VA = "0x1817D3820")]
    private void TryReadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017835 token=0x6017835 RVA=0x17D3820");
    }

    [Token(Token = "0x6017836")]
    [Address(RVA = "0x17D3B80", Offset = "0x17D2580", VA = "0x1817D3B80", Slot = "28")]
    public void DialogStartHandler(DialogStartData dialogStartData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017836 token=0x6017836 RVA=0x17D3B80");
    }

    [Token(Token = "0x6017839")]
    [Address(RVA = "0x17D3C40", Offset = "0x17D2640", VA = "0x1817D3C40", Slot = "29")]
    private bool EFT_002EUI_002EQuests_002EIChaptersViewController_002EIsConditionRead(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017839 token=0x6017839 RVA=0x17D3C40");
    }

    [Token(Token = "0x601783A")]
    [Address(RVA = "0x17D3CD0", Offset = "0x17D26D0", VA = "0x1817D3CD0", Slot = "30")]
    public bool IsQuestNoteRead(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601783A token=0x601783A RVA=0x17D3CD0");
    }

    [Token(Token = "0x601783B")]
    [Address(RVA = "0x17D3D10", Offset = "0x17D2710", VA = "0x1817D3D10", Slot = "31")]
    public bool IsLinkedItemRead(QuestNoteLinkItemBase linkedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601783B token=0x601783B RVA=0x17D3D10");
    }

    [Token(Token = "0x601783C")]
    [Address(RVA = "0x17D3DA0", Offset = "0x17D27A0", VA = "0x1817D3DA0", Slot = "32")]
    private void EFT_002EUI_002EQuests_002EIChaptersViewController_002ESelectChapter(QuestChapter chapter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601783C token=0x601783C RVA=0x17D3DA0");
    }

    [Token(Token = "0x601783D")]
    [Address(RVA = "0x17D3DB0", Offset = "0x17D27B0", VA = "0x1817D3DB0", Slot = "33")]
    private void EFT_002EUI_002EQuests_002EIChaptersViewController_002EReadChapterConditions(
        QuestChapter chapter,
        ReadChapterConditionsOperation.EChapterConditionType type
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601783D token=0x601783D RVA=0x17D3DB0");
    }

    [Token(Token = "0x601783E")]
    [Address(RVA = "0x17D3F50", Offset = "0x17D2950", VA = "0x1817D3F50", Slot = "34")]
    public void ReadQuestNote(QuestNote note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601783E token=0x601783E RVA=0x17D3F50");
    }

    [Token(Token = "0x601783F")]
    [Address(RVA = "0x17D40C0", Offset = "0x17D2AC0", VA = "0x1817D40C0", Slot = "35")]
    public void ReadQuestNoteLink(QuestNoteLinkItemBase link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601783F token=0x601783F RVA=0x17D40C0");
    }

    [Token(Token = "0x6017840")]
    [Address(RVA = "0x17D4230", Offset = "0x17D2C30", VA = "0x1817D4230")]
    public MainQuestTabView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017840 token=0x6017840 RVA=0x17D4230");
    }

    [Token(Token = "0x6017841")]
    [Address(RVA = "0x17D42E0", Offset = "0x17D2CE0", VA = "0x1817D42E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__37_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017841 token=0x6017841 RVA=0x17D42E0");
    }
}
