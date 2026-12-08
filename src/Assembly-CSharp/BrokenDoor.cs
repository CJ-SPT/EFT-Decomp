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

[Token(Token = "0x2000AB7")]
public class BrokenDoor : MonoBehaviour
{
    [Token(Token = "0x2000AB8")]
    [CompilerGenerated]
    private sealed class _003CSplintersGoneForGood_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40040A5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40040A6")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40040A7")]
        [FieldOffset(Offset = "0x20")]
        public BrokenDoor _003C_003E4__this;

        [Token(Token = "0x40040A8")]
        [FieldOffset(Offset = "0x28")]
        private float _003CtimePass_003E5__2;

        [Token(Token = "0x17000BD4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004B55")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B55 token=0x6004B55 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000BD5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004B57")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B57 token=0x6004B57 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004B52")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSplintersGoneForGood_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B52 token=0x6004B52 RVA=0x6C2010");
        }

        [Token(Token = "0x6004B53")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B53 token=0x6004B53 RVA=0x6C2000");
        }

        [Token(Token = "0x6004B54")]
        [Address(RVA = "0x1E157A0", Offset = "0x1E141A0", VA = "0x181E157A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B54 token=0x6004B54 RVA=0x1E157A0");
        }

        [Token(Token = "0x6004B56")]
        [Address(RVA = "0x1E15A10", Offset = "0x1E14410", VA = "0x181E15A10", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B56 token=0x6004B56 RVA=0x1E15A10");
        }
    }

    [Token(Token = "0x400409F")]
    [FieldOffset(Offset = "0x20")]
    public Rigidbody[] Splinters;

    [Token(Token = "0x40040A0")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 ExplosionCenter;

    [Token(Token = "0x40040A1")]
    [FieldOffset(Offset = "0x38")]
    public ParticleSystem VFX;

    [Token(Token = "0x40040A2")]
    [FieldOffset(Offset = "0x40")]
    [Header("Turned ON when breaking door")]
    public GameObject[] On;

    [Token(Token = "0x40040A3")]
    [FieldOffset(Offset = "0x48")]
    [Header("Turned OFF when breaking door")]
    public GameObject[] Off;

    [Token(Token = "0x40040A4")]
    [FieldOffset(Offset = "0x50")]
    public Collider[] IgnoreColliders;

    [Token(Token = "0x6004B4C")]
    [Address(RVA = "0x1E14590", Offset = "0x1E12F90", VA = "0x181E14590")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B4C token=0x6004B4C RVA=0x1E14590");
    }

    [Token(Token = "0x6004B4D")]
    [Address(RVA = "0x1E147A0", Offset = "0x1E131A0", VA = "0x181E147A0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B4D token=0x6004B4D RVA=0x1E147A0");
    }

    [Token(Token = "0x6004B4E")]
    [Address(RVA = "0x1E149A0", Offset = "0x1E133A0", VA = "0x181E149A0")]
    public void BreachQuick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B4E token=0x6004B4E RVA=0x1E149A0");
    }

    [Token(Token = "0x6004B4F")]
    [Address(RVA = "0x1E14B60", Offset = "0x1E13560", VA = "0x181E14B60")]
    public void Breach(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B4F token=0x6004B4F RVA=0x1E14B60");
    }

    [Token(Token = "0x6004B50")]
    [Address(RVA = "0x1E15700", Offset = "0x1E14100", VA = "0x181E15700")]
    [IteratorStateMachine(typeof(_003CSplintersGoneForGood_003Ed__10))]
    private IEnumerator SplintersGoneForGood()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B50 token=0x6004B50 RVA=0x1E15700");
    }

    [Token(Token = "0x6004B51")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BrokenDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B51 token=0x6004B51 RVA=0x6C3700");
    }
}
