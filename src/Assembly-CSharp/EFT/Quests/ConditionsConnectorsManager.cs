// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Counters;
using EFT.HandBook;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20041E6")]
public abstract class ConditionsConnectorsManager<TConditional>
    where TConditional : IConditional
{
    [Token(Token = "0x20041E7")]
    public delegate void ConditionValueChangeDelegate(TConditional conditional, EQuestStatus status, Condition condition, bool notify);

    [Serializable]
    [Token(Token = "0x20041E8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015551")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015552")]
        [FieldOffset(Offset = "0x0")]
        public static Func<ConditionProgressChecker, double> _003C_003E9__17_5;

        [Token(Token = "0x4015553")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Quest, bool> _003C_003E9__41_1;

        [Token(Token = "0x4015554")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Quest, IEnumerable<KeyValuePair<EQuestStatus, ConditionCollection>>> _003C_003E9__41_2;

        [Token(Token = "0x4015555")]
        [FieldOffset(Offset = "0x0")]
        public static Func<string, string> _003C_003E9__42_0;

        [Token(Token = "0x4015556")]
        [FieldOffset(Offset = "0x0")]
        public static Func<string, string> _003C_003E9__42_1;

        [Token(Token = "0x4015557")]
        [FieldOffset(Offset = "0x0")]
        public static Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<Condition>> _003C_003E9__54_0;

        [Token(Token = "0x6019105")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019105 token=0x6019105 RVA=unavailable");
        }

        [Token(Token = "0x6019106")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019106 token=0x6019106 RVA=unavailable");
        }

        [Token(Token = "0x6019107")]
        internal double _003CConnectConditionQuest_003Eb__17_5(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019107 token=0x6019107 RVA=unavailable");
        }

        [Token(Token = "0x6019108")]
        internal bool _003CTryGetExternalItemCondition_003Eb__41_1(Quest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019108 token=0x6019108 RVA=unavailable");
        }

        [Token(Token = "0x6019109")]
        internal IEnumerable<KeyValuePair<EQuestStatus, ConditionCollection>> _003CTryGetExternalItemCondition_003Eb__41_2(Quest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019109 token=0x6019109 RVA=unavailable");
        }

        [Token(Token = "0x601910A")]
        internal string _003CHasMatchingTargets_003Eb__42_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601910A token=0x601910A RVA=unavailable");
        }

        [Token(Token = "0x601910B")]
        internal string _003CHasMatchingTargets_003Eb__42_1(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601910B token=0x601910B RVA=unavailable");
        }

        [Token(Token = "0x601910C")]
        internal IEnumerable<Condition> _003CTestConditionsExcept_003Eb__54_0(KeyValuePair<EQuestStatus, ConditionCollection> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601910C token=0x601910C RVA=unavailable");
        }
    }

    [Token(Token = "0x20041E9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4015558")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015559")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x601910D")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601910D token=0x601910D RVA=unavailable");
        }

        [Token(Token = "0x601910E")]
        internal double _003CSetDefaultConditionValueGetter_003Eg__CurrentValueGetter_007C0(ConditionProgressChecker checker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601910E token=0x601910E RVA=unavailable");
        }
    }

    [Token(Token = "0x20041EA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x401555A")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401555B")]
        [FieldOffset(Offset = "0x0")]
        public Predicate<TConditional> _003C_003E9__0;

        [Token(Token = "0x601910F")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601910F token=0x601910F RVA=unavailable");
        }

        [Token(Token = "0x6019110")]
        internal bool _003CManageConditionsConnections_003Eb__0(TConditional data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019110 token=0x6019110 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041EB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x401555C")]
        [FieldOffset(Offset = "0x0")]
        public Quest conditionQuest;

        [Token(Token = "0x401555D")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401555E")]
        [FieldOffset(Offset = "0x0")]
        public TConditional quest;

        [Token(Token = "0x401555F")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x4015560")]
        [FieldOffset(Offset = "0x0")]
        public ConditionQuest condition;

        [Token(Token = "0x4015561")]
        [FieldOffset(Offset = "0x0")]
        public ConditionProgressChecker conditionHandler;

        [Token(Token = "0x6019111")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019111 token=0x6019111 RVA=unavailable");
        }

        [Token(Token = "0x6019112")]
        internal double _003CConnectConditionQuest_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019112 token=0x6019112 RVA=unavailable");
        }

        [Token(Token = "0x6019113")]
        internal void _003CConnectConditionQuest_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019113 token=0x6019113 RVA=unavailable");
        }

        [Token(Token = "0x6019114")]
        internal void _003CConnectConditionQuest_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019114 token=0x6019114 RVA=unavailable");
        }

        [Token(Token = "0x6019115")]
        internal float _003CConnectConditionQuest_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019115 token=0x6019115 RVA=unavailable");
        }

        [Token(Token = "0x6019116")]
        internal void _003CConnectConditionQuest_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019116 token=0x6019116 RVA=unavailable");
        }

        [Token(Token = "0x6019117")]
        internal void _003CConnectConditionQuest_003Eg__OnQuestStatusChanged_007C4(Quest _, bool __)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019117 token=0x6019117 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041EC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_1
    {
        [Token(Token = "0x4015562")]
        [FieldOffset(Offset = "0x0")]
        public IEnumerator timer;

        [Token(Token = "0x6019118")]
        public _003C_003Ec__DisplayClass17_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019118 token=0x6019118 RVA=unavailable");
        }

        [Token(Token = "0x6019119")]
        internal void _003CConnectConditionQuest_003Eb__7(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019119 token=0x6019119 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041ED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4015563")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015564")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015565")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x4015566")]
        [FieldOffset(Offset = "0x0")]
        public ConditionVisitPlace condition;

        [Token(Token = "0x601911A")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601911A token=0x601911A RVA=unavailable");
        }

        [Token(Token = "0x601911B")]
        internal double _003CConnectConditionVisitPlace_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601911B token=0x601911B RVA=unavailable");
        }

        [Token(Token = "0x601911C")]
        internal void _003CConnectConditionVisitPlace_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601911C token=0x601911C RVA=unavailable");
        }

        [Token(Token = "0x601911D")]
        internal void _003CConnectConditionVisitPlace_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601911D token=0x601911D RVA=unavailable");
        }

        [Token(Token = "0x601911E")]
        internal float _003CConnectConditionVisitPlace_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601911E token=0x601911E RVA=unavailable");
        }

        [Token(Token = "0x601911F")]
        internal void _003CConnectConditionVisitPlace_003Eg__OnCounterChanged_007C4(CountersCollection.Identifier counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601911F token=0x601911F RVA=unavailable");
        }
    }

    [Token(Token = "0x20041EE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4015567")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015568")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015569")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x401556A")]
        [FieldOffset(Offset = "0x0")]
        public ConditionLocationTrigger condition;

        [Token(Token = "0x6019120")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019120 token=0x6019120 RVA=unavailable");
        }

        [Token(Token = "0x6019121")]
        internal double _003CConnectConditionLocationTrigger_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019121 token=0x6019121 RVA=unavailable");
        }

        [Token(Token = "0x6019122")]
        internal void _003CConnectConditionLocationTrigger_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019122 token=0x6019122 RVA=unavailable");
        }

        [Token(Token = "0x6019123")]
        internal void _003CConnectConditionLocationTrigger_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019123 token=0x6019123 RVA=unavailable");
        }

        [Token(Token = "0x6019124")]
        internal float _003CConnectConditionLocationTrigger_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019124 token=0x6019124 RVA=unavailable");
        }

        [Token(Token = "0x6019125")]
        internal void _003CConnectConditionLocationTrigger_003Eg__OnCounterChanged_007C4(CountersCollection.Identifier counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019125 token=0x6019125 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041EF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x401556B")]
        [FieldOffset(Offset = "0x0")]
        public CountersCollection countersCollection;

        [Token(Token = "0x401556C")]
        [FieldOffset(Offset = "0x0")]
        public ConditionSearchAndDestroy condition;

        [Token(Token = "0x401556D")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401556E")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401556F")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x6019126")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019126 token=0x6019126 RVA=unavailable");
        }

        [Token(Token = "0x6019127")]
        internal double _003CConnectConditionSearchAndDestroy_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019127 token=0x6019127 RVA=unavailable");
        }

        [Token(Token = "0x6019128")]
        internal void _003CConnectConditionSearchAndDestroy_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019128 token=0x6019128 RVA=unavailable");
        }

        [Token(Token = "0x6019129")]
        internal void _003CConnectConditionSearchAndDestroy_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019129 token=0x6019129 RVA=unavailable");
        }

        [Token(Token = "0x601912A")]
        internal int _003CConnectConditionSearchAndDestroy_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601912A token=0x601912A RVA=unavailable");
        }

        [Token(Token = "0x601912B")]
        internal void _003CConnectConditionSearchAndDestroy_003Eg__OnCounterChanged_007C4(CountersCollection.Identifier counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601912B token=0x601912B RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4015570")]
        [FieldOffset(Offset = "0x0")]
        public ConditionStatistic condition;

        [Token(Token = "0x4015571")]
        [FieldOffset(Offset = "0x0")]
        public CountersCollection countersCollection;

        [Token(Token = "0x4015572")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015573")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015574")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x601912C")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601912C token=0x601912C RVA=unavailable");
        }

        [Token(Token = "0x601912D")]
        internal double _003CConnectConditionStatistic_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601912D token=0x601912D RVA=unavailable");
        }

        [Token(Token = "0x601912E")]
        internal void _003CConnectConditionStatistic_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601912E token=0x601912E RVA=unavailable");
        }

        [Token(Token = "0x601912F")]
        internal void _003CConnectConditionStatistic_003Eg__OnCounterChanged_007C2(CountersCollection.Identifier counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601912F token=0x601912F RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4015575")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015576")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015577")]
        [FieldOffset(Offset = "0x0")]
        public ConditionCompleteCondition condition;

        [Token(Token = "0x4015578")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x6019130")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019130 token=0x6019130 RVA=unavailable");
        }

        [Token(Token = "0x6019131")]
        internal double _003CConnectConditionCompletedCondition_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019131 token=0x6019131 RVA=unavailable");
        }

        [Token(Token = "0x6019132")]
        internal void _003CConnectConditionCompletedCondition_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019132 token=0x6019132 RVA=unavailable");
        }

        [Token(Token = "0x6019133")]
        internal bool _003CConnectConditionCompletedCondition_003Eg__CheckConditionComplete_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019133 token=0x6019133 RVA=unavailable");
        }

        [Token(Token = "0x6019134")]
        internal void _003CConnectConditionCompletedCondition_003Eg__ConditionChangeHandler_007C3(
            TConditional _,
            EQuestStatus __,
            Condition changedCondition,
            bool ___
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019134 token=0x6019134 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4015579")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401557A")]
        [FieldOffset(Offset = "0x0")]
        public ConditionExamineItem condition;

        [Token(Token = "0x401557B")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401557C")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x6019135")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019135 token=0x6019135 RVA=unavailable");
        }

        [Token(Token = "0x6019136")]
        internal double _003CConnectConditionExamineItem_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019136 token=0x6019136 RVA=unavailable");
        }

        [Token(Token = "0x6019137")]
        internal void _003CConnectConditionExamineItem_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019137 token=0x6019137 RVA=unavailable");
        }

        [Token(Token = "0x6019138")]
        internal void _003CConnectConditionExamineItem_003Eg__ExamineHandler_007C2(MongoID itemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019138 token=0x6019138 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x401557D")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401557E")]
        [FieldOffset(Offset = "0x0")]
        public ConditionLaunchFlare condition;

        [Token(Token = "0x401557F")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015580")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x6019139")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019139 token=0x6019139 RVA=unavailable");
        }

        [Token(Token = "0x601913A")]
        internal double _003CConnectConditionLaunchFlare_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601913A token=0x601913A RVA=unavailable");
        }

        [Token(Token = "0x601913B")]
        internal void _003CConnectConditionLaunchFlare_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601913B token=0x601913B RVA=unavailable");
        }

        [Token(Token = "0x601913C")]
        internal void _003CConnectConditionLaunchFlare_003Eg__ExamineHandler_007C2(MongoID itemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601913C token=0x601913C RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0<TConditionZone>
        where TConditionZone : ConditionZone
    {
        [Token(Token = "0x4015581")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015582")]
        [FieldOffset(Offset = "0x0")]
        public TConditionZone condition;

        [Token(Token = "0x4015583")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015584")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x4015585")]
        [FieldOffset(Offset = "0x0")]
        public Func<DroppedItem, bool> _003C_003E9__4;

        [Token(Token = "0x4015586")]
        [FieldOffset(Offset = "0x0")]
        public Predicate<DroppedItem> _003C_003E9__5;

        [Token(Token = "0x601913D")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601913D token=0x601913D RVA=unavailable");
        }

        [Token(Token = "0x601913E")]
        internal double _003CConnectConditionLeaveItemAtLocation_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601913E token=0x601913E RVA=unavailable");
        }

        [Token(Token = "0x601913F")]
        internal bool _003CConnectConditionLeaveItemAtLocation_003Eb__4(DroppedItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601913F token=0x601913F RVA=unavailable");
        }

        [Token(Token = "0x6019140")]
        internal void _003CConnectConditionLeaveItemAtLocation_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019140 token=0x6019140 RVA=unavailable");
        }

        [Token(Token = "0x6019141")]
        internal void _003CConnectConditionLeaveItemAtLocation_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019141 token=0x6019141 RVA=unavailable");
        }

        [Token(Token = "0x6019142")]
        internal bool _003CConnectConditionLeaveItemAtLocation_003Eb__5(DroppedItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019142 token=0x6019142 RVA=unavailable");
        }

        [Token(Token = "0x6019143")]
        internal void _003CConnectConditionLeaveItemAtLocation_003Eg__OnItemZoneDropped_007C3(string item, string zone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019143 token=0x6019143 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x4015587")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015588")]
        [FieldOffset(Offset = "0x0")]
        public ConditionCompletableItem condition;

        [Token(Token = "0x4015589")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401558A")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x6019144")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019144 token=0x6019144 RVA=unavailable");
        }

        [Token(Token = "0x6019145")]
        internal double _003CConnectConditionCompletableItem_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019145 token=0x6019145 RVA=unavailable");
        }

        [Token(Token = "0x6019146")]
        internal void _003CConnectConditionCompletableItem_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019146 token=0x6019146 RVA=unavailable");
        }

        [Token(Token = "0x6019147")]
        internal void _003CConnectConditionCompletableItem_003Eg__CompletableItemProgressChanged_007C2(MongoID templateId, bool completed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019147 token=0x6019147 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x401558B")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401558C")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401558D")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x401558E")]
        [FieldOffset(Offset = "0x0")]
        public ConditionTraderStanding condition;

        [Token(Token = "0x6019148")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019148 token=0x6019148 RVA=unavailable");
        }

        [Token(Token = "0x6019149")]
        internal double _003CConnectConditionTraderStanding_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019149 token=0x6019149 RVA=unavailable");
        }

        [Token(Token = "0x601914A")]
        internal void _003CConnectConditionTraderStanding_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601914A token=0x601914A RVA=unavailable");
        }

        [Token(Token = "0x601914B")]
        internal void _003CConnectConditionTraderStanding_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601914B token=0x601914B RVA=unavailable");
        }

        [Token(Token = "0x601914C")]
        internal float _003CConnectConditionTraderStanding_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601914C token=0x601914C RVA=unavailable");
        }

        [Token(Token = "0x601914D")]
        internal void _003CConnectConditionTraderStanding_003Eg__OnTraderStandingChanged_007C4(Profile.TraderInfo traderInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601914D token=0x601914D RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x401558F")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015590")]
        [FieldOffset(Offset = "0x0")]
        public ConditionTraderLoyalty condition;

        [Token(Token = "0x4015591")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015592")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x601914E")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601914E token=0x601914E RVA=unavailable");
        }

        [Token(Token = "0x601914F")]
        internal double _003CConnectConditionTraderLoyalty_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601914F token=0x601914F RVA=unavailable");
        }

        [Token(Token = "0x6019150")]
        internal void _003CConnectConditionTraderLoyalty_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019150 token=0x6019150 RVA=unavailable");
        }

        [Token(Token = "0x6019151")]
        internal void _003CConnectConditionTraderLoyalty_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019151 token=0x6019151 RVA=unavailable");
        }

        [Token(Token = "0x6019152")]
        internal float _003CConnectConditionTraderLoyalty_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019152 token=0x6019152 RVA=unavailable");
        }

        [Token(Token = "0x6019153")]
        internal void _003CConnectConditionTraderLoyalty_003Eg__OnTraderLoyaltyChanged_007C4(Profile.TraderInfo traderInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019153 token=0x6019153 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4015593")]
        [FieldOffset(Offset = "0x0")]
        public TaskConditionCounter counter;

        [Token(Token = "0x4015594")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x4015595")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x4015596")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x4015597")]
        [FieldOffset(Offset = "0x0")]
        public ConditionSellItemToTrader condition;

        [Token(Token = "0x6019154")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019154 token=0x6019154 RVA=unavailable");
        }

        [Token(Token = "0x6019155")]
        internal double _003CConnectConditionSellItemToTrader_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019155 token=0x6019155 RVA=unavailable");
        }

        [Token(Token = "0x6019156")]
        internal void _003CConnectConditionSellItemToTrader_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019156 token=0x6019156 RVA=unavailable");
        }

        [Token(Token = "0x6019157")]
        internal void _003CConnectConditionSellItemToTrader_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019157 token=0x6019157 RVA=unavailable");
        }

        [Token(Token = "0x6019158")]
        internal float _003CConnectConditionSellItemToTrader_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019158 token=0x6019158 RVA=unavailable");
        }

        [Token(Token = "0x6019159")]
        internal void _003CConnectConditionSellItemToTrader_003Eg__OnCounterChanged_007C4(TaskConditionCounter taskConditionCounter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019159 token=0x6019159 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041F9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4015598")]
        [FieldOffset(Offset = "0x0")]
        public TaskConditionCounter counter;

        [Token(Token = "0x4015599")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401559A")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401559B")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x401559C")]
        [FieldOffset(Offset = "0x0")]
        public ConditionCounterCreator condition;

        [Token(Token = "0x601915A")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601915A token=0x601915A RVA=unavailable");
        }

        [Token(Token = "0x601915B")]
        internal double _003CConnectConditionCounterCreator_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601915B token=0x601915B RVA=unavailable");
        }

        [Token(Token = "0x601915C")]
        internal void _003CConnectConditionCounterCreator_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601915C token=0x601915C RVA=unavailable");
        }

        [Token(Token = "0x601915D")]
        internal void _003CConnectConditionCounterCreator_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601915D token=0x601915D RVA=unavailable");
        }

        [Token(Token = "0x601915E")]
        internal float _003CConnectConditionCounterCreator_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601915E token=0x601915E RVA=unavailable");
        }

        [Token(Token = "0x601915F")]
        internal void _003CConnectConditionCounterCreator_003Eg__OnValueChanged_007C4(TaskConditionCounter _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601915F token=0x601915F RVA=unavailable");
        }
    }

    [Token(Token = "0x20041FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x401559D")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x401559E")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401559F")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40155A0")]
        [FieldOffset(Offset = "0x0")]
        public ConditionSkill condition;

        [Token(Token = "0x40155A1")]
        [FieldOffset(Offset = "0x0")]
        public Skill skill;

        [Token(Token = "0x6019160")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019160 token=0x6019160 RVA=unavailable");
        }

        [Token(Token = "0x6019161")]
        internal double _003CConnectConditionSkill_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019161 token=0x6019161 RVA=unavailable");
        }

        [Token(Token = "0x6019162")]
        internal void _003CConnectConditionSkill_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019162 token=0x6019162 RVA=unavailable");
        }

        [Token(Token = "0x6019163")]
        internal void _003CConnectConditionSkill_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019163 token=0x6019163 RVA=unavailable");
        }

        [Token(Token = "0x6019164")]
        internal float _003CConnectConditionSkill_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019164 token=0x6019164 RVA=unavailable");
        }

        [Token(Token = "0x6019165")]
        internal void _003CConnectConditionSkill_003Eg__OnUserSkillChanged_007C4(BaseSkill baseSkill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019165 token=0x6019165 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041FB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x40155A2")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155A3")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40155A4")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40155A5")]
        [FieldOffset(Offset = "0x0")]
        public ConditionLevel condition;

        [Token(Token = "0x6019166")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019166 token=0x6019166 RVA=unavailable");
        }

        [Token(Token = "0x6019167")]
        internal double _003CConnectConditionLevel_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019167 token=0x6019167 RVA=unavailable");
        }

        [Token(Token = "0x6019168")]
        internal void _003CConnectConditionLevel_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019168 token=0x6019168 RVA=unavailable");
        }

        [Token(Token = "0x6019169")]
        internal void _003CConnectConditionLevel_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019169 token=0x6019169 RVA=unavailable");
        }

        [Token(Token = "0x601916A")]
        internal float _003CConnectConditionLevel_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601916A token=0x601916A RVA=unavailable");
        }

        [Token(Token = "0x601916B")]
        internal void _003CConnectConditionLevel_003Eg__OnUserLevelChanged_007C4(int level, int diff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601916B token=0x601916B RVA=unavailable");
        }
    }

    [Token(Token = "0x20041FC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x40155A6")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155A7")]
        [FieldOffset(Offset = "0x0")]
        public ConditionPrestigeLevel condition;

        [Token(Token = "0x601916C")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601916C token=0x601916C RVA=unavailable");
        }

        [Token(Token = "0x601916D")]
        internal double _003CConnectConditionPrestigeLevel_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601916D token=0x601916D RVA=unavailable");
        }
    }

    [Token(Token = "0x20041FD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x40155A8")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155A9")]
        [FieldOffset(Offset = "0x0")]
        public ConditionSelectModifiers condition;

        [Token(Token = "0x40155AA")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40155AB")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x601916E")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601916E token=0x601916E RVA=unavailable");
        }

        [Token(Token = "0x601916F")]
        internal double _003CConnectConditionSelectModifiers_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601916F token=0x601916F RVA=unavailable");
        }

        [Token(Token = "0x6019170")]
        internal void _003CConnectConditionSelectModifiers_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019170 token=0x6019170 RVA=unavailable");
        }

        [Token(Token = "0x6019171")]
        internal int _003CConnectConditionSelectModifiers_003Eg__GetCurrentValue_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019171 token=0x6019171 RVA=unavailable");
        }

        [Token(Token = "0x6019172")]
        internal void _003CConnectConditionSelectModifiers_003Eg__OnModifiersChanged_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019172 token=0x6019172 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041FE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x40155AC")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155AD")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40155AE")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40155AF")]
        [FieldOffset(Offset = "0x0")]
        public ConditionGlobalVariableValue condition;

        [Token(Token = "0x6019173")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019173 token=0x6019173 RVA=unavailable");
        }

        [Token(Token = "0x6019174")]
        internal double _003CConnectConditionGlobalVariableValue_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019174 token=0x6019174 RVA=unavailable");
        }

        [Token(Token = "0x6019175")]
        internal void _003CConnectConditionGlobalVariableValue_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019175 token=0x6019175 RVA=unavailable");
        }

        [Token(Token = "0x6019176")]
        internal void _003CConnectConditionGlobalVariableValue_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019176 token=0x6019176 RVA=unavailable");
        }

        [Token(Token = "0x6019177")]
        internal float _003CConnectConditionGlobalVariableValue_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019177 token=0x6019177 RVA=unavailable");
        }

        [Token(Token = "0x6019178")]
        internal void _003CConnectConditionGlobalVariableValue_003Eg__OnProfileVariableChanged_007C4(MongoID variableId, int variableValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019178 token=0x6019178 RVA=unavailable");
        }
    }

    [Token(Token = "0x20041FF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x40155B0")]
        [FieldOffset(Offset = "0x0")]
        public TaskConditionCounter counter;

        [Token(Token = "0x40155B1")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155B2")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40155B3")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40155B4")]
        [FieldOffset(Offset = "0x0")]
        public ConditionHandoverItem condition;

        [Token(Token = "0x6019179")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019179 token=0x6019179 RVA=unavailable");
        }

        [Token(Token = "0x601917A")]
        internal double _003CConnectConditionHandoverItem_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601917A token=0x601917A RVA=unavailable");
        }

        [Token(Token = "0x601917B")]
        internal void _003CConnectConditionHandoverItem_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601917B token=0x601917B RVA=unavailable");
        }

        [Token(Token = "0x601917C")]
        internal void _003CConnectConditionHandoverItem_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601917C token=0x601917C RVA=unavailable");
        }

        [Token(Token = "0x601917D")]
        internal float _003CConnectConditionHandoverItem_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601917D token=0x601917D RVA=unavailable");
        }

        [Token(Token = "0x601917E")]
        internal void _003CConnectConditionHandoverItem_003Eg__OnCounterChanged_007C4(TaskConditionCounter taskConditionCounter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601917E token=0x601917E RVA=unavailable");
        }
    }

    [Token(Token = "0x2004200")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x40155B5")]
        [FieldOffset(Offset = "0x0")]
        public ConditionFindItem condition;

        [Token(Token = "0x40155B6")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155B7")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40155B8")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x601917F")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601917F token=0x601917F RVA=unavailable");
        }

        [Token(Token = "0x6019180")]
        internal double _003CConnectConditionFindItem_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019180 token=0x6019180 RVA=unavailable");
        }

        [Token(Token = "0x6019181")]
        internal void _003CConnectConditionFindItem_003Eg__ConditionChangeHandler_007C1(
            TConditional externalConditional,
            EQuestStatus _,
            Condition externalCondition,
            bool __
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019181 token=0x6019181 RVA=unavailable");
        }

        [Token(Token = "0x6019182")]
        internal void _003CConnectConditionFindItem_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019182 token=0x6019182 RVA=unavailable");
        }

        [Token(Token = "0x6019183")]
        internal void _003CConnectConditionFindItem_003Eb__3(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019183 token=0x6019183 RVA=unavailable");
        }

        [Token(Token = "0x6019184")]
        internal float _003CConnectConditionFindItem_003Eg__GetCurrentValue_007C4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019184 token=0x6019184 RVA=unavailable");
        }

        [Token(Token = "0x6019185")]
        internal void _003CConnectConditionFindItem_003Eg__OnAddItem_007C5(AddItemEventArgs eventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019185 token=0x6019185 RVA=unavailable");
        }

        [Token(Token = "0x6019186")]
        internal void _003CConnectConditionFindItem_003Eg__OnRemoveItem_007C6(RemoveItemEventArgs eventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019186 token=0x6019186 RVA=unavailable");
        }
    }

    [Token(Token = "0x2004201")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x40155B9")]
        [FieldOffset(Offset = "0x0")]
        public TaskConditionCounter counter;

        [Token(Token = "0x40155BA")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManager<TConditional> _003C_003E4__this;

        [Token(Token = "0x40155BB")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40155BC")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40155BD")]
        [FieldOffset(Offset = "0x0")]
        public ConditionWeaponAssembly condition;

        [Token(Token = "0x6019187")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019187 token=0x6019187 RVA=unavailable");
        }

        [Token(Token = "0x6019188")]
        internal double _003CConnectConditionWeaponAssembly_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019188 token=0x6019188 RVA=unavailable");
        }

        [Token(Token = "0x6019189")]
        internal void _003CConnectConditionWeaponAssembly_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019189 token=0x6019189 RVA=unavailable");
        }

        [Token(Token = "0x601918A")]
        internal void _003CConnectConditionWeaponAssembly_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601918A token=0x601918A RVA=unavailable");
        }

        [Token(Token = "0x601918B")]
        internal float _003CConnectConditionWeaponAssembly_003Eg__GetCurrentValue_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601918B token=0x601918B RVA=unavailable");
        }

        [Token(Token = "0x601918C")]
        internal void _003CConnectConditionWeaponAssembly_003Eg__OnCounterChanged_007C4(TaskConditionCounter taskConditionCounter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601918C token=0x601918C RVA=unavailable");
        }
    }

    [Token(Token = "0x2004202")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x40155BE")]
        [FieldOffset(Offset = "0x0")]
        public QuestBook questBook;

        [Token(Token = "0x40155BF")]
        [FieldOffset(Offset = "0x0")]
        public ConditionFindItem condition;

        [Token(Token = "0x40155C0")]
        [FieldOffset(Offset = "0x0")]
        public Func<ConditionQuest, Quest> _003C_003E9__0;

        [Token(Token = "0x40155C1")]
        [FieldOffset(Offset = "0x0")]
        public Func<ConditionMultipleTargets, bool> _003C_003E9__4;

        [Token(Token = "0x40155C2")]
        [FieldOffset(Offset = "0x0")]
        public Func<KeyValuePair<EQuestStatus, ConditionCollection>, IEnumerable<ConditionMultipleTargets>> _003C_003E9__3;

        [Token(Token = "0x601918D")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601918D token=0x601918D RVA=unavailable");
        }

        [Token(Token = "0x601918E")]
        internal Quest _003CTryGetExternalItemCondition_003Eb__0(ConditionQuest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601918E token=0x601918E RVA=unavailable");
        }

        [Token(Token = "0x601918F")]
        internal IEnumerable<ConditionMultipleTargets> _003CTryGetExternalItemCondition_003Eb__3(
            KeyValuePair<EQuestStatus, ConditionCollection> x
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601918F token=0x601918F RVA=unavailable");
        }

        [Token(Token = "0x6019190")]
        internal bool _003CTryGetExternalItemCondition_003Eb__4(ConditionMultipleTargets questCondition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019190 token=0x6019190 RVA=unavailable");
        }
    }

    [Token(Token = "0x2004203")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_0
    {
        [Token(Token = "0x40155C3")]
        [FieldOffset(Offset = "0x0")]
        public Condition exceptCondition;

        [Token(Token = "0x40155C4")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x6019191")]
        public _003C_003Ec__DisplayClass54_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019191 token=0x6019191 RVA=unavailable");
        }

        [Token(Token = "0x6019192")]
        internal bool _003CTestConditionsExcept_003Eb__1(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019192 token=0x6019192 RVA=unavailable");
        }

        [Token(Token = "0x6019193")]
        internal bool _003CTestConditionsExcept_003Eb__2(Condition condition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019193 token=0x6019193 RVA=unavailable");
        }
    }

    [Token(Token = "0x2004204")]
    [CompilerGenerated]
    private sealed class _003CGetItemsForConditionIEnumerable_003Ed__44
        : IEnumerable<Item>,
            IEnumerable,
            IEnumerator<Item>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40155C5")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x40155C6")]
        [FieldOffset(Offset = "0x0")]
        private Item _003C_003E2__current;

        [Token(Token = "0x40155C7")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40155C8")]
        [FieldOffset(Offset = "0x0")]
        private Inventory inventory;

        [Token(Token = "0x40155C9")]
        [FieldOffset(Offset = "0x0")]
        public Inventory _003C_003E3__inventory;

        [Token(Token = "0x40155CA")]
        [FieldOffset(Offset = "0x0")]
        private EPlayerItems source;

        [Token(Token = "0x40155CB")]
        [FieldOffset(Offset = "0x0")]
        public EPlayerItems _003C_003E3__source;

        [Token(Token = "0x40155CC")]
        [FieldOffset(Offset = "0x0")]
        private ConditionItem condition;

        [Token(Token = "0x40155CD")]
        [FieldOffset(Offset = "0x0")]
        public ConditionItem _003C_003E3__condition;

        [Token(Token = "0x40155CE")]
        [FieldOffset(Offset = "0x0")]
        private IBaseHandbook _003Chandbook_003E5__2;

        [Token(Token = "0x40155CF")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<Item> _003C_003E7__wrap2;

        [Token(Token = "0x17003EA6")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x6019198")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019198 token=0x6019198 RVA=unavailable"); }
        }

        [Token(Token = "0x17003EA7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601919A")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601919A token=0x601919A RVA=unavailable"); }
        }

        [Token(Token = "0x6019194")]
        [DebuggerHidden]
        public _003CGetItemsForConditionIEnumerable_003Ed__44(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019194 token=0x6019194 RVA=unavailable");
        }

        [Token(Token = "0x6019195")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019195 token=0x6019195 RVA=unavailable");
        }

        [Token(Token = "0x6019196")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019196 token=0x6019196 RVA=unavailable");
        }

        [Token(Token = "0x6019197")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019197 token=0x6019197 RVA=unavailable");
        }

        [Token(Token = "0x6019199")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019199 token=0x6019199 RVA=unavailable");
        }

        [Token(Token = "0x601919B")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601919B token=0x601919B RVA=unavailable");
        }

        [Token(Token = "0x601919C")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601919C token=0x601919C RVA=unavailable");
        }
    }

    [Token(Token = "0x401554C")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ConditionValueChangeDelegate m_OnConditionValueChanged;

    [Token(Token = "0x401554D")]
    [FieldOffset(Offset = "0x0")]
    protected readonly Profile Profile;

    [Token(Token = "0x401554E")]
    [FieldOffset(Offset = "0x0")]
    private readonly QuestBook _questBook;

    [Token(Token = "0x401554F")]
    [FieldOffset(Offset = "0x0")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x4015550")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<string, List<TConditional>> _missedQuestsPendingConditions;

    [Token(Token = "0x14000519")]
    public event ConditionValueChangeDelegate OnConditionValueChanged
    {
        [Token(Token = "0x60190CE")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190CE token=0x60190CE RVA=unavailable"); }
        [Token(Token = "0x60190CF")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190CF token=0x60190CF RVA=unavailable"); }
    }

    [Token(Token = "0x60190D0")]
    public abstract EPlayerItems GetPlayerItemSource(ConditionItem condition);

    [Token(Token = "0x60190D1")]
    protected ConditionsConnectorsManager(Profile profile, InventoryController inventoryController, QuestBook questBook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D1 token=0x60190D1 RVA=unavailable");
    }

    [Token(Token = "0x60190D2")]
    public abstract void SetConditionCurrentValue(
        Profile profile,
        TConditional conditional,
        Condition condition,
        double value,
        bool notify = true
    );

    [Token(Token = "0x60190D3")]
    public void InvokeConditionValueChanged(TConditional conditional, EQuestStatus status, Condition condition, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D3 token=0x60190D3 RVA=unavailable");
    }

    [Token(Token = "0x60190D4")]
    protected virtual void InvokeConditionsConnector(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D4 token=0x60190D4 RVA=unavailable");
    }

    [Token(Token = "0x60190D5")]
    public void SetDefaultConditionValueGetter(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D5 token=0x60190D5 RVA=unavailable");
    }

    [Token(Token = "0x60190D6")]
    private double FinishedValueGetter(TConditional conditional, ConditionProgressChecker checker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D6 token=0x60190D6 RVA=unavailable");
    }

    [Token(Token = "0x60190D7")]
    private void ConnectCondition(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D7 token=0x60190D7 RVA=unavailable");
    }

    [Token(Token = "0x60190D8")]
    public void ManageConditionsConnections(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D8 token=0x60190D8 RVA=unavailable");
    }

    [Token(Token = "0x60190D9")]
    private void ConnectConditionQuest(TConditional quest, EQuestStatus status, ConditionQuest condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190D9 token=0x60190D9 RVA=unavailable");
    }

    [Token(Token = "0x60190DA")]
    private void ConnectConditionVisitPlace(TConditional conditional, EQuestStatus status, ConditionVisitPlace condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190DA token=0x60190DA RVA=unavailable");
    }

    [Token(Token = "0x60190DB")]
    private void ConnectConditionLocationTrigger(TConditional conditional, EQuestStatus status, ConditionLocationTrigger condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190DB token=0x60190DB RVA=unavailable");
    }

    [Token(Token = "0x60190DC")]
    private void ConnectConditionSearchAndDestroy(TConditional conditional, EQuestStatus status, ConditionSearchAndDestroy condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190DC token=0x60190DC RVA=unavailable");
    }

    [Token(Token = "0x60190DD")]
    private void ConnectConditionStatistic(TConditional conditional, EQuestStatus status, ConditionStatistic condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190DD token=0x60190DD RVA=unavailable");
    }

    [Token(Token = "0x60190DE")]
    private void ConnectConditionCompletedCondition(TConditional conditional, ConditionCompleteCondition condition, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190DE token=0x60190DE RVA=unavailable");
    }

    [Token(Token = "0x60190DF")]
    private void ConnectConditionExamineItem(TConditional conditional, ConditionExamineItem condition, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190DF token=0x60190DF RVA=unavailable");
    }

    [Token(Token = "0x60190E0")]
    private void ConnectConditionLaunchFlare(TConditional conditional, ConditionLaunchFlare condition, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E0 token=0x60190E0 RVA=unavailable");
    }

    [Token(Token = "0x60190E1")]
    private void ConnectConditionLeaveItemAtLocation<TConditionZone>(
        TConditional conditional,
        EQuestStatus status,
        TConditionZone condition
    )
        where TConditionZone : ConditionZone
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E1 token=0x60190E1 RVA=unavailable");
    }

    [Token(Token = "0x60190E2")]
    private void ConnectConditionCompletableItem(TConditional conditional, EQuestStatus status, ConditionCompletableItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E2 token=0x60190E2 RVA=unavailable");
    }

    [Token(Token = "0x60190E3")]
    private void ConnectConditionTraderStanding(TConditional conditional, EQuestStatus status, ConditionTraderStanding condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E3 token=0x60190E3 RVA=unavailable");
    }

    [Token(Token = "0x60190E4")]
    private void ConnectConditionTraderLoyalty(TConditional conditional, EQuestStatus status, ConditionTraderLoyalty condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E4 token=0x60190E4 RVA=unavailable");
    }

    [Token(Token = "0x60190E5")]
    private void ConnectConditionSellItemToTrader(TConditional conditional, EQuestStatus status, ConditionSellItemToTrader condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E5 token=0x60190E5 RVA=unavailable");
    }

    [Token(Token = "0x60190E6")]
    private void ConnectConditionCounterCreator(TConditional conditional, EQuestStatus status, ConditionCounterCreator condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E6 token=0x60190E6 RVA=unavailable");
    }

    [Token(Token = "0x60190E7")]
    private void ConnectConditionSkill(TConditional conditional, EQuestStatus status, ConditionSkill condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E7 token=0x60190E7 RVA=unavailable");
    }

    [Token(Token = "0x60190E8")]
    private void ConnectConditionLevel(TConditional conditional, EQuestStatus status, ConditionLevel condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E8 token=0x60190E8 RVA=unavailable");
    }

    [Token(Token = "0x60190E9")]
    private void ConnectConditionPrestigeLevel(TConditional conditional, ConditionPrestigeLevel condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190E9 token=0x60190E9 RVA=unavailable");
    }

    [Token(Token = "0x60190EA")]
    private void ConnectConditionSelectModifiers(TConditional conditional, EQuestStatus status, ConditionSelectModifiers condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190EA token=0x60190EA RVA=unavailable");
    }

    [Token(Token = "0x60190EB")]
    private void ConnectConditionGlobalVariableValue(TConditional conditional, EQuestStatus status, ConditionGlobalVariableValue condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190EB token=0x60190EB RVA=unavailable");
    }

    [Token(Token = "0x60190EC")]
    private void ConnectConditionHandoverItem(TConditional conditional, EQuestStatus status, ConditionHandoverItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190EC token=0x60190EC RVA=unavailable");
    }

    [Token(Token = "0x60190ED")]
    private void ConnectConditionFindItem(TConditional conditional, EQuestStatus status, ConditionFindItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190ED token=0x60190ED RVA=unavailable");
    }

    [Token(Token = "0x60190EE")]
    private void ConnectConditionWeaponAssembly(TConditional conditional, EQuestStatus status, ConditionWeaponAssembly condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190EE token=0x60190EE RVA=unavailable");
    }

    [Token(Token = "0x60190EF")]
    protected virtual int GetFindItemConditionCount(TConditional conditional, ConditionFindItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190EF token=0x60190EF RVA=unavailable");
    }

    [Token(Token = "0x60190F0")]
    private static bool TryGetOwnParentCondition(
        TConditional conditional,
        ConditionFindItem condition,
        bool forced,
        out ConditionMultipleTargets foundCondition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F0 token=0x60190F0 RVA=unavailable");
    }

    [Token(Token = "0x60190F1")]
    private static bool TryGetExternalItemCondition(
        QuestBook questBook,
        TConditional conditional,
        ConditionFindItem condition,
        bool forced,
        out ConditionMultipleTargets foundCondition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F1 token=0x60190F1 RVA=unavailable");
    }

    [Token(Token = "0x60190F2")]
    private static bool HasMatchingTargets(ConditionFindItem itemCondition, ConditionMultipleTargets externalCondition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F2 token=0x60190F2 RVA=unavailable");
    }

    [Token(Token = "0x60190F3")]
    protected virtual int GetItemsForConditionCount(Inventory inventory, ConditionFindItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F3 token=0x60190F3 RVA=unavailable");
    }

    [Token(Token = "0x60190F4")]
    [IteratorStateMachine(typeof(ConditionsConnectorsManager<>._003CGetItemsForConditionIEnumerable_003Ed__44))]
    public static IEnumerable<Item> GetItemsForConditionIEnumerable(Inventory inventory, ConditionItem condition, EPlayerItems source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F4 token=0x60190F4 RVA=unavailable");
    }

    [Token(Token = "0x60190F5")]
    public static bool IsItemValidForCondition(Inventory inventory, ConditionItem condition, Item item, IBaseHandbook handbook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F5 token=0x60190F5 RVA=unavailable");
    }

    [Token(Token = "0x60190F6")]
    private static bool CheckForValidParent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F6 token=0x60190F6 RVA=unavailable");
    }

    [Token(Token = "0x60190F7")]
    private static bool IsInLockedSlot(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F7 token=0x60190F7 RVA=unavailable");
    }

    [Token(Token = "0x60190F8")]
    private static bool HasLockedSelfOrMergedParent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F8 token=0x60190F8 RVA=unavailable");
    }

    [Token(Token = "0x60190F9")]
    private static bool ContainsPass(Item item, ConditionItem condition, IBaseHandbook handbook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190F9 token=0x60190F9 RVA=unavailable");
    }

    [Token(Token = "0x60190FA")]
    private static bool CheckItemPredicate(Inventory inventory, ConditionItem condition, Item currentItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190FA token=0x60190FA RVA=unavailable");
    }

    [Token(Token = "0x60190FB")]
    private static bool FindInItemPass(Item item, ConditionItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190FB token=0x60190FB RVA=unavailable");
    }

    [Token(Token = "0x60190FC")]
    private static bool VitalPartsAcceptable(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190FC token=0x60190FC RVA=unavailable");
    }

    [Token(Token = "0x60190FD")]
    private static bool CheckRecodableComponent(Item item, ConditionItem conditionItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190FD token=0x60190FD RVA=unavailable");
    }

    [Token(Token = "0x60190FE")]
    protected bool TestConditionsExcept(TConditional conditional, Condition exceptCondition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190FE token=0x60190FE RVA=unavailable");
    }

    [Token(Token = "0x60190FF")]
    private void ForceReset(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190FF token=0x60190FF RVA=unavailable");
    }

    [Token(Token = "0x6019100")]
    public void ClearConditions(TConditional conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019100 token=0x6019100 RVA=unavailable");
    }
}
