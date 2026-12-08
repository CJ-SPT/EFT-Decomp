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

namespace EFT.Interactive;

[Token(Token = "0x2003525")]
[ExecuteInEditMode]
public class ExfiltrationDoor : ExfiltrationSubscriber
{
    [Serializable]
    [Token(Token = "0x2003526")]
    public class DoorTransform
    {
        [Token(Token = "0x4010FF5")]
        [FieldOffset(Offset = "0x10")]
        [HideInInspector]
        public Quaternion OpenRotation;

        [Token(Token = "0x4010FF6")]
        [FieldOffset(Offset = "0x20")]
        [HideInInspector]
        public Quaternion CloseRotation;

        [Token(Token = "0x4010FF7")]
        [FieldOffset(Offset = "0x30")]
        [HideInInspector]
        public Vector3 OpenPosition;

        [Token(Token = "0x4010FF8")]
        [FieldOffset(Offset = "0x3C")]
        [HideInInspector]
        public Vector3 ClosePosition;

        [Token(Token = "0x4010FF9")]
        [FieldOffset(Offset = "0x48")]
        [HideInInspector]
        public Vector3 OpenScale;

        [Token(Token = "0x4010FFA")]
        [FieldOffset(Offset = "0x54")]
        [HideInInspector]
        public Vector3 CloseScale;

        [Token(Token = "0x4010FFB")]
        [FieldOffset(Offset = "0x60")]
        public Transform Transform;

        [Token(Token = "0x4010FFC")]
        [FieldOffset(Offset = "0x68")]
        public bool PlaySoundAt;

        [Token(Token = "0x4010FFD")]
        [FieldOffset(Offset = "0x6C")]
        [HideInInspector]
        public Vector3 StartPosition;

        [Token(Token = "0x4010FFE")]
        [FieldOffset(Offset = "0x78")]
        [HideInInspector]
        public Vector3 StartScale;

        [Token(Token = "0x4010FFF")]
        [FieldOffset(Offset = "0x84")]
        [HideInInspector]
        public Quaternion StartRotation;

        [Token(Token = "0x60145B1")]
        [Address(RVA = "0x1366C70", Offset = "0x1365670", VA = "0x181366C70")]
        public void StoreValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B1 token=0x60145B1 RVA=0x1366C70");
        }

        [Token(Token = "0x60145B2")]
        [Address(RVA = "0x1366EA0", Offset = "0x13658A0", VA = "0x181366EA0")]
        public DoorTransform()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B2 token=0x60145B2 RVA=0x1366EA0");
        }
    }

    [Token(Token = "0x2003527")]
    [CompilerGenerated]
    private sealed class _003CLerpByCurve_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011000")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011001")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011002")]
        [FieldOffset(Offset = "0x20")]
        public float delay;

        [Token(Token = "0x4011003")]
        [FieldOffset(Offset = "0x28")]
        public ExfiltrationDoor _003C_003E4__this;

        [Token(Token = "0x4011004")]
        [FieldOffset(Offset = "0x30")]
        public AudioClip clip;

        [Token(Token = "0x4011005")]
        [FieldOffset(Offset = "0x38")]
        public bool isOpen;

        [Token(Token = "0x4011006")]
        [FieldOffset(Offset = "0x3C")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x4011007")]
        [FieldOffset(Offset = "0x40")]
        private float _003Ct_003E5__3;

        [Token(Token = "0x4011008")]
        [FieldOffset(Offset = "0x44")]
        private float _003Cduration_003E5__4;

        [Token(Token = "0x1700351D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60145B6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B6 token=0x60145B6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700351E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60145B8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B8 token=0x60145B8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60145B3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLerpByCurve_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B3 token=0x60145B3 RVA=0x6C2010");
        }

        [Token(Token = "0x60145B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B4 token=0x60145B4 RVA=0x6C2000");
        }

        [Token(Token = "0x60145B5")]
        [Address(RVA = "0x1366F30", Offset = "0x1365930", VA = "0x181366F30", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B5 token=0x60145B5 RVA=0x1366F30");
        }

        [Token(Token = "0x60145B7")]
        [Address(RVA = "0x1367BE0", Offset = "0x13665E0", VA = "0x181367BE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B7 token=0x60145B7 RVA=0x1367BE0");
        }
    }

    [Token(Token = "0x2003528")]
    [CompilerGenerated]
    private sealed class _003CLerpDoor_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011009")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401100A")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401100B")]
        [FieldOffset(Offset = "0x20")]
        public float delay;

        [Token(Token = "0x401100C")]
        [FieldOffset(Offset = "0x28")]
        public AudioClip clip;

        [Token(Token = "0x401100D")]
        [FieldOffset(Offset = "0x30")]
        public ExfiltrationDoor _003C_003E4__this;

        [Token(Token = "0x401100E")]
        [FieldOffset(Offset = "0x38")]
        public Quaternion q;

        [Token(Token = "0x401100F")]
        [FieldOffset(Offset = "0x48")]
        public Vector3 pos;

        [Token(Token = "0x1700351F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60145BC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145BC token=0x60145BC RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003520")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60145BE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145BE token=0x60145BE RVA=0x765DD0"); }
        }

        [Token(Token = "0x60145B9")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLerpDoor_003Ed__31(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B9 token=0x60145B9 RVA=0x6C2010");
        }

        [Token(Token = "0x60145BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145BA token=0x60145BA RVA=0x6C2000");
        }

        [Token(Token = "0x60145BB")]
        [Address(RVA = "0x1367C20", Offset = "0x1366620", VA = "0x181367C20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145BB token=0x60145BB RVA=0x1367C20");
        }

        [Token(Token = "0x60145BD")]
        [Address(RVA = "0x1368810", Offset = "0x1367210", VA = "0x181368810", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145BD token=0x60145BD RVA=0x1368810");
        }
    }

    [Token(Token = "0x4010FE2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private DoorTransform[] _doorTransforms;

    [Token(Token = "0x4010FE3")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    [Obsolete]
    public Quaternion OpenRotation;

    [Token(Token = "0x4010FE4")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    [Obsolete]
    public Quaternion CloseRotation;

    [Token(Token = "0x4010FE5")]
    [FieldOffset(Offset = "0x58")]
    [HideInInspector]
    [Obsolete]
    public Vector3 OpenPosition;

    [Token(Token = "0x4010FE6")]
    [FieldOffset(Offset = "0x64")]
    [HideInInspector]
    [Obsolete]
    public Vector3 ClosePosition;

    [Token(Token = "0x4010FE7")]
    [FieldOffset(Offset = "0x70")]
    [HideInInspector]
    [Obsolete]
    public Vector3 OpenScale;

    [Token(Token = "0x4010FE8")]
    [FieldOffset(Offset = "0x7C")]
    [HideInInspector]
    [Obsolete]
    public Vector3 ClosedScale;

    [Token(Token = "0x4010FE9")]
    [FieldOffset(Offset = "0x88")]
    public bool DisableWhenClosed;

    [Token(Token = "0x4010FEA")]
    [FieldOffset(Offset = "0x90")]
    private Coroutine _coroutine;

    [Token(Token = "0x4010FEB")]
    [FieldOffset(Offset = "0x98")]
    public AudioClip OpenClip;

    [Token(Token = "0x4010FEC")]
    [FieldOffset(Offset = "0xA0")]
    public AudioClip CloseClip;

    [Token(Token = "0x4010FED")]
    [FieldOffset(Offset = "0xA8")]
    public float Volume;

    [Token(Token = "0x4010FEE")]
    [FieldOffset(Offset = "0xAC")]
    public int Rolloff;

    [Token(Token = "0x4010FEF")]
    [FieldOffset(Offset = "0xB0")]
    public float LerpSpeed;

    [Token(Token = "0x4010FF0")]
    [FieldOffset(Offset = "0xB4")]
    public bool ForceStateOnStart;

    [Token(Token = "0x4010FF1")]
    [FieldOffset(Offset = "0xB8")]
    public AnimationCurve Curve;

    [Token(Token = "0x4010FF2")]
    [FieldOffset(Offset = "0xC0")]
    public EExfiltrationStatus[] OpenStatus;

    [Token(Token = "0x4010FF3")]
    [FieldOffset(Offset = "0xC8")]
    private bool _isOpen;

    [Token(Token = "0x4010FF4")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private List<Collider> _collisionColliders;

    [Token(Token = "0x1700351B")]
    private List<Collider> CollisionColliders
    {
        [Token(Token = "0x60145A0")]
        [Address(RVA = "0x1365070", Offset = "0x1363A70", VA = "0x181365070")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A0 token=0x60145A0 RVA=0x1365070"); }
    }

    [Token(Token = "0x1700351C")]
    public DoorTransform[] DoorTransforms
    {
        [Token(Token = "0x60145A2")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060145A2 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._doorTransforms;
        }
    }

    [Token(Token = "0x60145A1")]
    [Address(RVA = "0x13650D0", Offset = "0x1363AD0", VA = "0x1813650D0")]
    [ContextMenu("Cache collision colliders")]
    private void CacheCollisionColliders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A1 token=0x60145A1 RVA=0x13650D0");
    }

    [Token(Token = "0x60145A3")]
    [Address(RVA = "0x13654D0", Offset = "0x1363ED0", VA = "0x1813654D0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A3 token=0x60145A3 RVA=0x13654D0");
    }

    [Token(Token = "0x60145A4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetCollisionCollidersActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A4 token=0x60145A4 RVA=0x6C2000");
    }

    [Token(Token = "0x60145A5")]
    [Address(RVA = "0x13658A0", Offset = "0x13642A0", VA = "0x1813658A0", Slot = "4")]
    public override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A5 token=0x60145A5 RVA=0x13658A0");
    }

    [Token(Token = "0x60145A6")]
    [Address(RVA = "0x13659D0", Offset = "0x13643D0", VA = "0x1813659D0", Slot = "5")]
    protected override void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A6 token=0x60145A6 RVA=0x13659D0");
    }

    [Token(Token = "0x60145A7")]
    [Address(RVA = "0x13659F0", Offset = "0x13643F0", VA = "0x1813659F0")]
    protected void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A7 token=0x60145A7 RVA=0x13659F0");
    }

    [Token(Token = "0x60145A8")]
    [Address(RVA = "0x1365CA0", Offset = "0x13646A0", VA = "0x181365CA0")]
    [IteratorStateMachine(typeof(_003CLerpByCurve_003Ed__30))]
    private IEnumerator LerpByCurve(bool isOpen, AudioClip clip, float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A8 token=0x60145A8 RVA=0x1365CA0");
    }

    [Token(Token = "0x60145A9")]
    [Address(RVA = "0x1365DC0", Offset = "0x13647C0", VA = "0x181365DC0")]
    [IteratorStateMachine(typeof(_003CLerpDoor_003Ed__31))]
    private IEnumerator LerpDoor(Quaternion q, Vector3 pos, AudioClip clip, float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145A9 token=0x60145A9 RVA=0x1365DC0");
    }

    [Token(Token = "0x60145AA")]
    [Address(RVA = "0x1365F00", Offset = "0x1364900", VA = "0x181365F00")]
    [ContextMenu("try open")]
    public void TryOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145AA token=0x60145AA RVA=0x1365F00");
    }

    [Token(Token = "0x60145AB")]
    [Address(RVA = "0x1366170", Offset = "0x1364B70", VA = "0x181366170")]
    [ContextMenu("try close")]
    public void TryClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145AB token=0x60145AB RVA=0x1366170");
    }

    [Token(Token = "0x60145AC")]
    [Address(RVA = "0x13663E0", Offset = "0x1364DE0", VA = "0x1813663E0")]
    [ContextMenu("Set open")]
    public void SetOpenRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145AC token=0x60145AC RVA=0x13663E0");
    }

    [Token(Token = "0x60145AD")]
    [Address(RVA = "0x1366660", Offset = "0x1365060", VA = "0x181366660")]
    [ContextMenu("Set close")]
    public void SetCloseRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145AD token=0x60145AD RVA=0x1366660");
    }

    [Token(Token = "0x60145AE")]
    [Address(RVA = "0x13668E0", Offset = "0x13652E0", VA = "0x1813668E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145AE token=0x60145AE RVA=0x13668E0");
    }

    [Token(Token = "0x60145AF")]
    [Address(RVA = "0x13669E0", Offset = "0x13653E0", VA = "0x1813669E0")]
    public ExfiltrationDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145AF token=0x60145AF RVA=0x13669E0");
    }

    [Token(Token = "0x60145B0")]
    [Address(RVA = "0x1366B50", Offset = "0x1365550", VA = "0x181366B50")]
    [CompilerGenerated]
    internal static bool _003CCacheCollisionColliders_003Eg__DoesCollideWithPlayer_007C22_0(Collider currentCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145B0 token=0x60145B0 RVA=0x1366B50");
    }
}
