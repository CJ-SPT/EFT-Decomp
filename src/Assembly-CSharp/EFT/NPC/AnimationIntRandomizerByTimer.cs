// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NPC;

[Token(Token = "0x20022F8")]
public class AnimationIntRandomizerByTimer : MonoBehaviour
{
    [Token(Token = "0x20022F9")]
    [CompilerGenerated]
    private sealed class _003CRandomizeCooldown_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C887")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C888")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400C889")]
        [FieldOffset(Offset = "0x20")]
        public AnimationIntRandomizerByTimer _003C_003E4__this;

        [Token(Token = "0x400C88A")]
        [FieldOffset(Offset = "0x28")]
        private float _003Cduration_003E5__2;

        [Token(Token = "0x400C88B")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CresetOnDefaultTimer_003E5__3;

        [Token(Token = "0x400C88C")]
        [FieldOffset(Offset = "0x30")]
        private float _003CnormalizedTime_003E5__4;

        [Token(Token = "0x17001FE5")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600DFA6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA6 token=0x600DFA6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001FE6")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600DFA8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA8 token=0x600DFA8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600DFA3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRandomizeCooldown_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA3 token=0x600DFA3 RVA=0x6C2010");
        }

        [Token(Token = "0x600DFA4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA4 token=0x600DFA4 RVA=0x6C2000");
        }

        [Token(Token = "0x600DFA5")]
        [Address(RVA = "0xC63230", Offset = "0xC61C30", VA = "0x180C63230", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA5 token=0x600DFA5 RVA=0xC63230");
        }

        [Token(Token = "0x600DFA7")]
        [Address(RVA = "0xC634F0", Offset = "0xC61EF0", VA = "0x180C634F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA7 token=0x600DFA7 RVA=0xC634F0");
        }
    }

    [Token(Token = "0x400C87D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _targetAnimator;

    [Token(Token = "0x400C87E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Vector2 _randomizeMinMaxSeconds;

    [Token(Token = "0x400C87F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private string _paramForRandomize;

    [Token(Token = "0x400C880")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _defaultValue;

    [Token(Token = "0x400C881")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Vector2 _randomValueFromTo;

    [Token(Token = "0x400C882")]
    [FieldOffset(Offset = "0x44")]
    [Header("If false - fills list and randomize from it repeatedly")]
    [SerializeField]
    private bool fullRandom;

    [Token(Token = "0x400C883")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private BaseEventFilter _startWorkFilter;

    [Token(Token = "0x400C884")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private BaseEventFilter _stopWorkFilter;

    [Token(Token = "0x400C885")]
    [FieldOffset(Offset = "0x58")]
    private Coroutine _randomizeCooldownCoroutine;

    [Token(Token = "0x400C886")]
    [FieldOffset(Offset = "0x60")]
    private List<int> _valuesForRandomize;

    [Token(Token = "0x600DF9A")]
    [Address(RVA = "0xC62940", Offset = "0xC61340", VA = "0x180C62940")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF9A token=0x600DF9A RVA=0xC62940");
    }

    [Token(Token = "0x600DF9B")]
    [Address(RVA = "0xC62A30", Offset = "0xC61430", VA = "0x180C62A30")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF9B token=0x600DF9B RVA=0xC62A30");
    }

    [Token(Token = "0x600DF9C")]
    [Address(RVA = "0xC62B80", Offset = "0xC61580", VA = "0x180C62B80")]
    private void RefillValuesForRandomize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF9C token=0x600DF9C RVA=0xC62B80");
    }

    [Token(Token = "0x600DF9D")]
    [Address(RVA = "0xC62C60", Offset = "0xC61660", VA = "0x180C62C60")]
    private void OnStartFilterPassed(BaseEventFilter ef, BaseEvent ev)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF9D token=0x600DF9D RVA=0xC62C60");
    }

    [Token(Token = "0x600DF9E")]
    [Address(RVA = "0xC62CE0", Offset = "0xC616E0", VA = "0x180C62CE0")]
    private void OnEndFilterPassed(BaseEventFilter ef, BaseEvent ev)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF9E token=0x600DF9E RVA=0xC62CE0");
    }

    [Token(Token = "0x600DF9F")]
    [Address(RVA = "0xC62D60", Offset = "0xC61760", VA = "0x180C62D60")]
    private void ToggleRandomizationCycles(bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF9F token=0x600DF9F RVA=0xC62D60");
    }

    [Token(Token = "0x600DFA0")]
    [Address(RVA = "0xC62E60", Offset = "0xC61860", VA = "0x180C62E60")]
    private void Randomize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA0 token=0x600DFA0 RVA=0xC62E60");
    }

    [Token(Token = "0x600DFA1")]
    [Address(RVA = "0xC63090", Offset = "0xC61A90", VA = "0x180C63090")]
    [IteratorStateMachine(typeof(_003CRandomizeCooldown_003Ed__17))]
    private IEnumerator RandomizeCooldown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA1 token=0x600DFA1 RVA=0xC63090");
    }

    [Token(Token = "0x600DFA2")]
    [Address(RVA = "0xC63130", Offset = "0xC61B30", VA = "0x180C63130")]
    public AnimationIntRandomizerByTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFA2 token=0x600DFA2 RVA=0xC63130");
    }
}
