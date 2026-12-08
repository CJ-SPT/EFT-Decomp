// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UI.Hideout;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025C8")]
public sealed class WorkoutBehaviour : AreaBehaviour, IQteAreaBehaviour
{
    [Serializable]
    [Token(Token = "0x20025C9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D420")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D421")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Requirement, bool> _003C_003E9__25_0;

        [Token(Token = "0x400D422")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<QteEffect, bool> _003C_003E9__29_0;

        [Token(Token = "0x400D423")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<QteEffect, bool> _003C_003E9__33_0;

        [Token(Token = "0x600ED99")]
        [Address(RVA = "0xD5B920", Offset = "0xD5A320", VA = "0x180D5B920")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED99 token=0x600ED99 RVA=0xD5B920");
        }

        [Token(Token = "0x600ED9A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED9A token=0x600ED9A RVA=0x6C2000");
        }

        [Token(Token = "0x600ED9B")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003Cget_RequirementsPassed_003Eb__25_0(Requirement requirement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED9B token=0x600ED9B RVA=0xD240F0");
        }

        [Token(Token = "0x600ED9C")]
        [Address(RVA = "0xD5B9C0", Offset = "0xD5A3C0", VA = "0x180D5B9C0")]
        internal bool _003CProcess_003Eb__29_0(QteEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED9C token=0x600ED9C RVA=0xD5B9C0");
        }

        [Token(Token = "0x600ED9D")]
        [Address(RVA = "0xD5B9E0", Offset = "0xD5A3E0", VA = "0x180D5B9E0")]
        internal bool _003CTryToBrokeArm_003Eb__33_0(QteEffect x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED9D token=0x600ED9D RVA=0xD5B9E0");
        }
    }

    [Token(Token = "0x20025CA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x400D424")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int triggerLevel;

        [Token(Token = "0x600ED9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED9E token=0x600ED9E RVA=0x6C2000");
        }

        [Token(Token = "0x600ED9F")]
        [Address(RVA = "0xD16760", Offset = "0xD15160", VA = "0x180D16760")]
        internal bool _003CChooseDumbbells_003Eb__0(QteHandleData.PropsVariantData p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED9F token=0x600ED9F RVA=0xD16760");
        }
    }

    [Token(Token = "0x20025CB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x400D425")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public WorkoutBehaviour _003C_003E4__this;

        [Token(Token = "0x400D426")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public PerkManager perks;

        [Token(Token = "0x600EDA0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDA0 token=0x600EDA0 RVA=0x6C2000");
        }

        [Token(Token = "0x600EDA1")]
        [Address(RVA = "0xD5BA00", Offset = "0xD5A400", VA = "0x180D5BA00")]
        internal bool _003CCalculateExperience_003Eb__0(QteEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDA1 token=0x600EDA1 RVA=0xD5BA00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025CC")]
    [CompilerGenerated]
    private struct _003CProcess_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x400D427")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D428")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D429")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WorkoutBehaviour _003C_003E4__this;

        [Token(Token = "0x400D42A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuickTimeEvent[] quickTimeEvents;

        [Token(Token = "0x400D42B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private QTEResult _003Cresult_003E5__2;

        [Token(Token = "0x400D42C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400D42D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<QTEResult> _003C_003Eu__2;

        [Token(Token = "0x600EDA2")]
        [Address(RVA = "0xD5BB70", Offset = "0xD5A570", VA = "0x180D5BB70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDA2 token=0x600EDA2 RVA=0xD5BB70");
        }

        [Token(Token = "0x600EDA3")]
        [Address(RVA = "0xD5C9C0", Offset = "0xD5B3C0", VA = "0x180D5C9C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EDA3 token=0x600EDA3 RVA=0xD5C9C0");
        }
    }

    [Token(Token = "0x400D40C")]
    private const int MIN_STRENGTH_SKILL_LEVEL = 0;

    [Token(Token = "0x400D40D")]
    private const int AVERAGE_STRENGTH_SKILL_LEVEL = 1000;

    [Token(Token = "0x400D40E")]
    private const int MAX_STRENGTH_SKILL_LEVEL = 2500;

    [Token(Token = "0x400D40F")]
    private const int BLACK_SCREEN_AWAIT_TIME_BEFORE_QTE = 1000;

    [Token(Token = "0x400D410")]
    private const int DELAY_AFTER_QTE_FINISH = 2000;

    [Token(Token = "0x400D411")]
    private const int BLACK_SCREEN_AWAIT_TIME_AFTER_QTE = 500;

    [Token(Token = "0x400D412")]
    private const string WORKOUT_BROKEN_ARM_BLOCKER_MESSAGE = "WorkoutBrokenArmBlockerMessage";

    [Token(Token = "0x400D413")]
    private const string WORKOUT_TIRED_BLOCKER_MESSAGE = "WorkoutTiredBlockerMessage";

    [Token(Token = "0x400D414")]
    private const string ARM_BROKE_MESSAGE = "arm broke";

    [Token(Token = "0x400D415")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private HideoutPlayerOwner _playerOwner;

    [Token(Token = "0x400D416")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private OfflineHealthController _offlineHealthController;

    [Token(Token = "0x400D417")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _energyReduceSuccessAmount;

    [Token(Token = "0x400D418")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float _hydrationReduceSuccessAmount;

    [Token(Token = "0x400D419")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private float _energyReduceFailAmount;

    [Token(Token = "0x400D41A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private float _hydrationReduceFailAmount;

    [Token(Token = "0x400D41B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private QTEController _qteController;

    [Token(Token = "0x400D41C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private QteHandleData _qteData;

    [Token(Token = "0x400D41D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private List<QteHandleData.PropsData> _propsData;

    [Token(Token = "0x400D41E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private List<Transform> _instantiatedProps;

    [Token(Token = "0x400D41F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private HideoutRepresentation _hideout;

    [Token(Token = "0x1700225F")]
    private Vector3 UnseenPosition
    {
        [Token(Token = "0x600ED8A")]
        [Address(RVA = "0xD57EC0", Offset = "0xD568C0", VA = "0x180D57EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED8A token=0x600ED8A RVA=0xD57EC0"); }
    }

    [Token(Token = "0x17002260")]
    private bool HasBrokenArm
    {
        [Token(Token = "0x600ED8B")]
        [Address(RVA = "0xD57EE0", Offset = "0xD568E0", VA = "0x180D57EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED8B token=0x600ED8B RVA=0xD57EE0"); }
    }

    [Token(Token = "0x17002261")]
    private bool RequirementsPassed
    {
        [Token(Token = "0x600ED8C")]
        [Address(RVA = "0xD57FA0", Offset = "0xD569A0", VA = "0x180D57FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED8C token=0x600ED8C RVA=0xD57FA0"); }
    }

    [Token(Token = "0x600ED8D")]
    [Address(RVA = "0xD58120", Offset = "0xD56B20", VA = "0x180D58120", Slot = "14")]
    public void StartQte(HideoutPlayerOwner owner, QteHandleData qteData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED8D token=0x600ED8D RVA=0xD58120");
    }

    [Token(Token = "0x600ED8E")]
    [Address(RVA = "0xD58840", Offset = "0xD57240", VA = "0x180D58840")]
    private void ChooseDumbbells()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED8E token=0x600ED8E RVA=0xD58840");
    }

    [Token(Token = "0x600ED8F")]
    [Address(RVA = "0xD59050", Offset = "0xD57A50", VA = "0x180D59050")]
    private void ExtractQteData(QteData qteData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED8F token=0x600ED8F RVA=0xD59050");
    }

    [Token(Token = "0x600ED90")]
    [Address(RVA = "0xD59610", Offset = "0xD58010", VA = "0x180D59610")]
    [AsyncStateMachine(typeof(_003CProcess_003Ed__29))]
    private Task Process(QuickTimeEvent[] quickTimeEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED90 token=0x600ED90 RVA=0xD59610");
    }

    [Token(Token = "0x600ED91")]
    [Address(RVA = "0xD59820", Offset = "0xD58220", VA = "0x180D59820")]
    private void OnSingleQteFinished(bool succeed, QTEResult qteResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED91 token=0x600ED91 RVA=0xD59820");
    }

    [Token(Token = "0x600ED92")]
    [Address(RVA = "0xD598C0", Offset = "0xD582C0", VA = "0x180D598C0")]
    private void PlayAnimation(bool succeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED92 token=0x600ED92 RVA=0xD598C0");
    }

    [Token(Token = "0x600ED93")]
    [Address(RVA = "0xD59A70", Offset = "0xD58470", VA = "0x180D59A70")]
    private void PlaySound(string soundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED93 token=0x600ED93 RVA=0xD59A70");
    }

    [Token(Token = "0x600ED94")]
    [Address(RVA = "0xD59F50", Offset = "0xD58950", VA = "0x180D59F50")]
    private void TryToBrokeArm(int coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED94 token=0x600ED94 RVA=0xD59F50");
    }

    [Token(Token = "0x600ED95")]
    [Address(RVA = "0xD5A4F0", Offset = "0xD58EF0", VA = "0x180D5A4F0")]
    private void CalculateExperience()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED95 token=0x600ED95 RVA=0xD5A4F0");
    }

    [Token(Token = "0x600ED96")]
    [Address(RVA = "0xD5AC20", Offset = "0xD59620", VA = "0x180D5AC20")]
    private void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED96 token=0x600ED96 RVA=0xD5AC20");
    }

    [Token(Token = "0x600ED97")]
    [Address(RVA = "0xD5B070", Offset = "0xD59A70", VA = "0x180D5B070")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED97 token=0x600ED97 RVA=0xD5B070");
    }

    [Token(Token = "0x600ED98")]
    [Address(RVA = "0xD5B840", Offset = "0xD5A240", VA = "0x180D5B840")]
    public WorkoutBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED98 token=0x600ED98 RVA=0xD5B840");
    }
}
