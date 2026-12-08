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

namespace EFT.UI;

[Token(Token = "0x2003B80")]
public sealed class QuestAccessoryChainGroupView : BaseQuestAccessoryGroupView
{
    [Serializable]
    [Token(Token = "0x2003B81")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013323")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013324")]
        [FieldOffset(Offset = "0x8")]
        public static Func<QuestChainDisplayData, string> _003C_003E9__18_0;

        [Token(Token = "0x4013325")]
        [FieldOffset(Offset = "0x10")]
        public static Func<QuestChainView, string> _003C_003E9__18_1;

        [Token(Token = "0x6016A25")]
        [Address(RVA = "0x169D740", Offset = "0x169C140", VA = "0x18169D740")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A25 token=0x6016A25 RVA=0x169D740");
        }

        [Token(Token = "0x6016A26")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A26 token=0x6016A26 RVA=0x6C2000");
        }

        [Token(Token = "0x6016A27")]
        [Address(RVA = "0x12044A0", Offset = "0x1202EA0", VA = "0x1812044A0")]
        internal string _003CSyncChainsList_003Eb__18_0(QuestChainDisplayData chain)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A27 token=0x6016A27 RVA=0x12044A0");
        }

        [Token(Token = "0x6016A28")]
        [Address(RVA = "0x169D7E0", Offset = "0x169C1E0", VA = "0x18169D7E0")]
        internal string _003CSyncChainsList_003Eb__18_1(QuestChainView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A28 token=0x6016A28 RVA=0x169D7E0");
        }
    }

    [Token(Token = "0x2003B82")]
    [CompilerGenerated]
    private sealed class _003CGetQuestViews_003Ed__17
        : IEnumerable<QuestListItemView>,
            IEnumerable,
            IEnumerator<QuestListItemView>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4013326")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013327")]
        [FieldOffset(Offset = "0x18")]
        private QuestListItemView _003C_003E2__current;

        [Token(Token = "0x4013328")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4013329")]
        [FieldOffset(Offset = "0x28")]
        public QuestAccessoryChainGroupView _003C_003E4__this;

        [Token(Token = "0x401332A")]
        [FieldOffset(Offset = "0x30")]
        private List<QuestChainView>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x401332B")]
        [FieldOffset(Offset = "0x48")]
        private IEnumerator<QuestListItemView> _003C_003E7__wrap2;

        [Token(Token = "0x170039D1")]
        private QuestListItemView System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EUI_002EQuestListItemView_003E_002ECurrent
        {
            [Token(Token = "0x6016A2E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A2E token=0x6016A2E RVA=0x765DD0"); }
        }

        [Token(Token = "0x170039D2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016A30")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A30 token=0x6016A30 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016A29")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetQuestViews_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A29 token=0x6016A29 RVA=0x76B320");
        }

        [Token(Token = "0x6016A2A")]
        [Address(RVA = "0x169D800", Offset = "0x169C200", VA = "0x18169D800", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A2A token=0x6016A2A RVA=0x169D800");
        }

        [Token(Token = "0x6016A2B")]
        [Address(RVA = "0x169D9C0", Offset = "0x169C3C0", VA = "0x18169D9C0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A2B token=0x6016A2B RVA=0x169D9C0");
        }

        [Token(Token = "0x6016A2C")]
        [Address(RVA = "0x169DEF0", Offset = "0x169C8F0", VA = "0x18169DEF0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A2C token=0x6016A2C RVA=0x169DEF0");
        }

        [Token(Token = "0x6016A2D")]
        [Address(RVA = "0x169DF40", Offset = "0x169C940", VA = "0x18169DF40")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A2D token=0x6016A2D RVA=0x169DF40");
        }

        [Token(Token = "0x6016A2F")]
        [Address(RVA = "0x169DFA0", Offset = "0x169C9A0", VA = "0x18169DFA0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A2F token=0x6016A2F RVA=0x169DFA0");
        }

        [Token(Token = "0x6016A31")]
        [Address(RVA = "0x169DFE0", Offset = "0x169C9E0", VA = "0x18169DFE0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<QuestListItemView> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EUI_002EQuestListItemView_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A31 token=0x6016A31 RVA=0x169DFE0");
        }

        [Token(Token = "0x6016A32")]
        [Address(RVA = "0x169DFE0", Offset = "0x169C9E0", VA = "0x18169DFE0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A32 token=0x6016A32 RVA=0x169DFE0");
        }
    }

    [Token(Token = "0x401331D")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RectTransform _chainsContainer;

    [Token(Token = "0x401331E")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private QuestChainView _questChainViewPrefab;

    [Token(Token = "0x401331F")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private QuestListItemView _questListItemViewPrefab;

    [Token(Token = "0x4013320")]
    [FieldOffset(Offset = "0xF0")]
    private IReadOnlyList<QuestChainDisplayData> _chains;

    [Token(Token = "0x4013321")]
    [FieldOffset(Offset = "0xF8")]
    private readonly List<QuestChainView> _chainViews;

    [Token(Token = "0x4013322")]
    [FieldOffset(Offset = "0x100")]
    private readonly List<Quest> _questsForStatusIcons;

    [Token(Token = "0x170039D0")]
    protected override RectTransform _contentContainer
    {
        [Token(Token = "0x6016A17")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06016A17 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._chainsContainer;
        }
    }

    [Token(Token = "0x6016A18")]
    [Address(RVA = "0x169BE10", Offset = "0x169A810", VA = "0x18169BE10")]
    public void Show(IReadOnlyList<QuestChainDisplayData> chains)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A18 token=0x6016A18 RVA=0x169BE10");
    }

    [Token(Token = "0x6016A19")]
    [Address(RVA = "0x169BF10", Offset = "0x169A910", VA = "0x18169BF10", Slot = "22")]
    protected override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A19 token=0x6016A19 RVA=0x169BF10");
    }

    [Token(Token = "0x6016A1A")]
    [Address(RVA = "0x169C160", Offset = "0x169AB60", VA = "0x18169C160", Slot = "23")]
    public override void RefreshStatusIcons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A1A token=0x6016A1A RVA=0x169C160");
    }

    [Token(Token = "0x6016A1B")]
    [Address(RVA = "0x169C170", Offset = "0x169AB70", VA = "0x18169C170", Slot = "24")]
    protected override void SyncContentContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A1B token=0x6016A1B RVA=0x169C170");
    }

    [Token(Token = "0x6016A1C")]
    [Address(RVA = "0x169C270", Offset = "0x169AC70", VA = "0x18169C270", Slot = "25")]
    protected override void ClearContentViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A1C token=0x6016A1C RVA=0x169C270");
    }

    [Token(Token = "0x6016A1D")]
    [Address(RVA = "0x169C2C0", Offset = "0x169ACC0", VA = "0x18169C2C0", Slot = "26")]
    protected override void ResetContentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A1D token=0x6016A1D RVA=0x169C2C0");
    }

    [Token(Token = "0x6016A1E")]
    [Address(RVA = "0x169C3D0", Offset = "0x169ADD0", VA = "0x18169C3D0")]
    private IEnumerable<QuestChainDisplayData> GetDisplayableChains()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A1E token=0x6016A1E RVA=0x169C3D0");
    }

    [Token(Token = "0x6016A1F")]
    [Address(RVA = "0x169C470", Offset = "0x169AE70", VA = "0x18169C470")]
    public bool ContainsQuest(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A1F token=0x6016A1F RVA=0x169C470");
    }

    [Token(Token = "0x6016A20")]
    [Address(RVA = "0x169C680", Offset = "0x169B080", VA = "0x18169C680")]
    public bool TryGetQuestView(string questId, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A20 token=0x6016A20 RVA=0x169C680");
    }

    [Token(Token = "0x6016A21")]
    [Address(RVA = "0x169C7E0", Offset = "0x169B1E0", VA = "0x18169C7E0")]
    [IteratorStateMachine(typeof(_003CGetQuestViews_003Ed__17))]
    public IEnumerable<QuestListItemView> GetQuestViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A21 token=0x6016A21 RVA=0x169C7E0");
    }

    [Token(Token = "0x6016A22")]
    [Address(RVA = "0x169C890", Offset = "0x169B290", VA = "0x18169C890")]
    private void SyncChainsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A22 token=0x6016A22 RVA=0x169C890");
    }

    [Token(Token = "0x6016A23")]
    [Address(RVA = "0x169D4F0", Offset = "0x169BEF0", VA = "0x18169D4F0")]
    public QuestAccessoryChainGroupView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A23 token=0x6016A23 RVA=0x169D4F0");
    }

    [Token(Token = "0x6016A24")]
    [Address(RVA = "0x169D710", Offset = "0x169C110", VA = "0x18169D710")]
    [CompilerGenerated]
    private bool _003CGetDisplayableChains_003Eb__14_0(QuestChainDisplayData chain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A24 token=0x6016A24 RVA=0x169D710");
    }
}
