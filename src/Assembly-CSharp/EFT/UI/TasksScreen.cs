// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using CommonAssets.Scripts.Utilities;
using EFT.InventoryLogic;
using EFT.Notes;
using EFT.Quests;
using EFT.UI.DragAndDrop;
using EFT.UI.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B52")]
[Obfuscation(Exclude = true)]
public sealed class TasksScreen : UIElement
{
    [Token(Token = "0x2003B53")]
    public sealed class TasksTabController : UIElementTabController<TasksScreen>
    {
        [Token(Token = "0x4013253")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly InventoryController _inventoryController;

        [Token(Token = "0x4013254")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly QuestController _questController;

        [Token(Token = "0x4013255")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private readonly IEftSession _session;

        [Token(Token = "0x4013256")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly NotesManager _notesManager;

        [Token(Token = "0x4013257")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly InventoryScreen.InventoryScreenController _screenController;

        [Token(Token = "0x4013258")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private readonly ItemContext _sourceContext;

        [Token(Token = "0x601691C")]
        [Address(RVA = "0x168BD10", Offset = "0x168A710", VA = "0x18168BD10")]
        public TasksTabController(
            TasksScreen tasksTab,
            InventoryController inventoryController,
            QuestController questController,
            IEftSession session,
            NotesManager notesManager,
            InventoryScreen.InventoryScreenController screenController,
            ItemContext sourceContext
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601691C token=0x601691C RVA=0x168BD10");
        }

        [Token(Token = "0x601691D")]
        [Address(RVA = "0x168BFB0", Offset = "0x168A9B0", VA = "0x18168BFB0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601691D token=0x601691D RVA=0x168BFB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B54")]
    [CompilerGenerated]
    private struct _003C_003CStartAddNote_003Eg__AddNote_007C66_1_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4013259")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401325A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401325B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TasksScreen _003C_003E4__this;

        [Token(Token = "0x401325C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string text;

        [Token(Token = "0x401325D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Locker<NotesManager> _003C_003E7__wrap1;

        [Token(Token = "0x401325E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Note _003Cnote_003E5__3;

        [Token(Token = "0x401325F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x601691E")]
        [Address(RVA = "0x168C000", Offset = "0x168AA00", VA = "0x18168C000", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601691E token=0x601691E RVA=0x168C000");
        }

        [Token(Token = "0x601691F")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601691F token=0x601691F RVA=0x9C8840");
        }
    }

    [Token(Token = "0x2003B55")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4013260")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Quest, bool> _003C0_003E__IsChapter;

        [Token(Token = "0x4013261")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Quest, bool> _003C1_003E__IsRegularQuest;

        [Token(Token = "0x4013262")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Quest, bool> _003C2_003E__IsDailyQuest;
    }

    [Serializable]
    [Token(Token = "0x2003B56")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013263")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013264")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<JournalNote, bool> _003C_003E9__71_0;

        [Token(Token = "0x6016920")]
        [Address(RVA = "0x168C820", Offset = "0x168B220", VA = "0x18168C820")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016920 token=0x6016920 RVA=0x168C820");
        }

        [Token(Token = "0x6016921")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016921 token=0x6016921 RVA=0x6C2000");
        }

        [Token(Token = "0x6016922")]
        [Address(RVA = "0x168C8C0", Offset = "0x168B2C0", VA = "0x18168C8C0")]
        internal bool _003COnSearchTextChanged_003Eb__71_0(JournalNote x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016922 token=0x6016922 RVA=0x168C8C0");
        }
    }

    [Token(Token = "0x2003B57")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x4013265")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TasksScreen _003C_003E4__this;

        [Token(Token = "0x4013266")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CanvasGroup canvasGroup;

        [Token(Token = "0x6016923")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016923 token=0x6016923 RVA=0x6C2000");
        }

        [Token(Token = "0x6016924")]
        [Address(RVA = "0x168C960", Offset = "0x168B360", VA = "0x18168C960")]
        internal void _003CShowCurrentTab_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016924 token=0x6016924 RVA=0x168C960");
        }

        [Token(Token = "0x6016925")]
        [Address(RVA = "0x168CA10", Offset = "0x168B410", VA = "0x18168CA10")]
        internal void _003CShowCurrentTab_003Eg__QuestAddedHandler_007C1(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016925 token=0x6016925 RVA=0x168CA10");
        }

        [Token(Token = "0x6016926")]
        [Address(RVA = "0x168CBA0", Offset = "0x168B5A0", VA = "0x18168CBA0")]
        internal void _003CShowCurrentTab_003Eb__2(bool show)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016926 token=0x6016926 RVA=0x168CBA0");
        }

        [Token(Token = "0x6016927")]
        [Address(RVA = "0x168CC40", Offset = "0x168B640", VA = "0x18168CC40")]
        internal void _003CShowCurrentTab_003Eb__3(bool show)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016927 token=0x6016927 RVA=0x168CC40");
        }

        [Token(Token = "0x6016928")]
        [Address(RVA = "0x168CCE0", Offset = "0x168B6E0", VA = "0x18168CCE0")]
        internal void _003CShowCurrentTab_003Eb__4(bool show)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016928 token=0x6016928 RVA=0x168CCE0");
        }
    }

    [Token(Token = "0x2003B58")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass68_0
    {
        [Token(Token = "0x4013267")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Note note;

        [Token(Token = "0x6016929")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass68_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016929 token=0x6016929 RVA=0x6C2000");
        }

        [Token(Token = "0x601692A")]
        [Address(RVA = "0x168CD80", Offset = "0x168B780", VA = "0x18168CD80")]
        internal bool _003CGetNoteView_003Eb__0(JournalNote journalNote)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601692A token=0x601692A RVA=0x168CD80");
        }
    }

    [Token(Token = "0x2003B59")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass69_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003B5A")]
        private struct _003C_003CStartEditNote_003Eg__EditNote_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x401326A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401326B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x401326C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass69_0 _003C_003E4__this;

            [Token(Token = "0x401326D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public string text;

            [Token(Token = "0x401326E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private Locker<NotesManager> _003C_003E7__wrap1;

            [Token(Token = "0x401326F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x601692E")]
            [Address(RVA = "0x168D010", Offset = "0x168BA10", VA = "0x18168D010", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601692E token=0x601692E RVA=0x168D010");
            }

            [Token(Token = "0x601692F")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601692F token=0x601692F RVA=0x9C8840");
            }
        }

        [Token(Token = "0x4013268")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TasksScreen _003C_003E4__this;

        [Token(Token = "0x4013269")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Note note;

        [Token(Token = "0x601692B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass69_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601692B token=0x601692B RVA=0x6C2000");
        }

        [Token(Token = "0x601692C")]
        [Address(RVA = "0x168CDB0", Offset = "0x168B7B0", VA = "0x18168CDB0")]
        internal void _003CStartEditNote_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601692C token=0x601692C RVA=0x168CDB0");
        }

        [Token(Token = "0x601692D")]
        [Address(RVA = "0x168CDF0", Offset = "0x168B7F0", VA = "0x18168CDF0")]
        [AsyncStateMachine(typeof(_003C_003CStartEditNote_003Eg__EditNote_007C1_003Ed))]
        internal void _003CStartEditNote_003Eg__EditNote_007C1(string text)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601692D token=0x601692D RVA=0x168CDF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B5B")]
    [CompilerGenerated]
    private struct _003CDestroyNote_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x4013270")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013271")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013272")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TasksScreen _003C_003E4__this;

        [Token(Token = "0x4013273")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Note note;

        [Token(Token = "0x4013274")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Locker<NotesManager> _003C_003E7__wrap1;

        [Token(Token = "0x4013275")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6016930")]
        [Address(RVA = "0x168D7B0", Offset = "0x168C1B0", VA = "0x18168D7B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016930 token=0x6016930 RVA=0x168D7B0");
        }

        [Token(Token = "0x6016931")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016931 token=0x6016931 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x4013225")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private UIAnimatedToggleSpawner _mainQuestToggleSpawner;

    [Token(Token = "0x4013226")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private UIAnimatedToggleSpawner _defaultQuestsToggleSpawner;

    [Token(Token = "0x4013227")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private UIAnimatedToggleSpawner _dailyQuestsToggleSpawner;

    [Token(Token = "0x4013228")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private HoverTooltipArea _mainQuestTooltip;

    [Token(Token = "0x4013229")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private UIAnimatedToggleSpawner _notesToggleSpawner;

    [Token(Token = "0x401322A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private UIAnimatedToggleSpawner _questItemsToggleSpawner;

    [Token(Token = "0x401322B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _inventoryBlocker;

    [Token(Token = "0x401322C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _notesPart;

    [Token(Token = "0x401322D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _questItemsPart;

    [Token(Token = "0x401322E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TasksPanel _tasksPanel;

    [Token(Token = "0x401322F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MainQuestTabView _mainQuestView;

    [Token(Token = "0x4013230")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private NoteWindow _noteWindow;

    [Token(Token = "0x4013231")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _notesIsBusySpinner;

    [Token(Token = "0x4013232")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CanvasGroup _notesCanvasGroup;

    [Token(Token = "0x4013233")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private JournalNote _noteTemplate;

    [Token(Token = "0x4013234")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private RectTransform _notesContent;

    [Token(Token = "0x4013235")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private DefaultUIButton _addNoteButton;

    [Token(Token = "0x4013236")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4013237")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    [Space]
    private GridView _questRaidGrid;

    [Token(Token = "0x4013238")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GridView _questStashGrid;

    [Token(Token = "0x4013239")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CanvasGroup _transferCanvasGroup;

    [Token(Token = "0x401323A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private DefaultUIButton _transferButtonSpawner;

    [Token(Token = "0x401323B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Image _transferIcon;

    [Token(Token = "0x401323C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Sprite _downTransferSprite;

    [Token(Token = "0x401323D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private Sprite _upTransferSprite;

    [Token(Token = "0x401323E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Image _warningImage;

    [Token(Token = "0x401323F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private GameObject _noActiveTasksObject;

    [Token(Token = "0x4013240")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private TextMeshProUGUI _notesCounter;

    [Token(Token = "0x4013241")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private TMP_InputField _searchField;

    [Token(Token = "0x4013242")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private MainQuestUnreadWarning _mainUnreadWarning;

    [Token(Token = "0x4013243")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private TasksFilterInput _questSearchInputField;

    [Token(Token = "0x4013244")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action m_OnBackButtonClick;

    [Token(Token = "0x4013245")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4013246")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static Action<QuestItemView> OnQuestItemSelected;

    [Token(Token = "0x4013247")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private QuestItemView _selectedItemView;

    [Token(Token = "0x4013248")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013249")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private NotesManager _notesManager;

    [Token(Token = "0x401324A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private readonly List<JournalNote> _notes;

    [Token(Token = "0x401324B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private CompoundItem _questRaidItem;

    [Token(Token = "0x401324C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private CompoundItem _questStashItem;

    [Token(Token = "0x401324D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private IEftSession _session;

    [Token(Token = "0x401324E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private QuestController _questController;

    [Token(Token = "0x401324F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private Func<Quest, bool> _questsAdditionalFilter;

    [Token(Token = "0x4013250")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private bool _isInventoryBlocked;

    [Token(Token = "0x4013251")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private ItemContext _sourceContext;

    [Token(Token = "0x4013252")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private InventoryScreen.InventoryScreenController _screenController;

    [Token(Token = "0x170039B9")]
    private bool IsInRaid
    {
        [Token(Token = "0x60168FA")]
        [Address(RVA = "0x1686890", Offset = "0x1685290", VA = "0x181686890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168FA token=0x60168FA RVA=0x1686890"); }
    }

    [Token(Token = "0x170039BA")]
    private bool CanTransferQuestItems
    {
        [Token(Token = "0x60168FB")]
        [Address(RVA = "0x16868D0", Offset = "0x16852D0", VA = "0x1816868D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168FB token=0x60168FB RVA=0x16868D0"); }
    }

    [Token(Token = "0x170039BB")]
    private bool SelectedItemInRaidStash
    {
        [Token(Token = "0x60168FC")]
        [Address(RVA = "0x1686930", Offset = "0x1685330", VA = "0x181686930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168FC token=0x60168FC RVA=0x1686930"); }
    }

    [Token(Token = "0x170039BC")]
    private string RaidQuestWarningText
    {
        [Token(Token = "0x60168FD")]
        [Address(RVA = "0x1686A70", Offset = "0x1685470", VA = "0x181686A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168FD token=0x60168FD RVA=0x1686A70"); }
    }

    [Token(Token = "0x14000486")]
    public event Action OnBackButtonClick
    {
        [Token(Token = "0x60168F8")]
        [Address(RVA = "0x1686690", Offset = "0x1685090", VA = "0x181686690")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168F8 token=0x60168F8 RVA=0x1686690"); }
        [Token(Token = "0x60168F9")]
        [Address(RVA = "0x1686790", Offset = "0x1685190", VA = "0x181686790")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168F9 token=0x60168F9 RVA=0x1686790"); }
    }

    [Token(Token = "0x60168FE")]
    [Address(RVA = "0x1686B70", Offset = "0x1685570", VA = "0x181686B70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168FE token=0x60168FE RVA=0x1686B70");
    }

    [Token(Token = "0x60168FF")]
    [Address(RVA = "0x1686F70", Offset = "0x1685970", VA = "0x181686F70")]
    private void Show(
        InventoryController inventoryController,
        QuestController questController,
        IEftSession session,
        NotesManager notesManager,
        InventoryScreen.InventoryScreenController screenController,
        ItemContext sourceContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168FF token=0x60168FF RVA=0x1686F70");
    }

    [Token(Token = "0x6016900")]
    [Address(RVA = "0x1687DD0", Offset = "0x16867D0", VA = "0x181687DD0")]
    private void ShowCurrentTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016900 token=0x6016900 RVA=0x1687DD0");
    }

    [Token(Token = "0x6016901")]
    [Address(RVA = "0x1688A00", Offset = "0x1687400", VA = "0x181688A00")]
    private void ShowMainQuests(bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016901 token=0x6016901 RVA=0x1688A00");
    }

    [Token(Token = "0x6016902")]
    [Address(RVA = "0x1688D80", Offset = "0x1687780", VA = "0x181688D80")]
    private void ShowSideQuests(bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016902 token=0x6016902 RVA=0x1688D80");
    }

    [Token(Token = "0x6016903")]
    [Address(RVA = "0x1689120", Offset = "0x1687B20", VA = "0x181689120")]
    private void ShowDailyQuests(bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016903 token=0x6016903 RVA=0x1689120");
    }

    [Token(Token = "0x6016904")]
    [Address(RVA = "0x16894C0", Offset = "0x1687EC0", VA = "0x1816894C0")]
    private void QuestItemSelectedHandler([CanBeNull] QuestItemView itemView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016904 token=0x6016904 RVA=0x16894C0");
    }

    [Token(Token = "0x6016905")]
    [Address(RVA = "0x1689920", Offset = "0x1688320", VA = "0x181689920")]
    private void CreateNotes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016905 token=0x6016905 RVA=0x1689920");
    }

    [Token(Token = "0x6016906")]
    [Address(RVA = "0x1689B20", Offset = "0x1688520", VA = "0x181689B20")]
    private void CleanNotes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016906 token=0x6016906 RVA=0x1689B20");
    }

    [Token(Token = "0x6016907")]
    [Address(RVA = "0x1689E00", Offset = "0x1688800", VA = "0x181689E00")]
    private void StartAddNote()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016907 token=0x6016907 RVA=0x1689E00");
    }

    [Token(Token = "0x6016908")]
    [Address(RVA = "0x1689EF0", Offset = "0x16888F0", VA = "0x181689EF0")]
    private void CreateNote(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016908 token=0x6016908 RVA=0x1689EF0");
    }

    [Token(Token = "0x6016909")]
    [Address(RVA = "0x168A210", Offset = "0x1688C10", VA = "0x18168A210")]
    [CanBeNull]
    private JournalNote GetNoteView(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016909 token=0x6016909 RVA=0x168A210");
    }

    [Token(Token = "0x601690A")]
    [Address(RVA = "0x168A340", Offset = "0x1688D40", VA = "0x18168A340")]
    private void StartEditNote(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601690A token=0x601690A RVA=0x168A340");
    }

    [Token(Token = "0x601690B")]
    [Address(RVA = "0x168A540", Offset = "0x1688F40", VA = "0x18168A540")]
    [AsyncStateMachine(typeof(_003CDestroyNote_003Ed__70))]
    private void DestroyNote(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601690B token=0x601690B RVA=0x168A540");
    }

    [Token(Token = "0x601690C")]
    [Address(RVA = "0x168A760", Offset = "0x1689160", VA = "0x18168A760")]
    private void OnSearchTextChanged(string newText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601690C token=0x601690C RVA=0x168A760");
    }

    [Token(Token = "0x601690D")]
    [Address(RVA = "0x168AF70", Offset = "0x1689970", VA = "0x18168AF70")]
    private static bool IsChapter(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601690D token=0x601690D RVA=0x168AF70");
    }

    [Token(Token = "0x601690E")]
    [Address(RVA = "0x168AFC0", Offset = "0x16899C0", VA = "0x18168AFC0")]
    public static bool IsRegularQuest(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601690E token=0x601690E RVA=0x168AFC0");
    }

    [Token(Token = "0x601690F")]
    [Address(RVA = "0x168B060", Offset = "0x1689A60", VA = "0x18168B060")]
    public static bool IsDailyQuest(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601690F token=0x601690F RVA=0x168B060");
    }

    [Token(Token = "0x6016910")]
    [Address(RVA = "0x168B0B0", Offset = "0x1689AB0", VA = "0x18168B0B0")]
    public TasksScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016910 token=0x6016910 RVA=0x168B0B0");
    }

    [Token(Token = "0x6016911")]
    [Address(RVA = "0x168B180", Offset = "0x1689B80", VA = "0x18168B180")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__57_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016911 token=0x6016911 RVA=0x168B180");
    }

    [Token(Token = "0x6016912")]
    [Address(RVA = "0x168B1D0", Offset = "0x1689BD0", VA = "0x18168B1D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__57_1(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016912 token=0x6016912 RVA=0x168B1D0");
    }

    [Token(Token = "0x6016913")]
    [Address(RVA = "0x168B220", Offset = "0x1689C20", VA = "0x18168B220")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__57_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016913 token=0x6016913 RVA=0x168B220");
    }

    [Token(Token = "0x6016914")]
    [Address(RVA = "0x168B240", Offset = "0x1689C40", VA = "0x18168B240")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__57_3(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016914 token=0x6016914 RVA=0x168B240");
    }

    [Token(Token = "0x6016915")]
    [Address(RVA = "0x168B390", Offset = "0x1689D90", VA = "0x18168B390")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__57_4(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016915 token=0x6016915 RVA=0x168B390");
    }

    [Token(Token = "0x6016916")]
    [Address(RVA = "0x168B3C0", Offset = "0x1689DC0", VA = "0x18168B3C0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__57_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016916 token=0x6016916 RVA=0x168B3C0");
    }

    [Token(Token = "0x6016917")]
    [Address(RVA = "0x168B650", Offset = "0x168A050", VA = "0x18168B650")]
    [CompilerGenerated]
    private void _003CShow_003Eb__58_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016917 token=0x6016917 RVA=0x168B650");
    }

    [Token(Token = "0x6016918")]
    [Address(RVA = "0x168B7D0", Offset = "0x168A1D0", VA = "0x18168B7D0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__58_1(bool newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016918 token=0x6016918 RVA=0x168B7D0");
    }

    [Token(Token = "0x6016919")]
    [Address(RVA = "0x168BA70", Offset = "0x168A470", VA = "0x18168BA70")]
    [CompilerGenerated]
    internal static void _003CShowCurrentTab_003Eg__ShowTab_007C59_5(bool show, Action<bool> showMethod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016919 token=0x6016919 RVA=0x168BA70");
    }

    [Token(Token = "0x601691A")]
    [Address(RVA = "0x168BAA0", Offset = "0x168A4A0", VA = "0x18168BAA0")]
    [CompilerGenerated]
    private void _003CStartAddNote_003Eb__66_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601691A token=0x601691A RVA=0x168BAA0");
    }

    [Token(Token = "0x601691B")]
    [Address(RVA = "0x168BAE0", Offset = "0x168A4E0", VA = "0x18168BAE0")]
    [AsyncStateMachine(typeof(_003C_003CStartAddNote_003Eg__AddNote_007C66_1_003Ed))]
    [CompilerGenerated]
    private void _003CStartAddNote_003Eg__AddNote_007C66_1(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601691B token=0x601691B RVA=0x168BAE0");
    }
}
