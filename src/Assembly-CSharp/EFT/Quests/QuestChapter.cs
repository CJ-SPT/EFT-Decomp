// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004239")]
public sealed class QuestChapter : Quest
{
    [Serializable]
    [Token(Token = "0x200423A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401564C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401564D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ConditionQuest, MongoID> _003C_003E9__1_0;

        [Token(Token = "0x401564E")]
        [FieldOffset(Offset = "0x10")]
        public static Func<MainQuest, bool> _003C_003E9__3_0;

        [Token(Token = "0x401564F")]
        [FieldOffset(Offset = "0x18")]
        public static Func<QuestNote, IEnumerable<QuestNoteLinkItemBase>> _003C_003E9__5_0;

        [Token(Token = "0x4015650")]
        [FieldOffset(Offset = "0x20")]
        public static Func<MainQuest, bool> _003C_003E9__6_0;

        [Token(Token = "0x4015651")]
        [FieldOffset(Offset = "0x28")]
        public static Func<MainQuest, string> _003C_003E9__6_1;

        [Token(Token = "0x6019299")]
        [Address(RVA = "0x19F1890", Offset = "0x19F0290", VA = "0x1819F1890")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019299 token=0x6019299 RVA=0x19F1890");
        }

        [Token(Token = "0x601929A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601929A token=0x601929A RVA=0x6C2000");
        }

        [Token(Token = "0x601929B")]
        [Address(RVA = "0x19F1930", Offset = "0x19F0330", VA = "0x1819F1930")]
        internal MongoID _003C_002Ector_003Eb__1_0(ConditionQuest condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601929B token=0x601929B RVA=0x19F1930");
        }

        [Token(Token = "0x601929C")]
        [Address(RVA = "0x19F19D0", Offset = "0x19F03D0", VA = "0x1819F19D0")]
        internal bool _003CGetAllVisibleConditions_003Eb__3_0(MainQuest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601929C token=0x601929C RVA=0x19F19D0");
        }

        [Token(Token = "0x601929D")]
        [Address(RVA = "0x19F1A60", Offset = "0x19F0460", VA = "0x1819F1A60")]
        internal IEnumerable<QuestNoteLinkItemBase> _003CGetLinks_003Eb__5_0(QuestNote note)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601929D token=0x601929D RVA=0x19F1A60");
        }

        [Token(Token = "0x601929E")]
        [Address(RVA = "0x19F1AC0", Offset = "0x19F04C0", VA = "0x1819F1AC0")]
        internal bool _003CGetActiveLinks_003Eb__6_0(MainQuest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601929E token=0x601929E RVA=0x19F1AC0");
        }

        [Token(Token = "0x601929F")]
        [Address(RVA = "0x19F1B10", Offset = "0x19F0510", VA = "0x1819F1B10")]
        internal string _003CGetActiveLinks_003Eb__6_1(MainQuest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601929F token=0x601929F RVA=0x19F1B10");
        }
    }

    [Token(Token = "0x200423B")]
    [CompilerGenerated]
    private sealed class _003CGetActiveLinks_003Ed__6
        : IEnumerable<QuestNoteLinkItemBase>,
            IEnumerable,
            IEnumerator<QuestNoteLinkItemBase>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4015652")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4015653")]
        [FieldOffset(Offset = "0x18")]
        private QuestNoteLinkItemBase _003C_003E2__current;

        [Token(Token = "0x4015654")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4015655")]
        [FieldOffset(Offset = "0x28")]
        public QuestChapter _003C_003E4__this;

        [Token(Token = "0x4015656")]
        [FieldOffset(Offset = "0x30")]
        private QuestBook quests;

        [Token(Token = "0x4015657")]
        [FieldOffset(Offset = "0x38")]
        public QuestBook _003C_003E3__quests;

        [Token(Token = "0x4015658")]
        [FieldOffset(Offset = "0x40")]
        private Profile profile;

        [Token(Token = "0x4015659")]
        [FieldOffset(Offset = "0x48")]
        public Profile _003C_003E3__profile;

        [Token(Token = "0x401565A")]
        [FieldOffset(Offset = "0x50")]
        private List<string> _003CactiveQuests_003E5__2;

        [Token(Token = "0x401565B")]
        [FieldOffset(Offset = "0x58")]
        private IEnumerator<QuestNoteLinkItemBase> _003C_003E7__wrap2;

        [Token(Token = "0x17003ECF")]
        private QuestNoteLinkItemBase System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EQuests_002EQuestNoteLinkItemBase_003E_002ECurrent
        {
            [Token(Token = "0x60192A4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A4 token=0x60192A4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003ED0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60192A6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A6 token=0x60192A6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60192A0")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetActiveLinks_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A0 token=0x60192A0 RVA=0x76B320");
        }

        [Token(Token = "0x60192A1")]
        [Address(RVA = "0x19F1B50", Offset = "0x19F0550", VA = "0x1819F1B50", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A1 token=0x60192A1 RVA=0x19F1B50");
        }

        [Token(Token = "0x60192A2")]
        [Address(RVA = "0x19F1C20", Offset = "0x19F0620", VA = "0x1819F1C20", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A2 token=0x60192A2 RVA=0x19F1C20");
        }

        [Token(Token = "0x60192A3")]
        [Address(RVA = "0x19F2480", Offset = "0x19F0E80", VA = "0x1819F2480")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A3 token=0x60192A3 RVA=0x19F2480");
        }

        [Token(Token = "0x60192A5")]
        [Address(RVA = "0x19F24E0", Offset = "0x19F0EE0", VA = "0x1819F24E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A5 token=0x60192A5 RVA=0x19F24E0");
        }

        [Token(Token = "0x60192A7")]
        [Address(RVA = "0x19F2520", Offset = "0x19F0F20", VA = "0x1819F2520", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<QuestNoteLinkItemBase> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EQuests_002EQuestNoteLinkItemBase_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A7 token=0x60192A7 RVA=0x19F2520");
        }

        [Token(Token = "0x60192A8")]
        [Address(RVA = "0x19F2520", Offset = "0x19F0F20", VA = "0x1819F2520", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A8 token=0x60192A8 RVA=0x19F2520");
        }
    }

    [Token(Token = "0x200423C")]
    [CompilerGenerated]
    private sealed class _003CGetAllVisibleConditions_003Ed__3
        : IEnumerable<(MainQuest, Condition)>,
            IEnumerable,
            IEnumerator<(MainQuest, Condition)>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401565C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401565D")]
        [FieldOffset(Offset = "0x18")]
        private (MainQuest Quest, Condition Condition) _003C_003E2__current;

        [Token(Token = "0x401565E")]
        [FieldOffset(Offset = "0x28")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x401565F")]
        [FieldOffset(Offset = "0x30")]
        public QuestChapter _003C_003E4__this;

        [Token(Token = "0x4015660")]
        [FieldOffset(Offset = "0x38")]
        private QuestBook quests;

        [Token(Token = "0x4015661")]
        [FieldOffset(Offset = "0x40")]
        public QuestBook _003C_003E3__quests;

        [Token(Token = "0x4015662")]
        [FieldOffset(Offset = "0x48")]
        private bool includeInvisible;

        [Token(Token = "0x4015663")]
        [FieldOffset(Offset = "0x49")]
        public bool _003C_003E3__includeInvisible;

        [Token(Token = "0x4015664")]
        [FieldOffset(Offset = "0x50")]
        private IEnumerator<MainQuest> _003C_003E7__wrap1;

        [Token(Token = "0x4015665")]
        [FieldOffset(Offset = "0x58")]
        private MainQuest _003Cquest_003E5__3;

        [Token(Token = "0x4015666")]
        [FieldOffset(Offset = "0x60")]
        private IEnumerator<Condition> _003C_003E7__wrap3;

        [Token(Token = "0x17003ED1")]
        private (
            MainQuest,
            Condition
        ) System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EValueTuple_003CEFT_002EQuests_002EMainQuest_002CEFT_002EQuests_002ECondition_003E_003E_002ECurrent
        {
            [Token(Token = "0x60192AE")]
            [Address(RVA = "0x76CF50", Offset = "0x76B950", VA = "0x18076CF50", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192AE token=0x60192AE RVA=0x76CF50"); }
        }

        [Token(Token = "0x17003ED2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60192B0")]
            [Address(RVA = "0x19F3120", Offset = "0x19F1B20", VA = "0x1819F3120", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B0 token=0x60192B0 RVA=0x19F3120"); }
        }

        [Token(Token = "0x60192A9")]
        [Address(RVA = "0x76C530", Offset = "0x76AF30", VA = "0x18076C530")]
        [DebuggerHidden]
        public _003CGetAllVisibleConditions_003Ed__3(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192A9 token=0x60192A9 RVA=0x76C530");
        }

        [Token(Token = "0x60192AA")]
        [Address(RVA = "0x19F26C0", Offset = "0x19F10C0", VA = "0x1819F26C0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192AA token=0x60192AA RVA=0x19F26C0");
        }

        [Token(Token = "0x60192AB")]
        [Address(RVA = "0x19F2850", Offset = "0x19F1250", VA = "0x1819F2850", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192AB token=0x60192AB RVA=0x19F2850");
        }

        [Token(Token = "0x60192AC")]
        [Address(RVA = "0x19F3020", Offset = "0x19F1A20", VA = "0x1819F3020")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192AC token=0x60192AC RVA=0x19F3020");
        }

        [Token(Token = "0x60192AD")]
        [Address(RVA = "0x19F3080", Offset = "0x19F1A80", VA = "0x1819F3080")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192AD token=0x60192AD RVA=0x19F3080");
        }

        [Token(Token = "0x60192AF")]
        [Address(RVA = "0x19F30E0", Offset = "0x19F1AE0", VA = "0x1819F30E0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192AF token=0x60192AF RVA=0x19F30E0");
        }

        [Token(Token = "0x60192B1")]
        [Address(RVA = "0x19F3170", Offset = "0x19F1B70", VA = "0x1819F3170", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<(
            MainQuest,
            Condition
        )> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EValueTuple_003CEFT_002EQuests_002EMainQuest_002CEFT_002EQuests_002ECondition_003E_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B1 token=0x60192B1 RVA=0x19F3170");
        }

        [Token(Token = "0x60192B2")]
        [Address(RVA = "0x19F3170", Offset = "0x19F1B70", VA = "0x1819F3170", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B2 token=0x60192B2 RVA=0x19F3170");
        }
    }

    [Token(Token = "0x200423D")]
    [CompilerGenerated]
    private sealed class _003CGetNotes_003Ed__4 : IEnumerable<QuestNote>, IEnumerable, IEnumerator<QuestNote>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4015667")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4015668")]
        [FieldOffset(Offset = "0x18")]
        private QuestNote _003C_003E2__current;

        [Token(Token = "0x4015669")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x401566A")]
        [FieldOffset(Offset = "0x28")]
        private Profile profile;

        [Token(Token = "0x401566B")]
        [FieldOffset(Offset = "0x30")]
        public Profile _003C_003E3__profile;

        [Token(Token = "0x401566C")]
        [FieldOffset(Offset = "0x38")]
        public QuestChapter _003C_003E4__this;

        [Token(Token = "0x401566D")]
        [FieldOffset(Offset = "0x40")]
        private IEnumerator<QuestNote> _003C_003E7__wrap1;

        [Token(Token = "0x17003ED3")]
        private QuestNote System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EQuests_002EQuestNote_003E_002ECurrent
        {
            [Token(Token = "0x60192B7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B7 token=0x60192B7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003ED4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60192B9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B9 token=0x60192B9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60192B3")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetNotes_003Ed__4(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B3 token=0x60192B3 RVA=0x76B320");
        }

        [Token(Token = "0x60192B4")]
        [Address(RVA = "0x19F32C0", Offset = "0x19F1CC0", VA = "0x1819F32C0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B4 token=0x60192B4 RVA=0x19F32C0");
        }

        [Token(Token = "0x60192B5")]
        [Address(RVA = "0x19F3390", Offset = "0x19F1D90", VA = "0x1819F3390", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B5 token=0x60192B5 RVA=0x19F3390");
        }

        [Token(Token = "0x60192B6")]
        [Address(RVA = "0x19F36C0", Offset = "0x19F20C0", VA = "0x1819F36C0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B6 token=0x60192B6 RVA=0x19F36C0");
        }

        [Token(Token = "0x60192B8")]
        [Address(RVA = "0x19F3720", Offset = "0x19F2120", VA = "0x1819F3720", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192B8 token=0x60192B8 RVA=0x19F3720");
        }

        [Token(Token = "0x60192BA")]
        [Address(RVA = "0x19F3760", Offset = "0x19F2160", VA = "0x1819F3760", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<QuestNote> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EQuests_002EQuestNote_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192BA token=0x60192BA RVA=0x19F3760");
        }

        [Token(Token = "0x60192BB")]
        [Address(RVA = "0x19F3760", Offset = "0x19F2160", VA = "0x1819F3760", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192BB token=0x60192BB RVA=0x19F3760");
        }
    }

    [Token(Token = "0x200423E")]
    [CompilerGenerated]
    private sealed class _003CGetSubQuests_003Ed__2 : IEnumerable<MainQuest>, IEnumerable, IEnumerator<MainQuest>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401566E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401566F")]
        [FieldOffset(Offset = "0x18")]
        private MainQuest _003C_003E2__current;

        [Token(Token = "0x4015670")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4015671")]
        [FieldOffset(Offset = "0x28")]
        public QuestChapter _003C_003E4__this;

        [Token(Token = "0x4015672")]
        [FieldOffset(Offset = "0x30")]
        private QuestBook quests;

        [Token(Token = "0x4015673")]
        [FieldOffset(Offset = "0x38")]
        public QuestBook _003C_003E3__quests;

        [Token(Token = "0x4015674")]
        [FieldOffset(Offset = "0x40")]
        private bool includeInvisible;

        [Token(Token = "0x4015675")]
        [FieldOffset(Offset = "0x41")]
        public bool _003C_003E3__includeInvisible;

        [Token(Token = "0x4015676")]
        [FieldOffset(Offset = "0x48")]
        private IEnumerator<MongoID> _003C_003E7__wrap1;

        [Token(Token = "0x17003ED5")]
        private MainQuest System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EQuests_002EMainQuest_003E_002ECurrent
        {
            [Token(Token = "0x60192C0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C0 token=0x60192C0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003ED6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60192C2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C2 token=0x60192C2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60192BC")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetSubQuests_003Ed__2(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192BC token=0x60192BC RVA=0x76B320");
        }

        [Token(Token = "0x60192BD")]
        [Address(RVA = "0x19F38B0", Offset = "0x19F22B0", VA = "0x1819F38B0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192BD token=0x60192BD RVA=0x19F38B0");
        }

        [Token(Token = "0x60192BE")]
        [Address(RVA = "0x19F3980", Offset = "0x19F2380", VA = "0x1819F3980", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192BE token=0x60192BE RVA=0x19F3980");
        }

        [Token(Token = "0x60192BF")]
        [Address(RVA = "0x19F3D80", Offset = "0x19F2780", VA = "0x1819F3D80")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192BF token=0x60192BF RVA=0x19F3D80");
        }

        [Token(Token = "0x60192C1")]
        [Address(RVA = "0x19F3DE0", Offset = "0x19F27E0", VA = "0x1819F3DE0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C1 token=0x60192C1 RVA=0x19F3DE0");
        }

        [Token(Token = "0x60192C3")]
        [Address(RVA = "0x19F3E20", Offset = "0x19F2820", VA = "0x1819F3E20", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<MainQuest> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EQuests_002EMainQuest_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C3 token=0x60192C3 RVA=0x19F3E20");
        }

        [Token(Token = "0x60192C4")]
        [Address(RVA = "0x19F3E20", Offset = "0x19F2820", VA = "0x1819F3E20", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060192C4 token=0x60192C4 RVA=0x19F3E20");
        }
    }

    [Token(Token = "0x401564B")]
    [FieldOffset(Offset = "0x98")]
    public readonly IReadOnlyList<MongoID> SubQuests;

    [Token(Token = "0x6019293")]
    [Address(RVA = "0x19F0EE0", Offset = "0x19EF8E0", VA = "0x1819F0EE0")]
    public QuestChapter(
        QuestTemplate template,
        QuestStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019293 token=0x6019293 RVA=0x19F0EE0");
    }

    [Token(Token = "0x6019294")]
    [Address(RVA = "0x19F1210", Offset = "0x19EFC10", VA = "0x1819F1210")]
    [IteratorStateMachine(typeof(_003CGetSubQuests_003Ed__2))]
    public IEnumerable<MainQuest> GetSubQuests(QuestBook quests, bool includeInvisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019294 token=0x6019294 RVA=0x19F1210");
    }

    [Token(Token = "0x6019295")]
    [Address(RVA = "0x19F1340", Offset = "0x19EFD40", VA = "0x1819F1340")]
    [IteratorStateMachine(typeof(_003CGetAllVisibleConditions_003Ed__3))]
    public IEnumerable<(MainQuest, Condition)> GetAllVisibleConditions(QuestBook quests, bool includeInvisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019295 token=0x6019295 RVA=0x19F1340");
    }

    [Token(Token = "0x6019296")]
    [Address(RVA = "0x19F1470", Offset = "0x19EFE70", VA = "0x1819F1470")]
    [IteratorStateMachine(typeof(_003CGetNotes_003Ed__4))]
    public IEnumerable<QuestNote> GetNotes(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019296 token=0x6019296 RVA=0x19F1470");
    }

    [Token(Token = "0x6019297")]
    [Address(RVA = "0x19F1580", Offset = "0x19EFF80", VA = "0x1819F1580")]
    private IEnumerable<QuestNoteLinkItemBase> GetLinks(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019297 token=0x6019297 RVA=0x19F1580");
    }

    [Token(Token = "0x6019298")]
    [Address(RVA = "0x19F1710", Offset = "0x19F0110", VA = "0x1819F1710")]
    [IteratorStateMachine(typeof(_003CGetActiveLinks_003Ed__6))]
    public IEnumerable<QuestNoteLinkItemBase> GetActiveLinks(Profile profile, QuestBook quests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019298 token=0x6019298 RVA=0x19F1710");
    }
}
