// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008AA")]
public class ColliderExtrusion : MonoBehaviour
{
    [Token(Token = "0x20008AB")]
    [CompilerGenerated]
    private sealed class _003CCalculateCoroutine_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4003268")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003269")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400326A")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 position;

        [Token(Token = "0x400326B")]
        [FieldOffset(Offset = "0x30")]
        public ColliderExtrusion _003C_003E4__this;

        [Token(Token = "0x400326C")]
        [FieldOffset(Offset = "0x38")]
        private Vector3 _003CresolvedPoint_003E5__2;

        [Token(Token = "0x400326D")]
        [FieldOffset(Offset = "0x44")]
        private int _003CpenetrationCount_003E5__3;

        [Token(Token = "0x400326E")]
        [FieldOffset(Offset = "0x48")]
        private int _003Cj_003E5__4;

        [Token(Token = "0x170009D9")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003D32")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D32 token=0x6003D32 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009DA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003D34")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D34 token=0x6003D34 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003D2F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCalculateCoroutine_003Ed__20(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D2F token=0x6003D2F RVA=0x6C2010");
        }

        [Token(Token = "0x6003D30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D30 token=0x6003D30 RVA=0x6C2000");
        }

        [Token(Token = "0x6003D31")]
        [Address(RVA = "0x1CF7990", Offset = "0x1CF6390", VA = "0x181CF7990", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D31 token=0x6003D31 RVA=0x1CF7990");
        }

        [Token(Token = "0x6003D33")]
        [Address(RVA = "0x1CF7F00", Offset = "0x1CF6900", VA = "0x181CF7F00", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D33 token=0x6003D33 RVA=0x1CF7F00");
        }
    }

    [Token(Token = "0x400325E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Collider _collider;

    [Token(Token = "0x400325F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _castHalo;

    [Token(Token = "0x4003260")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private LayerMask _castMask;

    [Token(Token = "0x4003261")]
    private const int _maxNeighboursColliders = 16;

    [Token(Token = "0x4003262")]
    [FieldOffset(Offset = "0x30")]
    private Collider[] _neighboursColliders;

    [Token(Token = "0x4003263")]
    [FieldOffset(Offset = "0x38")]
    private int _neighboursCount;

    [Token(Token = "0x4003264")]
    [FieldOffset(Offset = "0x3C")]
    private float _castRadius;

    [Token(Token = "0x4003265")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _depenetration;

    [Token(Token = "0x4003266")]
    [FieldOffset(Offset = "0x50")]
    private WaitForEndOfFrame _waitForEndOfFrame;

    [Token(Token = "0x4003267")]
    [FieldOffset(Offset = "0x58")]
    private HashSet<int> _ignoredColliders;

    [Token(Token = "0x170009D8")]
    public Collider Collider
    {
        [Token(Token = "0x6003D20")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06003D20 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collider;
        }
    }

    [Token(Token = "0x6003D21")]
    [Address(RVA = "0x1CF6200", Offset = "0x1CF4C00", VA = "0x181CF6200")]
    public void Init(LayerMask castMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D21 token=0x6003D21 RVA=0x1CF6200");
    }

    [Token(Token = "0x6003D22")]
    [Address(RVA = "0x1CF6350", Offset = "0x1CF4D50", VA = "0x181CF6350")]
    public void SetCollider(Collider newCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D22 token=0x6003D22 RVA=0x1CF6350");
    }

    [Token(Token = "0x6003D23")]
    [Address(RVA = "0x1CF65F0", Offset = "0x1CF4FF0", VA = "0x181CF65F0")]
    private void CalculateCastRadius()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D23 token=0x6003D23 RVA=0x1CF65F0");
    }

    [Token(Token = "0x6003D24")]
    [Address(RVA = "0x1CF66D0", Offset = "0x1CF50D0", VA = "0x181CF66D0")]
    public void AddIgnoredCollider(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D24 token=0x6003D24 RVA=0x1CF66D0");
    }

    [Token(Token = "0x6003D25")]
    [Address(RVA = "0x1CF6760", Offset = "0x1CF5160", VA = "0x181CF6760")]
    public void RemoveIgnoredCollider(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D25 token=0x6003D25 RVA=0x1CF6760");
    }

    [Token(Token = "0x6003D26")]
    [Address(RVA = "0x1CF67E0", Offset = "0x1CF51E0", VA = "0x181CF67E0")]
    private bool IsColliderIgnored(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D26 token=0x6003D26 RVA=0x1CF67E0");
    }

    [Token(Token = "0x6003D27")]
    [Address(RVA = "0x1CF6860", Offset = "0x1CF5260", VA = "0x181CF6860")]
    public void Calculate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D27 token=0x6003D27 RVA=0x1CF6860");
    }

    [Token(Token = "0x6003D28")]
    [Address(RVA = "0x1CF6AA0", Offset = "0x1CF54A0", VA = "0x181CF6AA0")]
    public void CalculateThroughMotion(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D28 token=0x6003D28 RVA=0x1CF6AA0");
    }

    [Token(Token = "0x6003D29")]
    [Address(RVA = "0x1CF6D40", Offset = "0x1CF5740", VA = "0x181CF6D40")]
    [IteratorStateMachine(typeof(_003CCalculateCoroutine_003Ed__20))]
    public IEnumerator CalculateCoroutine(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D29 token=0x6003D29 RVA=0x1CF6D40");
    }

    [Token(Token = "0x6003D2A")]
    [Address(RVA = "0x1CF6DF0", Offset = "0x1CF57F0", VA = "0x181CF6DF0")]
    public void Calculate(Vector3 position, Quaternion rotation, float depenetrationModification = 0.001f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D2A token=0x6003D2A RVA=0x1CF6DF0");
    }

    [Token(Token = "0x6003D2B")]
    [Address(RVA = "0x1CF6EE0", Offset = "0x1CF58E0", VA = "0x181CF6EE0")]
    public void RefreshNeighbours(Vector3 position, Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D2B token=0x6003D2B RVA=0x1CF6EE0");
    }

    [Token(Token = "0x6003D2C")]
    [Address(RVA = "0x1CF7330", Offset = "0x1CF5D30", VA = "0x181CF7330")]
    public Vector3 CalculateDepenetration(Vector3 position, Quaternion rotation, float depenetrationModification = 0.001f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D2C token=0x6003D2C RVA=0x1CF7330");
    }

    [Token(Token = "0x6003D2D")]
    [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
    public Vector3 GetDepenetration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D2D token=0x6003D2D RVA=0x1B05210");
    }

    [Token(Token = "0x6003D2E")]
    [Address(RVA = "0x1CF77B0", Offset = "0x1CF61B0", VA = "0x181CF77B0")]
    public ColliderExtrusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D2E token=0x6003D2E RVA=0x1CF77B0");
    }
}
