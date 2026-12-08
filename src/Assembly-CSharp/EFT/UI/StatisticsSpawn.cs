// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Counters;
using EFT.UI.SessionEnd;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A77")]
public sealed class StatisticsSpawn : UIElement
{
    [Token(Token = "0x2003A78")]
    public enum EStatisticsType
    {
        [Token(Token = "0x4012E1C")]
        Overall,

        [Token(Token = "0x4012E1D")]
        Session,
    }

    [Token(Token = "0x2003A79")]
    public enum EStatGroupLayoutType
    {
        [Token(Token = "0x4012E1F")]
        Default,

        [Token(Token = "0x4012E20")]
        SameColumn,
    }

    [Token(Token = "0x2003A7A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003A7B")]
        private struct _003C_003CSpawnStats_003Eg__AwaitShowComplete_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4012E28")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012E29")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4012E2A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass5_0 _003C_003E4__this;

            [Token(Token = "0x4012E2B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x601655B")]
            [Address(RVA = "0x1637990", Offset = "0x1636390", VA = "0x181637990", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601655B token=0x601655B RVA=0x1637990");
            }

            [Token(Token = "0x601655C")]
            [Address(RVA = "0x1637F40", Offset = "0x1636940", VA = "0x181637F40", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601655C token=0x601655C RVA=0x1637F40");
            }
        }

        [Token(Token = "0x4012E21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public StatisticsSpawn _003C_003E4__this;

        [Token(Token = "0x4012E22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public StatGroupView prevGroupView;

        [Token(Token = "0x4012E23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<(StatGroupView, StatGroupView)> updateParents;

        [Token(Token = "0x4012E24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int currentViewCount;

        [Token(Token = "0x4012E25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public GameObject currentGroup;

        [Token(Token = "0x4012E26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AsyncViewList<SessionResultStatistics.StatGroup, StatGroupView> viewList;

        [Token(Token = "0x4012E27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x6016558")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016558 token=0x6016558 RVA=0x6C2000");
        }

        [Token(Token = "0x6016559")]
        [Address(RVA = "0x1637470", Offset = "0x1635E70", VA = "0x181637470")]
        internal void _003CSpawnStats_003Eb__0(SessionResultStatistics.StatGroup group, StatGroupView groupView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016559 token=0x6016559 RVA=0x1637470");
        }

        [Token(Token = "0x601655A")]
        [Address(RVA = "0x16377E0", Offset = "0x16361E0", VA = "0x1816377E0")]
        [AsyncStateMachine(typeof(_003C_003CSpawnStats_003Eg__AwaitShowComplete_007C1_003Ed))]
        internal Task _003CSpawnStats_003Eg__AwaitShowComplete_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601655A token=0x601655A RVA=0x16377E0");
        }
    }

    [Token(Token = "0x2003A7C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4012E2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HorizontalLayoutGroup group;

        [Token(Token = "0x601655D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601655D token=0x601655D RVA=0x6C2000");
        }

        [Token(Token = "0x601655E")]
        [Address(RVA = "0x1637FA0", Offset = "0x16369A0", VA = "0x181637FA0")]
        internal void _003CCreateVerticalGroup_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601655E token=0x601655E RVA=0x1637FA0");
        }
    }

    [Token(Token = "0x4012E18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private StatGroupView _statGroupViewTemplate;

    [Token(Token = "0x4012E19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _statsContainer;

    [Token(Token = "0x4012E1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private HorizontalLayoutGroup _horizontalGroup;

    [Token(Token = "0x6016555")]
    [Address(RVA = "0x16369F0", Offset = "0x16353F0", VA = "0x1816369F0")]
    internal void SpawnStats(Profile profile, CountersCollection counters, EStatisticsType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016555 token=0x6016555 RVA=0x16369F0");
    }

    [Token(Token = "0x6016556")]
    [Address(RVA = "0x1637230", Offset = "0x1635C30", VA = "0x181637230")]
    private GameObject CreateVerticalGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016556 token=0x6016556 RVA=0x1637230");
    }

    [Token(Token = "0x6016557")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public StatisticsSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016557 token=0x6016557 RVA=0xBD6320");
    }
}
