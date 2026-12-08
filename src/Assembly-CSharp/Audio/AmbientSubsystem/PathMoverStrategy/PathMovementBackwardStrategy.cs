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

[Token(Token = "0x200128E")]
public class PathMovementBackwardStrategy : PathMovementStrategyBase
{
    [Token(Token = "0x200128F")]
    [CompilerGenerated]
    private sealed class _003CMoveCoroutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40070DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40070DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40070DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PathMovementBackwardStrategy _003C_003E4__this;

        [Token(Token = "0x40070DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action onDone;

        [Token(Token = "0x40070DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003Cduration_003E5__2;

        [Token(Token = "0x40070E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _003CelapsedTime_003E5__3;

        [Token(Token = "0x1700125C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007957")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007957 token=0x6007957 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700125D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007959")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007959 token=0x6007959 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007954")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CMoveCoroutine_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007954 token=0x6007954 RVA=0x6C2010");
        }

        [Token(Token = "0x6007955")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007955 token=0x6007955 RVA=0x6C2000");
        }

        [Token(Token = "0x6007956")]
        [Address(RVA = "0x2256780", Offset = "0x2255180", VA = "0x182256780", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007956 token=0x6007956 RVA=0x2256780");
        }

        [Token(Token = "0x6007958")]
        [Address(RVA = "0x2256B90", Offset = "0x2255590", VA = "0x182256B90", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007958 token=0x6007958 RVA=0x2256B90");
        }
    }

    [Token(Token = "0x40070D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _progress;

    [Token(Token = "0x40070D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Coroutine _moveCoroutine;

    [Token(Token = "0x40070DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private float _startTime;

    [Token(Token = "0x1700125B")]
    public override EMovementStrategy MovementStrategy
    {
        [Token(Token = "0x600794F")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600794F token=0x600794F RVA=0x746A10"); }
    }

    [Token(Token = "0x600794E")]
    [Address(RVA = "0x2256210", Offset = "0x2254C10", VA = "0x182256210")]
    public PathMovementBackwardStrategy(
        MonoBehaviour behaviour,
        IPositionTranslator posTranslator,
        Vector3[] points,
        float[] segmentLengths,
        float totalLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600794E token=0x600794E RVA=0x2256210");
    }

    [Token(Token = "0x6007950")]
    [Address(RVA = "0x2256250", Offset = "0x2254C50", VA = "0x182256250", Slot = "12")]
    protected override void OnExecute([Optional] Action onDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007950 token=0x6007950 RVA=0x2256250");
    }

    [Token(Token = "0x6007951")]
    [Address(RVA = "0x2256400", Offset = "0x2254E00", VA = "0x182256400")]
    [IteratorStateMachine(typeof(_003CMoveCoroutine_003Ed__7))]
    private IEnumerator MoveCoroutine([Optional] Action onDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007951 token=0x6007951 RVA=0x2256400");
    }

    [Token(Token = "0x6007952")]
    [Address(RVA = "0x2256500", Offset = "0x2254F00", VA = "0x182256500", Slot = "13")]
    protected override void ResetParameters(bool resetPosition = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007952 token=0x6007952 RVA=0x2256500");
    }

    [Token(Token = "0x6007953")]
    [Address(RVA = "0x2256630", Offset = "0x2255030", VA = "0x182256630")]
    private void StopMoveCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007953 token=0x6007953 RVA=0x2256630");
    }
}
