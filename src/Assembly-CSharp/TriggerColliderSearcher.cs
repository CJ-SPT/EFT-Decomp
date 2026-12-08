// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20008D5")]
public class TriggerColliderSearcher : MonoBehaviour
{
    [Token(Token = "0x20008D6")]
    private class Core
    {
        [Token(Token = "0x20008D7")]
        [CompilerGenerated]
        private sealed class _003CSearch_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
        {
            [Token(Token = "0x4003355")]
            [FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x4003356")]
            [FieldOffset(Offset = "0x18")]
            private object _003C_003E2__current;

            [Token(Token = "0x4003357")]
            [FieldOffset(Offset = "0x20")]
            public Core _003C_003E4__this;

            [Token(Token = "0x4003358")]
            [FieldOffset(Offset = "0x28")]
            private PhysicsExtensions.Worlds.AwaitMultiWorldsOverlapBoxAsyncData _003CawaitData_003E5__2;

            [Token(Token = "0x4003359")]
            [FieldOffset(Offset = "0x30")]
            private Vector3 _003ClastPosition_003E5__3;

            [Token(Token = "0x400335A")]
            [FieldOffset(Offset = "0x40")]
            private PhysicsExtensions.Worlds.AwaitMultiWorldsOverlapBoxAsyncData _003ClastResult_003E5__4;

            [Token(Token = "0x400335B")]
            [FieldOffset(Offset = "0x48")]
            private int _003Ccount_003E5__5;

            [Token(Token = "0x400335C")]
            [FieldOffset(Offset = "0x4C")]
            private int _003CenteredCollidersCount_003E5__6;

            [Token(Token = "0x400335D")]
            [FieldOffset(Offset = "0x50")]
            private int _003Ci_003E5__7;

            [Token(Token = "0x17000A07")]
            private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
            {
                [Token(Token = "0x6003E5F")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E5F token=0x6003E5F RVA=0x765DD0"); }
            }

            [Token(Token = "0x17000A08")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x6003E61")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E61 token=0x6003E61 RVA=0x765DD0"); }
            }

            [Token(Token = "0x6003E5C")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [DebuggerHidden]
            public _003CSearch_003Ed__25(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E5C token=0x6003E5C RVA=0x6C2010");
            }

            [Token(Token = "0x6003E5D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E5D token=0x6003E5D RVA=0x6C2000");
            }

            [Token(Token = "0x6003E5E")]
            [Address(RVA = "0x1D13750", Offset = "0x1D12150", VA = "0x181D13750", Slot = "6")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E5E token=0x6003E5E RVA=0x1D13750");
            }

            [Token(Token = "0x6003E60")]
            [Address(RVA = "0x1D140B0", Offset = "0x1D12AB0", VA = "0x181D140B0", Slot = "8")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E60 token=0x6003E60 RVA=0x1D140B0");
            }
        }

        [Token(Token = "0x4003343")]
        [FieldOffset(Offset = "0x10")]
        private string _name;

        [Token(Token = "0x4003344")]
        [FieldOffset(Offset = "0x18")]
        private Collider _collider;

        [Token(Token = "0x4003345")]
        [FieldOffset(Offset = "0x20")]
        private LayerMask _castLayerMask;

        [Token(Token = "0x4003346")]
        [FieldOffset(Offset = "0x28")]
        private Func<Bounds> _boundsGetter;

        [Token(Token = "0x4003347")]
        [FieldOffset(Offset = "0x30")]
        public Transform OverrideTransformPosition;

        [Token(Token = "0x4003348")]
        [FieldOffset(Offset = "0x38")]
        private PhysicsExtensions.Worlds.EWorldType _physicsWorldTypeMask;

        [Token(Token = "0x4003349")]
        [FieldOffset(Offset = "0x40")]
        private Collider[] _hits;

        [Token(Token = "0x400334A")]
        [FieldOffset(Offset = "0x48")]
        private Collider[][] _hitsTempBuffer;

        [Token(Token = "0x400334B")]
        [FieldOffset(Offset = "0x50")]
        private List<Collider> _enteredColliders;

        [Token(Token = "0x400334C")]
        [FieldOffset(Offset = "0x58")]
        private List<Collider> _enteredCollidersWithStay;

        [Token(Token = "0x400334D")]
        [FieldOffset(Offset = "0x60")]
        private Dictionary<Collider, List<IPhysicsTrigger>> _colliderTriggers;

        [Token(Token = "0x400334E")]
        [FieldOffset(Offset = "0x68")]
        private ListPool<IPhysicsTrigger> _listsCache;

        [Token(Token = "0x400334F")]
        [FieldOffset(Offset = "0x70")]
        private List<Component> _componentsBuffer;

        [Token(Token = "0x4003350")]
        [FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private Action<IPhysicsTrigger> m_OnEnter;

        [Token(Token = "0x4003351")]
        [FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private Action<IPhysicsTrigger> m_OnExit;

        [Token(Token = "0x4003352")]
        [FieldOffset(Offset = "0x88")]
        private IEnumerator _searchWorker;

        [Token(Token = "0x4003353")]
        [FieldOffset(Offset = "0x90")]
        private long _coroutineTimeBreakerInterval;

        [Token(Token = "0x4003354")]
        [FieldOffset(Offset = "0x98")]
        private Stopwatch _stopwatch;

        [Token(Token = "0x140000AD")]
        public event Action<IPhysicsTrigger> OnEnter
        {
            [Token(Token = "0x6003E50")]
            [Address(RVA = "0x1D11DA0", Offset = "0x1D107A0", VA = "0x181D11DA0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E50 token=0x6003E50 RVA=0x1D11DA0"); }
            [Token(Token = "0x6003E51")]
            [Address(RVA = "0x1D11EB0", Offset = "0x1D108B0", VA = "0x181D11EB0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E51 token=0x6003E51 RVA=0x1D11EB0"); }
        }

        [Token(Token = "0x140000AE")]
        public event Action<IPhysicsTrigger> OnExit
        {
            [Token(Token = "0x6003E52")]
            [Address(RVA = "0x1D11FC0", Offset = "0x1D109C0", VA = "0x181D11FC0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E52 token=0x6003E52 RVA=0x1D11FC0"); }
            [Token(Token = "0x6003E53")]
            [Address(RVA = "0x1D120E0", Offset = "0x1D10AE0", VA = "0x181D120E0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E53 token=0x6003E53 RVA=0x1D120E0"); }
        }

        [Token(Token = "0x6003E54")]
        [Address(RVA = "0x1D12200", Offset = "0x1D10C00", VA = "0x181D12200")]
        public Core(string name, Collider collider, float timeBreakerInterval = 9999f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E54 token=0x6003E54 RVA=0x1D12200");
        }

        [Token(Token = "0x6003E55")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        public void Connect(Func<Bounds> boundsGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E55 token=0x6003E55 RVA=0x7246B0");
        }

        [Token(Token = "0x6003E56")]
        [Address(RVA = "0x1D12C50", Offset = "0x1D11650", VA = "0x181D12C50")]
        public void ManualUpdate(PhysicsExtensions.Worlds.EWorldType physicsWorldTypeMask, LayerMask castLayerMask)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E56 token=0x6003E56 RVA=0x1D12C50");
        }

        [Token(Token = "0x6003E57")]
        [Address(RVA = "0x1D12D50", Offset = "0x1D11750", VA = "0x181D12D50")]
        [IteratorStateMachine(typeof(_003CSearch_003Ed__25))]
        private IEnumerator Search()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E57 token=0x6003E57 RVA=0x1D12D50");
        }

        [Token(Token = "0x6003E58")]
        [Address(RVA = "0x1D12DF0", Offset = "0x1D117F0", VA = "0x181D12DF0")]
        private void PerformEnter(Collider collider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E58 token=0x6003E58 RVA=0x1D12DF0");
        }

        [Token(Token = "0x6003E59")]
        [Address(RVA = "0x1D13220", Offset = "0x1D11C20", VA = "0x181D13220")]
        private void PerformExit(Collider collider, int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E59 token=0x6003E59 RVA=0x1D13220");
        }

        [Token(Token = "0x6003E5A")]
        [Address(RVA = "0x1D13520", Offset = "0x1D11F20", VA = "0x181D13520")]
        private void PerformStay(Collider collider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E5A token=0x6003E5A RVA=0x1D13520");
        }

        [Token(Token = "0x6003E5B")]
        [Address(RVA = "0x1D136B0", Offset = "0x1D120B0", VA = "0x181D136B0")]
        public void Shutdown()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E5B token=0x6003E5B RVA=0x1D136B0");
        }
    }

    [Token(Token = "0x4003338")]
    public const int MAX_COLLIDERS = 512;

    [Token(Token = "0x4003339")]
    public const int MAX_WORLDS_COLLIDERS = 8;

    [Token(Token = "0x400333A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Collider _collider;

    [Token(Token = "0x400333B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private LayerMask _castLayerMask;

    [Token(Token = "0x400333C")]
    [FieldOffset(Offset = "0x30")]
    private ICharacterController _characterController;

    [Token(Token = "0x400333D")]
    [FieldOffset(Offset = "0x38")]
    private Transform _overrideTransformPosition;

    [Token(Token = "0x400333E")]
    [FieldOffset(Offset = "0x40")]
    private Core _defaultCore;

    [Token(Token = "0x400333F")]
    [FieldOffset(Offset = "0x48")]
    [CanBeNull]
    private Core _hoboCore;

    [Token(Token = "0x4003340")]
    [FieldOffset(Offset = "0x50")]
    private List<Core> _cores;

    [Token(Token = "0x4003341")]
    [FieldOffset(Offset = "0x58")]
    public bool IsEnabled;

    [Token(Token = "0x4003342")]
    [FieldOffset(Offset = "0x59")]
    [CompilerGenerated]
    private bool IsInited__BackingField;

    [Token(Token = "0x17000A05")]
    public Transform OverrideTransformPosition
    {
        [Token(Token = "0x6003E45")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06003E45 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overrideTransformPosition;
        }
        [Token(Token = "0x6003E46")]
        [Address(RVA = "0x1D11060", Offset = "0x1D0FA60", VA = "0x181D11060")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E46 token=0x6003E46 RVA=0x1D11060"); }
    }

    [Token(Token = "0x17000A06")]
    public bool IsInited
    {
        [Token(Token = "0x6003E47")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003E47 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInited__BackingField;
        }
        [Token(Token = "0x6003E48")]
        [Address(RVA = "0xC20930", Offset = "0xC1F330", VA = "0x180C20930")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003E48 nativeRVA=0xC20930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInited__BackingField = value;
        }
    }

    [Token(Token = "0x140000AB")]
    public event Action<IPhysicsTrigger> OnEnter
    {
        [Token(Token = "0x6003E41")]
        [Address(RVA = "0x1D10660", Offset = "0x1D0F060", VA = "0x181D10660")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E41 token=0x6003E41 RVA=0x1D10660"); }
        [Token(Token = "0x6003E42")]
        [Address(RVA = "0x1D108E0", Offset = "0x1D0F2E0", VA = "0x181D108E0")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E42 token=0x6003E42 RVA=0x1D108E0"); }
    }

    [Token(Token = "0x140000AC")]
    public event Action<IPhysicsTrigger> OnExit
    {
        [Token(Token = "0x6003E43")]
        [Address(RVA = "0x1D10B60", Offset = "0x1D0F560", VA = "0x181D10B60")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E43 token=0x6003E43 RVA=0x1D10B60"); }
        [Token(Token = "0x6003E44")]
        [Address(RVA = "0x1D10DE0", Offset = "0x1D0F7E0", VA = "0x181D10DE0")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E44 token=0x6003E44 RVA=0x1D10DE0"); }
    }

    [Token(Token = "0x6003E49")]
    [Address(RVA = "0x1D11290", Offset = "0x1D0FC90", VA = "0x181D11290")]
    public void Init(Collider collider, LayerMask castLayerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E49 token=0x6003E49 RVA=0x1D11290");
    }

    [Token(Token = "0x6003E4A")]
    [Address(RVA = "0x1D11550", Offset = "0x1D0FF50", VA = "0x181D11550")]
    public void SetDisablerCullingObjectLayerEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E4A token=0x6003E4A RVA=0x1D11550");
    }

    [Token(Token = "0x6003E4B")]
    [Address(RVA = "0x1D11800", Offset = "0x1D10200", VA = "0x181D11800")]
    public void ConnectToCharacterController(ICharacterController characterController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E4B token=0x6003E4B RVA=0x1D11800");
    }

    [Token(Token = "0x6003E4C")]
    [Address(RVA = "0x1D11B40", Offset = "0x1D10540", VA = "0x181D11B40")]
    public void ManualUpdate(float deltaTime, bool isCloseToCamera = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E4C token=0x6003E4C RVA=0x1D11B40");
    }

    [Token(Token = "0x6003E4D")]
    [Address(RVA = "0x1D11BA0", Offset = "0x1D105A0", VA = "0x181D11BA0")]
    public TriggerColliderSearcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E4D token=0x6003E4D RVA=0x1D11BA0");
    }

    [Token(Token = "0x6003E4E")]
    [Address(RVA = "0x1D11CA0", Offset = "0x1D106A0", VA = "0x181D11CA0")]
    [CompilerGenerated]
    private Bounds _003CSetDisablerCullingObjectLayerEnabled_003Eb__25_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E4E token=0x6003E4E RVA=0x1D11CA0");
    }

    [Token(Token = "0x6003E4F")]
    [Address(RVA = "0x1D11D20", Offset = "0x1D10720", VA = "0x181D11D20")]
    [CompilerGenerated]
    private Bounds _003CConnectToCharacterController_003Eb__26_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E4F token=0x6003E4F RVA=0x1D11D20");
    }
}
