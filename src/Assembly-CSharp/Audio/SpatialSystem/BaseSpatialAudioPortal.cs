// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x200118E")]
public abstract class BaseSpatialAudioPortal : MonoBehaviour, ISpatialPortal
{
    [Serializable]
    [Token(Token = "0x200118F")]
    public enum PortalType
    {
        [Token(Token = "0x4006BE7")]
        Opening,

        [Token(Token = "0x4006BE8")]
        Static,

        [Token(Token = "0x4006BE9")]
        Window,
    }

    [Serializable]
    [Token(Token = "0x2001190")]
    public enum PortalState : byte
    {
        [Token(Token = "0x4006BEB")]
        Open,

        [Token(Token = "0x4006BEC")]
        Closed,

        [Token(Token = "0x4006BED")]
        InProgressOpen,

        [Token(Token = "0x4006BEE")]
        InProgressClose,
    }

    [Token(Token = "0x2001191")]
    [CompilerGenerated]
    private sealed class _003CClosePortal_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006BEF")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006BF0")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006BF1")]
        [FieldOffset(Offset = "0x20")]
        public float duration;

        [Token(Token = "0x4006BF2")]
        [FieldOffset(Offset = "0x28")]
        public BaseSpatialAudioPortal _003C_003E4__this;

        [Token(Token = "0x4006BF3")]
        [FieldOffset(Offset = "0x30")]
        public float start;

        [Token(Token = "0x4006BF4")]
        [FieldOffset(Offset = "0x34")]
        private float _003CfadeTimePassed_003E5__2;

        [Token(Token = "0x170011B8")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007494")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007494 token=0x6007494 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170011B9")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007496")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007496 token=0x6007496 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007491")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CClosePortal_003Ed__48(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007491 token=0x6007491 RVA=0x6C2010");
        }

        [Token(Token = "0x6007492")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007492 token=0x6007492 RVA=0x6C2000");
        }

        [Token(Token = "0x6007493")]
        [Address(RVA = "0x220D7C0", Offset = "0x220C1C0", VA = "0x18220D7C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007493 token=0x6007493 RVA=0x220D7C0");
        }

        [Token(Token = "0x6007495")]
        [Address(RVA = "0x220DA00", Offset = "0x220C400", VA = "0x18220DA00", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007495 token=0x6007495 RVA=0x220DA00");
        }
    }

    [Token(Token = "0x2001192")]
    [CompilerGenerated]
    private sealed class _003COpenPortal_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006BF5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006BF6")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006BF7")]
        [FieldOffset(Offset = "0x20")]
        public float duration;

        [Token(Token = "0x4006BF8")]
        [FieldOffset(Offset = "0x28")]
        public BaseSpatialAudioPortal _003C_003E4__this;

        [Token(Token = "0x4006BF9")]
        [FieldOffset(Offset = "0x30")]
        public float start;

        [Token(Token = "0x4006BFA")]
        [FieldOffset(Offset = "0x34")]
        private float _003CfadeTimePassed_003E5__2;

        [Token(Token = "0x170011BA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600749A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600749A token=0x600749A RVA=0x765DD0"); }
        }

        [Token(Token = "0x170011BB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600749C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600749C token=0x600749C RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007497")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003COpenPortal_003Ed__47(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007497 token=0x6007497 RVA=0x6C2010");
        }

        [Token(Token = "0x6007498")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007498 token=0x6007498 RVA=0x6C2000");
        }

        [Token(Token = "0x6007499")]
        [Address(RVA = "0x220DA40", Offset = "0x220C440", VA = "0x18220DA40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007499 token=0x6007499 RVA=0x220DA40");
        }

        [Token(Token = "0x600749B")]
        [Address(RVA = "0x220DC50", Offset = "0x220C650", VA = "0x18220DC50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600749B token=0x600749B RVA=0x220DC50");
        }
    }

    [Token(Token = "0x4006BD1")]
    private const byte CONNECTED_ROOMS_COUNT = 2;

    [Token(Token = "0x4006BD2")]
    private const float MAX_ALLOWED_POSITION_OFFSET = 15f;

    [Token(Token = "0x4006BD3")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The level of portal transmission, 1 - full transmission like open portal, 0 - min transmission, like wall")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _transmission;

    [Token(Token = "0x4006BD4")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Represent portal depth, it's affected for outdoor ambient audible")]
    public float Depth;

    [Token(Token = "0x4006BD5")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Optionally give the portal a unique name for more informative debug messages.")]
    public string portalName;

    [Token(Token = "0x4006BD6")]
    [FieldOffset(Offset = "0x30")]
    public PortalType portalType;

    [Token(Token = "0x4006BD7")]
    [FieldOffset(Offset = "0x34")]
    public PortalState state;

    [Token(Token = "0x4006BD8")]
    [FieldOffset(Offset = "0x38")]
    public BoxCollider portalCollider;

    [Token(Token = "0x4006BD9")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float traversalMaxCost;

    [Token(Token = "0x4006BDA")]
    [FieldOffset(Offset = "0x44")]
    public bool ToOutdoor;

    [Token(Token = "0x4006BDB")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve openEnvelope;

    [Token(Token = "0x4006BDC")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve closeEnvelope;

    [Token(Token = "0x4006BDD")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 10f)]
    public float openFadeTime;

    [Token(Token = "0x4006BDE")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0f, 10f)]
    public float closeFadeTime;

    [Token(Token = "0x4006BDF")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private short _iD;

    [Token(Token = "0x4006BE0")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private List<SpatialAudioRoom> _connectedRooms;

    [Token(Token = "0x4006BE1")]
    [FieldOffset(Offset = "0x70")]
    private bool _inProgressOpen;

    [Token(Token = "0x4006BE2")]
    [FieldOffset(Offset = "0x71")]
    private bool _inProgressClose;

    [Token(Token = "0x4006BE3")]
    [FieldOffset(Offset = "0x78")]
    private Coroutine _interactionCoroutine;

    [Token(Token = "0x4006BE4")]
    [FieldOffset(Offset = "0x80")]
    private PortalState _prevFinalState;

    [Token(Token = "0x4006BE5")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private float PortalClosureLevel__BackingField;

    [Token(Token = "0x170011B3")]
    public short ID
    {
        [Token(Token = "0x6007473")]
        [Address(RVA = "0x1E4EAA0", Offset = "0x1E4D4A0", VA = "0x181E4EAA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007473 token=0x6007473 RVA=0x1E4EAA0"); }
    }

    [Token(Token = "0x170011B4")]
    public float PortalClosureLevel
    {
        [Token(Token = "0x6007474")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007474 nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PortalClosureLevel__BackingField;
        }
        [Token(Token = "0x6007475")]
        [Address(RVA = "0xA53B70", Offset = "0xA52570", VA = "0x180A53B70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007475 nativeRVA=0xA53B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PortalClosureLevel__BackingField = value;
        }
    }

    [Token(Token = "0x170011B5")]
    protected PortalState State
    {
        [Token(Token = "0x6007476")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        get
        {
            // Reimplemented token=0x06007476 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.state;
        }
        [Token(Token = "0x6007477")]
        [Address(RVA = "0x220C760", Offset = "0x220B160", VA = "0x18220C760")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007477 token=0x6007477 RVA=0x220C760"); }
    }

    [Token(Token = "0x170011B6")]
    public SpatialAudioRoom FrontRoom
    {
        [Token(Token = "0x6007478")]
        [Address(RVA = "0x220C880", Offset = "0x220B280", VA = "0x18220C880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007478 token=0x6007478 RVA=0x220C880"); }
    }

    [Token(Token = "0x170011B7")]
    public SpatialAudioRoom BackRoom
    {
        [Token(Token = "0x6007479")]
        [Address(RVA = "0x220C910", Offset = "0x220B310", VA = "0x18220C910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007479 token=0x6007479 RVA=0x220C910"); }
    }

    [Token(Token = "0x600747A")]
    [Address(RVA = "0x220C9A0", Offset = "0x220B3A0", VA = "0x18220C9A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600747A token=0x600747A RVA=0x220C9A0");
    }

    [Token(Token = "0x600747B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void Sync(GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600747B token=0x600747B RVA=0x6C2000");
    }

    [Token(Token = "0x600747C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    protected virtual void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600747C token=0x600747C RVA=0x6C2000");
    }

    [Token(Token = "0x600747D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600747D token=0x600747D RVA=0x6C2000");
    }

    [Token(Token = "0x600747E")]
    [Address(RVA = "0x220CA00", Offset = "0x220B400", VA = "0x18220CA00")]
    protected bool IsPositionIdentical(Vector3 interactiveObjectPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600747E token=0x600747E RVA=0x220CA00");
    }

    [Token(Token = "0x600747F")]
    [Address(RVA = "0x220CB80", Offset = "0x220B580", VA = "0x18220CB80")]
    private void InvokeChangedEventOnFinalState(PortalState newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600747F token=0x600747F RVA=0x220CB80");
    }

    [Token(Token = "0x6007480")]
    [Address(RVA = "0x220CC20", Offset = "0x220B620", VA = "0x18220CC20")]
    protected void ApplySnapshotState(PortalState portalState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007480 token=0x6007480 RVA=0x220CC20");
    }

    [Token(Token = "0x6007481")]
    [Address(RVA = "0x220CC90", Offset = "0x220B690", VA = "0x18220CC90")]
    protected void SetPortalStatus(PortalState requiredState, bool allowFade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007481 token=0x6007481 RVA=0x220CC90");
    }

    [Token(Token = "0x6007482")]
    [Address(RVA = "0x220CCB0", Offset = "0x220B6B0", VA = "0x18220CCB0")]
    private void SetPortalClosed(bool allowFade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007482 token=0x6007482 RVA=0x220CCB0");
    }

    [Token(Token = "0x6007483")]
    [Address(RVA = "0x220CE00", Offset = "0x220B800", VA = "0x18220CE00")]
    protected void SetPortalOpen(bool allowFade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007483 token=0x6007483 RVA=0x220CE00");
    }

    [Token(Token = "0x6007484")]
    [Address(RVA = "0x220CF50", Offset = "0x220B950", VA = "0x18220CF50")]
    public void SetConnectedRoom(SpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007484 token=0x6007484 RVA=0x220CF50");
    }

    [Token(Token = "0x6007485")]
    [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
    public List<SpatialAudioRoom> GetConnectedRooms()
    {
        // Reimplemented token=0x06007485 nativeRVA=0x722830.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._connectedRooms;
    }

    [Token(Token = "0x6007486")]
    [Address(RVA = "0x220CFF0", Offset = "0x220B9F0", VA = "0x18220CFF0")]
    [IteratorStateMachine(typeof(_003COpenPortal_003Ed__47))]
    private IEnumerator OpenPortal(float start, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007486 token=0x6007486 RVA=0x220CFF0");
    }

    [Token(Token = "0x6007487")]
    [Address(RVA = "0x220D0B0", Offset = "0x220BAB0", VA = "0x18220D0B0")]
    [IteratorStateMachine(typeof(_003CClosePortal_003Ed__48))]
    private IEnumerator ClosePortal(float start, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007487 token=0x6007487 RVA=0x220D0B0");
    }

    [Token(Token = "0x6007488")]
    [Address(RVA = "0x220D170", Offset = "0x220BB70", VA = "0x18220D170")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007488 token=0x6007488 RVA=0x220D170");
    }

    [Token(Token = "0x6007489")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    protected virtual void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007489 token=0x6007489 RVA=0x6C2000");
    }

    [Token(Token = "0x600748A")]
    [Address(RVA = "0x220D1A0", Offset = "0x220BBA0", VA = "0x18220D1A0")]
    private void StopInteractionCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600748A token=0x600748A RVA=0x220D1A0");
    }

    [Token(Token = "0x600748B")]
    [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "4")]
    public Vector3 Center()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600748B token=0x600748B RVA=0x11FD4B0");
    }

    [Token(Token = "0x600748C")]
    [Address(RVA = "0x220D220", Offset = "0x220BC20", VA = "0x18220D220", Slot = "5")]
    public bool IsOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600748C token=0x600748C RVA=0x220D220");
    }

    [Token(Token = "0x600748D")]
    [Address(RVA = "0x220D230", Offset = "0x220BC30", VA = "0x18220D230")]
    public float GetPortalArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600748D token=0x600748D RVA=0x220D230");
    }

    [Token(Token = "0x600748E")]
    [Address(RVA = "0x220D260", Offset = "0x220BC60", VA = "0x18220D260")]
    public Vector2 GetPortalSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600748E token=0x600748E RVA=0x220D260");
    }

    [Token(Token = "0x600748F")]
    [Address(RVA = "0x220D3F0", Offset = "0x220BDF0", VA = "0x18220D3F0")]
    public float2 GetPortalHalfSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600748F token=0x600748F RVA=0x220D3F0");
    }

    [Token(Token = "0x6007490")]
    [Address(RVA = "0x220D430", Offset = "0x220BE30", VA = "0x18220D430")]
    protected BaseSpatialAudioPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007490 token=0x6007490 RVA=0x220D430");
    }
}
