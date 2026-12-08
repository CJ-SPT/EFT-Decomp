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

[Token(Token = "0x20027FC")]
public class ClientAirDrop : ISynchronizableLogic
{
    [Token(Token = "0x20027FD")]
    [CompilerGenerated]
    private sealed class _003CParachuteDisplayingCoroutine_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400DFD8")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400DFD9")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400DFDA")]
        [FieldOffset(Offset = "0x20")]
        public ClientAirDrop _003C_003E4__this;

        [Token(Token = "0x400DFDB")]
        [FieldOffset(Offset = "0x28")]
        private float _003CfadeTime_003E5__2;

        [Token(Token = "0x400DFDC")]
        [FieldOffset(Offset = "0x2C")]
        private float _003Cend_003E5__3;

        [Token(Token = "0x17002476")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600F9C4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C4 token=0x600F9C4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002477")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600F9C6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C6 token=0x600F9C6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600F9C1")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CParachuteDisplayingCoroutine_003Ed__48(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C1 token=0x600F9C1 RVA=0x6C2010");
        }

        [Token(Token = "0x600F9C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C2 token=0x600F9C2 RVA=0x6C2000");
        }

        [Token(Token = "0x600F9C3")]
        [Address(RVA = "0xE71090", Offset = "0xE6FA90", VA = "0x180E71090", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C3 token=0x600F9C3 RVA=0xE71090");
        }

        [Token(Token = "0x600F9C5")]
        [Address(RVA = "0xE713A0", Offset = "0xE6FDA0", VA = "0x180E713A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C5 token=0x600F9C5 RVA=0xE713A0");
        }
    }

    [Token(Token = "0x20027FE")]
    [CompilerGenerated]
    private sealed class _003CParachuteFadeCoroutine_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400DFDD")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400DFDE")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400DFDF")]
        [FieldOffset(Offset = "0x20")]
        public ClientAirDrop _003C_003E4__this;

        [Token(Token = "0x400DFE0")]
        [FieldOffset(Offset = "0x28")]
        private float _003Cend_003E5__2;

        [Token(Token = "0x17002478")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600F9CA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9CA token=0x600F9CA RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002479")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600F9CC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9CC token=0x600F9CC RVA=0x765DD0"); }
        }

        [Token(Token = "0x600F9C7")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CParachuteFadeCoroutine_003Ed__47(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C7 token=0x600F9C7 RVA=0x6C2010");
        }

        [Token(Token = "0x600F9C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C8 token=0x600F9C8 RVA=0x6C2000");
        }

        [Token(Token = "0x600F9C9")]
        [Address(RVA = "0xE713E0", Offset = "0xE6FDE0", VA = "0x180E713E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C9 token=0x600F9C9 RVA=0xE713E0");
        }

        [Token(Token = "0x600F9CB")]
        [Address(RVA = "0xE71770", Offset = "0xE70170", VA = "0x180E71770", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9CB token=0x600F9CB RVA=0xE71770");
        }
    }

    [Token(Token = "0x20027FF")]
    [CompilerGenerated]
    private sealed class _003CShakeAfterLanding_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400DFE1")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400DFE2")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400DFE3")]
        [FieldOffset(Offset = "0x20")]
        public ClientAirDrop _003C_003E4__this;

        [Token(Token = "0x400DFE4")]
        [FieldOffset(Offset = "0x28")]
        private float _003CshakingTime_003E5__2;

        [Token(Token = "0x400DFE5")]
        [FieldOffset(Offset = "0x2C")]
        private float _003Cend_003E5__3;

        [Token(Token = "0x1700247A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600F9D0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D0 token=0x600F9D0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700247B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600F9D2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D2 token=0x600F9D2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600F9CD")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CShakeAfterLanding_003Ed__40(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9CD token=0x600F9CD RVA=0x6C2010");
        }

        [Token(Token = "0x600F9CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9CE token=0x600F9CE RVA=0x6C2000");
        }

        [Token(Token = "0x600F9CF")]
        [Address(RVA = "0xE717B0", Offset = "0xE701B0", VA = "0x180E717B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9CF token=0x600F9CF RVA=0xE717B0");
        }

        [Token(Token = "0x600F9D1")]
        [Address(RVA = "0xE71E70", Offset = "0xE70870", VA = "0x180E71E70", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9D1 token=0x600F9D1 RVA=0xE71E70");
        }
    }

    [Token(Token = "0x400DFBE")]
    [FieldOffset(Offset = "0x10")]
    public ServerAirDrop OfflineServerLogic;

    [Token(Token = "0x400DFBF")]
    [FieldOffset(Offset = "0x18")]
    public bool offlineMode;

    [Token(Token = "0x400DFC0")]
    private const string COLLISION_ANIMATOR_PARAMETER = "collision";

    [Token(Token = "0x400DFC1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _crossfade;

    [Token(Token = "0x400DFC2")]
    [FieldOffset(Offset = "0x1C")]
    private Vector3 _destinationPosition;

    [Token(Token = "0x400DFC3")]
    [FieldOffset(Offset = "0x28")]
    private Quaternion _destinationRotation;

    [Token(Token = "0x400DFC4")]
    [FieldOffset(Offset = "0x38")]
    private SynchronizableObjectType _objectType;

    [Token(Token = "0x400DFC5")]
    [FieldOffset(Offset = "0x3C")]
    private EAirdropFallingStage _fallingStage;

    [Token(Token = "0x400DFC6")]
    [FieldOffset(Offset = "0x40")]
    private EAirdropFallingStage _startFallingStage;

    [Token(Token = "0x400DFC7")]
    [FieldOffset(Offset = "0x48")]
    private AirdropSynchronizableObject _syncObject;

    [Token(Token = "0x400DFC8")]
    [FieldOffset(Offset = "0x50")]
    private bool _startClosingParachute;

    [Token(Token = "0x400DFC9")]
    [FieldOffset(Offset = "0x58")]
    private GameObject _parachute;

    [Token(Token = "0x400DFCA")]
    [FieldOffset(Offset = "0x60")]
    private Material _parachuteMaterial;

    [Token(Token = "0x400DFCB")]
    [FieldOffset(Offset = "0x68")]
    private GameObject _airdropFlare;

    [Token(Token = "0x400DFCC")]
    [FieldOffset(Offset = "0x70")]
    private GameObject _airdropDust;

    [Token(Token = "0x400DFCD")]
    [FieldOffset(Offset = "0x78")]
    private bool _signalFire;

    [Token(Token = "0x400DFCE")]
    [FieldOffset(Offset = "0x80")]
    private List<Collider> _myColliders;

    [Token(Token = "0x400DFCF")]
    [FieldOffset(Offset = "0x88")]
    private BaseBallistic.ESurfaceSound CurrentSurface;

    [Token(Token = "0x400DFD0")]
    [FieldOffset(Offset = "0x8C")]
    private bool _isSurfaceHit;

    [Token(Token = "0x400DFD1")]
    [FieldOffset(Offset = "0x90")]
    private RaycastHit _surfaceHit;

    [Token(Token = "0x400DFD2")]
    [FieldOffset(Offset = "0xC0")]
    private AirdropSurfaceSet _currentSet;

    [Token(Token = "0x400DFD3")]
    [FieldOffset(Offset = "0xC8")]
    private Dictionary<BaseBallistic.ESurfaceSound, AirdropSurfaceSet> _soundBySurface;

    [Token(Token = "0x400DFD4")]
    [FieldOffset(Offset = "0xD0")]
    private BetterSource _loopSoundSource;

    [Token(Token = "0x400DFD5")]
    [FieldOffset(Offset = "0xD8")]
    private Coroutine ParachuteUnFadeCorooutine;

    [Token(Token = "0x400DFD6")]
    [FieldOffset(Offset = "0xE0")]
    private Renderer[] _airdropMeshRenderers;

    [Token(Token = "0x400DFD7")]
    [FieldOffset(Offset = "0xE8")]
    private SkinnedMeshRenderer[] _airdropSkinnedMeshRenderers;

    [Token(Token = "0x17002473")]
    private Transform SyncObjectTransform
    {
        [Token(Token = "0x600F9A4")]
        [Address(RVA = "0xE6CBD0", Offset = "0xE6B5D0", VA = "0x180E6CBD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A4 token=0x600F9A4 RVA=0xE6CBD0"); }
    }

    [Token(Token = "0x17002474")]
    private EFTHardSettings EftSettings
    {
        [Token(Token = "0x600F9A5")]
        [Address(RVA = "0x879B30", Offset = "0x878530", VA = "0x180879B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A5 token=0x600F9A5 RVA=0x879B30"); }
    }

    [Token(Token = "0x17002475")]
    private BetterSource LoopSoundSource
    {
        [Token(Token = "0x600F9A6")]
        [Address(RVA = "0xE6CBF0", Offset = "0xE6B5F0", VA = "0x180E6CBF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A6 token=0x600F9A6 RVA=0xE6CBF0"); }
        [Token(Token = "0x600F9A7")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A7 token=0x600F9A7 RVA=0x722D80"); }
    }

    [Token(Token = "0x600F9A3")]
    [Address(RVA = "0xE6C9D0", Offset = "0xE6B3D0", VA = "0x180E6C9D0")]
    public ClientAirDrop(bool offlineServerLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A3 token=0x600F9A3 RVA=0xE6C9D0");
    }

    [Token(Token = "0x600F9A8")]
    [Address(RVA = "0xE6CE20", Offset = "0xE6B820", VA = "0x180E6CE20", Slot = "4")]
    public void Init(int objectID, Vector3 position, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A8 token=0x600F9A8 RVA=0xE6CE20");
    }

    [Token(Token = "0x600F9A9")]
    [Address(RVA = "0xE6D1C0", Offset = "0xE6BBC0", VA = "0x180E6D1C0", Slot = "5")]
    public void InitStaticObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9A9 token=0x600F9A9 RVA=0xE6D1C0");
    }

    [Token(Token = "0x600F9AA")]
    [Address(RVA = "0xE6D480", Offset = "0xE6BE80", VA = "0x180E6D480", Slot = "6")]
    public void SetSyncObject(SynchronizableObject syncObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9AA token=0x600F9AA RVA=0xE6D480");
    }

    [Token(Token = "0x600F9AB")]
    [Address(RVA = "0xE6DCA0", Offset = "0xE6C6A0", VA = "0x180E6DCA0", Slot = "7")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9AB token=0x600F9AB RVA=0xE6DCA0");
    }

    [Token(Token = "0x600F9AC")]
    [Address(RVA = "0xE6E670", Offset = "0xE6D070", VA = "0x180E6E670")]
    private void PlayLandingSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9AC token=0x600F9AC RVA=0xE6E670");
    }

    [Token(Token = "0x600F9AD")]
    [Address(RVA = "0xE6E800", Offset = "0xE6D200", VA = "0x180E6E800")]
    private void PlayFlareSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9AD token=0x600F9AD RVA=0xE6E800");
    }

    [Token(Token = "0x600F9AE")]
    [Address(RVA = "0xE6E9D0", Offset = "0xE6D3D0", VA = "0x180E6E9D0")]
    [IteratorStateMachine(typeof(_003CShakeAfterLanding_003Ed__40))]
    private IEnumerator ShakeAfterLanding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9AE token=0x600F9AE RVA=0xE6E9D0");
    }

    [Token(Token = "0x600F9AF")]
    [Address(RVA = "0xE6EA70", Offset = "0xE6D470", VA = "0x180E6EA70")]
    private void CloseParachute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9AF token=0x600F9AF RVA=0xE6EA70");
    }

    [Token(Token = "0x600F9B0")]
    [Address(RVA = "0xE6EBB0", Offset = "0xE6D5B0", VA = "0x180E6EBB0")]
    private void PlaySqueakSoundLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B0 token=0x600F9B0 RVA=0xE6EBB0");
    }

    [Token(Token = "0x600F9B1")]
    [Address(RVA = "0xE6EC00", Offset = "0xE6D600", VA = "0x180E6EC00")]
    private void PlaySound(TaggedClip clip, bool looped = false, bool oneShot = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B1 token=0x600F9B1 RVA=0xE6EC00");
    }

    [Token(Token = "0x600F9B2")]
    [Address(RVA = "0xE6EE10", Offset = "0xE6D810", VA = "0x180E6EE10")]
    private void ReleaseSoundSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B2 token=0x600F9B2 RVA=0xE6EE10");
    }

    [Token(Token = "0x600F9B3")]
    [Address(RVA = "0xE6EFF0", Offset = "0xE6D9F0", VA = "0x180E6EFF0")]
    private bool GetRaycastPoint(Vector3 point, float distance, out RaycastHit raycastHit, LayerMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B3 token=0x600F9B3 RVA=0xE6EFF0");
    }

    [Token(Token = "0x600F9B4")]
    [Address(RVA = "0xE6F3A0", Offset = "0xE6DDA0", VA = "0x180E6F3A0")]
    private bool HasRaycastHit(Vector3 point, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B4 token=0x600F9B4 RVA=0xE6F3A0");
    }

    [Token(Token = "0x600F9B5")]
    [Address(RVA = "0xE6F6B0", Offset = "0xE6E0B0", VA = "0x180E6F6B0")]
    [IteratorStateMachine(typeof(_003CParachuteFadeCoroutine_003Ed__47))]
    private IEnumerator ParachuteFadeCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B5 token=0x600F9B5 RVA=0xE6F6B0");
    }

    [Token(Token = "0x600F9B6")]
    [Address(RVA = "0xE6F750", Offset = "0xE6E150", VA = "0x180E6F750")]
    [IteratorStateMachine(typeof(_003CParachuteDisplayingCoroutine_003Ed__48))]
    private IEnumerator ParachuteDisplayingCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B6 token=0x600F9B6 RVA=0xE6F750");
    }

    [Token(Token = "0x600F9B7")]
    [Address(RVA = "0xE6F7F0", Offset = "0xE6E1F0", VA = "0x180E6F7F0")]
    private void StopParachuteDisplayingCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B7 token=0x600F9B7 RVA=0xE6F7F0");
    }

    [Token(Token = "0x600F9B8")]
    [Address(RVA = "0xE6F880", Offset = "0xE6E280", VA = "0x180E6F880", Slot = "8")]
    public void UpdateSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B8 token=0x600F9B8 RVA=0xE6F880");
    }

    [Token(Token = "0x600F9B9")]
    [Address(RVA = "0xE6FB40", Offset = "0xE6E540", VA = "0x180E6FB40")]
    private void UpdateContainerType(EAirdropType airdropContainerType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9B9 token=0x600F9B9 RVA=0xE6FB40");
    }

    [Token(Token = "0x600F9BA")]
    [Address(RVA = "0xE6FC80", Offset = "0xE6E680", VA = "0x180E6FC80")]
    private void SwitchAirdropContainerDecals(AirdropSynchronizableObject container, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9BA token=0x600F9BA RVA=0xE6FC80");
    }

    [Token(Token = "0x600F9BB")]
    [Address(RVA = "0xE6FF20", Offset = "0xE6E920", VA = "0x180E6FF20")]
    private void InitializeLandedAirdrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9BB token=0x600F9BB RVA=0xE6FF20");
    }

    [Token(Token = "0x600F9BC")]
    [Address(RVA = "0xE6FFC0", Offset = "0xE6E9C0", VA = "0x180E6FFC0", Slot = "9")]
    public void TakeFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9BC token=0x600F9BC RVA=0xE6FFC0");
    }

    [Token(Token = "0x600F9BD")]
    [Address(RVA = "0xE70290", Offset = "0xE6EC90", VA = "0x180E70290", Slot = "10")]
    public void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9BD token=0x600F9BD RVA=0xE70290");
    }

    [Token(Token = "0x600F9BE")]
    [Address(RVA = "0xE707A0", Offset = "0xE6F1A0", VA = "0x180E707A0", Slot = "11")]
    public void CollisionEnter(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9BE token=0x600F9BE RVA=0xE707A0");
    }

    [Token(Token = "0x600F9BF")]
    [Address(RVA = "0xE707D0", Offset = "0xE6F1D0", VA = "0x180E707D0")]
    private void CheckSurface()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9BF token=0x600F9BF RVA=0xE707D0");
    }

    [Token(Token = "0x600F9C0")]
    [Address(RVA = "0xE71030", Offset = "0xE6FA30", VA = "0x180E71030")]
    static ClientAirDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F9C0 token=0x600F9C0 RVA=0xE71030");
    }
}
