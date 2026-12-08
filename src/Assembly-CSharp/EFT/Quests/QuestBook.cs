// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004228")]
public sealed class QuestBook : ConditionalBook<Quest>, IDisposable
{
    [Token(Token = "0x2004229")]
    private sealed class LobbyOnlyQuestError : Error
    {
        [Token(Token = "0x601926B")]
        [Address(RVA = "0x19EFBF0", Offset = "0x19EE5F0", VA = "0x1819EFBF0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601926B token=0x601926B RVA=0x19EFBF0");
        }

        [Token(Token = "0x601926C")]
        [Address(RVA = "0x19EFC30", Offset = "0x19EE630", VA = "0x1819EFC30")]
        public LobbyOnlyQuestError()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601926C token=0x601926C RVA=0x19EFC30");
        }
    }

    [Token(Token = "0x200422A")]
    private sealed class UnavailableQuestError : Error
    {
        [Token(Token = "0x401562B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly IConditional _conditional;

        [Token(Token = "0x601926D")]
        [Address(RVA = "0x19EFC80", Offset = "0x19EE680", VA = "0x1819EFC80")]
        public UnavailableQuestError(IConditional conditional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601926D token=0x601926D RVA=0x19EFC80");
        }

        [Token(Token = "0x601926E")]
        [Address(RVA = "0x19EFD20", Offset = "0x19EE720", VA = "0x1819EFD20", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601926E token=0x601926E RVA=0x19EFD20");
        }
    }

    [Serializable]
    [Token(Token = "0x200422B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401562C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401562D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RepeatableQuestsRange, IEnumerable<RepeatableQuestTemplate>> _003C_003E9__16_0;

        [Token(Token = "0x601926F")]
        [Address(RVA = "0x19EFE40", Offset = "0x19EE840", VA = "0x1819EFE40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601926F token=0x601926F RVA=0x19EFE40");
        }

        [Token(Token = "0x6019270")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019270 token=0x6019270 RVA=0x6C2000");
        }

        [Token(Token = "0x6019271")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal IEnumerable<RepeatableQuestTemplate> _003CUpdateDailyQuests_003Eb__16_0(RepeatableQuestsRange questRange)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019271 token=0x6019271 RVA=0x9C74B0");
        }
    }

    [Serializable]
    [Token(Token = "0x200422C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__29<T>
        where T : ConditionZone
    {
        [Token(Token = "0x401562E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__29<T> _003C_003E9;

        [Token(Token = "0x401562F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Quest, bool> _003C_003E9__29_0;

        [Token(Token = "0x6019272")]
        static _003C_003Ec__29()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019272 token=0x6019272 RVA=unavailable");
        }

        [Token(Token = "0x6019273")]
        public _003C_003Ec__29()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019273 token=0x6019273 RVA=unavailable");
        }

        [Token(Token = "0x6019274")]
        internal bool _003CGetConditionHandlersByZone_003Eb__29_0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019274 token=0x6019274 RVA=unavailable");
        }
    }

    [Token(Token = "0x200422D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4015630")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestStatusData statusData;

        [Token(Token = "0x6019275")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019275 token=0x6019275 RVA=0x6C2000");
        }

        [Token(Token = "0x6019276")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003CSetQuestStatusData_003Eb__0(QuestStatusData quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019276 token=0x6019276 RVA=0xA96F00");
        }
    }

    [Token(Token = "0x200422E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4015631")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestBook _003C_003E4__this;

        [Token(Token = "0x4015632")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int i;

        [Token(Token = "0x4015633")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<QuestTemplate, bool> _003C_003E9__0;

        [Token(Token = "0x6019277")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019277 token=0x6019277 RVA=0x6C2000");
        }

        [Token(Token = "0x6019278")]
        [Address(RVA = "0x19EFEE0", Offset = "0x19EE8E0", VA = "0x1819EFEE0")]
        internal bool _003CRemoveConditionalsWithoutTemplate_003Eb__0(QuestTemplate x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019278 token=0x6019278 RVA=0x19EFEE0");
        }
    }

    [Token(Token = "0x200422F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4015634")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestTemplate template;

        [Token(Token = "0x6019279")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019279 token=0x6019279 RVA=0x6C2000");
        }

        [Token(Token = "0x601927A")]
        [Address(RVA = "0x19EFFD0", Offset = "0x19EE9D0", VA = "0x1819EFFD0")]
        internal bool _003CTryCreateAutoStartQuest_003Eb__0(Quest existingQuest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601927A token=0x601927A RVA=0x19EFFD0");
        }

        [Token(Token = "0x601927B")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003CTryCreateAutoStartQuest_003Eb__1(QuestStatusData existingQuestData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601927B token=0x601927B RVA=0xA96F00");
        }
    }

    [Token(Token = "0x2004230")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4015635")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Quest quest;

        [Token(Token = "0x601927C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601927C token=0x601927C RVA=0x6C2000");
        }

        [Token(Token = "0x601927D")]
        [Address(RVA = "0x19F0040", Offset = "0x19EEA40", VA = "0x1819F0040")]
        internal bool _003CRemoveAutoStartQuest_003Eb__0(QuestStatusData questData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601927D token=0x601927D RVA=0x19F0040");
        }
    }

    [Token(Token = "0x2004231")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x4015636")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Quest quest;

        [Token(Token = "0x4015637")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public DailyQuest dailyQuest;

        [Token(Token = "0x4015638")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestBook _003C_003E4__this;

        [Token(Token = "0x601927E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601927E token=0x601927E RVA=0x6C2000");
        }

        [Token(Token = "0x601927F")]
        [Address(RVA = "0x19F00E0", Offset = "0x19EEAE0", VA = "0x1819F00E0")]
        internal void _003CCreateNewQuest_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601927F token=0x601927F RVA=0x19F00E0");
        }

        [Token(Token = "0x6019280")]
        [Address(RVA = "0x19F0240", Offset = "0x19EEC40", VA = "0x1819F0240")]
        internal void _003CCreateNewQuest_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019280 token=0x6019280 RVA=0x19F0240");
        }

        [Token(Token = "0x6019281")]
        [Address(RVA = "0x19F03B0", Offset = "0x19EEDB0", VA = "0x1819F03B0")]
        internal void _003CCreateNewQuest_003Eg__QuestExpiredHandler_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019281 token=0x6019281 RVA=0x19F03B0");
        }

        [Token(Token = "0x6019282")]
        [Address(RVA = "0x19F03F0", Offset = "0x19EEDF0", VA = "0x1819F03F0")]
        internal void _003CCreateNewQuest_003Eg__QuestFailedHandler_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019282 token=0x6019282 RVA=0x19F03F0");
        }
    }

    [Token(Token = "0x2004232")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4015639")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuestTemplate template;

        [Token(Token = "0x6019283")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019283 token=0x6019283 RVA=0x6C2000");
        }

        [Token(Token = "0x6019284")]
        [Address(RVA = "0x19EFFD0", Offset = "0x19EE9D0", VA = "0x1819EFFD0")]
        internal bool _003CTryCreateQuest_003Eb__0(Quest existingQuest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019284 token=0x6019284 RVA=0x19EFFD0");
        }

        [Token(Token = "0x6019285")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003CTryCreateQuest_003Eb__1(QuestStatusData existingQuestData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019285 token=0x6019285 RVA=0xA96F00");
        }
    }

    [Token(Token = "0x2004233")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0<T>
        where T : ConditionZone
    {
        [Token(Token = "0x401563A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string zoneId;

        [Token(Token = "0x6019286")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019286 token=0x6019286 RVA=unavailable");
        }

        [Token(Token = "0x6019287")]
        internal IEnumerable<ConditionProgressChecker> _003CGetConditionHandlersByZone_003Eb__1(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019287 token=0x6019287 RVA=unavailable");
        }
    }

    [Token(Token = "0x2004234")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_1<T>
        where T : ConditionZone
    {
        [Token(Token = "0x401563B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Quest quest;

        [Token(Token = "0x401563C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass29_0<T> CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6019288")]
        public _003C_003Ec__DisplayClass29_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019288 token=0x6019288 RVA=unavailable");
        }

        [Token(Token = "0x6019289")]
        internal bool _003CGetConditionHandlersByZone_003Eb__2(T conditionZone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019289 token=0x6019289 RVA=unavailable");
        }

        [Token(Token = "0x601928A")]
        internal ConditionProgressChecker _003CGetConditionHandlersByZone_003Eb__3(T x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601928A token=0x601928A RVA=unavailable");
        }
    }

    [Token(Token = "0x2004235")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x401563D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EQuestStatus status;

        [Token(Token = "0x601928B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601928B token=0x601928B RVA=0x6C2000");
        }

        [Token(Token = "0x601928C")]
        [Address(RVA = "0x19F0430", Offset = "0x19EEE30", VA = "0x1819F0430")]
        internal bool _003CGetQuestsCount_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601928C token=0x601928C RVA=0x19F0430");
        }
    }

    [Token(Token = "0x2004236")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x401563E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string traderId;

        [Token(Token = "0x401563F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public QuestBook _003C_003E4__this;

        [Token(Token = "0x601928D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601928D token=0x601928D RVA=0x6C2000");
        }

        [Token(Token = "0x601928E")]
        [Address(RVA = "0x19F0480", Offset = "0x19EEE80", VA = "0x1819F0480")]
        internal bool _003CGetQuests_003Eb__0(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601928E token=0x601928E RVA=0x19F0480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004237")]
    [CompilerGenerated]
    private struct _003CAwaitVisible_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x4015640")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015641")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015642")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Quest quest;

        [Token(Token = "0x4015643")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestBook _003C_003E4__this;

        [Token(Token = "0x4015644")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601928F")]
        [Address(RVA = "0x19F0510", Offset = "0x19EEF10", VA = "0x1819F0510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601928F token=0x601928F RVA=0x19F0510");
        }

        [Token(Token = "0x6019290")]
        [Address(RVA = "0x19F07B0", Offset = "0x19EF1B0", VA = "0x1819F07B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019290 token=0x6019290 RVA=0x19F07B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004238")]
    [CompilerGenerated]
    private struct _003CInitRepeatableQuests_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4015645")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015646")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015647")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestBook _003C_003E4__this;

        [Token(Token = "0x4015648")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IQuestSession session;

        [Token(Token = "0x4015649")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Task<RepeatableQuestsRange[]> prefetchedQuestsTask;

        [Token(Token = "0x401564A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6019291")]
        [Address(RVA = "0x19F0810", Offset = "0x19EF210", VA = "0x1819F0810", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019291 token=0x6019291 RVA=0x19F0810");
        }

        [Token(Token = "0x6019292")]
        [Address(RVA = "0x19F0E80", Offset = "0x19EF880", VA = "0x1819F0E80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019292 token=0x6019292 RVA=0x19F0E80");
        }
    }

    [Token(Token = "0x4015623")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<DailyQuest> m_OnQuestExpired;

    [Token(Token = "0x4015624")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<Quest> m_OnQuestFailed;

    [Token(Token = "0x4015625")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly List<QuestStatusData> _questsData;

    [Token(Token = "0x4015626")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly bool _fromServer;

    [Token(Token = "0x4015627")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA1")]
    private readonly bool _inRaid;

    [Token(Token = "0x4015628")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private readonly EProfileType _profileType;

    [Token(Token = "0x4015629")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly CompositeDisposable _unsubscriber;

    [Token(Token = "0x401562A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private RepeatableQuestUpdater _repeatableQuestUpdater;

    [Token(Token = "0x1400051F")]
    public event Action<DailyQuest> OnQuestExpired
    {
        [Token(Token = "0x601924C")]
        [Address(RVA = "0x19EB5C0", Offset = "0x19E9FC0", VA = "0x1819EB5C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601924C token=0x601924C RVA=0x19EB5C0"); }
        [Token(Token = "0x601924D")]
        [Address(RVA = "0x19EB6E0", Offset = "0x19EA0E0", VA = "0x1819EB6E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601924D token=0x601924D RVA=0x19EB6E0"); }
    }

    [Token(Token = "0x14000520")]
    public event Action<Quest> OnQuestFailed
    {
        [Token(Token = "0x601924E")]
        [Address(RVA = "0x19EB800", Offset = "0x19EA200", VA = "0x1819EB800")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601924E token=0x601924E RVA=0x19EB800"); }
        [Token(Token = "0x601924F")]
        [Address(RVA = "0x19EB920", Offset = "0x19EA320", VA = "0x1819EB920")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601924F token=0x601924F RVA=0x19EB920"); }
    }

    [Token(Token = "0x6019250")]
    [Address(RVA = "0x19EBA40", Offset = "0x19EA440", VA = "0x1819EBA40")]
    public QuestBook(
        string profileId,
        EPlayerSide profileSide,
        List<QuestStatusData> questsData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        EProfileType profileType,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019250 token=0x6019250 RVA=0x19EBA40");
    }

    [Token(Token = "0x6019251")]
    [Address(RVA = "0x19EBC10", Offset = "0x19EA610", VA = "0x1819EBC10")]
    public void AddTemplates(IEnumerable<QuestTemplate> templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019251 token=0x6019251 RVA=0x19EBC10");
    }

    [Token(Token = "0x6019252")]
    [Address(RVA = "0x19EBCD0", Offset = "0x19EA6D0", VA = "0x1819EBCD0")]
    [AsyncStateMachine(typeof(_003CInitRepeatableQuests_003Ed__14))]
    public Task InitRepeatableQuests(IQuestSession session, [Optional] Task<RepeatableQuestsRange[]> prefetchedQuestsTask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019252 token=0x6019252 RVA=0x19EBCD0");
    }

    [Token(Token = "0x6019253")]
    [Address(RVA = "0x19EBF40", Offset = "0x19EA940", VA = "0x1819EBF40")]
    public void RemoveQuestTemplate(QuestTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019253 token=0x6019253 RVA=0x19EBF40");
    }

    [Token(Token = "0x6019254")]
    [Address(RVA = "0x19EC010", Offset = "0x19EAA10", VA = "0x1819EC010")]
    public void UpdateDailyQuests(IEnumerable<RepeatableQuestsRange> questsRanges, bool notify = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019254 token=0x6019254 RVA=0x19EC010");
    }

    [Token(Token = "0x6019255")]
    [Address(RVA = "0x19EC920", Offset = "0x19EB320", VA = "0x1819EC920")]
    private void NotifyNewQuest(RepeatableQuestTemplate newQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019255 token=0x6019255 RVA=0x19EC920");
    }

    [Token(Token = "0x6019256")]
    [Address(RVA = "0x19ECC60", Offset = "0x19EB660", VA = "0x1819ECC60")]
    public void SetQuestStatusData(QuestStatusData[] questStatusData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019256 token=0x6019256 RVA=0x19ECC60");
    }

    [Token(Token = "0x6019257")]
    [Address(RVA = "0x19ECE30", Offset = "0x19EB830", VA = "0x1819ECE30")]
    private void Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019257 token=0x6019257 RVA=0x19ECE30");
    }

    [Token(Token = "0x6019258")]
    [Address(RVA = "0x19ECEF0", Offset = "0x19EB8F0", VA = "0x1819ECEF0", Slot = "33")]
    public override void LoadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019258 token=0x6019258 RVA=0x19ECEF0");
    }

    [Token(Token = "0x6019259")]
    [Address(RVA = "0x19ECFC0", Offset = "0x19EB9C0", VA = "0x1819ECFC0")]
    private void CreateQuests(IEnumerable<QuestTemplate> templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019259 token=0x6019259 RVA=0x19ECFC0");
    }

    [Token(Token = "0x601925A")]
    [Address(RVA = "0x19ED280", Offset = "0x19EBC80", VA = "0x1819ED280", Slot = "34")]
    public override void RemoveConditionalsWithoutTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601925A token=0x601925A RVA=0x19ED280");
    }

    [Token(Token = "0x601925B")]
    [Address(RVA = "0x19ED490", Offset = "0x19EBE90", VA = "0x1819ED490")]
    public Option<Quest> TryCreateAutoStartQuest(QuestTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601925B token=0x601925B RVA=0x19ED490");
    }

    [Token(Token = "0x601925C")]
    [Address(RVA = "0x19EDA70", Offset = "0x19EC470", VA = "0x1819EDA70")]
    public void RemoveAutoStartQuest(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601925C token=0x601925C RVA=0x19EDA70");
    }

    [Token(Token = "0x601925D")]
    [Address(RVA = "0x19EDBE0", Offset = "0x19EC5E0", VA = "0x1819EDBE0")]
    private Quest CreateNewQuest(QuestTemplate template, QuestStatusData questData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601925D token=0x601925D RVA=0x19EDBE0");
    }

    [Token(Token = "0x601925E")]
    [Address(RVA = "0x19EE160", Offset = "0x19ECB60", VA = "0x1819EE160")]
    private void SetupQuestLocalization(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601925E token=0x601925E RVA=0x19EE160");
    }

    [Token(Token = "0x601925F")]
    [Address(RVA = "0x19EE580", Offset = "0x19ECF80", VA = "0x1819EE580")]
    private Option TryCreateQuest(QuestTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601925F token=0x601925F RVA=0x19EE580");
    }

    [Token(Token = "0x6019260")]
    [Address(RVA = "0x19EF0A0", Offset = "0x19EDAA0", VA = "0x1819EF0A0")]
    [AsyncStateMachine(typeof(_003CAwaitVisible_003Ed__28))]
    private Task AwaitVisible(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019260 token=0x6019260 RVA=0x19EF0A0");
    }

    [Token(Token = "0x6019261")]
    public IEnumerable<ConditionProgressChecker> GetConditionHandlersByZone<T>(string zoneId)
        where T : ConditionZone
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019261 token=0x6019261 RVA=unavailable");
    }

    [Token(Token = "0x6019262")]
    [Address(RVA = "0x19EF2A0", Offset = "0x19EDCA0", VA = "0x1819EF2A0")]
    public int GetQuestsCount(string traderId, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019262 token=0x6019262 RVA=0x19EF2A0");
    }

    [Token(Token = "0x6019263")]
    [Address(RVA = "0x19EF390", Offset = "0x19EDD90", VA = "0x1819EF390")]
    public int GetQuestsSuccessCount(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019263 token=0x6019263 RVA=0x19EF390");
    }

    [Token(Token = "0x6019264")]
    [Address(RVA = "0x19EF470", Offset = "0x19EDE70", VA = "0x1819EF470")]
    public int GetQuestsCount(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019264 token=0x6019264 RVA=0x19EF470");
    }

    [Token(Token = "0x6019265")]
    [Address(RVA = "0x19EF4D0", Offset = "0x19EDED0", VA = "0x1819EF4D0")]
    private IEnumerable<Quest> GetQuests(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019265 token=0x6019265 RVA=0x19EF4D0");
    }

    [Token(Token = "0x6019266")]
    [Address(RVA = "0x19EF650", Offset = "0x19EE050", VA = "0x1819EF650")]
    public bool IsVisibleToCurrentProfile(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019266 token=0x6019266 RVA=0x19EF650");
    }

    [Token(Token = "0x6019267")]
    [Address(RVA = "0x19EF760", Offset = "0x19EE160", VA = "0x1819EF760")]
    private bool CanAcceptanceOrFinishing(QuestTemplate questTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019267 token=0x6019267 RVA=0x19EF760");
    }

    [Token(Token = "0x6019268")]
    [Address(RVA = "0x19EF7A0", Offset = "0x19EE1A0", VA = "0x1819EF7A0")]
    private bool CanProgress(QuestTemplate questTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019268 token=0x6019268 RVA=0x19EF7A0");
    }

    [Token(Token = "0x6019269")]
    [Address(RVA = "0x19EF7E0", Offset = "0x19EE1E0", VA = "0x1819EF7E0", Slot = "35")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019269 token=0x6019269 RVA=0x19EF7E0");
    }

    [Token(Token = "0x601926A")]
    [Address(RVA = "0x19EF9E0", Offset = "0x19EE3E0", VA = "0x1819EF9E0")]
    [CompilerGenerated]
    private void _003CInitRepeatableQuests_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601926A token=0x601926A RVA=0x19EF9E0");
    }
}
