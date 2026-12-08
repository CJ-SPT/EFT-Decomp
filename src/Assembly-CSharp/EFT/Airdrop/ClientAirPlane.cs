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

[Token(Token = "0x2002800")]
public class ClientAirPlane : ISynchronizableLogic
{
    [Token(Token = "0x2002801")]
    [CompilerGenerated]
    private sealed class _003CSpawnLTCCoroutine_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E001")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E002")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E003")]
        [FieldOffset(Offset = "0x20")]
        public ClientAirPlane _003C_003E4__this;

        [Token(Token = "0x400E004")]
        [FieldOffset(Offset = "0x28")]
        public float emissionTime;

        [Token(Token = "0x400E005")]
        [FieldOffset(Offset = "0x30")]
        private GameObject _003Cprojectile_003E5__2;

        [Token(Token = "0x400E006")]
        [FieldOffset(Offset = "0x38")]
        private ParticleSystem[] _003CprojectileParticles_003E5__3;

        [Token(Token = "0x400E007")]
        [FieldOffset(Offset = "0x40")]
        private float _003CprojectileEmissionTime_003E5__4;

        [Token(Token = "0x1700247E")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600F9E8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E8 token=0x600F9E8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700247F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600F9EA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9EA token=0x600F9EA RVA=0x765DD0"); }
        }

        [Token(Token = "0x600F9E5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSpawnLTCCoroutine_003Ed__43(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E5 token=0x600F9E5 RVA=0x6C2010");
        }

        [Token(Token = "0x600F9E6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E6 token=0x600F9E6 RVA=0x6C2000");
        }

        [Token(Token = "0x600F9E7")]
        [Address(RVA = "0xE73ED0", Offset = "0xE728D0", VA = "0x180E73ED0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E7 token=0x600F9E7 RVA=0xE73ED0");
        }

        [Token(Token = "0x600F9E9")]
        [Address(RVA = "0xE746F0", Offset = "0xE730F0", VA = "0x180E746F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E9 token=0x600F9E9 RVA=0xE746F0");
        }
    }

    [Token(Token = "0x400DFE6")]
    [FieldOffset(Offset = "0x10")]
    public ServerPlane OfflineServerLogic;

    [Token(Token = "0x400DFE7")]
    [FieldOffset(Offset = "0x18")]
    public bool offlineMode;

    [Token(Token = "0x400DFE8")]
    private const float MIN_PITCH = 0.7f;

    [Token(Token = "0x400DFE9")]
    private const float MAX_PITCH = 1.1f;

    [Token(Token = "0x400DFEA")]
    private const float DOPPLER = 1.5f;

    [Token(Token = "0x400DFEB")]
    private const float MIN_SPREAD = 60f;

    [Token(Token = "0x400DFEC")]
    private const float MAX_SPREAD = 180f;

    [Token(Token = "0x400DFED")]
    private const float SPREAD_DISTANCE = 800f;

    [Token(Token = "0x400DFEE")]
    private const float MIN_DISTANCE_TO_PLAYER = 300f;

    [Token(Token = "0x400DFEF")]
    private const float LAST_PROJECTILE_EMISSION_TIME = 5f;

    [Token(Token = "0x400DFF0")]
    private const float LAST_PROJECTILE_INIT_PERCENT = 49f;

    [Token(Token = "0x400DFF1")]
    private const float PROJECTILE_STEP = 4f;

    [Token(Token = "0x400DFF2")]
    private const float MIN_PROJECTILE_EMISSION_TIME = 0.2f;

    [Token(Token = "0x400DFF3")]
    private const float MAX_PROJECTILE_EMISSION_TIME = 0.4f;

    [Token(Token = "0x400DFF4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector3 PROJECTILE_LOCAL_POSITION;

    [Token(Token = "0x400DFF5")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextProjectileSpawnedTime;

    [Token(Token = "0x400DFF6")]
    [FieldOffset(Offset = "0x20")]
    private bool _lastProjectileSpawned;

    [Token(Token = "0x400DFF7")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _destinationPosition;

    [Token(Token = "0x400DFF8")]
    [FieldOffset(Offset = "0x30")]
    private Quaternion _destinationRotation;

    [Token(Token = "0x400DFF9")]
    [FieldOffset(Offset = "0x40")]
    private SynchronizableObjectType _objectType;

    [Token(Token = "0x400DFFA")]
    [FieldOffset(Offset = "0x48")]
    private AirplaneSynchronizableObject _syncObject;

    [Token(Token = "0x400DFFB")]
    [FieldOffset(Offset = "0x50")]
    private int _airplanePercent;

    [Token(Token = "0x400DFFC")]
    [FieldOffset(Offset = "0x54")]
    private int _currentMaxAirplanePercent;

    [Token(Token = "0x400DFFD")]
    [FieldOffset(Offset = "0x58")]
    private MeshRenderer[] _airplaneMeshRenderers;

    [Token(Token = "0x400DFFE")]
    [FieldOffset(Offset = "0x60")]
    private AudioListener _listener;

    [Token(Token = "0x400DFFF")]
    [FieldOffset(Offset = "0x68")]
    private Bounds _mapBounds;

    [Token(Token = "0x400E000")]
    [FieldOffset(Offset = "0x80")]
    private BetterSource _soundSource;

    [Token(Token = "0x1700247C")]
    private Transform SyncObjectTransform
    {
        [Token(Token = "0x600F9D4")]
        [Address(RVA = "0xE6CBD0", Offset = "0xE6B5D0", VA = "0x180E6CBD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D4 token=0x600F9D4 RVA=0xE6CBD0"); }
    }

    [Token(Token = "0x1700247D")]
    private BetterSource SoundSource
    {
        [Token(Token = "0x600F9D5")]
        [Address(RVA = "0xE71FD0", Offset = "0xE709D0", VA = "0x180E71FD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D5 token=0x600F9D5 RVA=0xE71FD0"); }
        [Token(Token = "0x600F9D6")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D6 token=0x600F9D6 RVA=0x722970"); }
    }

    [Token(Token = "0x600F9D3")]
    [Address(RVA = "0xE71EB0", Offset = "0xE708B0", VA = "0x180E71EB0")]
    public ClientAirPlane(bool offlineServerLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D3 token=0x600F9D3 RVA=0xE71EB0");
    }

    [Token(Token = "0x600F9D7")]
    [Address(RVA = "0xE72200", Offset = "0xE70C00", VA = "0x180E72200", Slot = "4")]
    public void Init(int objectID, Vector3 position, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D7 token=0x600F9D7 RVA=0xE72200");
    }

    [Token(Token = "0x600F9D8")]
    [Address(RVA = "0xE72630", Offset = "0xE71030", VA = "0x180E72630", Slot = "6")]
    public void SetSyncObject(SynchronizableObject syncObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D8 token=0x600F9D8 RVA=0xE72630");
    }

    [Token(Token = "0x600F9D9")]
    [Address(RVA = "0xE72820", Offset = "0xE71220", VA = "0x180E72820", Slot = "7")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D9 token=0x600F9D9 RVA=0xE72820");
    }

    [Token(Token = "0x600F9DA")]
    [Address(RVA = "0xE72DA0", Offset = "0xE717A0", VA = "0x180E72DA0")]
    private void ManualProjectileUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9DA token=0x600F9DA RVA=0xE72DA0");
    }

    [Token(Token = "0x600F9DB")]
    [Address(RVA = "0xE72ED0", Offset = "0xE718D0", VA = "0x180E72ED0", Slot = "8")]
    public void UpdateSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9DB token=0x600F9DB RVA=0xE72ED0");
    }

    [Token(Token = "0x600F9DC")]
    [Address(RVA = "0xE730D0", Offset = "0xE71AD0", VA = "0x180E730D0", Slot = "9")]
    public void TakeFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9DC token=0x600F9DC RVA=0xE730D0");
    }

    [Token(Token = "0x600F9DD")]
    [Address(RVA = "0xE73290", Offset = "0xE71C90", VA = "0x180E73290", Slot = "10")]
    public void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9DD token=0x600F9DD RVA=0xE73290");
    }

    [Token(Token = "0x600F9DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void CollisionEnter(Collider colliderComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9DE token=0x600F9DE RVA=0x6C2000");
    }

    [Token(Token = "0x600F9DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void InitStaticObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9DF token=0x600F9DF RVA=0x6C2000");
    }

    [Token(Token = "0x600F9E0")]
    [Address(RVA = "0xE73560", Offset = "0xE71F60", VA = "0x180E73560")]
    private void PlaySound(TaggedClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E0 token=0x600F9E0 RVA=0xE73560");
    }

    [Token(Token = "0x600F9E1")]
    [Address(RVA = "0xE73870", Offset = "0xE72270", VA = "0x180E73870")]
    [IteratorStateMachine(typeof(_003CSpawnLTCCoroutine_003Ed__43))]
    private IEnumerator SpawnLTCCoroutine(float emissionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E1 token=0x600F9E1 RVA=0xE73870");
    }

    [Token(Token = "0x600F9E2")]
    [Address(RVA = "0xE73930", Offset = "0xE72330", VA = "0x180E73930")]
    private float GetDistancePercent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E2 token=0x600F9E2 RVA=0xE73930");
    }

    [Token(Token = "0x600F9E3")]
    [Address(RVA = "0xE73CC0", Offset = "0xE726C0", VA = "0x180E73CC0")]
    private void ReleaseSpeechSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E3 token=0x600F9E3 RVA=0xE73CC0");
    }

    [Token(Token = "0x600F9E4")]
    [Address(RVA = "0xE73E70", Offset = "0xE72870", VA = "0x180E73E70")]
    static ClientAirPlane()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9E4 token=0x600F9E4 RVA=0xE73E70");
    }
}
