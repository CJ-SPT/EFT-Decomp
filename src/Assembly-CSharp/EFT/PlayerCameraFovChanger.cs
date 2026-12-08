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

namespace EFT;

[Token(Token = "0x20020A3")]
public class PlayerCameraFovChanger : MonoBehaviour
{
    [Token(Token = "0x20020A4")]
    [CompilerGenerated]
    private sealed class _003CChangeFovCoroutine_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BD1A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BD1B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BD1C")]
        [FieldOffset(Offset = "0x20")]
        public PlayerCameraFovChanger _003C_003E4__this;

        [Token(Token = "0x400BD1D")]
        [FieldOffset(Offset = "0x28")]
        public float from;

        [Token(Token = "0x400BD1E")]
        [FieldOffset(Offset = "0x2C")]
        public float to;

        [Token(Token = "0x400BD1F")]
        [FieldOffset(Offset = "0x30")]
        private float _003CnormalizedTime_003E5__2;

        [Token(Token = "0x17001E63")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D2E7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E7 token=0x600D2E7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E64")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D2E9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E9 token=0x600D2E9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D2E4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CChangeFovCoroutine_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E4 token=0x600D2E4 RVA=0x6C2010");
        }

        [Token(Token = "0x600D2E5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E5 token=0x600D2E5 RVA=0x6C2000");
        }

        [Token(Token = "0x600D2E6")]
        [Address(RVA = "0xB33E90", Offset = "0xB32890", VA = "0x180B33E90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E6 token=0x600D2E6 RVA=0xB33E90");
        }

        [Token(Token = "0x600D2E8")]
        [Address(RVA = "0xB34080", Offset = "0xB32A80", VA = "0x180B34080", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E8 token=0x600D2E8 RVA=0xB34080");
        }
    }

    [Token(Token = "0x400BD14")]
    [FieldOffset(Offset = "0x20")]
    [Header("Use only two keys")]
    [SerializeField]
    private AnimationCurve _changeFovCurve;

    [Token(Token = "0x400BD15")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _changingTime;

    [Token(Token = "0x400BD16")]
    [FieldOffset(Offset = "0x2C")]
    private float _normalFov;

    [Token(Token = "0x400BD17")]
    [FieldOffset(Offset = "0x30")]
    private Camera _targetCamera;

    [Token(Token = "0x400BD18")]
    [FieldOffset(Offset = "0x38")]
    private Coroutine _changeFovCoroutine;

    [Token(Token = "0x400BD19")]
    [FieldOffset(Offset = "0x40")]
    private readonly float MAGIC_MULTIPLIER_FOR_BETTER_EXPIRIENCE;

    [Token(Token = "0x600D2DE")]
    [Address(RVA = "0xB33870", Offset = "0xB32270", VA = "0x180B33870")]
    public void ChangeFov(float targetFov, float changeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2DE token=0x600D2DE RVA=0xB33870");
    }

    [Token(Token = "0x600D2DF")]
    [Address(RVA = "0xB338A0", Offset = "0xB322A0", VA = "0x180B338A0")]
    public void ChangeFov(float targetFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2DF token=0x600D2DF RVA=0xB338A0");
    }

    [Token(Token = "0x600D2E0")]
    [Address(RVA = "0xB33B30", Offset = "0xB32530", VA = "0x180B33B30")]
    public void ReturnFov(float changeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E0 token=0x600D2E0 RVA=0xB33B30");
    }

    [Token(Token = "0x600D2E1")]
    [Address(RVA = "0xB33D00", Offset = "0xB32700", VA = "0x180B33D00")]
    [IteratorStateMachine(typeof(_003CChangeFovCoroutine_003Ed__9))]
    private IEnumerator ChangeFovCoroutine(float from, float to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E1 token=0x600D2E1 RVA=0xB33D00");
    }

    [Token(Token = "0x600D2E2")]
    [Address(RVA = "0xB33DC0", Offset = "0xB327C0", VA = "0x180B33DC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E2 token=0x600D2E2 RVA=0xB33DC0");
    }

    [Token(Token = "0x600D2E3")]
    [Address(RVA = "0xB33E40", Offset = "0xB32840", VA = "0x180B33E40")]
    public PlayerCameraFovChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D2E3 token=0x600D2E3 RVA=0xB33E40");
    }
}
