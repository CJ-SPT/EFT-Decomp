// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Assets.Scripts.Utils;

[Token(Token = "0x2001497")]
public class StateMachine
{
    [Token(Token = "0x2001498")]
    private class State
    {
        [Serializable]
        [Token(Token = "0x2001499")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4007D33")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x600849F")]
            [Address(RVA = "0x236FB20", Offset = "0x236E520", VA = "0x18236FB20")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600849F token=0x600849F RVA=0x236FB20");
            }

            [Token(Token = "0x60084A0")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A0 token=0x60084A0 RVA=0x6C2000");
            }

            [Token(Token = "0x60084A1")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            internal void _003C_002Ecctor_003Eb__8_0(bool s, bool e)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A1 token=0x60084A1 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4007D2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Enum My;

        [Token(Token = "0x4007D2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ActionDel Action;

        [Token(Token = "0x4007D2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float Duration;

        [Token(Token = "0x4007D30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<int, Event> Events;

        [Token(Token = "0x4007D31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int OnTimeEndState;

        [Token(Token = "0x4007D32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static readonly ActionDel None;

        [Token(Token = "0x600849C")]
        [Address(RVA = "0x236F750", Offset = "0x236E150", VA = "0x18236F750")]
        public void Initialize(Enum my, ActionDel action, float duration, int onTimeEndState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600849C token=0x600849C RVA=0x236F750");
        }

        [Token(Token = "0x600849D")]
        [Address(RVA = "0x236F890", Offset = "0x236E290", VA = "0x18236F890")]
        public State()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600849D token=0x600849D RVA=0x236F890");
        }

        [Token(Token = "0x600849E")]
        [Address(RVA = "0x236F950", Offset = "0x236E350", VA = "0x18236F950")]
        static State()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600849E token=0x600849E RVA=0x236F950");
        }
    }

    [Token(Token = "0x200149A")]
    private class Event
    {
        [Token(Token = "0x200149B")]
        private class Case
        {
            [Token(Token = "0x4007D37")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Func<bool> _action;

            [Token(Token = "0x4007D38")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public int _state;

            [Token(Token = "0x60084A6")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Case()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A6 token=0x60084A6 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4007D34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private List<Case> _cases;

        [Token(Token = "0x4007D35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Func<Enum> _func;

        [Token(Token = "0x4007D36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int DefaultState;

        [Token(Token = "0x60084A2")]
        [Address(RVA = "0x236FBC0", Offset = "0x236E5C0", VA = "0x18236FBC0")]
        public int GetNextState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A2 token=0x60084A2 RVA=0x236FBC0");
        }

        [Token(Token = "0x60084A3")]
        [Address(RVA = "0x236FDC0", Offset = "0x236E7C0", VA = "0x18236FDC0")]
        public void AddCase(Func<bool> action, int state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A3 token=0x60084A3 RVA=0x236FDC0");
        }

        [Token(Token = "0x60084A4")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        public void SetFunc(Func<Enum> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A4 token=0x60084A4 RVA=0x759C30");
        }

        [Token(Token = "0x60084A5")]
        [Address(RVA = "0x236FEF0", Offset = "0x236E8F0", VA = "0x18236FEF0")]
        public Event()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084A5 token=0x60084A5 RVA=0x236FEF0");
        }
    }

    [Token(Token = "0x200149C")]
    public delegate void ActionDel(bool start, bool end);

    [Serializable]
    [Token(Token = "0x200149D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4007D39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4007D3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<Enum, float> _003C_003E9__10_0;

        [Token(Token = "0x60084AB")]
        [Address(RVA = "0x2370030", Offset = "0x236EA30", VA = "0x182370030")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084AB token=0x60084AB RVA=0x2370030");
        }

        [Token(Token = "0x60084AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084AC token=0x60084AC RVA=0x6C2000");
        }

        [Token(Token = "0x60084AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__10_0(Enum e, float f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084AD token=0x60084AD RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4007D27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private State[] _states;

    [Token(Token = "0x4007D28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<Enum, float> m_OnStartState;

    [Token(Token = "0x4007D29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private State _current;

    [Token(Token = "0x4007D2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private State _next;

    [Token(Token = "0x4007D2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private State _nextFromEvent;

    [Token(Token = "0x4007D2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private float _cashedNextTime;

    [Token(Token = "0x1700138A")]
    public Enum CurrentState
    {
        [Token(Token = "0x600848C")]
        [Address(RVA = "0x236E300", Offset = "0x236CD00", VA = "0x18236E300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600848C token=0x600848C RVA=0x236E300"); }
    }

    [Token(Token = "0x1400015F")]
    public event Action<Enum, float> OnStartState
    {
        [Token(Token = "0x600848A")]
        [Address(RVA = "0x236E0E0", Offset = "0x236CAE0", VA = "0x18236E0E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600848A token=0x600848A RVA=0x236E0E0"); }
        [Token(Token = "0x600848B")]
        [Address(RVA = "0x236E1F0", Offset = "0x236CBF0", VA = "0x18236E1F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600848B token=0x600848B RVA=0x236E1F0"); }
    }

    [Token(Token = "0x600848D")]
    [Address(RVA = "0x236E320", Offset = "0x236CD20", VA = "0x18236E320")]
    public StateMachine(Type stateEnumType, Enum defaultEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600848D token=0x600848D RVA=0x236E320");
    }

    [Token(Token = "0x600848E")]
    [Address(RVA = "0x236E8B0", Offset = "0x236D2B0", VA = "0x18236E8B0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600848E token=0x600848E RVA=0x236E8B0");
    }

    [Token(Token = "0x600848F")]
    [Address(RVA = "0x236EBB0", Offset = "0x236D5B0", VA = "0x18236EBB0")]
    public void DoEvent(Enum @event)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600848F token=0x600848F RVA=0x236EBB0");
    }

    [Token(Token = "0x6008490")]
    [Address(RVA = "0x236ECE0", Offset = "0x236D6E0", VA = "0x18236ECE0")]
    public void SetNextState(Enum state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008490 token=0x6008490 RVA=0x236ECE0");
    }

    [Token(Token = "0x6008491")]
    [Address(RVA = "0x236EDB0", Offset = "0x236D7B0", VA = "0x18236EDB0")]
    public void SetStateImmediate(Enum state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008491 token=0x6008491 RVA=0x236EDB0");
    }

    [Token(Token = "0x6008492")]
    [Address(RVA = "0x236EEF0", Offset = "0x236D8F0", VA = "0x18236EEF0")]
    public void AddState(Enum state, float duration, Enum onTimeEndState, [Optional] ActionDel action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008492 token=0x6008492 RVA=0x236EEF0");
    }

    [Token(Token = "0x6008493")]
    [Address(RVA = "0x236EFC0", Offset = "0x236D9C0", VA = "0x18236EFC0")]
    public void AddState(Enum state, [Optional] ActionDel action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008493 token=0x6008493 RVA=0x236EFC0");
    }

    [Token(Token = "0x6008494")]
    [Address(RVA = "0x236F080", Offset = "0x236DA80", VA = "0x18236F080")]
    public void AddTransition(Enum fromState, Enum @event, Func<Enum> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008494 token=0x6008494 RVA=0x236F080");
    }

    [Token(Token = "0x6008495")]
    [Address(RVA = "0x236F240", Offset = "0x236DC40", VA = "0x18236F240")]
    public void AddTransition(Enum fromState, Enum @event, Func<bool> action, Enum toState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008495 token=0x6008495 RVA=0x236F240");
    }

    [Token(Token = "0x6008496")]
    [Address(RVA = "0x236F270", Offset = "0x236DC70", VA = "0x18236F270")]
    public void AddTransition(Enum fromState, Enum @event, Enum toState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008496 token=0x6008496 RVA=0x236F270");
    }

    [Token(Token = "0x6008497")]
    [Address(RVA = "0x236F290", Offset = "0x236DC90", VA = "0x18236F290")]
    private void AddTransition(Enum fromState, Enum @event, Enum toState, Func<bool> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008497 token=0x6008497 RVA=0x236F290");
    }

    [Token(Token = "0x6008498")]
    [Address(RVA = "0x236F540", Offset = "0x236DF40", VA = "0x18236F540")]
    private void StartAnimation(Enum state, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008498 token=0x6008498 RVA=0x236F540");
    }

    [Token(Token = "0x6008499")]
    [Address(RVA = "0x236F620", Offset = "0x236E020", VA = "0x18236F620")]
    public void FixCurrentStateDuration(float newDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008499 token=0x6008499 RVA=0x236F620");
    }

    [Token(Token = "0x600849A")]
    [Address(RVA = "0x236F650", Offset = "0x236E050", VA = "0x18236F650")]
    public void SetStateDuration(Enum state, float newDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600849A token=0x600849A RVA=0x236F650");
    }

    [Token(Token = "0x600849B")]
    [Address(RVA = "0x236F6F0", Offset = "0x236E0F0", VA = "0x18236F6F0")]
    private bool TimePassed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600849B token=0x600849B RVA=0x236F6F0");
    }
}
