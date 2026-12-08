// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000E1")]
public static class MonoBehaviourExtensions
{
    [Token(Token = "0x20000E2")]
    [CompilerGenerated]
    private sealed class _003CTimerBehaviourCoroutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40005DD")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40005DE")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40005DF")]
        [FieldOffset(Offset = "0x20")]
        public bool ignoreTimeScale;

        [Token(Token = "0x40005E0")]
        [FieldOffset(Offset = "0x24")]
        public float? delay;

        [Token(Token = "0x40005E1")]
        [FieldOffset(Offset = "0x30")]
        public Action action;

        [Token(Token = "0x40005E2")]
        [FieldOffset(Offset = "0x38")]
        public bool repeatable;

        [Token(Token = "0x40005E3")]
        [FieldOffset(Offset = "0x3C")]
        private float _003Cstart_003E5__2;

        [Token(Token = "0x170001C4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60005B3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005B3 token=0x60005B3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170001C5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60005B5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005B5 token=0x60005B5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60005B0")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTimerBehaviourCoroutine_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005B0 token=0x60005B0 RVA=0x6C2010");
        }

        [Token(Token = "0x60005B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005B1 token=0x60005B1 RVA=0x6C2000");
        }

        [Token(Token = "0x60005B2")]
        [Address(RVA = "0x16FB310", Offset = "0x16F9D10", VA = "0x1816FB310", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005B2 token=0x60005B2 RVA=0x16FB310");
        }

        [Token(Token = "0x60005B4")]
        [Address(RVA = "0x16FB650", Offset = "0x16FA050", VA = "0x1816FB650", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005B4 token=0x60005B4 RVA=0x16FB650");
        }
    }

    [Token(Token = "0x60005A7")]
    [Address(RVA = "0x16FAB10", Offset = "0x16F9510", VA = "0x1816FAB10")]
    public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float delay, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A7 token=0x60005A7 RVA=0x16FAB10");
    }

    [Token(Token = "0x60005A8")]
    [Address(RVA = "0x16FAB90", Offset = "0x16F9590", VA = "0x1816FAB90")]
    public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float? delay, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A8 token=0x60005A8 RVA=0x16FAB90");
    }

    [Token(Token = "0x60005A9")]
    [Address(RVA = "0x16FABC0", Offset = "0x16F95C0", VA = "0x1816FABC0")]
    public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float delay, bool repeatable, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A9 token=0x60005A9 RVA=0x16FABC0");
    }

    [Token(Token = "0x60005AA")]
    [Address(RVA = "0x16FAC50", Offset = "0x16F9650", VA = "0x1816FAC50")]
    public static IEnumerator StartBehaviourTimer(
        this MonoBehaviour monoBehaviour,
        float? delay,
        bool repeatable,
        bool ignoreTimeScale,
        Action action
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AA token=0x60005AA RVA=0x16FAC50");
    }

    [Token(Token = "0x60005AB")]
    [Address(RVA = "0x16FAD50", Offset = "0x16F9750", VA = "0x1816FAD50")]
    public static void StopBehaviourTimer(this MonoBehaviour monoBehaviour, ref IEnumerator timerCoroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AB token=0x60005AB RVA=0x16FAD50");
    }

    [Token(Token = "0x60005AC")]
    [Address(RVA = "0x16FAE80", Offset = "0x16F9880", VA = "0x1816FAE80")]
    public static void TryStopCoroutine(this MonoBehaviour monoBehaviour, ref Coroutine coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AC token=0x60005AC RVA=0x16FAE80");
    }

    [Token(Token = "0x60005AD")]
    [Address(RVA = "0x16FAFB0", Offset = "0x16F99B0", VA = "0x1816FAFB0")]
    public static void TryStopCoroutine(this MonoBehaviour monoBehaviour, ref IEnumerator coroutine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AD token=0x60005AD RVA=0x16FAFB0");
    }

    [Token(Token = "0x60005AE")]
    [Address(RVA = "0x16FB0E0", Offset = "0x16F9AE0", VA = "0x1816FB0E0")]
    [IteratorStateMachine(typeof(_003CTimerBehaviourCoroutine_003Ed__7))]
    public static IEnumerator TimerBehaviourCoroutine(
        this MonoBehaviour monoBehaviour,
        float? delay,
        bool repeatable,
        bool ignoreTimeScale,
        Action action
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AE token=0x60005AE RVA=0x16FB0E0");
    }

    [Token(Token = "0x60005AF")]
    [Address(RVA = "0x16FB1B0", Offset = "0x16F9BB0", VA = "0x1816FB1B0")]
    public static bool IsNullOrDestroyed(this MonoBehaviour monoBehaviour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AF token=0x60005AF RVA=0x16FB1B0");
    }
}
