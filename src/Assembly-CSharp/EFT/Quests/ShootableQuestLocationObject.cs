// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x200425D")]
public sealed class ShootableQuestLocationObject : QuestLocationObject
{
    [Token(Token = "0x200425E")]
    [CompilerGenerated]
    private sealed class _003CHideAfterDelay_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40156F0")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40156F1")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40156F2")]
        [FieldOffset(Offset = "0x20")]
        public ShootableQuestLocationObject _003C_003E4__this;

        [Token(Token = "0x17003EF1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6019375")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019375 token=0x6019375 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003EF2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6019377")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019377 token=0x6019377 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6019372")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CHideAfterDelay_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019372 token=0x6019372 RVA=0x6C2010");
        }

        [Token(Token = "0x6019373")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019373 token=0x6019373 RVA=0x6C2000");
        }

        [Token(Token = "0x6019374")]
        [Address(RVA = "0x1A05750", Offset = "0x1A04150", VA = "0x181A05750", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019374 token=0x6019374 RVA=0x1A05750");
        }

        [Token(Token = "0x6019376")]
        [Address(RVA = "0x1A058E0", Offset = "0x1A042E0", VA = "0x181A058E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019376 token=0x6019376 RVA=0x1A058E0");
        }
    }

    [Token(Token = "0x40156E5")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private BallisticCollider _ballisticCollider;

    [Token(Token = "0x40156E6")]
    private const float HIDE_DELAY_SECONDS = 35f;

    [Token(Token = "0x40156E7")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private GameObject _solidObject;

    [Token(Token = "0x40156E8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _fragmentedObject;

    [Token(Token = "0x40156E9")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _breakForceMultiplier;

    [Token(Token = "0x40156EA")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private List<Rigidbody> _rigidbodies;

    [Token(Token = "0x40156EB")]
    [FieldOffset(Offset = "0x88")]
    private bool _isBroken;

    [Token(Token = "0x40156EC")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 _lastLocalHitPoint;

    [Token(Token = "0x40156ED")]
    [FieldOffset(Offset = "0x98")]
    private Vector3 _lastLocalHitDirection;

    [Token(Token = "0x40156EE")]
    [FieldOffset(Offset = "0xA8")]
    private Coroutine _hideCoroutine;

    [Token(Token = "0x40156EF")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_OnBroken;

    [Token(Token = "0x17003EF0")]
    public BallisticCollider BallisticCollider
    {
        [Token(Token = "0x601936A")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0601936A nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ballisticCollider;
        }
    }

    [Token(Token = "0x14000524")]
    public event Action OnBroken
    {
        [Token(Token = "0x6019365")]
        [Address(RVA = "0x1A03C90", Offset = "0x1A02690", VA = "0x181A03C90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019365 token=0x6019365 RVA=0x1A03C90"); }
        [Token(Token = "0x6019366")]
        [Address(RVA = "0x1A03D90", Offset = "0x1A02790", VA = "0x181A03D90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019366 token=0x6019366 RVA=0x1A03D90"); }
    }

    [Token(Token = "0x6019367")]
    [Address(RVA = "0x1A03E90", Offset = "0x1A02890", VA = "0x181A03E90")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019367 token=0x6019367 RVA=0x1A03E90");
    }

    [Token(Token = "0x6019368")]
    [Address(RVA = "0x1A04220", Offset = "0x1A02C20", VA = "0x181A04220")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019368 token=0x6019368 RVA=0x1A04220");
    }

    [Token(Token = "0x6019369")]
    [Address(RVA = "0x1A04370", Offset = "0x1A02D70", VA = "0x181A04370")]
    private void OnHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019369 token=0x6019369 RVA=0x1A04370");
    }

    [Token(Token = "0x601936B")]
    [Address(RVA = "0x1A046C0", Offset = "0x1A030C0", VA = "0x181A046C0", Slot = "10")]
    public override void SetQuestObjectActiveState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601936B token=0x601936B RVA=0x1A046C0");
    }

    [Token(Token = "0x601936C")]
    [Address(RVA = "0x1A04B00", Offset = "0x1A03500", VA = "0x181A04B00")]
    private void BreakLocal(Vector3 hitPoint, Vector3 hitDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601936C token=0x601936C RVA=0x1A04B00");
    }

    [Token(Token = "0x601936D")]
    [Address(RVA = "0x1A04D90", Offset = "0x1A03790", VA = "0x181A04D90")]
    private void DisableHitColliders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601936D token=0x601936D RVA=0x1A04D90");
    }

    [Token(Token = "0x601936E")]
    [Address(RVA = "0x1A04E80", Offset = "0x1A03880", VA = "0x181A04E80")]
    private void PlayBreakPhysics(Vector3 force, Vector3 position, float forceMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601936E token=0x601936E RVA=0x1A04E80");
    }

    [Token(Token = "0x601936F")]
    [Address(RVA = "0x1A05490", Offset = "0x1A03E90", VA = "0x181A05490")]
    private void InitializeClientBreak()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601936F token=0x601936F RVA=0x1A05490");
    }

    [Token(Token = "0x6019370")]
    [Address(RVA = "0x1A055B0", Offset = "0x1A03FB0", VA = "0x181A055B0")]
    [IteratorStateMachine(typeof(_003CHideAfterDelay_003Ed__23))]
    private IEnumerator HideAfterDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019370 token=0x6019370 RVA=0x1A055B0");
    }

    [Token(Token = "0x6019371")]
    [Address(RVA = "0x1A05650", Offset = "0x1A04050", VA = "0x181A05650")]
    public ShootableQuestLocationObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019371 token=0x6019371 RVA=0x1A05650");
    }
}
