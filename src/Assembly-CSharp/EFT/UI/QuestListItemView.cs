// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B8C")]
[Obfuscation(Exclude = true)]
public class QuestListItemView : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B8D")]
    [CompilerGenerated]
    private struct _003CUpdateTimer_003Ed__44 : IAsyncStateMachine
    {
        [Token(Token = "0x4013377")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013378")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013379")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestListItemView _003C_003E4__this;

        [Token(Token = "0x401337A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x401337B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016AA0")]
        [Address(RVA = "0x16A59F0", Offset = "0x16A43F0", VA = "0x1816A59F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA0 token=0x6016AA0 RVA=0x16A59F0");
        }

        [Token(Token = "0x6016AA1")]
        [Address(RVA = "0x16A5D90", Offset = "0x16A4790", VA = "0x1816A5D90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AA1 token=0x6016AA1 RVA=0x16A5D90");
        }
    }

    [Token(Token = "0x401335D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Button _questButton;

    [Token(Token = "0x401335E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _typeIcon;

    [Token(Token = "0x401335F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _title;

    [Token(Token = "0x4013360")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _starIcon;

    [Token(Token = "0x4013361")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _statusIcon;

    [Token(Token = "0x4013362")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private HoverTooltipArea _statusTooltip;

    [Token(Token = "0x4013363")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Sprite _handoverStatusSprite;

    [Token(Token = "0x4013364")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Sprite _newStatusSprite;

    [Token(Token = "0x4013365")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Sprite _lockedStatusSprite;

    [Token(Token = "0x4013366")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Sprite _readyToFinishStatusSprite;

    [Token(Token = "0x4013367")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CustomTextMeshProUGUI _timer;

    [Token(Token = "0x4013368")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _timerIcon;

    [Token(Token = "0x4013369")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _selectedIcon;

    [Token(Token = "0x401336A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x401336B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _dailyBackground;

    [Token(Token = "0x401336C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Image _scavBackground;

    [Token(Token = "0x401336D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private ColorMap _backColors;

    [Token(Token = "0x401336E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private ColorMap _scavBackColors;

    [Token(Token = "0x401336F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private ColorMap _textColors;

    [Token(Token = "0x4013370")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public Quest Quest;

    [Token(Token = "0x4013371")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Action<QuestListItemView> _onSelect;

    [Token(Token = "0x4013372")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private QuestController _questController;

    [Token(Token = "0x4013373")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private Action m_ViewChanged;

    [Token(Token = "0x4013374")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private bool _isSelected;

    [Token(Token = "0x4013375")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private IEnumerator _timerWorker;

    [Token(Token = "0x4013376")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private CancellationTokenSource _timerCancellation;

    [Token(Token = "0x170039E2")]
    public Color BackgroundColor
    {
        [Token(Token = "0x6016A8B")]
        [Address(RVA = "0x16A3550", Offset = "0x16A1F50", VA = "0x1816A3550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A8B token=0x6016A8B RVA=0x16A3550"); }
    }

    [Token(Token = "0x170039E3")]
    public bool IsSelected
    {
        [Token(Token = "0x6016A8C")]
        [Address(RVA = "0x16A35A0", Offset = "0x16A1FA0", VA = "0x1816A35A0")]
        get
        {
            // Reimplemented token=0x06016A8C nativeRVA=0x16A35A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isSelected;
        }
    }

    [Token(Token = "0x1400048A")]
    public event Action ViewChanged
    {
        [Token(Token = "0x6016A89")]
        [Address(RVA = "0x16A3350", Offset = "0x16A1D50", VA = "0x1816A3350")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A89 token=0x6016A89 RVA=0x16A3350"); }
        [Token(Token = "0x6016A8A")]
        [Address(RVA = "0x16A3450", Offset = "0x16A1E50", VA = "0x1816A3450")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A8A token=0x6016A8A RVA=0x16A3450"); }
    }

    [Token(Token = "0x6016A8D")]
    [Address(RVA = "0x16A35B0", Offset = "0x16A1FB0", VA = "0x1816A35B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A8D token=0x6016A8D RVA=0x16A35B0");
    }

    [Token(Token = "0x6016A8E")]
    [Address(RVA = "0x16A3660", Offset = "0x16A2060", VA = "0x1816A3660")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A8E token=0x6016A8E RVA=0x16A3660");
    }

    [Token(Token = "0x6016A8F")]
    [Address(RVA = "0x16A3680", Offset = "0x16A2080", VA = "0x1816A3680")]
    public void Init(Quest quest, Action<QuestListItemView> onSelect, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A8F token=0x6016A8F RVA=0x16A3680");
    }

    [Token(Token = "0x6016A90")]
    [Address(RVA = "0x16A3810", Offset = "0x16A2210", VA = "0x1816A3810")]
    private void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A90 token=0x6016A90 RVA=0x16A3810");
    }

    [Token(Token = "0x6016A91")]
    [Address(RVA = "0x16A42C0", Offset = "0x16A2CC0", VA = "0x1816A42C0")]
    public void RefreshStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A91 token=0x6016A91 RVA=0x16A42C0");
    }

    [Token(Token = "0x6016A92")]
    [Address(RVA = "0x16A4520", Offset = "0x16A2F20", VA = "0x1816A4520")]
    private void SubscribeToQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A92 token=0x6016A92 RVA=0x16A4520");
    }

    [Token(Token = "0x6016A93")]
    [Address(RVA = "0x16A4990", Offset = "0x16A3390", VA = "0x1816A4990")]
    private void UnsubscribeFromQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A93 token=0x6016A93 RVA=0x16A4990");
    }

    [Token(Token = "0x6016A94")]
    [Address(RVA = "0x16A4E00", Offset = "0x16A3800", VA = "0x1816A4E00")]
    private void OnHandoverConditionChanged(ConditionProgressChecker _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A94 token=0x6016A94 RVA=0x16A4E00");
    }

    [Token(Token = "0x6016A95")]
    [Address(RVA = "0x16A4E10", Offset = "0x16A3810", VA = "0x1816A4E10")]
    private void PrepareTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A95 token=0x6016A95 RVA=0x16A4E10");
    }

    [Token(Token = "0x6016A96")]
    [Address(RVA = "0x16A4F70", Offset = "0x16A3970", VA = "0x1816A4F70")]
    private void UpdateDailyView(DailyQuest daily, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A96 token=0x6016A96 RVA=0x16A4F70");
    }

    [Token(Token = "0x6016A97")]
    [Address(RVA = "0x16A52C0", Offset = "0x16A3CC0", VA = "0x1816A52C0")]
    public void SetSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A97 token=0x6016A97 RVA=0x16A52C0");
    }

    [Token(Token = "0x6016A98")]
    [Address(RVA = "0x16A52D0", Offset = "0x16A3CD0", VA = "0x1816A52D0")]
    private void OnQuestStatusChanged(Quest quest, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A98 token=0x6016A98 RVA=0x16A52D0");
    }

    [Token(Token = "0x6016A99")]
    [Address(RVA = "0x16A52E0", Offset = "0x16A3CE0", VA = "0x1816A52E0")]
    [AsyncStateMachine(typeof(_003CUpdateTimer_003Ed__44))]
    private Task UpdateTimer(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A99 token=0x6016A99 RVA=0x16A52E0");
    }

    [Token(Token = "0x6016A9A")]
    [Address(RVA = "0x16A54E0", Offset = "0x16A3EE0", VA = "0x1816A54E0")]
    private bool HandleDailyTimer(DailyQuest dailyQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A9A token=0x6016A9A RVA=0x16A54E0");
    }

    [Token(Token = "0x6016A9B")]
    [Address(RVA = "0x16A5730", Offset = "0x16A4130", VA = "0x1816A5730")]
    private bool HandleDefaultTimer(int timeToFail)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A9B token=0x6016A9B RVA=0x16A5730");
    }

    [Token(Token = "0x6016A9C")]
    [Address(RVA = "0x16A5850", Offset = "0x16A4250", VA = "0x1816A5850")]
    private void StopTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A9C token=0x6016A9C RVA=0x16A5850");
    }

    [Token(Token = "0x6016A9D")]
    [Address(RVA = "0x16A58F0", Offset = "0x16A42F0", VA = "0x1816A58F0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A9D token=0x6016A9D RVA=0x16A58F0");
    }

    [Token(Token = "0x6016A9E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public QuestListItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A9E token=0x6016A9E RVA=0xBD6320");
    }

    [Token(Token = "0x6016A9F")]
    [Address(RVA = "0x16A5950", Offset = "0x16A4350", VA = "0x1816A5950")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A9F token=0x6016A9F RVA=0x16A5950");
    }
}
