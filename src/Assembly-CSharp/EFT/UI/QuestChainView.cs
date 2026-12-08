// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B86")]
public sealed class QuestChainView : UIElement
{
    [Token(Token = "0x2003B87")]
    [CompilerGenerated]
    private sealed class _003CGetChainListQuests_003Ed__36 : IEnumerable<Quest>, IEnumerable, IEnumerator<Quest>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401334A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401334B")]
        [FieldOffset(Offset = "0x18")]
        private Quest _003C_003E2__current;

        [Token(Token = "0x401334C")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x401334D")]
        [FieldOffset(Offset = "0x28")]
        public QuestChainView _003C_003E4__this;

        [Token(Token = "0x401334E")]
        [FieldOffset(Offset = "0x30")]
        private Quest _003CcurrentQuest_003E5__2;

        [Token(Token = "0x401334F")]
        [FieldOffset(Offset = "0x38")]
        private IEnumerator<Quest> _003C_003E7__wrap2;

        [Token(Token = "0x170039D7")]
        private Quest System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EQuests_002EQuest_003E_002ECurrent
        {
            [Token(Token = "0x6016A65")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A65 token=0x6016A65 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170039D8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016A67")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A67 token=0x6016A67 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016A61")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetChainListQuests_003Ed__36(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A61 token=0x6016A61 RVA=0x76B320");
        }

        [Token(Token = "0x6016A62")]
        [Address(RVA = "0x16A2440", Offset = "0x16A0E40", VA = "0x1816A2440", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A62 token=0x6016A62 RVA=0x16A2440");
        }

        [Token(Token = "0x6016A63")]
        [Address(RVA = "0x16A2510", Offset = "0x16A0F10", VA = "0x1816A2510", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A63 token=0x6016A63 RVA=0x16A2510");
        }

        [Token(Token = "0x6016A64")]
        [Address(RVA = "0x16A28E0", Offset = "0x16A12E0", VA = "0x1816A28E0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A64 token=0x6016A64 RVA=0x16A28E0");
        }

        [Token(Token = "0x6016A66")]
        [Address(RVA = "0x16A2940", Offset = "0x16A1340", VA = "0x1816A2940", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A66 token=0x6016A66 RVA=0x16A2940");
        }

        [Token(Token = "0x6016A68")]
        [Address(RVA = "0x16A2980", Offset = "0x16A1380", VA = "0x1816A2980", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Quest> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EQuests_002EQuest_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A68 token=0x6016A68 RVA=0x16A2980");
        }

        [Token(Token = "0x6016A69")]
        [Address(RVA = "0x16A2980", Offset = "0x16A1380", VA = "0x1816A2980", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A69 token=0x6016A69 RVA=0x16A2980");
        }
    }

    [Token(Token = "0x2003B88")]
    [CompilerGenerated]
    private sealed class _003CGetQuestViews_003Ed__29
        : IEnumerable<QuestListItemView>,
            IEnumerable,
            IEnumerator<QuestListItemView>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4013350")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013351")]
        [FieldOffset(Offset = "0x18")]
        private QuestListItemView _003C_003E2__current;

        [Token(Token = "0x4013352")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4013353")]
        [FieldOffset(Offset = "0x28")]
        public QuestChainView _003C_003E4__this;

        [Token(Token = "0x4013354")]
        [FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x170039D9")]
        private QuestListItemView System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EUI_002EQuestListItemView_003E_002ECurrent
        {
            [Token(Token = "0x6016A6D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A6D token=0x6016A6D RVA=0x765DD0"); }
        }

        [Token(Token = "0x170039DA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016A6F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A6F token=0x6016A6F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016A6A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetQuestViews_003Ed__29(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A6A token=0x6016A6A RVA=0x76B320");
        }

        [Token(Token = "0x6016A6B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A6B token=0x6016A6B RVA=0x6C2000");
        }

        [Token(Token = "0x6016A6C")]
        [Address(RVA = "0x16A2A50", Offset = "0x16A1450", VA = "0x1816A2A50", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A6C token=0x6016A6C RVA=0x16A2A50");
        }

        [Token(Token = "0x6016A6E")]
        [Address(RVA = "0x16A2D00", Offset = "0x16A1700", VA = "0x1816A2D00", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A6E token=0x6016A6E RVA=0x16A2D00");
        }

        [Token(Token = "0x6016A70")]
        [Address(RVA = "0x16A2D40", Offset = "0x16A1740", VA = "0x1816A2D40", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<QuestListItemView> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EUI_002EQuestListItemView_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A70 token=0x6016A70 RVA=0x16A2D40");
        }

        [Token(Token = "0x6016A71")]
        [Address(RVA = "0x16A2D40", Offset = "0x16A1740", VA = "0x1816A2D40", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A71 token=0x6016A71 RVA=0x16A2D40");
        }
    }

    [Token(Token = "0x4013336")]
    private const float HISTORY_TOGGLE_DISABLED_ALPHA = 0.3f;

    [Token(Token = "0x4013337")]
    private const float HISTORY_TOGGLE_ENABLED_ALPHA = 1f;

    [Token(Token = "0x4013338")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private QuestListItemView _mainQuestView;

    [Token(Token = "0x4013339")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _historyToggle;

    [Token(Token = "0x401333A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _historyToggleCanvasGroup;

    [Token(Token = "0x401333B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _historyContainer;

    [Token(Token = "0x401333C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _arrowBackground;

    [Token(Token = "0x401333D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _arrowIcon;

    [Token(Token = "0x401333E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _arrowIconQuestSelectedColor;

    [Token(Token = "0x401333F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Color _arrowIconQuestDeselectedColor;

    [Token(Token = "0x4013340")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private float _arrowIconExpandedRotation;

    [Token(Token = "0x4013341")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private QuestListItemView _questListItemViewPrefab;

    [Token(Token = "0x4013342")]
    [FieldOffset(Offset = "0xD0")]
    private IReadOnlyList<Quest> _chain;

    [Token(Token = "0x4013343")]
    [FieldOffset(Offset = "0xD8")]
    private IReadOnlyList<EQuestStatus> _excludeFilter;

    [Token(Token = "0x4013344")]
    [FieldOffset(Offset = "0xE0")]
    private Action<QuestListItemView> _onQuestSelected;

    [Token(Token = "0x4013345")]
    [FieldOffset(Offset = "0xE8")]
    private QuestController _questController;

    [Token(Token = "0x4013346")]
    [FieldOffset(Offset = "0xF0")]
    private bool _historyExpanded;

    [Token(Token = "0x4013347")]
    [FieldOffset(Offset = "0xF1")]
    private bool _mainQuestViewIsSelected;

    [Token(Token = "0x4013348")]
    [FieldOffset(Offset = "0xF8")]
    private readonly List<QuestListItemView> _historyViews;

    [Token(Token = "0x4013349")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private string ChainId__BackingField;

    [Token(Token = "0x170039D6")]
    public string ChainId
    {
        [Token(Token = "0x6016A49")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016A49 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChainId__BackingField;
        }
        [Token(Token = "0x6016A4A")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A4A token=0x6016A4A RVA=0x723020"); }
    }

    [Token(Token = "0x6016A4B")]
    [Address(RVA = "0x169FAF0", Offset = "0x169E4F0", VA = "0x18169FAF0")]
    public void Show(
        string chainId,
        IReadOnlyList<Quest> chain,
        QuestListItemView questListItemViewPrefab,
        Action<QuestListItemView> onQuestSelected,
        QuestController questController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A4B token=0x6016A4B RVA=0x169FAF0");
    }

    [Token(Token = "0x6016A4C")]
    [Address(RVA = "0x169FFE0", Offset = "0x169E9E0", VA = "0x18169FFE0")]
    public void ApplyFilters(IReadOnlyList<EQuestStatus> excludeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A4C token=0x6016A4C RVA=0x169FFE0");
    }

    [Token(Token = "0x6016A4D")]
    [Address(RVA = "0x16A00E0", Offset = "0x169EAE0", VA = "0x1816A00E0")]
    public void UpdateChain(IReadOnlyList<Quest> chain, IReadOnlyList<EQuestStatus> excludeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A4D token=0x6016A4D RVA=0x16A00E0");
    }

    [Token(Token = "0x6016A4E")]
    [Address(RVA = "0x16A02B0", Offset = "0x169ECB0", VA = "0x1816A02B0")]
    public void SetHistoryExpanded(bool expanded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A4E token=0x6016A4E RVA=0x16A02B0");
    }

    [Token(Token = "0x6016A4F")]
    [Address(RVA = "0x16A02D0", Offset = "0x169ECD0", VA = "0x1816A02D0")]
    public bool TryGetQuestView(string questId, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A4F token=0x6016A4F RVA=0x16A02D0");
    }

    [Token(Token = "0x6016A50")]
    [Address(RVA = "0x16A0610", Offset = "0x169F010", VA = "0x1816A0610")]
    public bool TryRevealQuestView(string questId, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A50 token=0x6016A50 RVA=0x16A0610");
    }

    [Token(Token = "0x6016A51")]
    [Address(RVA = "0x16A0B40", Offset = "0x169F540", VA = "0x1816A0B40")]
    [IteratorStateMachine(typeof(_003CGetQuestViews_003Ed__29))]
    public IEnumerable<QuestListItemView> GetQuestViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A51 token=0x6016A51 RVA=0x16A0B40");
    }

    [Token(Token = "0x6016A52")]
    [Address(RVA = "0x16A0BF0", Offset = "0x169F5F0", VA = "0x1816A0BF0")]
    private void RefreshMainQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A52 token=0x6016A52 RVA=0x16A0BF0");
    }

    [Token(Token = "0x6016A53")]
    [Address(RVA = "0x16A0DB0", Offset = "0x169F7B0", VA = "0x1816A0DB0")]
    private void OnMainQuestViewChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A53 token=0x6016A53 RVA=0x16A0DB0");
    }

    [Token(Token = "0x6016A54")]
    [Address(RVA = "0x16A0F20", Offset = "0x169F920", VA = "0x1816A0F20")]
    private void SyncMainQuestSelectionArrowColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A54 token=0x6016A54 RVA=0x16A0F20");
    }

    [Token(Token = "0x6016A55")]
    [Address(RVA = "0x16A0F50", Offset = "0x169F950", VA = "0x1816A0F50")]
    private Quest GetCurrentQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A55 token=0x6016A55 RVA=0x16A0F50");
    }

    [Token(Token = "0x6016A56")]
    [Address(RVA = "0x16A0F70", Offset = "0x169F970", VA = "0x1816A0F70")]
    private void ToggleHistory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A56 token=0x6016A56 RVA=0x16A0F70");
    }

    [Token(Token = "0x6016A57")]
    [Address(RVA = "0x16A0FF0", Offset = "0x169F9F0", VA = "0x1816A0FF0")]
    private void SyncHistoryContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A57 token=0x6016A57 RVA=0x16A0FF0");
    }

    [Token(Token = "0x6016A58")]
    [Address(RVA = "0x16A12C0", Offset = "0x169FCC0", VA = "0x1816A12C0")]
    [IteratorStateMachine(typeof(_003CGetChainListQuests_003Ed__36))]
    private IEnumerable<Quest> GetChainListQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A58 token=0x6016A58 RVA=0x16A12C0");
    }

    [Token(Token = "0x6016A59")]
    [Address(RVA = "0x16A1370", Offset = "0x169FD70", VA = "0x1816A1370")]
    private void UpdateHistoryList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A59 token=0x6016A59 RVA=0x16A1370");
    }

    [Token(Token = "0x6016A5A")]
    [Address(RVA = "0x16A1680", Offset = "0x16A0080", VA = "0x1816A1680")]
    private void UpdateArrowIconColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A5A token=0x6016A5A RVA=0x16A1680");
    }

    [Token(Token = "0x6016A5B")]
    [Address(RVA = "0x16A17A0", Offset = "0x16A01A0", VA = "0x1816A17A0")]
    private void UpdateArrowIconRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A5B token=0x6016A5B RVA=0x16A17A0");
    }

    [Token(Token = "0x6016A5C")]
    [Address(RVA = "0x16A19C0", Offset = "0x16A03C0", VA = "0x1816A19C0")]
    private void ClearHistoryViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A5C token=0x6016A5C RVA=0x16A19C0");
    }

    [Token(Token = "0x6016A5D")]
    [Address(RVA = "0x16A1C60", Offset = "0x16A0660", VA = "0x1816A1C60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A5D token=0x6016A5D RVA=0x16A1C60");
    }

    [Token(Token = "0x6016A5E")]
    [Address(RVA = "0x16A1FB0", Offset = "0x16A09B0", VA = "0x1816A1FB0")]
    public QuestChainView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A5E token=0x6016A5E RVA=0x16A1FB0");
    }

    [Token(Token = "0x6016A5F")]
    [Address(RVA = "0x16A2200", Offset = "0x16A0C00", VA = "0x1816A2200")]
    [CompilerGenerated]
    private void _003CShow_003Eb__23_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A5F token=0x6016A5F RVA=0x16A2200");
    }

    [Token(Token = "0x6016A60")]
    [Address(RVA = "0x16A22D0", Offset = "0x16A0CD0", VA = "0x1816A22D0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__23_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A60 token=0x6016A60 RVA=0x16A22D0");
    }
}
