// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BezierSplineTools;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.MovingPlatforms;

[Token(Token = "0x20033BC")]
public abstract class MovingPlatform : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x20033BD")]
    public interface IPlatformTransportee
    {
        [Token(Token = "0x6013A1E")]
        void Board(MovingPlatform platform);

        [Token(Token = "0x6013A1F")]
        void GetOff(MovingPlatform platform);
    }

    [Token(Token = "0x20033BE")]
    public class NetworkAdapter
    {
        [Token(Token = "0x401098E")]
        [FieldOffset(Offset = "0x10")]
        public Locomotive Platform;

        [Token(Token = "0x401098F")]
        [FieldOffset(Offset = "0x18")]
        public byte Id;

        [Token(Token = "0x4010990")]
        [FieldOffset(Offset = "0x1C")]
        private PlatformSyncPacket _incomingPacket;

        [Token(Token = "0x4010991")]
        public const float SYNC_SMOOTHNESS = 1.5f;

        [Token(Token = "0x4010992")]
        [FieldOffset(Offset = "0x24")]
        private float _vel;

        [Token(Token = "0x4010993")]
        [FieldOffset(Offset = "0x28")]
        private bool _hasIncomingPacket;

        [Token(Token = "0x17003309")]
        public bool HasNetPacket
        {
            [Token(Token = "0x6013A20")]
            [Address(RVA = "0x127D5B0", Offset = "0x127BFB0", VA = "0x18127D5B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A20 token=0x6013A20 RVA=0x127D5B0"); }
        }

        [Token(Token = "0x6013A21")]
        [Address(RVA = "0x127D6A0", Offset = "0x127C0A0", VA = "0x18127D6A0")]
        public PlatformSyncPacket GetNetPacket()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A21 token=0x6013A21 RVA=0x127D6A0");
        }

        [Token(Token = "0x6013A22")]
        [Address(RVA = "0x127D6F0", Offset = "0x127C0F0", VA = "0x18127D6F0")]
        public void StoreNetPacket(PlatformSyncPacket packet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A22 token=0x6013A22 RVA=0x127D6F0");
        }

        [Token(Token = "0x6013A23")]
        [Address(RVA = "0x127D710", Offset = "0x127C110", VA = "0x18127D710")]
        public void ApplyStoredPackets()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A23 token=0x6013A23 RVA=0x127D710");
        }

        [Token(Token = "0x6013A24")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public NetworkAdapter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A24 token=0x6013A24 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20033BF")]
    public class PreciseInterpolator
    {
        [Token(Token = "0x4010994")]
        [FieldOffset(Offset = "0x10")]
        public float Distance1;

        [Token(Token = "0x4010995")]
        [FieldOffset(Offset = "0x14")]
        public float Distance2;

        [Token(Token = "0x4010996")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 Point1;

        [Token(Token = "0x4010997")]
        [FieldOffset(Offset = "0x24")]
        public Vector3 Point2;

        [Token(Token = "0x6013A25")]
        [Address(RVA = "0x127D8A0", Offset = "0x127C2A0", VA = "0x18127D8A0")]
        public Vector3 GetPosition(Vector3 initial, float distance, out float blendFactor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A25 token=0x6013A25 RVA=0x127D8A0");
        }

        [Token(Token = "0x6013A26")]
        [Address(RVA = "0x127DA60", Offset = "0x127C460", VA = "0x18127DA60")]
        public Vector3 GetPosition(Vector3 initial, float distance)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A26 token=0x6013A26 RVA=0x127DA60");
        }

        [Token(Token = "0x6013A27")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PreciseInterpolator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A27 token=0x6013A27 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4010976")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [FormerlySerializedAs("Spline")]
    private BezierSpline _spline;

    [Token(Token = "0x4010977")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _approxLength;

    [Token(Token = "0x4010978")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    protected float _routeDuration;

    [Token(Token = "0x4010979")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int DebugViewSteps;

    [Token(Token = "0x401097A")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    protected Vector3 _forwardRotation;

    [Token(Token = "0x401097B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    protected float _currentDistance;

    [Token(Token = "0x401097C")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    protected float _currentTime;

    [Token(Token = "0x401097D")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    protected Vector3 _contactPoint;

    [Token(Token = "0x401097E")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve MovementCurve;

    [Token(Token = "0x401097F")]
    [FieldOffset(Offset = "0x60")]
    public BindableList<Player> Passengers;

    [Token(Token = "0x4010980")]
    [FieldOffset(Offset = "0x68")]
    public float Precision;

    [Token(Token = "0x4010981")]
    [FieldOffset(Offset = "0x70")]
    [HideInInspector]
    protected Transform Transform;

    [Token(Token = "0x4010982")]
    [FieldOffset(Offset = "0x78")]
    public PreciseInterpolator LinearInterpolator;

    [Token(Token = "0x4010983")]
    [FieldOffset(Offset = "0x80")]
    public BoxCollider Area;

    [Token(Token = "0x4010984")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x4010985")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Vector3[] CachedDirections__BackingField;

    [Token(Token = "0x4010986")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action m_OnPlatformMoving;

    [Token(Token = "0x4010987")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x4010988")]
    [FieldOffset(Offset = "0xA8")]
    public Vector3 JitterDirection;

    [Token(Token = "0x4010989")]
    [FieldOffset(Offset = "0xB4")]
    public Vector3 JitterAngle;

    [Token(Token = "0x401098A")]
    [FieldOffset(Offset = "0xC0")]
    public float JitterPeriod;

    [Token(Token = "0x401098B")]
    [FieldOffset(Offset = "0xC4")]
    private Quaternion _oldRotation;

    [Token(Token = "0x401098C")]
    [FieldOffset(Offset = "0xD8")]
    private readonly List<Vector3> _passengerPositions;

    [Token(Token = "0x401098D")]
    [FieldOffset(Offset = "0xE0")]
    private DateTime _depart;

    [Token(Token = "0x170032FF")]
    public bool Initialized
    {
        [Token(Token = "0x60139FC")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060139FC nativeRVA=0x742320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Initialized__BackingField;
        }
        [Token(Token = "0x60139FD")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060139FD nativeRVA=0x742330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Initialized__BackingField = value;
        }
    }

    [Token(Token = "0x17003300")]
    public virtual Vector3[] CachedDirections
    {
        [Token(Token = "0x60139FE")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060139FE nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedDirections__BackingField;
        }
        [Token(Token = "0x60139FF")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40", Slot = "10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139FF token=0x60139FF RVA=0x722A40"); }
    }

    [Token(Token = "0x17003301")]
    public float CurrentRouteTime
    {
        [Token(Token = "0x6013A00")]
        [Address(RVA = "0x127B500", Offset = "0x1279F00", VA = "0x18127B500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A00 token=0x6013A00 RVA=0x127B500"); }
    }

    [Token(Token = "0x17003302")]
    public float NormalCurvePosition
    {
        [Token(Token = "0x6013A01")]
        [Address(RVA = "0x127B5E0", Offset = "0x1279FE0", VA = "0x18127B5E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A01 token=0x6013A01 RVA=0x127B5E0"); }
    }

    [Token(Token = "0x17003303")]
    public float Position
    {
        [Token(Token = "0x6013A02")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06013A02 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentDistance;
        }
    }

    [Token(Token = "0x17003304")]
    public float CTime
    {
        [Token(Token = "0x6013A03")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06013A03 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentTime;
        }
    }

    [Token(Token = "0x17003305")]
    public virtual float CurveApproxLength
    {
        [Token(Token = "0x6013A04")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "11")]
        get
        {
            // Reimplemented token=0x06013A04 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._approxLength;
        }
    }

    [Token(Token = "0x17003306")]
    public string Description
    {
        [Token(Token = "0x6013A07")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A07 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x17003307")]
    public virtual BezierSpline Spline
    {
        [Token(Token = "0x6013A08")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "12")]
        get
        {
            // Reimplemented token=0x06013A08 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._spline;
        }
        [Token(Token = "0x6013A09")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "13")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A09 token=0x6013A09 RVA=0x710A20"); }
    }

    [Token(Token = "0x17003308")]
    public Quaternion RotationAtCurrentDistance
    {
        [Token(Token = "0x6013A0E")]
        [Address(RVA = "0x127B940", Offset = "0x127A340", VA = "0x18127B940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A0E token=0x6013A0E RVA=0x127B940"); }
    }

    [Token(Token = "0x140003DE")]
    public event Action OnPlatformMoving
    {
        [Token(Token = "0x6013A05")]
        [Address(RVA = "0x127B600", Offset = "0x127A000", VA = "0x18127B600")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A05 token=0x6013A05 RVA=0x127B600"); }
        [Token(Token = "0x6013A06")]
        [Address(RVA = "0x127B700", Offset = "0x127A100", VA = "0x18127B700")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A06 token=0x6013A06 RVA=0x127B700"); }
    }

    [Token(Token = "0x6013A0A")]
    [Address(RVA = "0x127B800", Offset = "0x127A200", VA = "0x18127B800", Slot = "14")]
    public virtual void Init(DateTime depart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A0A token=0x6013A0A RVA=0x127B800");
    }

    [Token(Token = "0x6013A0B")]
    [Address(RVA = "0x127B880", Offset = "0x127A280", VA = "0x18127B880", Slot = "15")]
    public virtual void CalculateLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A0B token=0x6013A0B RVA=0x127B880");
    }

    [Token(Token = "0x6013A0C")]
    public abstract void PlaceAtStartPosition();

    [Token(Token = "0x6013A0D")]
    public abstract void PlaceAtEndPosition();

    [Token(Token = "0x6013A0F")]
    [Address(RVA = "0x127B970", Offset = "0x127A370", VA = "0x18127B970")]
    public Quaternion RotationAtDistance(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A0F token=0x6013A0F RVA=0x127B970");
    }

    [Token(Token = "0x6013A10")]
    [Address(RVA = "0x127BD80", Offset = "0x127A780", VA = "0x18127BD80")]
    public void Jitter(ref Vector3 position, ref Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A10 token=0x6013A10 RVA=0x127BD80");
    }

    [Token(Token = "0x6013A11")]
    [Address(RVA = "0x127C060", Offset = "0x127AA60", VA = "0x18127C060", Slot = "18")]
    public virtual void Move(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A11 token=0x6013A11 RVA=0x127C060");
    }

    [Token(Token = "0x6013A12")]
    [Address(RVA = "0x127C070", Offset = "0x127AA70", VA = "0x18127C070")]
    protected void StorePassengers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A12 token=0x6013A12 RVA=0x127C070");
    }

    [Token(Token = "0x6013A13")]
    [Address(RVA = "0x127C300", Offset = "0x127AD00", VA = "0x18127C300", Slot = "19")]
    public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A13 token=0x6013A13 RVA=0x127C300");
    }

    [Token(Token = "0x6013A14")]
    [Address(RVA = "0x127C6B0", Offset = "0x127B0B0", VA = "0x18127C6B0")]
    protected void UpdatePassengerPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A14 token=0x6013A14 RVA=0x127C6B0");
    }

    [Token(Token = "0x6013A15")]
    [Address(RVA = "0x127CC00", Offset = "0x127B600", VA = "0x18127CC00", Slot = "20")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A15 token=0x6013A15 RVA=0x127CC00");
    }

    [Token(Token = "0x6013A16")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public virtual void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A16 token=0x6013A16 RVA=0x6C2000");
    }

    [Token(Token = "0x6013A17")]
    [Address(RVA = "0x127CC20", Offset = "0x127B620", VA = "0x18127CC20", Slot = "22")]
    public virtual void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A17 token=0x6013A17 RVA=0x127CC20");
    }

    [Token(Token = "0x6013A18")]
    [Address(RVA = "0x127D130", Offset = "0x127BB30", VA = "0x18127D130", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A18 token=0x6013A18 RVA=0x127D130");
    }

    [Token(Token = "0x6013A19")]
    [Address(RVA = "0x127D1B0", Offset = "0x127BBB0", VA = "0x18127D1B0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A19 token=0x6013A19 RVA=0x127D1B0");
    }

    [Token(Token = "0x6013A1A")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160", Slot = "23")]
    public virtual void OnRouteFinished()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A1A token=0x6013A1A RVA=0x860160");
    }

    [Token(Token = "0x6013A1B")]
    [Address(RVA = "0x127D230", Offset = "0x127BC30", VA = "0x18127D230")]
    protected MovingPlatform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A1B token=0x6013A1B RVA=0x127D230");
    }

    [Token(Token = "0x6013A1C")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A1C token=0x6013A1C RVA=0x8209B0");
    }

    [Token(Token = "0x6013A1D")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A1D token=0x6013A1D RVA=0x820A50");
    }
}
