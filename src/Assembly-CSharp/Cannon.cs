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

[Token(Token = "0x2000E6E")]
public class Cannon : MonoBehaviour
{
    [Token(Token = "0x2000E6F")]
    [CompilerGenerated]
    private sealed class _003CFireCannon_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005935")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005936")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005937")]
        [FieldOffset(Offset = "0x20")]
        public Cannon _003C_003E4__this;

        [Token(Token = "0x4005938")]
        [FieldOffset(Offset = "0x28")]
        private RaycastHit _003Chit_003E5__2;

        [Token(Token = "0x17000F15")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006231")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006231 token=0x6006231 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000F16")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006233")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006233 token=0x6006233 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600622E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFireCannon_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600622E token=0x600622E RVA=0x6C2010");
        }

        [Token(Token = "0x600622F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600622F token=0x600622F RVA=0x6C2000");
        }

        [Token(Token = "0x6006230")]
        [Address(RVA = "0x2050310", Offset = "0x204ED10", VA = "0x182050310", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006230 token=0x6006230 RVA=0x2050310");
        }

        [Token(Token = "0x6006232")]
        [Address(RVA = "0x2050850", Offset = "0x204F250", VA = "0x182050850", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006232 token=0x6006232 RVA=0x2050850");
        }
    }

    [Token(Token = "0x400592C")]
    [FieldOffset(Offset = "0x20")]
    public float Distance;

    [Token(Token = "0x400592D")]
    [FieldOffset(Offset = "0x24")]
    public float XSpeed;

    [Token(Token = "0x400592E")]
    [FieldOffset(Offset = "0x28")]
    public float YSpeed;

    [Token(Token = "0x400592F")]
    [FieldOffset(Offset = "0x2C")]
    public float YMinLimit;

    [Token(Token = "0x4005930")]
    [FieldOffset(Offset = "0x30")]
    public float YMaxLimit;

    [Token(Token = "0x4005931")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 50000f)]
    public float Force;

    [Token(Token = "0x4005932")]
    [FieldOffset(Offset = "0x38")]
    public Transform Target;

    [Token(Token = "0x4005933")]
    [FieldOffset(Offset = "0x40")]
    private float _x;

    [Token(Token = "0x4005934")]
    [FieldOffset(Offset = "0x44")]
    private float _y;

    [Token(Token = "0x6006228")]
    [Address(RVA = "0x204FA40", Offset = "0x204E440", VA = "0x18204FA40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006228 token=0x6006228 RVA=0x204FA40");
    }

    [Token(Token = "0x6006229")]
    [Address(RVA = "0x204FA90", Offset = "0x204E490", VA = "0x18204FA90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006229 token=0x6006229 RVA=0x204FA90");
    }

    [Token(Token = "0x600622A")]
    [Address(RVA = "0x204FCA0", Offset = "0x204E6A0", VA = "0x18204FCA0")]
    private void UpdatePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600622A token=0x600622A RVA=0x204FCA0");
    }

    [Token(Token = "0x600622B")]
    [Address(RVA = "0x1DBB970", Offset = "0x1DBA370", VA = "0x181DBB970")]
    private static float ClampAngle(float angle, float min, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600622B token=0x600622B RVA=0x1DBB970");
    }

    [Token(Token = "0x600622C")]
    [Address(RVA = "0x2050200", Offset = "0x204EC00", VA = "0x182050200")]
    [IteratorStateMachine(typeof(_003CFireCannon_003Ed__13))]
    private IEnumerator FireCannon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600622C token=0x600622C RVA=0x2050200");
    }

    [Token(Token = "0x600622D")]
    [Address(RVA = "0x20502A0", Offset = "0x204ECA0", VA = "0x1820502A0")]
    public Cannon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600622D token=0x600622D RVA=0x20502A0");
    }
}
