// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace EFT.WeaponMounting;

[Token(Token = "0x200282E")]
public sealed class MountingPointDetectionSystem : IDisposable
{
    [Token(Token = "0x200282F")]
    private struct HorizontalHits
    {
        [Token(Token = "0x400E0A1")]
        [FieldOffset(Offset = "0x0")]
        public RaycastHit Hit;

        [Token(Token = "0x400E0A2")]
        [FieldOffset(Offset = "0x30")]
        public bool BlockedByDotDiff;

        [Token(Token = "0x400E0A3")]
        [FieldOffset(Offset = "0x31")]
        public bool HasBothNeighbours;
    }

    [Token(Token = "0x2002830")]
    private sealed class CoroutineWithData
    {
        [Token(Token = "0x2002831")]
        [CompilerGenerated]
        private sealed class _003CRun_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
        {
            [Token(Token = "0x400E0A7")]
            [FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x400E0A8")]
            [FieldOffset(Offset = "0x18")]
            private object _003C_003E2__current;

            [Token(Token = "0x400E0A9")]
            [FieldOffset(Offset = "0x20")]
            public CoroutineWithData _003C_003E4__this;

            [Token(Token = "0x17002509")]
            private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
            {
                [Token(Token = "0x600FB51")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB51 token=0x600FB51 RVA=0x765DD0"); }
            }

            [Token(Token = "0x1700250A")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x600FB53")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB53 token=0x600FB53 RVA=0x765DD0"); }
            }

            [Token(Token = "0x600FB4E")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [DebuggerHidden]
            public _003CRun_003Ed__7(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB4E token=0x600FB4E RVA=0x6C2010");
            }

            [Token(Token = "0x600FB4F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB4F token=0x600FB4F RVA=0x6C2000");
            }

            [Token(Token = "0x600FB50")]
            [Address(RVA = "0xE7FE60", Offset = "0xE7E860", VA = "0x180E7FE60", Slot = "6")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB50 token=0x600FB50 RVA=0xE7FE60");
            }

            [Token(Token = "0x600FB52")]
            [Address(RVA = "0xE7FFC0", Offset = "0xE7E9C0", VA = "0x180E7FFC0", Slot = "8")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB52 token=0x600FB52 RVA=0xE7FFC0");
            }
        }

        [Token(Token = "0x400E0A4")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Coroutine Coroutine__BackingField;

        [Token(Token = "0x400E0A5")]
        [FieldOffset(Offset = "0x18")]
        public object Result;

        [Token(Token = "0x400E0A6")]
        [FieldOffset(Offset = "0x20")]
        private readonly IEnumerator _target;

        [Token(Token = "0x17002508")]
        public Coroutine Coroutine
        {
            [Token(Token = "0x600FB4A")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600FB4A nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Coroutine__BackingField;
            }
            [Token(Token = "0x600FB4B")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB4B token=0x600FB4B RVA=0x700780"); }
        }

        [Token(Token = "0x600FB4C")]
        [Address(RVA = "0xE7FC60", Offset = "0xE7E660", VA = "0x180E7FC60")]
        public CoroutineWithData(MonoBehaviour owner, IEnumerator target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB4C token=0x600FB4C RVA=0xE7FC60");
        }

        [Token(Token = "0x600FB4D")]
        [Address(RVA = "0xE7FDC0", Offset = "0xE7E7C0", VA = "0x180E7FDC0")]
        [IteratorStateMachine(typeof(_003CRun_003Ed__7))]
        private IEnumerator Run()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB4D token=0x600FB4D RVA=0xE7FDC0");
        }
    }

    [Token(Token = "0x2002832")]
    [CompilerGenerated]
    private sealed class _003CFindHorizontalGridPoint_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E0AA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E0AB")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E0AC")]
        [FieldOffset(Offset = "0x20")]
        public MountingPointDetectionSystem _003C_003E4__this;

        [Token(Token = "0x400E0AD")]
        [FieldOffset(Offset = "0x28")]
        public Vector3 horizontalGridStartPos;

        [Token(Token = "0x400E0AE")]
        [FieldOffset(Offset = "0x34")]
        public int framesForRaycast;

        [Token(Token = "0x400E0AF")]
        [FieldOffset(Offset = "0x38")]
        public int detectionLayer;

        [Token(Token = "0x1700250B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600FB57")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB57 token=0x600FB57 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700250C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600FB59")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB59 token=0x600FB59 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600FB54")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFindHorizontalGridPoint_003Ed__29(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB54 token=0x600FB54 RVA=0x6C2010");
        }

        [Token(Token = "0x600FB55")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB55 token=0x600FB55 RVA=0x6C2000");
        }

        [Token(Token = "0x600FB56")]
        [Address(RVA = "0xE80000", Offset = "0xE7EA00", VA = "0x180E80000", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB56 token=0x600FB56 RVA=0xE80000");
        }

        [Token(Token = "0x600FB58")]
        [Address(RVA = "0xE81680", Offset = "0xE80080", VA = "0x180E81680", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB58 token=0x600FB58 RVA=0xE81680");
        }
    }

    [Token(Token = "0x2002833")]
    [CompilerGenerated]
    private sealed class _003CFindHorizontalMountingPoint_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E0B0")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E0B1")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E0B2")]
        [FieldOffset(Offset = "0x20")]
        public MountingPointDetectionSystem _003C_003E4__this;

        [Token(Token = "0x400E0B3")]
        [FieldOffset(Offset = "0x28")]
        private Vector3 _003CbestHitPos_003E5__2;

        [Token(Token = "0x400E0B4")]
        [FieldOffset(Offset = "0x38")]
        private RaycastHit _003CbestHit_003E5__3;

        [Token(Token = "0x1700250D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600FB5D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB5D token=0x600FB5D RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700250E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600FB5F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB5F token=0x600FB5F RVA=0x765DD0"); }
        }

        [Token(Token = "0x600FB5A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFindHorizontalMountingPoint_003Ed__25(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB5A token=0x600FB5A RVA=0x6C2010");
        }

        [Token(Token = "0x600FB5B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB5B token=0x600FB5B RVA=0x6C2000");
        }

        [Token(Token = "0x600FB5C")]
        [Address(RVA = "0xE816C0", Offset = "0xE800C0", VA = "0x180E816C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB5C token=0x600FB5C RVA=0xE816C0");
        }

        [Token(Token = "0x600FB5E")]
        [Address(RVA = "0xE827E0", Offset = "0xE811E0", VA = "0x180E827E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB5E token=0x600FB5E RVA=0xE827E0");
        }
    }

    [Token(Token = "0x2002834")]
    [CompilerGenerated]
    private sealed class _003CFindVerticalMountingPoint_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E0B5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E0B6")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E0B7")]
        [FieldOffset(Offset = "0x20")]
        public MountingPointDetectionSystem _003C_003E4__this;

        [Token(Token = "0x400E0B8")]
        [FieldOffset(Offset = "0x28")]
        private Vector3 _003ChorizontalGridStartPos_003E5__2;

        [Token(Token = "0x1700250F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600FB63")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB63 token=0x600FB63 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002510")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600FB65")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB65 token=0x600FB65 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600FB60")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFindVerticalMountingPoint_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB60 token=0x600FB60 RVA=0x6C2010");
        }

        [Token(Token = "0x600FB61")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB61 token=0x600FB61 RVA=0x6C2000");
        }

        [Token(Token = "0x600FB62")]
        [Address(RVA = "0xE82820", Offset = "0xE81220", VA = "0x180E82820", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB62 token=0x600FB62 RVA=0xE82820");
        }

        [Token(Token = "0x600FB64")]
        [Address(RVA = "0xE82C30", Offset = "0xE81630", VA = "0x180E82C30", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB64 token=0x600FB64 RVA=0xE82C30");
        }
    }

    [Token(Token = "0x2002835")]
    [CompilerGenerated]
    private sealed class _003CSetRaycasts_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E0B9")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E0BA")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E0BB")]
        [FieldOffset(Offset = "0x20")]
        public MountingPointDetectionSystem _003C_003E4__this;

        [Token(Token = "0x400E0BC")]
        [FieldOffset(Offset = "0x28")]
        public float gridSize;

        [Token(Token = "0x400E0BD")]
        [FieldOffset(Offset = "0x2C")]
        public int gridStepsAmount;

        [Token(Token = "0x400E0BE")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 startPos;

        [Token(Token = "0x400E0BF")]
        [FieldOffset(Offset = "0x3C")]
        public Vector3 gridExpansionDirection;

        [Token(Token = "0x400E0C0")]
        [FieldOffset(Offset = "0x48")]
        public Vector3 raycastDirection;

        [Token(Token = "0x400E0C1")]
        [FieldOffset(Offset = "0x54")]
        public int detectionLayer;

        [Token(Token = "0x400E0C2")]
        [FieldOffset(Offset = "0x58")]
        public float raycastDistance;

        [Token(Token = "0x400E0C3")]
        [FieldOffset(Offset = "0x5C")]
        public int framesForCast;

        [Token(Token = "0x400E0C4")]
        [FieldOffset(Offset = "0x60")]
        private int _003CframesPassed_003E5__2;

        [Token(Token = "0x17002511")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600FB69")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB69 token=0x600FB69 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002512")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600FB6B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB6B token=0x600FB6B RVA=0x765DD0"); }
        }

        [Token(Token = "0x600FB66")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetRaycasts_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB66 token=0x600FB66 RVA=0x6C2010");
        }

        [Token(Token = "0x600FB67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB67 token=0x600FB67 RVA=0x6C2000");
        }

        [Token(Token = "0x600FB68")]
        [Address(RVA = "0xE82C70", Offset = "0xE81670", VA = "0x180E82C70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB68 token=0x600FB68 RVA=0xE82C70");
        }

        [Token(Token = "0x600FB6A")]
        [Address(RVA = "0xE83100", Offset = "0xE81B00", VA = "0x180E83100", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB6A token=0x600FB6A RVA=0xE83100");
        }
    }

    [Token(Token = "0x400E08E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E08F")]
    [FieldOffset(Offset = "0x18")]
    private readonly IMountingPointDetectionSettings _pointDetectionSettings;

    [Token(Token = "0x400E090")]
    [FieldOffset(Offset = "0x20")]
    private readonly WeaponMountingView _view;

    [Token(Token = "0x400E091")]
    [FieldOffset(Offset = "0x28")]
    private readonly LayerMask _mainDetectionLayer;

    [Token(Token = "0x400E092")]
    [FieldOffset(Offset = "0x2C")]
    private readonly LayerMask _secondaryDetectionLayer;

    [Token(Token = "0x400E093")]
    [FieldOffset(Offset = "0x30")]
    private float _baseHeight;

    [Token(Token = "0x400E094")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _gridRootPos;

    [Token(Token = "0x400E095")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _gridRootForward;

    [Token(Token = "0x400E096")]
    [FieldOffset(Offset = "0x4C")]
    private Vector3 _gridRootRight;

    [Token(Token = "0x400E097")]
    [FieldOffset(Offset = "0x58")]
    private bool _canMountVertically;

    [Token(Token = "0x400E098")]
    [FieldOffset(Offset = "0x5C")]
    private float _horizontalHeightOffset;

    [Token(Token = "0x400E099")]
    [FieldOffset(Offset = "0x60")]
    private float _verticalHeightOffset;

    [Token(Token = "0x400E09A")]
    [FieldOffset(Offset = "0x68")]
    private NativeArray<RaycastHit> _raycastHits;

    [Token(Token = "0x400E09B")]
    [FieldOffset(Offset = "0x78")]
    private NativeArray<RaycastCommand> _raycastCommands;

    [Token(Token = "0x400E09C")]
    [FieldOffset(Offset = "0x88")]
    private JobHandle _jobHandle;

    [Token(Token = "0x400E09D")]
    private const float MAX_GROUND_SEARCH_DISTANCE = 0.4f;

    [Token(Token = "0x400E09E")]
    [FieldOffset(Offset = "0x98")]
    public Action<MountPointData> OnMountingPointFound;

    [Token(Token = "0x400E09F")]
    [FieldOffset(Offset = "0xA0")]
    public Action OnNoPointFound;

    [Token(Token = "0x400E0A0")]
    [FieldOffset(Offset = "0xA8")]
    private bool _pointFound;

    [Token(Token = "0x600FB3D")]
    [Address(RVA = "0xE7E7A0", Offset = "0xE7D1A0", VA = "0x180E7E7A0")]
    public MountingPointDetectionSystem(IMountingPointDetectionSettings pointDetectionSettings, WeaponMountingView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB3D token=0x600FB3D RVA=0xE7E7A0");
    }

    [Token(Token = "0x600FB3E")]
    [Address(RVA = "0xE7EBA0", Offset = "0xE7D5A0", VA = "0x180E7EBA0")]
    public void CancelFindingPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB3E token=0x600FB3E RVA=0xE7EBA0");
    }

    [Token(Token = "0x600FB3F")]
    [Address(RVA = "0xE7ECA0", Offset = "0xE7D6A0", VA = "0x180E7ECA0")]
    public void FindMountingPointProne(float yaw, float distance, float bipodHeight, float currentPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB3F token=0x600FB3F RVA=0xE7ECA0");
    }

    [Token(Token = "0x600FB40")]
    [Address(RVA = "0xE7F370", Offset = "0xE7DD70", VA = "0x180E7F370")]
    public void FindMountingPoint(
        float yaw,
        float baseHeight,
        float horizontalHeightOffset,
        float verticalHeightOffset,
        bool canMountVertically
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB40 token=0x600FB40 RVA=0xE7F370");
    }

    [Token(Token = "0x600FB41")]
    [Address(RVA = "0xE7F760", Offset = "0xE7E160", VA = "0x180E7F760")]
    private void OnHorizontalMountingPointFound(MountPointData pointData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB41 token=0x600FB41 RVA=0xE7F760");
    }

    [Token(Token = "0x600FB42")]
    [Address(RVA = "0xE7F760", Offset = "0xE7E160", VA = "0x180E7F760")]
    private void OnVerticalMountingPointFound(MountPointData pointData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB42 token=0x600FB42 RVA=0xE7F760");
    }

    [Token(Token = "0x600FB43")]
    [Address(RVA = "0xE7F7A0", Offset = "0xE7E1A0", VA = "0x180E7F7A0")]
    private void OnNothingFound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB43 token=0x600FB43 RVA=0xE7F7A0");
    }

    [Token(Token = "0x600FB44")]
    [Address(RVA = "0xE7F7E0", Offset = "0xE7E1E0", VA = "0x180E7F7E0")]
    [IteratorStateMachine(typeof(_003CFindHorizontalMountingPoint_003Ed__25))]
    private IEnumerator FindHorizontalMountingPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB44 token=0x600FB44 RVA=0xE7F7E0");
    }

    [Token(Token = "0x600FB45")]
    [Address(RVA = "0xE7F880", Offset = "0xE7E280", VA = "0x180E7F880")]
    [IteratorStateMachine(typeof(_003CFindVerticalMountingPoint_003Ed__28))]
    private IEnumerator FindVerticalMountingPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB45 token=0x600FB45 RVA=0xE7F880");
    }

    [Token(Token = "0x600FB46")]
    [Address(RVA = "0xE7F920", Offset = "0xE7E320", VA = "0x180E7F920")]
    [IteratorStateMachine(typeof(_003CFindHorizontalGridPoint_003Ed__29))]
    private IEnumerator FindHorizontalGridPoint(Vector3 horizontalGridStartPos, int detectionLayer, int framesForRaycast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB46 token=0x600FB46 RVA=0xE7F920");
    }

    [Token(Token = "0x600FB47")]
    [Address(RVA = "0xE7F9F0", Offset = "0xE7E3F0", VA = "0x180E7F9F0")]
    [IteratorStateMachine(typeof(_003CSetRaycasts_003Ed__30))]
    private IEnumerator SetRaycasts(
        Vector3 gridExpansionDirection,
        Vector3 raycastDirection,
        Vector3 startPos,
        float gridSize,
        int gridStepsAmount,
        float raycastDistance,
        int framesForCast,
        int detectionLayer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB47 token=0x600FB47 RVA=0xE7F9F0");
    }

    [Token(Token = "0x600FB48")]
    [Address(RVA = "0xE7FB10", Offset = "0xE7E510", VA = "0x180E7FB10")]
    private void ClearRaycastArrays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB48 token=0x600FB48 RVA=0xE7FB10");
    }

    [Token(Token = "0x600FB49")]
    [Address(RVA = "0xE7FBA0", Offset = "0xE7E5A0", VA = "0x180E7FBA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB49 token=0x600FB49 RVA=0xE7FBA0");
    }
}
