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

[Token(Token = "0x2001B8E")]
public class BeltDetachablePart : MonoBehaviour
{
    [Token(Token = "0x2001B8F")]
    [CompilerGenerated]
    private sealed class _003CDestroyBelt_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400A052")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A053")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400A054")]
        [FieldOffset(Offset = "0x20")]
        public BeltDetachablePart _003C_003E4__this;

        [Token(Token = "0x400A055")]
        [FieldOffset(Offset = "0x28")]
        private float _003CtimeForDisableRigidbody_003E5__2;

        [Token(Token = "0x17001AEF")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B45C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B45C token=0x600B45C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001AF0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B45E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B45E token=0x600B45E RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B459")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDestroyBelt_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B459 token=0x600B459 RVA=0x6C2010");
        }

        [Token(Token = "0x600B45A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B45A token=0x600B45A RVA=0x6C2000");
        }

        [Token(Token = "0x600B45B")]
        [Address(RVA = "0x862940", Offset = "0x861340", VA = "0x180862940", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B45B token=0x600B45B RVA=0x862940");
        }

        [Token(Token = "0x600B45D")]
        [Address(RVA = "0x862B60", Offset = "0x861560", VA = "0x180862B60", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B45D token=0x600B45D RVA=0x862B60");
        }
    }

    [Token(Token = "0x400A04C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Rigidbody _rigidbody;

    [Token(Token = "0x400A04D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private EAmmoBeltSpawnDirection _spawnDirection;

    [Token(Token = "0x400A04E")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _beltLifetime;

    [Token(Token = "0x400A04F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _forceInSpawn;

    [Token(Token = "0x400A050")]
    [FieldOffset(Offset = "0x38")]
    private IEnumerator _destroyBeltCoroutine;

    [Token(Token = "0x400A051")]
    [FieldOffset(Offset = "0x40")]
    private bool _collided;

    [Token(Token = "0x600B453")]
    [Address(RVA = "0x862200", Offset = "0x860C00", VA = "0x180862200")]
    public void Spawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B453 token=0x600B453 RVA=0x862200");
    }

    [Token(Token = "0x600B454")]
    [Address(RVA = "0x862570", Offset = "0x860F70", VA = "0x180862570")]
    public void OnCollisionEnter(Collision other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B454 token=0x600B454 RVA=0x862570");
    }

    [Token(Token = "0x600B455")]
    [Address(RVA = "0x862690", Offset = "0x861090", VA = "0x180862690")]
    private Vector3 GetDirection(EAmmoBeltSpawnDirection spawnDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B455 token=0x600B455 RVA=0x862690");
    }

    [Token(Token = "0x600B456")]
    [Address(RVA = "0x862820", Offset = "0x861220", VA = "0x180862820")]
    [IteratorStateMachine(typeof(_003CDestroyBelt_003Ed__9))]
    private IEnumerator DestroyBelt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B456 token=0x600B456 RVA=0x862820");
    }

    [Token(Token = "0x600B457")]
    [Address(RVA = "0x8628C0", Offset = "0x8612C0", VA = "0x1808628C0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B457 token=0x600B457 RVA=0x8628C0");
    }

    [Token(Token = "0x600B458")]
    [Address(RVA = "0x8628E0", Offset = "0x8612E0", VA = "0x1808628E0")]
    public BeltDetachablePart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B458 token=0x600B458 RVA=0x8628E0");
    }
}
