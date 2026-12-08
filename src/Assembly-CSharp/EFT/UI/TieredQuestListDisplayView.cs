// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BAA")]
public sealed class TieredQuestListDisplayView : BaseQuestListDisplayView
{
    [Serializable]
    [Token(Token = "0x2003BAB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401342E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401342F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Quest, bool> _003C_003E9__24_0;

        [Token(Token = "0x4013430")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Quest, bool> _003C_003E9__26_0;

        [Token(Token = "0x6016B61")]
        [Address(RVA = "0x16BAA70", Offset = "0x16B9470", VA = "0x1816BAA70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B61 token=0x6016B61 RVA=0x16BAA70");
        }

        [Token(Token = "0x6016B62")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B62 token=0x6016B62 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B63")]
        [Address(RVA = "0x16BAB10", Offset = "0x16B9510", VA = "0x1816BAB10")]
        internal bool _003CUpdateChainsGroup_003Eb__24_0(Quest q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B63 token=0x6016B63 RVA=0x16BAB10");
        }

        [Token(Token = "0x6016B64")]
        [Address(RVA = "0x16BAB80", Offset = "0x16B9580", VA = "0x1816BAB80")]
        internal bool _003CSetDailyQuests_003Eb__26_0(Quest q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B64 token=0x6016B64 RVA=0x16BAB80");
        }
    }

    [Token(Token = "0x2003BAC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x4013431")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ETierAccessoryType tier;

        [Token(Token = "0x6016B65")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B65 token=0x6016B65 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B66")]
        [Address(RVA = "0x16BABD0", Offset = "0x16B95D0", VA = "0x1816BABD0")]
        internal bool _003CSetTierQuests_003Eb__0(Quest q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B66 token=0x6016B66 RVA=0x16BABD0");
        }
    }

    [Token(Token = "0x2003BAD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4013432")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string traderId;

        [Token(Token = "0x6016B67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B67 token=0x6016B67 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B68")]
        [Address(RVA = "0x16BAC50", Offset = "0x16B9650", VA = "0x1816BAC50")]
        internal bool _003CGetTraderQuests_003Eb__0(Quest q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B68 token=0x6016B68 RVA=0x16BAC50");
        }
    }

    [Token(Token = "0x2003BAE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4013433")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x6016B69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B69 token=0x6016B69 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B6A")]
        [Address(RVA = "0x16BAD30", Offset = "0x16B9730", VA = "0x1816BAD30")]
        internal bool _003CGroupIntoChains_003Eb__0(Quest q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B6A token=0x6016B6A RVA=0x16BAD30");
        }
    }

    [Token(Token = "0x2003BAF")]
    [CompilerGenerated]
    private sealed class _003CEnumerateGroups_003Ed__17
        : IEnumerable<BaseQuestAccessoryGroupView>,
            IEnumerable,
            IEnumerator<BaseQuestAccessoryGroupView>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4013434")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013435")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private BaseQuestAccessoryGroupView _003C_003E2__current;

        [Token(Token = "0x4013436")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4013437")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TieredQuestListDisplayView _003C_003E4__this;

        [Token(Token = "0x4013438")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private QuestAccessoryTierGroupView[] _003C_003E7__wrap1;

        [Token(Token = "0x4013439")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x170039EA")]
        private BaseQuestAccessoryGroupView System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EUI_002EBaseQuestAccessoryGroupView_003E_002ECurrent
        {
            [Token(Token = "0x6016B6E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B6E token=0x6016B6E RVA=0x765DD0"); }
        }

        [Token(Token = "0x170039EB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016B70")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B70 token=0x6016B70 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016B6B")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CEnumerateGroups_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B6B token=0x6016B6B RVA=0x76B320");
        }

        [Token(Token = "0x6016B6C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B6C token=0x6016B6C RVA=0x6C2000");
        }

        [Token(Token = "0x6016B6D")]
        [Address(RVA = "0x16BADA0", Offset = "0x16B97A0", VA = "0x1816BADA0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B6D token=0x6016B6D RVA=0x16BADA0");
        }

        [Token(Token = "0x6016B6F")]
        [Address(RVA = "0x16BB0E0", Offset = "0x16B9AE0", VA = "0x1816BB0E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B6F token=0x6016B6F RVA=0x16BB0E0");
        }

        [Token(Token = "0x6016B71")]
        [Address(RVA = "0x16BB120", Offset = "0x16B9B20", VA = "0x1816BB120", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<BaseQuestAccessoryGroupView> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EUI_002EBaseQuestAccessoryGroupView_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B71 token=0x6016B71 RVA=0x16BB120");
        }

        [Token(Token = "0x6016B72")]
        [Address(RVA = "0x16BB120", Offset = "0x16B9B20", VA = "0x1816BB120", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B72 token=0x6016B72 RVA=0x16BB120");
        }
    }

    [Token(Token = "0x2003BB0")]
    [CompilerGenerated]
    private sealed class _003CGetSelectableQuestViews_003Ed__11
        : IEnumerable<QuestListItemView>,
            IEnumerable,
            IEnumerator<QuestListItemView>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401343A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401343B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private QuestListItemView _003C_003E2__current;

        [Token(Token = "0x401343C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x401343D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TieredQuestListDisplayView _003C_003E4__this;

        [Token(Token = "0x401343E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<BaseQuestAccessoryGroupView> _003C_003E7__wrap1;

        [Token(Token = "0x401343F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEnumerator<QuestListItemView> _003C_003E7__wrap2;

        [Token(Token = "0x170039EC")]
        private QuestListItemView System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EUI_002EQuestListItemView_003E_002ECurrent
        {
            [Token(Token = "0x6016B78")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B78 token=0x6016B78 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170039ED")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016B7A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B7A token=0x6016B7A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016B73")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetSelectableQuestViews_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B73 token=0x6016B73 RVA=0x76B320");
        }

        [Token(Token = "0x6016B74")]
        [Address(RVA = "0x16BB1F0", Offset = "0x16B9BF0", VA = "0x1816BB1F0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B74 token=0x6016B74 RVA=0x16BB1F0");
        }

        [Token(Token = "0x6016B75")]
        [Address(RVA = "0x16BB380", Offset = "0x16B9D80", VA = "0x1816BB380", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B75 token=0x6016B75 RVA=0x16BB380");
        }

        [Token(Token = "0x6016B76")]
        [Address(RVA = "0x16BB8F0", Offset = "0x16BA2F0", VA = "0x1816BB8F0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B76 token=0x6016B76 RVA=0x16BB8F0");
        }

        [Token(Token = "0x6016B77")]
        [Address(RVA = "0x16BB950", Offset = "0x16BA350", VA = "0x1816BB950")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B77 token=0x6016B77 RVA=0x16BB950");
        }

        [Token(Token = "0x6016B79")]
        [Address(RVA = "0x16BB9B0", Offset = "0x16BA3B0", VA = "0x1816BB9B0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B79 token=0x6016B79 RVA=0x16BB9B0");
        }

        [Token(Token = "0x6016B7B")]
        [Address(RVA = "0x16BB9F0", Offset = "0x16BA3F0", VA = "0x1816BB9F0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<QuestListItemView> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EUI_002EQuestListItemView_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B7B token=0x6016B7B RVA=0x16BB9F0");
        }

        [Token(Token = "0x6016B7C")]
        [Address(RVA = "0x16BB9F0", Offset = "0x16BA3F0", VA = "0x1816BB9F0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B7C token=0x6016B7C RVA=0x16BB9F0");
        }
    }

    [Token(Token = "0x4013426")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private QuestAccessoryTierGroupView _tier1Group;

    [Token(Token = "0x4013427")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private QuestAccessoryTierGroupView _tier2Group;

    [Token(Token = "0x4013428")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private QuestAccessoryTierGroupView _tier3Group;

    [Token(Token = "0x4013429")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private QuestAccessoryTierGroupView _tier4Group;

    [Token(Token = "0x401342A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private QuestAccessoryTierGroupView _dailyGroup;

    [Token(Token = "0x401342B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private QuestAccessoryChainGroupView _chainsGroup;

    [Token(Token = "0x401342C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private QuestAccessoryTierGroupView[] _tierGroups;

    [Token(Token = "0x401342D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private IReadOnlyList<EQuestStatus> _excludeFilter;

    [Token(Token = "0x6016B47")]
    [Address(RVA = "0x16B7760", Offset = "0x16B6160", VA = "0x1816B7760")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B47 token=0x6016B47 RVA=0x16B7760");
    }

    [Token(Token = "0x6016B48")]
    [Address(RVA = "0x16B7860", Offset = "0x16B6260", VA = "0x1816B7860", Slot = "19")]
    public override void Show(QuestListDisplayContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B48 token=0x6016B48 RVA=0x16B7860");
    }

    [Token(Token = "0x6016B49")]
    [Address(RVA = "0x16B7A80", Offset = "0x16B6480", VA = "0x1816B7A80", Slot = "20")]
    public override void ApplyFilters(IReadOnlyList<EQuestStatus> excludeFilter, bool showCompleted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B49 token=0x6016B49 RVA=0x16B7A80");
    }

    [Token(Token = "0x6016B4A")]
    [Address(RVA = "0x16B7B10", Offset = "0x16B6510", VA = "0x1816B7B10", Slot = "21")]
    [IteratorStateMachine(typeof(_003CGetSelectableQuestViews_003Ed__11))]
    public override IEnumerable<QuestListItemView> GetSelectableQuestViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B4A token=0x6016B4A RVA=0x16B7B10");
    }

    [Token(Token = "0x6016B4B")]
    [Address(RVA = "0x16B7BC0", Offset = "0x16B65C0", VA = "0x1816B7BC0", Slot = "22")]
    public override void RefreshStatuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B4B token=0x6016B4B RVA=0x16B7BC0");
    }

    [Token(Token = "0x6016B4C")]
    [Address(RVA = "0x16B7DB0", Offset = "0x16B67B0", VA = "0x1816B7DB0", Slot = "23")]
    public override bool TryRevealQuestView(string questId, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B4C token=0x6016B4C RVA=0x16B7DB0");
    }

    [Token(Token = "0x6016B4D")]
    [Address(RVA = "0x16B8070", Offset = "0x16B6A70", VA = "0x1816B8070", Slot = "24")]
    public override bool TryRevealFirstQuestView(ETierAccessoryType category, out QuestListItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B4D token=0x6016B4D RVA=0x16B8070");
    }

    [Token(Token = "0x6016B4E")]
    [Address(RVA = "0x16B8470", Offset = "0x16B6E70", VA = "0x1816B8470")]
    private BaseQuestAccessoryGroupView FindGroup(ETierAccessoryType category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B4E token=0x6016B4E RVA=0x16B8470");
    }

    [Token(Token = "0x6016B4F")]
    [Address(RVA = "0x16B8610", Offset = "0x16B7010", VA = "0x1816B8610")]
    private void ConfigureGroups(Action<QuestListItemView> onQuestSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B4F token=0x6016B4F RVA=0x16B8610");
    }

    [Token(Token = "0x6016B50")]
    [Address(RVA = "0x16B8B30", Offset = "0x16B7530", VA = "0x1816B8B30")]
    [IteratorStateMachine(typeof(_003CEnumerateGroups_003Ed__17))]
    private IEnumerable<BaseQuestAccessoryGroupView> EnumerateGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B50 token=0x6016B50 RVA=0x16B8B30");
    }

    [Token(Token = "0x6016B51")]
    [Address(RVA = "0x16B8BE0", Offset = "0x16B75E0", VA = "0x1816B8BE0")]
    private void OnGroupExpandedChanged(ETierAccessoryType tier, bool expanded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B51 token=0x6016B51 RVA=0x16B8BE0");
    }

    [Token(Token = "0x6016B52")]
    [Address(RVA = "0x16B8C80", Offset = "0x16B7680", VA = "0x1816B8C80")]
    private static string GetCollapsedKey(string traderId, ETierAccessoryType tier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B52 token=0x6016B52 RVA=0x16B8C80");
    }

    [Token(Token = "0x6016B53")]
    [Address(RVA = "0x16B8D50", Offset = "0x16B7750", VA = "0x1816B8D50")]
    private void OnConditionStatusChanged(Conditional<Quest> _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B53 token=0x6016B53 RVA=0x16B8D50");
    }

    [Token(Token = "0x6016B54")]
    [Address(RVA = "0x16B8DA0", Offset = "0x16B77A0", VA = "0x1816B8DA0")]
    private void OnQuestCollectionChanged(Quest _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B54 token=0x6016B54 RVA=0x16B8DA0");
    }

    [Token(Token = "0x6016B55")]
    [Address(RVA = "0x16B8D50", Offset = "0x16B7750", VA = "0x1816B8D50")]
    private void RefreshAfterStatusChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B55 token=0x6016B55 RVA=0x16B8D50");
    }

    [Token(Token = "0x6016B56")]
    [Address(RVA = "0x16B8DB0", Offset = "0x16B77B0", VA = "0x1816B8DB0")]
    private void RebuildList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B56 token=0x6016B56 RVA=0x16B8DB0");
    }

    [Token(Token = "0x6016B57")]
    [Address(RVA = "0x16B8E80", Offset = "0x16B7880", VA = "0x1816B8E80")]
    private void UpdateChainsGroup([Optional] IReadOnlyList<Quest> allQuests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B57 token=0x6016B57 RVA=0x16B8E80");
    }

    [Token(Token = "0x6016B58")]
    [Address(RVA = "0x16B91B0", Offset = "0x16B7BB0", VA = "0x1816B91B0")]
    private void SetTierQuests(QuestAccessoryTierGroupView group, IReadOnlyList<Quest> allQuests, ETierAccessoryType tier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B58 token=0x6016B58 RVA=0x16B91B0");
    }

    [Token(Token = "0x6016B59")]
    [Address(RVA = "0x16B93E0", Offset = "0x16B7DE0", VA = "0x1816B93E0")]
    private void SetDailyQuests(IReadOnlyList<Quest> allQuests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B59 token=0x6016B59 RVA=0x16B93E0");
    }

    [Token(Token = "0x6016B5A")]
    [Address(RVA = "0x16B9780", Offset = "0x16B8180", VA = "0x1816B9780")]
    private void ApplyFiltersToTierGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B5A token=0x6016B5A RVA=0x16B9780");
    }

    [Token(Token = "0x6016B5B")]
    [Address(RVA = "0x16B9830", Offset = "0x16B8230", VA = "0x1816B9830")]
    private List<Quest> GetTraderQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B5B token=0x6016B5B RVA=0x16B9830");
    }

    [Token(Token = "0x6016B5C")]
    [Address(RVA = "0x16B9A10", Offset = "0x16B8410", VA = "0x1816B9A10")]
    private List<QuestChainDisplayData> GroupIntoChains(List<Quest> quests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B5C token=0x6016B5C RVA=0x16B9A10");
    }

    [Token(Token = "0x6016B5D")]
    [Address(RVA = "0x16BA2A0", Offset = "0x16B8CA0", VA = "0x1816BA2A0")]
    private void UpdateCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B5D token=0x6016B5D RVA=0x16BA2A0");
    }

    [Token(Token = "0x6016B5E")]
    [Address(RVA = "0x16BA3E0", Offset = "0x16B8DE0", VA = "0x1816BA3E0")]
    private void CloseGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B5E token=0x6016B5E RVA=0x16BA3E0");
    }

    [Token(Token = "0x6016B5F")]
    [Address(RVA = "0x16BA670", Offset = "0x16B9070", VA = "0x1816BA670", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B5F token=0x6016B5F RVA=0x16BA670");
    }

    [Token(Token = "0x6016B60")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TieredQuestListDisplayView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B60 token=0x6016B60 RVA=0xBD6320");
    }
}
