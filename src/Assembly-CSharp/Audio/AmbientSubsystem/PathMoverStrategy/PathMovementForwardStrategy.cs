// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.PathMoverStrategy;

[Token(Token = "0x2001290")]
public class PathMovementForwardStrategy : PathMovementStrategyBase
{
    [Token(Token = "0x2001291")]
    [CompilerGenerated]
    private sealed class _003CMoveCoroutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40070E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40070E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40070E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PathMovementForwardStrategy _003C_003E4__this;

        [Token(Token = "0x40070E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action onDone;

        [Token(Token = "0x40070E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003Cduration_003E5__2;

        [Token(Token = "0x40070E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _003CelapsedTime_003E5__3;

        [Token(Token = "0x1700125F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007963")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007963 token=0x6007963 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001260")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007965")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007965 token=0x6007965 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007960")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMoveCoroutine_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007960 token=0x6007960 RVA=0x6C2010");
        }

        [Token(Token = "0x6007961")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007961 token=0x6007961 RVA=0x6C2000");
        }

        [Token(Token = "0x6007962")]
        [Address(RVA = "0x2257130", Offset = "0x2255B30", VA = "0x182257130", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007962 token=0x6007962 RVA=0x2257130");
        }

        [Token(Token = "0x6007964")]
        [Address(RVA = "0x2257530", Offset = "0x2255F30", VA = "0x182257530", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007964 token=0x6007964 RVA=0x2257530");
        }
    }

    [Token(Token = "0x40070E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _progress;

    [Token(Token = "0x40070E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Coroutine _moveCoroutine;

    [Token(Token = "0x40070E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private float _startTime;

    [Token(Token = "0x1700125E")]
    public override EMovementStrategy MovementStrategy
    {
        [Token(Token = "0x600795B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600795B token=0x600795B RVA=0x6C3680"); }
    }

    [Token(Token = "0x600795A")]
    [Address(RVA = "0x2256BD0", Offset = "0x22555D0", VA = "0x182256BD0")]
    public PathMovementForwardStrategy(
        MonoBehaviour behaviour,
        IPositionTranslator posTranslator,
        Vector3[] points,
        float[] segmentLengths,
        float totalLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600795A token=0x600795A RVA=0x2256BD0");
    }

    [Token(Token = "0x600795C")]
    [Address(RVA = "0x2256C10", Offset = "0x2255610", VA = "0x182256C10", Slot = "12")]
    protected override void OnExecute([Optional] Action onDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600795C token=0x600795C RVA=0x2256C10");
    }

    [Token(Token = "0x600795D")]
    [Address(RVA = "0x2256DC0", Offset = "0x22557C0", VA = "0x182256DC0")]
    [IteratorStateMachine(typeof(_003CMoveCoroutine_003Ed__7))]
    private IEnumerator MoveCoroutine([Optional] Action onDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600795D token=0x600795D RVA=0x2256DC0");
    }

    [Token(Token = "0x600795E")]
    [Address(RVA = "0x2256EC0", Offset = "0x22558C0", VA = "0x182256EC0", Slot = "13")]
    protected override void ResetParameters(bool resetPosition = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600795E token=0x600795E RVA=0x2256EC0");
    }

    [Token(Token = "0x600795F")]
    [Address(RVA = "0x2256FE0", Offset = "0x22559E0", VA = "0x182256FE0")]
    private void StopMoveCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600795F token=0x600795F RVA=0x2256FE0");
    }
}
