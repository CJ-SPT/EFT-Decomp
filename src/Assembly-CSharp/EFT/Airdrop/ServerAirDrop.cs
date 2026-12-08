// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Airdrop;

[Token(Token = "0x20027EC")]
public sealed class ServerAirDrop : ISynchronizableLogic
{
    [Token(Token = "0x20027ED")]
    [CompilerGenerated]
    private sealed class _003CRotateAfterDrop_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400DF60")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400DF61")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400DF62")]
        [FieldOffset(Offset = "0x20")]
        public float angle;

        [Token(Token = "0x400DF63")]
        [FieldOffset(Offset = "0x28")]
        public ServerAirDrop _003C_003E4__this;

        [Token(Token = "0x400DF64")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 axis;

        [Token(Token = "0x400DF65")]
        [FieldOffset(Offset = "0x3C")]
        public bool onePointContact;

        [Token(Token = "0x400DF66")]
        [FieldOffset(Offset = "0x40")]
        private int _003CrotationFrames_003E5__2;

        [Token(Token = "0x400DF67")]
        [FieldOffset(Offset = "0x44")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x17002464")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600F94F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F94F token=0x600F94F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002465")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600F951")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F951 token=0x600F951 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600F94C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRotateAfterDrop_003Ed__54(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F94C token=0x600F94C RVA=0x6C2010");
        }

        [Token(Token = "0x600F94D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F94D token=0x600F94D RVA=0x6C2000");
        }

        [Token(Token = "0x600F94E")]
        [Address(RVA = "0xE62170", Offset = "0xE60B70", VA = "0x180E62170", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F94E token=0x600F94E RVA=0xE62170");
        }

        [Token(Token = "0x600F950")]
        [Address(RVA = "0xE62320", Offset = "0xE60D20", VA = "0x180E62320", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F950 token=0x600F950 RVA=0xE62320");
        }
    }

    [Token(Token = "0x20027EE")]
    [CompilerGenerated]
    private sealed class _003CSignalFireCoroutine_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400DF68")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400DF69")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400DF6A")]
        [FieldOffset(Offset = "0x20")]
        public ServerAirDrop _003C_003E4__this;

        [Token(Token = "0x400DF6B")]
        [FieldOffset(Offset = "0x28")]
        private float _003Cend_003E5__2;

        [Token(Token = "0x17002466")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600F955")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F955 token=0x600F955 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002467")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600F957")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F957 token=0x600F957 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600F952")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSignalFireCoroutine_003Ed__38(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F952 token=0x600F952 RVA=0x6C2010");
        }

        [Token(Token = "0x600F953")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F953 token=0x600F953 RVA=0x6C2000");
        }

        [Token(Token = "0x600F954")]
        [Address(RVA = "0xE62360", Offset = "0xE60D60", VA = "0x180E62360", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F954 token=0x600F954 RVA=0xE62360");
        }

        [Token(Token = "0x600F956")]
        [Address(RVA = "0xE62660", Offset = "0xE61060", VA = "0x180E62660", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F956 token=0x600F956 RVA=0xE62660");
        }
    }

    [Token(Token = "0x400DF47")]
    [FieldOffset(Offset = "0x10")]
    private AirdropSynchronizableObject _syncObject;

    [Token(Token = "0x400DF48")]
    [FieldOffset(Offset = "0x18")]
    private Transform _parachuteJoint;

    [Token(Token = "0x400DF49")]
    [FieldOffset(Offset = "0x20")]
    private float _tiltAngle;

    [Token(Token = "0x400DF4A")]
    [FieldOffset(Offset = "0x28")]
    private BoxCollider _collisionCollider;

    [Token(Token = "0x400DF4B")]
    [FieldOffset(Offset = "0x30")]
    private Timer _swingTimer;

    [Token(Token = "0x400DF4C")]
    [FieldOffset(Offset = "0x38")]
    private bool _descending;

    [Token(Token = "0x400DF4D")]
    [FieldOffset(Offset = "0x40")]
    private Vector3[] _extents;

    [Token(Token = "0x400DF4E")]
    [FieldOffset(Offset = "0x48")]
    private EAirdropFallingStage _fallingStage;

    [Token(Token = "0x400DF4F")]
    [FieldOffset(Offset = "0x4C")]
    private float _decelerationSpeed;

    [Token(Token = "0x400DF50")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _velocity;

    [Token(Token = "0x400DF51")]
    [FieldOffset(Offset = "0x5C")]
    private Vector3 _wind;

    [Token(Token = "0x400DF52")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _parachuteOpeningStartVelocity;

    [Token(Token = "0x400DF53")]
    [FieldOffset(Offset = "0x74")]
    private float _parachuteOpeningTime;

    [Token(Token = "0x400DF54")]
    [FieldOffset(Offset = "0x78")]
    private float _parachuteOpeningCurrentTime;

    [Token(Token = "0x400DF55")]
    [FieldOffset(Offset = "0x7C")]
    private Vector3 _parachuteOpeningStartPosition;

    [Token(Token = "0x400DF56")]
    [FieldOffset(Offset = "0x88")]
    private float _previousTiltAngle;

    [Token(Token = "0x400DF57")]
    [FieldOffset(Offset = "0x8C")]
    private float _torque;

    [Token(Token = "0x400DF58")]
    [FieldOffset(Offset = "0x90")]
    private Collider[] _myColliders;

    [Token(Token = "0x400DF59")]
    [FieldOffset(Offset = "0x98")]
    private Vector3[] _extentsHeights;

    [Token(Token = "0x400DF5A")]
    [FieldOffset(Offset = "0xA0")]
    private bool _signalFire;

    [Token(Token = "0x400DF5B")]
    [FieldOffset(Offset = "0xA8")]
    private Coroutine _signalFireCoroutine;

    [Token(Token = "0x400DF5C")]
    [FieldOffset(Offset = "0xB0")]
    private float _torqueDeceleration;

    [Token(Token = "0x400DF5D")]
    [FieldOffset(Offset = "0xB4")]
    private bool _signalFireCoroutineDone;

    [Token(Token = "0x400DF5E")]
    [FieldOffset(Offset = "0xB8")]
    private GlobalConfiguration.AirdropSettings _airdropSettings;

    [Token(Token = "0x400DF5F")]
    [FieldOffset(Offset = "0xC0")]
    private SynchronizableObjectPacket _offlineSyncPacket;

    [Token(Token = "0x1700245F")]
    private EFTHardSettings EftSettings
    {
        [Token(Token = "0x600F92B")]
        [Address(RVA = "0x879B30", Offset = "0x878530", VA = "0x180879B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F92B token=0x600F92B RVA=0x879B30"); }
    }

    [Token(Token = "0x17002460")]
    private Transform SyncObjectTransform
    {
        [Token(Token = "0x600F92C")]
        [Address(RVA = "0xE4E360", Offset = "0xE4CD60", VA = "0x180E4E360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F92C token=0x600F92C RVA=0xE4E360"); }
    }

    [Token(Token = "0x17002461")]
    private Rigidbody SyncObjectRigidbody
    {
        [Token(Token = "0x600F92D")]
        [Address(RVA = "0xE5CB10", Offset = "0xE5B510", VA = "0x180E5CB10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F92D token=0x600F92D RVA=0xE5CB10"); }
    }

    [Token(Token = "0x17002462")]
    private float ParachuteSpeed
    {
        [Token(Token = "0x600F92E")]
        [Address(RVA = "0xE5CB60", Offset = "0xE5B560", VA = "0x180E5CB60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F92E token=0x600F92E RVA=0xE5CB60"); }
    }

    [Token(Token = "0x17002463")]
    private float CurrentTiltAngle
    {
        [Token(Token = "0x600F92F")]
        [Address(RVA = "0xE5CB90", Offset = "0xE5B590", VA = "0x180E5CB90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F92F token=0x600F92F RVA=0xE5CB90"); }
    }

    [Token(Token = "0x600F930")]
    [Address(RVA = "0xE5CBF0", Offset = "0xE5B5F0", VA = "0x180E5CBF0", Slot = "4")]
    public void Init(int objectId, Vector3 position, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F930 token=0x600F930 RVA=0xE5CBF0");
    }

    [Token(Token = "0x600F931")]
    [Address(RVA = "0xE5D2A0", Offset = "0xE5BCA0", VA = "0x180E5D2A0", Slot = "6")]
    public void SetSyncObject(SynchronizableObject syncObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F931 token=0x600F931 RVA=0xE5D2A0");
    }

    [Token(Token = "0x600F932")]
    [Address(RVA = "0xE5D4D0", Offset = "0xE5BED0", VA = "0x180E5D4D0", Slot = "7")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F932 token=0x600F932 RVA=0xE5D4D0");
    }

    [Token(Token = "0x600F933")]
    [Address(RVA = "0xE5D670", Offset = "0xE5C070", VA = "0x180E5D670")]
    [IteratorStateMachine(typeof(_003CSignalFireCoroutine_003Ed__38))]
    private IEnumerator SignalFireCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F933 token=0x600F933 RVA=0xE5D670");
    }

    [Token(Token = "0x600F934")]
    [Address(RVA = "0xE5D710", Offset = "0xE5C110", VA = "0x180E5D710", Slot = "11")]
    public void CollisionEnter(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F934 token=0x600F934 RVA=0xE5D710");
    }

    [Token(Token = "0x600F935")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void InitStaticObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F935 token=0x600F935 RVA=0x6C2000");
    }

    [Token(Token = "0x600F936")]
    [Address(RVA = "0xE5DAA0", Offset = "0xE5C4A0", VA = "0x180E5DAA0")]
    public void UpdateOfflineClientLogic(ClientAirDrop clientAirDrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F936 token=0x600F936 RVA=0xE5DAA0");
    }

    [Token(Token = "0x600F937")]
    [Address(RVA = "0xE5DD10", Offset = "0xE5C710", VA = "0x180E5DD10", Slot = "8")]
    public void UpdateSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F937 token=0x600F937 RVA=0xE5DD10");
    }

    [Token(Token = "0x600F938")]
    [Address(RVA = "0xE5DF50", Offset = "0xE5C950", VA = "0x180E5DF50", Slot = "9")]
    public void TakeFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F938 token=0x600F938 RVA=0xE5DF50");
    }

    [Token(Token = "0x600F939")]
    [Address(RVA = "0xE5DF70", Offset = "0xE5C970", VA = "0x180E5DF70", Slot = "10")]
    public void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F939 token=0x600F939 RVA=0xE5DF70");
    }

    [Token(Token = "0x600F93A")]
    [Address(RVA = "0xE5E030", Offset = "0xE5CA30", VA = "0x180E5E030")]
    private void Fall(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F93A token=0x600F93A RVA=0xE5E030");
    }

    [Token(Token = "0x600F93B")]
    [Address(RVA = "0xE5E570", Offset = "0xE5CF70", VA = "0x180E5E570")]
    private void StartOpeningParashute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F93B token=0x600F93B RVA=0xE5E570");
    }

    [Token(Token = "0x600F93C")]
    [Address(RVA = "0xE5E910", Offset = "0xE5D310", VA = "0x180E5E910")]
    private void ParashuteOpening(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F93C token=0x600F93C RVA=0xE5E910");
    }

    [Token(Token = "0x600F93D")]
    [Address(RVA = "0xE5EC80", Offset = "0xE5D680", VA = "0x180E5EC80")]
    private Vector3 WindVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F93D token=0x600F93D RVA=0xE5EC80");
    }

    [Token(Token = "0x600F93E")]
    [Address(RVA = "0xE5EE20", Offset = "0xE5D820", VA = "0x180E5EE20")]
    private void ParashuteLanding(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F93E token=0x600F93E RVA=0xE5EE20");
    }

    [Token(Token = "0x600F93F")]
    [Address(RVA = "0xE5F070", Offset = "0xE5DA70", VA = "0x180E5F070")]
    private Vector3 ParashuteOpeningResultVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F93F token=0x600F93F RVA=0xE5F070");
    }

    [Token(Token = "0x600F940")]
    [Address(RVA = "0xE5F0A0", Offset = "0xE5DAA0", VA = "0x180E5F0A0")]
    private void Swing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F940 token=0x600F940 RVA=0xE5F0A0");
    }

    [Token(Token = "0x600F941")]
    [Address(RVA = "0xE5F300", Offset = "0xE5DD00", VA = "0x180E5F300")]
    private void OnTwoPointContact()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F941 token=0x600F941 RVA=0xE5F300");
    }

    [Token(Token = "0x600F942")]
    [Address(RVA = "0xE5FB30", Offset = "0xE5E530", VA = "0x180E5FB30")]
    private void OnOnePointContact()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F942 token=0x600F942 RVA=0xE5FB30");
    }

    [Token(Token = "0x600F943")]
    [Address(RVA = "0xE60120", Offset = "0xE5EB20", VA = "0x180E60120")]
    [IteratorStateMachine(typeof(_003CRotateAfterDrop_003Ed__54))]
    private IEnumerator RotateAfterDrop(Vector3 axis, float angle, bool onePointContact)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F943 token=0x600F943 RVA=0xE60120");
    }

    [Token(Token = "0x600F944")]
    [Address(RVA = "0xE60200", Offset = "0xE5EC00", VA = "0x180E60200")]
    private void Torque()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F944 token=0x600F944 RVA=0xE60200");
    }

    [Token(Token = "0x600F945")]
    [Address(RVA = "0xE60420", Offset = "0xE5EE20", VA = "0x180E60420")]
    private void SetExtents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F945 token=0x600F945 RVA=0xE60420");
    }

    [Token(Token = "0x600F946")]
    [Address(RVA = "0xE61130", Offset = "0xE5FB30", VA = "0x180E61130")]
    private void CalcExtents(bool onInit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F946 token=0x600F946 RVA=0xE61130");
    }

    [Token(Token = "0x600F947")]
    [Address(RVA = "0xE61780", Offset = "0xE60180", VA = "0x180E61780")]
    private bool GetRaycastPoint(Vector3 point, float distance, out RaycastHit raycastHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F947 token=0x600F947 RVA=0xE61780");
    }

    [Token(Token = "0x600F948")]
    [Address(RVA = "0xE61B60", Offset = "0xE60560", VA = "0x180E61B60")]
    private bool HasRaycastHit(Vector3 point, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F948 token=0x600F948 RVA=0xE61B60");
    }

    [Token(Token = "0x600F949")]
    [Address(RVA = "0xE61EC0", Offset = "0xE608C0", VA = "0x180E61EC0")]
    private Vector3 GetOppositePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F949 token=0x600F949 RVA=0xE61EC0");
    }

    [Token(Token = "0x600F94A")]
    [Address(RVA = "0xE61FD0", Offset = "0xE609D0", VA = "0x180E61FD0")]
    private Vector3 GetDiagonalPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F94A token=0x600F94A RVA=0xE61FD0");
    }

    [Token(Token = "0x600F94B")]
    [Address(RVA = "0xE620E0", Offset = "0xE60AE0", VA = "0x180E620E0")]
    public ServerAirDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F94B token=0x600F94B RVA=0xE620E0");
    }
}
