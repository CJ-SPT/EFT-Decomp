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

[Token(Token = "0x20008B9")]
public class PhysicsCustomOverlapBoxSimulationTest : MonoBehaviour
{
    [Token(Token = "0x20008BA")]
    public class BoxColliderGizmoDrawer : MonoBehaviour
    {
        [Token(Token = "0x40032B5")]
        [FieldOffset(Offset = "0x20")]
        public BoxCollider Tester;

        [Token(Token = "0x40032B6")]
        [FieldOffset(Offset = "0x28")]
        public BoxCollider Collider;

        [Token(Token = "0x40032B7")]
        [FieldOffset(Offset = "0x30")]
        public bool IsOverlapDetected;

        [Token(Token = "0x40032B8")]
        [FieldOffset(Offset = "0x31")]
        public bool IsTriggerDetected;

        [Token(Token = "0x40032B9")]
        [FieldOffset(Offset = "0x32")]
        public bool IsTriggerDetectedPrevFrame;

        [Token(Token = "0x40032BA")]
        [FieldOffset(Offset = "0x38")]
        public Func<bool> AllowSimulatePhysics;

        [Token(Token = "0x6003D6F")]
        [Address(RVA = "0x1CFDED0", Offset = "0x1CFC8D0", VA = "0x181CFDED0")]
        private void OnDrawGizmos()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D6F token=0x6003D6F RVA=0x1CFDED0");
        }

        [Token(Token = "0x6003D70")]
        [Address(RVA = "0x1CFE450", Offset = "0x1CFCE50", VA = "0x181CFE450")]
        private void OnTriggerEnter(Collider other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D70 token=0x6003D70 RVA=0x1CFE450");
        }

        [Token(Token = "0x6003D71")]
        [Address(RVA = "0x1CFE580", Offset = "0x1CFCF80", VA = "0x181CFE580")]
        private void OnTriggerExit(Collider other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D71 token=0x6003D71 RVA=0x1CFE580");
        }

        [Token(Token = "0x6003D72")]
        [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
        public BoxColliderGizmoDrawer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D72 token=0x6003D72 RVA=0x6C3700");
        }
    }

    [Token(Token = "0x20008BB")]
    [CompilerGenerated]
    private sealed class _003CTest_Coroutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40032BB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40032BC")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40032BD")]
        [FieldOffset(Offset = "0x20")]
        public PhysicsCustomOverlapBoxSimulationTest _003C_003E4__this;

        [Token(Token = "0x40032BE")]
        [FieldOffset(Offset = "0x28")]
        private PhysicsExtensions.Worlds.AwaitMultiWorldsOverlapBoxAsyncData _003CawaitData_003E5__2;

        [Token(Token = "0x170009E1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003D76")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D76 token=0x6003D76 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009E2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003D78")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D78 token=0x6003D78 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003D73")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTest_Coroutine_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D73 token=0x6003D73 RVA=0x6C2010");
        }

        [Token(Token = "0x6003D74")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D74 token=0x6003D74 RVA=0x6C2000");
        }

        [Token(Token = "0x6003D75")]
        [Address(RVA = "0x1CFE6B0", Offset = "0x1CFD0B0", VA = "0x181CFE6B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D75 token=0x6003D75 RVA=0x1CFE6B0");
        }

        [Token(Token = "0x6003D77")]
        [Address(RVA = "0x1CFED90", Offset = "0x1CFD790", VA = "0x181CFED90", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D77 token=0x6003D77 RVA=0x1CFED90");
        }
    }

    [Token(Token = "0x40032A9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BoxCollider _tester;

    [Token(Token = "0x40032AA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private LayerMask _layerMask;

    [Token(Token = "0x40032AB")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _manualMode;

    [Token(Token = "0x40032AC")]
    [FieldOffset(Offset = "0x2D")]
    [SerializeField]
    private bool _simulateTriggers;

    [Token(Token = "0x40032AD")]
    [FieldOffset(Offset = "0x30")]
    private BoxCollider[] _triggers;

    [Token(Token = "0x40032AE")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<Collider, BoxColliderGizmoDrawer> _overlapDrawer;

    [Token(Token = "0x40032AF")]
    [FieldOffset(Offset = "0x40")]
    private BoxColliderGizmoDrawer[] _overlapDrawerList;

    [Token(Token = "0x40032B0")]
    [FieldOffset(Offset = "0x48")]
    private OverlapBoxSearcher _searcher;

    [Token(Token = "0x40032B1")]
    [FieldOffset(Offset = "0x50")]
    private Collider[] _result;

    [Token(Token = "0x40032B2")]
    [FieldOffset(Offset = "0x58")]
    private Collider[][] _resultBuffer;

    [Token(Token = "0x40032B3")]
    [FieldOffset(Offset = "0x60")]
    private Transform _testerTransform;

    [Token(Token = "0x40032B4")]
    [FieldOffset(Offset = "0x68")]
    private bool _processCurrentFrame;

    [Token(Token = "0x6003D66")]
    [Address(RVA = "0x1CFCEE0", Offset = "0x1CFB8E0", VA = "0x181CFCEE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D66 token=0x6003D66 RVA=0x1CFCEE0");
    }

    [Token(Token = "0x6003D67")]
    [Address(RVA = "0x1CFD270", Offset = "0x1CFBC70", VA = "0x181CFD270")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D67 token=0x6003D67 RVA=0x1CFD270");
    }

    [Token(Token = "0x6003D68")]
    [Address(RVA = "0x1CFDA40", Offset = "0x1CFC440", VA = "0x181CFDA40")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D68 token=0x6003D68 RVA=0x1CFDA40");
    }

    [Token(Token = "0x6003D69")]
    [Address(RVA = "0x1CFDB30", Offset = "0x1CFC530", VA = "0x181CFDB30")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D69 token=0x6003D69 RVA=0x1CFDB30");
    }

    [Token(Token = "0x6003D6A")]
    [Address(RVA = "0x1CFDBD0", Offset = "0x1CFC5D0", VA = "0x181CFDBD0")]
    [IteratorStateMachine(typeof(_003CTest_Coroutine_003Ed__16))]
    private IEnumerator Test_Coroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D6A token=0x6003D6A RVA=0x1CFDBD0");
    }

    [Token(Token = "0x6003D6B")]
    [Address(RVA = "0x1CFDC70", Offset = "0x1CFC670", VA = "0x181CFDC70")]
    private void ProcessOverlapResult(int count, Collider[] result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D6B token=0x6003D6B RVA=0x1CFDC70");
    }

    [Token(Token = "0x6003D6C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PhysicsCustomOverlapBoxSimulationTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D6C token=0x6003D6C RVA=0x6C3700");
    }

    [Token(Token = "0x6003D6D")]
    [Address(RVA = "0x1CFDD90", Offset = "0x1CFC790", VA = "0x181CFDD90")]
    [CompilerGenerated]
    private bool _003CAwake_003Eb__12_0(BoxCollider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D6D token=0x6003D6D RVA=0x1CFDD90");
    }

    [Token(Token = "0x6003D6E")]
    [Address(RVA = "0x1BD01C0", Offset = "0x1BCEBC0", VA = "0x181BD01C0")]
    [CompilerGenerated]
    private bool _003CStart_003Eb__13_0()
    {
        // Reimplemented token=0x06003D6E nativeRVA=0x1BD01C0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._simulateTriggers;
    }
}
