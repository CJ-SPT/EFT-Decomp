// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Network;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200090A")]
public abstract class Throwable : MonoBehaviour
{
    [Token(Token = "0x200090B")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40034D7")]
        [FieldOffset(Offset = "0x0")]
        public static Func<GrenadeSnapshotMessage, GrenadeSnapshotMessage, float, GrenadeSnapshotMessage> _003C0_003E__Interpolate;
    }

    [Token(Token = "0x40034C0")]
    private const float COLLISION_TRACK_TIMEOUT = 0.5f;

    [Token(Token = "0x40034C1")]
    private const int SERVER_FRAMERATE = 30;

    [Token(Token = "0x40034C2")]
    private const float SMOOTH_DAMP_TIME = 0.07f;

    [Token(Token = "0x40034C3")]
    [FieldOffset(Offset = "0x0")]
    private static readonly SnapshotInterpolator.SnapshotInterpolatorOptions THROWABLE_OPTIONS;

    [Token(Token = "0x40034C4")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Throwable> m_DestroyEvent;

    [Token(Token = "0x40034C5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<Throwable> m_VelocityBelowThreshold;

    [Token(Token = "0x40034C6")]
    [FieldOffset(Offset = "0x30")]
    protected Rigidbody Rigidbody;

    [Token(Token = "0x40034C7")]
    [FieldOffset(Offset = "0x38")]
    protected Vector3 Velocity;

    [Token(Token = "0x40034C8")]
    [FieldOffset(Offset = "0x44")]
    protected float IgnoreCollisionTrackingTimer;

    [Token(Token = "0x40034C9")]
    [FieldOffset(Offset = "0x48")]
    private int _velocityBelowThresholdCount;

    [Token(Token = "0x40034CA")]
    private const int _velocityBelowThresholdCountMax = 180;

    [Token(Token = "0x40034CB")]
    [FieldOffset(Offset = "0x4C")]
    private bool _live;

    [Token(Token = "0x40034CC")]
    [FieldOffset(Offset = "0x4D")]
    private bool _isDestroyed;

    [Token(Token = "0x40034CD")]
    [FieldOffset(Offset = "0x50")]
    private ThrowableSettings _throwableSettings;

    [Token(Token = "0x40034CE")]
    [FieldOffset(Offset = "0x58")]
    private float _timePass;

    [Token(Token = "0x40034CF")]
    [FieldOffset(Offset = "0x5C")]
    private byte _collisionNumber;

    [Token(Token = "0x40034D0")]
    [FieldOffset(Offset = "0x60")]
    private SnapshotInterpolator<GrenadeSnapshotMessage> _interpolator;

    [Token(Token = "0x40034D1")]
    [FieldOffset(Offset = "0x68")]
    private bool _interpolatorInitialized;

    [Token(Token = "0x40034D2")]
    [FieldOffset(Offset = "0x69")]
    private bool _networkDone;

    [Token(Token = "0x40034D3")]
    [FieldOffset(Offset = "0x6A")]
    private byte _lastSyncedCollisionNumber;

    [Token(Token = "0x40034D4")]
    [FieldOffset(Offset = "0x6B")]
    private bool _forceAuthoritativeCorrection;

    [Token(Token = "0x40034D5")]
    [FieldOffset(Offset = "0x6C")]
    private bool _disableForwardOnlyCorrection;

    [Token(Token = "0x40034D6")]
    [FieldOffset(Offset = "0x70")]
    private Vector3 _smoothDampVelocity;

    [Token(Token = "0x17000A2F")]
    public byte CollisionNumber
    {
        [Token(Token = "0x60040FB")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        get
        {
            // Reimplemented token=0x060040FB nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collisionNumber;
        }
        [Token(Token = "0x60040FC")]
        [Address(RVA = "0x1D45130", Offset = "0x1D43B30", VA = "0x181D45130")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040FC token=0x60040FC RVA=0x1D45130"); }
    }

    [Token(Token = "0x17000A30")]
    public abstract int Id
    {
        [Token(Token = "0x60040FD")]
        get;
    }

    [Token(Token = "0x17000A31")]
    public abstract bool HasNetData
    {
        [Token(Token = "0x60040FE")]
        get;
    }

    [Token(Token = "0x140000B3")]
    public event Action<Throwable> DestroyEvent
    {
        [Token(Token = "0x60040F7")]
        [Address(RVA = "0x1D44CF0", Offset = "0x1D436F0", VA = "0x181D44CF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F7 token=0x60040F7 RVA=0x1D44CF0"); }
        [Token(Token = "0x60040F8")]
        [Address(RVA = "0x1D44E00", Offset = "0x1D43800", VA = "0x181D44E00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F8 token=0x60040F8 RVA=0x1D44E00"); }
    }

    [Token(Token = "0x140000B4")]
    public event Action<Throwable> VelocityBelowThreshold
    {
        [Token(Token = "0x60040F9")]
        [Address(RVA = "0x1D44F10", Offset = "0x1D43910", VA = "0x181D44F10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040F9 token=0x60040F9 RVA=0x1D44F10"); }
        [Token(Token = "0x60040FA")]
        [Address(RVA = "0x1D45020", Offset = "0x1D43A20", VA = "0x181D45020")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040FA token=0x60040FA RVA=0x1D45020"); }
    }

    [Token(Token = "0x60040FF")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0", Slot = "6")]
    public virtual void Init(ThrowableSettings throwableSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040FF token=0x60040FF RVA=0x7226F0");
    }

    [Token(Token = "0x6004100")]
    [Address(RVA = "0x1D451B0", Offset = "0x1D43BB0", VA = "0x181D451B0", Slot = "7")]
    public virtual void OnCollisionHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004100 token=0x6004100 RVA=0x1D451B0");
    }

    [Token(Token = "0x6004101")]
    [Address(RVA = "0x1D45210", Offset = "0x1D43C10", VA = "0x181D45210", Slot = "8")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004101 token=0x6004101 RVA=0x1D45210");
    }

    [Token(Token = "0x6004102")]
    [Address(RVA = "0x1D45230", Offset = "0x1D43C30", VA = "0x181D45230")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004102 token=0x6004102 RVA=0x1D45230");
    }

    [Token(Token = "0x6004103")]
    [Address(RVA = "0x1D454E0", Offset = "0x1D43EE0", VA = "0x181D454E0", Slot = "9")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004103 token=0x6004103 RVA=0x1D454E0");
    }

    [Token(Token = "0x6004104")]
    [Address(RVA = "0x1D45550", Offset = "0x1D43F50", VA = "0x181D45550", Slot = "10")]
    public virtual GrenadeSyncPacket GetNetPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004104 token=0x6004104 RVA=0x1D45550");
    }

    [Token(Token = "0x6004105")]
    [Address(RVA = "0x1D45990", Offset = "0x1D44390", VA = "0x181D45990", Slot = "11")]
    public virtual void ApplyNetPacket(GrenadeSyncPacket packet, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004105 token=0x6004105 RVA=0x1D45990");
    }

    [Token(Token = "0x6004106")]
    [Address(RVA = "0x1D459D0", Offset = "0x1D443D0", VA = "0x181D459D0")]
    public void SetKinematic(bool isKinematic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004106 token=0x6004106 RVA=0x1D459D0");
    }

    [Token(Token = "0x6004107")]
    [Address(RVA = "0x1D459F0", Offset = "0x1D443F0", VA = "0x181D459F0")]
    private void ApplyNetPacketSnapshot(ref GrenadeSyncPacket packet, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004107 token=0x6004107 RVA=0x1D459F0");
    }

    [Token(Token = "0x6004108")]
    [Address(RVA = "0x1D461E0", Offset = "0x1D44BE0", VA = "0x181D461E0")]
    private void InitializeInterpolator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004108 token=0x6004108 RVA=0x1D461E0");
    }

    [Token(Token = "0x6004109")]
    [Address(RVA = "0x1D46560", Offset = "0x1D44F60", VA = "0x181D46560")]
    private void UpdateSnapshotInterpolation(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004109 token=0x6004109 RVA=0x1D46560");
    }

    [Token(Token = "0x600410A")]
    [Address(RVA = "0x1D46920", Offset = "0x1D45320", VA = "0x181D46920")]
    private void ApplyInterpolatedState(ref GrenadeSnapshotMessage state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600410A token=0x600410A RVA=0x1D46920");
    }

    [Token(Token = "0x600410B")]
    [Address(RVA = "0x1D47190", Offset = "0x1D45B90", VA = "0x181D47190")]
    private Vector3 SmoothPosition(Vector3 fromPosition, Vector3 toPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600410B token=0x600410B RVA=0x1D47190");
    }

    [Token(Token = "0x600410C")]
    [Address(RVA = "0x1D47270", Offset = "0x1D45C70", VA = "0x181D47270")]
    private bool ShouldSkipBackwardCorrection(ref GrenadeSnapshotMessage state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600410C token=0x600410C RVA=0x1D47270");
    }

    [Token(Token = "0x600410D")]
    [Address(RVA = "0x1D47670", Offset = "0x1D46070", VA = "0x181D47670")]
    private void ApplyForwardOnlyCorrection(ref GrenadeSnapshotMessage state, Vector3 smoothedPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600410D token=0x600410D RVA=0x1D47670");
    }

    [Token(Token = "0x600410E")]
    [Address(RVA = "0x1D47F90", Offset = "0x1D46990", VA = "0x181D47F90")]
    private bool IsOwnedByLocalPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600410E token=0x600410E RVA=0x1D47F90");
    }

    [Token(Token = "0x600410F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected virtual void OnDoneFromNet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600410F token=0x600410F RVA=0x6C2000");
    }

    [Token(Token = "0x6004110")]
    [Address(RVA = "0x1D48160", Offset = "0x1D46B60", VA = "0x181D48160")]
    protected Throwable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004110 token=0x6004110 RVA=0x1D48160");
    }

    [Token(Token = "0x6004111")]
    [Address(RVA = "0x1D481B0", Offset = "0x1D46BB0", VA = "0x181D481B0")]
    static Throwable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004111 token=0x6004111 RVA=0x1D481B0");
    }
}
