// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200094B")]
public class ImpostorCharacterController : ICharacterController
{
    [Token(Token = "0x40036C2")]
    [FieldOffset(Offset = "0x10")]
    private bool _performMovementValidation;

    [Token(Token = "0x40036C3")]
    [FieldOffset(Offset = "0x18")]
    private CapsuleCollider _collider;

    [Token(Token = "0x40036C4")]
    [FieldOffset(Offset = "0x20")]
    private IPlayer _player;

    [Token(Token = "0x40036C5")]
    [FieldOffset(Offset = "0x28")]
    private Rigidbody _rigidbody;

    [Token(Token = "0x40036C6")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private CollisionFlags collisionFlags__BackingField;

    [Token(Token = "0x40036C7")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool detectCollisions__BackingField;

    [Token(Token = "0x40036C8")]
    [FieldOffset(Offset = "0x35")]
    [CompilerGenerated]
    private bool isGrounded__BackingField;

    [Token(Token = "0x40036C9")]
    [FieldOffset(Offset = "0x38")]
    private float _skinWidth;

    [Token(Token = "0x40036CA")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float slopeLimit__BackingField;

    [Token(Token = "0x40036CB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float stepOffset__BackingField;

    [Token(Token = "0x40036CC")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _velocity;

    [Token(Token = "0x40036CD")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float SpeedLimit__BackingField;

    [Token(Token = "0x40036CE")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private bool IsSpeedLimitWasEnabledAtTheFrame__BackingField;

    [Token(Token = "0x40036CF")]
    [FieldOffset(Offset = "0x55")]
    [CompilerGenerated]
    private bool IsMoveIgnored__BackingField;

    [Token(Token = "0x40036D0")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<float> m_OnHeightChanged;

    [Token(Token = "0x40036D1")]
    [FieldOffset(Offset = "0x60")]
    private LayerMask _maskToValidateMove;

    [Token(Token = "0x40036D2")]
    [FieldOffset(Offset = "0x68")]
    private AsyncRaycastsBatchManager.RaycastJobContainer _raycastContainer;

    [Token(Token = "0x40036D3")]
    [FieldOffset(Offset = "0x70")]
    private bool _delayedValidationCheckRequested;

    [Token(Token = "0x40036D4")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _curPointCached;

    [Token(Token = "0x40036D5")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _motionCached;

    [Token(Token = "0x17000ABD")]
    public bool isEnabled
    {
        [Token(Token = "0x600436B")]
        [Address(RVA = "0x1D71AD0", Offset = "0x1D704D0", VA = "0x181D71AD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600436B token=0x600436B RVA=0x1D71AD0"); }
        [Token(Token = "0x600436C")]
        [Address(RVA = "0x1D71B70", Offset = "0x1D70570", VA = "0x181D71B70", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600436C token=0x600436C RVA=0x1D71B70"); }
    }

    [Token(Token = "0x17000ABE")]
    public Vector3 center
    {
        [Token(Token = "0x600436D")]
        [Address(RVA = "0x1D71B90", Offset = "0x1D70590", VA = "0x181D71B90", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600436D token=0x600436D RVA=0x1D71B90"); }
        [Token(Token = "0x600436E")]
        [Address(RVA = "0x1D71C60", Offset = "0x1D70660", VA = "0x181D71C60", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600436E token=0x600436E RVA=0x1D71C60"); }
    }

    [Token(Token = "0x17000ABF")]
    public CollisionFlags collisionFlags
    {
        [Token(Token = "0x600436F")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600436F nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.collisionFlags__BackingField;
        }
        [Token(Token = "0x6004370")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004370 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.collisionFlags__BackingField = value;
        }
    }

    [Token(Token = "0x17000AC0")]
    public bool detectCollisions
    {
        [Token(Token = "0x6004371")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004371 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.detectCollisions__BackingField;
        }
        [Token(Token = "0x6004372")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650", Slot = "10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06004372 nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.detectCollisions__BackingField = value;
        }
    }

    [Token(Token = "0x17000AC1")]
    public float height
    {
        [Token(Token = "0x6004373")]
        [Address(RVA = "0x1D71D10", Offset = "0x1D70710", VA = "0x181D71D10", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004373 token=0x6004373 RVA=0x1D71D10"); }
        [Token(Token = "0x6004374")]
        [Address(RVA = "0x1D71DB0", Offset = "0x1D707B0", VA = "0x181D71DB0", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004374 token=0x6004374 RVA=0x1D71DB0"); }
    }

    [Token(Token = "0x17000AC2")]
    public bool isGrounded
    {
        [Token(Token = "0x6004375")]
        [Address(RVA = "0x1D71E00", Offset = "0x1D70800", VA = "0x181D71E00", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004375 nativeRVA=0x1D71E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isGrounded__BackingField;
        }
        [Token(Token = "0x6004376")]
        [Address(RVA = "0x1D71E10", Offset = "0x1D70810", VA = "0x181D71E10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004376 nativeRVA=0x1D71E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.isGrounded__BackingField = value;
        }
    }

    [Token(Token = "0x17000AC3")]
    public float skinWidth
    {
        [Token(Token = "0x6004377")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "14")]
        get
        {
            // Reimplemented token=0x06004377 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._skinWidth;
        }
        [Token(Token = "0x6004378")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10", Slot = "15")]
        set
        {
            // Reimplemented token=0x06004378 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._skinWidth = value;
        }
    }

    [Token(Token = "0x17000AC4")]
    public float radius
    {
        [Token(Token = "0x6004379")]
        [Address(RVA = "0x1D71E20", Offset = "0x1D70820", VA = "0x181D71E20", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004379 token=0x6004379 RVA=0x1D71E20"); }
        [Token(Token = "0x600437A")]
        [Address(RVA = "0x1D71EC0", Offset = "0x1D708C0", VA = "0x181D71EC0", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600437A token=0x600437A RVA=0x1D71EC0"); }
    }

    [Token(Token = "0x17000AC5")]
    public float slopeLimit
    {
        [Token(Token = "0x600437B")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600437B nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.slopeLimit__BackingField;
        }
        [Token(Token = "0x600437C")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30", Slot = "19")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600437C nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.slopeLimit__BackingField = value;
        }
    }

    [Token(Token = "0x17000AC6")]
    public float stepOffset
    {
        [Token(Token = "0x600437D")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600437D nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.stepOffset__BackingField;
        }
        [Token(Token = "0x600437E")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50", Slot = "21")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600437E nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.stepOffset__BackingField = value;
        }
    }

    [Token(Token = "0x17000AC7")]
    public Vector3 velocity
    {
        [Token(Token = "0x600437F")]
        [Address(RVA = "0x1B5E210", Offset = "0x1B5CC10", VA = "0x181B5E210", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600437F token=0x600437F RVA=0x1B5E210"); }
        [Token(Token = "0x6004380")]
        [Address(RVA = "0x1D71EE0", Offset = "0x1D708E0", VA = "0x181D71EE0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004380 token=0x6004380 RVA=0x1D71EE0"); }
    }

    [Token(Token = "0x17000AC8")]
    public Rigidbody attachedRigidbody
    {
        [Token(Token = "0x6004381")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "23")]
        get
        {
            // Reimplemented token=0x06004381 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rigidbody;
        }
        [Token(Token = "0x6004382")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004382 token=0x6004382 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000AC9")]
    public Bounds bounds
    {
        [Token(Token = "0x6004383")]
        [Address(RVA = "0x1D71F20", Offset = "0x1D70920", VA = "0x181D71F20", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004383 token=0x6004383 RVA=0x1D71F20"); }
        [Token(Token = "0x6004384")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004384 token=0x6004384 RVA=0x6C2000"); }
    }

    [Token(Token = "0x17000ACA")]
    public float contactOffset
    {
        [Token(Token = "0x6004385")]
        [Address(RVA = "0x1D72000", Offset = "0x1D70A00", VA = "0x181D72000", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004385 token=0x6004385 RVA=0x1D72000"); }
        [Token(Token = "0x6004386")]
        [Address(RVA = "0x1D720A0", Offset = "0x1D70AA0", VA = "0x181D720A0", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004386 token=0x6004386 RVA=0x1D720A0"); }
    }

    [Token(Token = "0x17000ACB")]
    protected virtual float _distanceRaycast
    {
        [Token(Token = "0x6004387")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "43")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004387 token=0x6004387 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000ACC")]
    public bool SupportDepenetration
    {
        [Token(Token = "0x6004388")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "34")]
        get
        {
            // Reimplemented token=0x06004388 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000ACD")]
    public virtual bool UseAsyncMoveValidation
    {
        [Token(Token = "0x6004389")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "44")]
        get
        {
            // Reimplemented token=0x06004389 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000ACE")]
    public float SpeedLimit
    {
        [Token(Token = "0x600438B")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0", Slot = "36")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600438B nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpeedLimit__BackingField;
        }
        [Token(Token = "0x600438C")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140", Slot = "37")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600438C nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SpeedLimit__BackingField = value;
        }
    }

    [Token(Token = "0x17000ACF")]
    public bool IsSpeedLimitWasEnabledAtTheFrame
    {
        [Token(Token = "0x600438D")]
        [Address(RVA = "0x1A08CF0", Offset = "0x1A076F0", VA = "0x181A08CF0", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600438D nativeRVA=0x1A08CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpeedLimitWasEnabledAtTheFrame__BackingField;
        }
        [Token(Token = "0x600438E")]
        [Address(RVA = "0x1A08D00", Offset = "0x1A07700", VA = "0x181A08D00", Slot = "39")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600438E nativeRVA=0x1A08D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpeedLimitWasEnabledAtTheFrame__BackingField = value;
        }
    }

    [Token(Token = "0x17000AD0")]
    public bool IsMoveIgnored
    {
        [Token(Token = "0x600438F")]
        [Address(RVA = "0x1D720C0", Offset = "0x1D70AC0", VA = "0x181D720C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600438F nativeRVA=0x1D720C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMoveIgnored__BackingField;
        }
        [Token(Token = "0x6004390")]
        [Address(RVA = "0x1D720D0", Offset = "0x1D70AD0", VA = "0x181D720D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06004390 nativeRVA=0x1D720D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMoveIgnored__BackingField = value;
        }
    }

    [Token(Token = "0x17000AD1")]
    public virtual bool ShouldStickToGround
    {
        [Token(Token = "0x60043A1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "47")]
        get
        {
            // Reimplemented token=0x060043A1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x140000C7")]
    public event Action<float> OnHeightChanged
    {
        [Token(Token = "0x6004391")]
        [Address(RVA = "0x1D720E0", Offset = "0x1D70AE0", VA = "0x181D720E0", Slot = "40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004391 token=0x6004391 RVA=0x1D720E0"); }
        [Token(Token = "0x6004392")]
        [Address(RVA = "0x1D721F0", Offset = "0x1D70BF0", VA = "0x181D721F0", Slot = "41")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004392 token=0x6004392 RVA=0x1D721F0"); }
    }

    [Token(Token = "0x600438A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    public virtual void SetSteerDirection(Vector3 steerDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600438A token=0x600438A RVA=0x6C2000");
    }

    [Token(Token = "0x6004393")]
    [Address(RVA = "0x1D72300", Offset = "0x1D70D00", VA = "0x181D72300")]
    public ImpostorCharacterController(
        bool performMovementValidation,
        CapsuleCollider collider,
        Rigidbody rigidbody,
        IPlayer player,
        float skinWidth,
        LayerMask maskToValidateMove
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004393 token=0x6004393 RVA=0x1D72300");
    }

    [Token(Token = "0x6004394")]
    [Address(RVA = "0x1D72650", Offset = "0x1D71050", VA = "0x181D72650")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004394 token=0x6004394 RVA=0x1D72650");
    }

    [Token(Token = "0x6004395")]
    [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
    public void PerformMovementValidation(bool performMovementValidation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004395 token=0x6004395 RVA=0x805040");
    }

    [Token(Token = "0x6004396")]
    [Address(RVA = "0x1D72710", Offset = "0x1D71110", VA = "0x181D72710", Slot = "46")]
    public virtual CollisionFlags Move(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004396 token=0x6004396 RVA=0x1D72710");
    }

    [Token(Token = "0x6004397")]
    [Address(RVA = "0x1D72920", Offset = "0x1D71320", VA = "0x181D72920")]
    private bool IsValidMove(Vector3 currentPoint, Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004397 token=0x6004397 RVA=0x1D72920");
    }

    [Token(Token = "0x6004398")]
    [Address(RVA = "0x1D72CA0", Offset = "0x1D716A0", VA = "0x181D72CA0")]
    private void RunMoveValidationCheck(Vector3 currentPoint, Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004398 token=0x6004398 RVA=0x1D72CA0");
    }

    [Token(Token = "0x6004399")]
    [Address(RVA = "0x1D72F70", Offset = "0x1D71970", VA = "0x181D72F70")]
    public CollisionFlags UpdateDelayedMoveLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004399 token=0x6004399 RVA=0x1D72F70");
    }

    [Token(Token = "0x600439A")]
    [Address(RVA = "0x1D73610", Offset = "0x1D72010", VA = "0x181D73610")]
    private bool CanBeOpenDoor(RaycastHit hitInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600439A token=0x600439A RVA=0x1D73610");
    }

    [Token(Token = "0x600439B")]
    [Address(RVA = "0x1D73880", Offset = "0x1D72280", VA = "0x181D73880")]
    private bool IsRigidbodySupported()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600439B token=0x600439B RVA=0x1D73880");
    }

    [Token(Token = "0x600439C")]
    [Address(RVA = "0x1D739F0", Offset = "0x1D723F0", VA = "0x181D739F0", Slot = "28")]
    public bool SimpleMove(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600439C token=0x600439C RVA=0x1D739F0");
    }

    [Token(Token = "0x600439D")]
    [Address(RVA = "0x1D0EE90", Offset = "0x1D0D890", VA = "0x181D0EE90", Slot = "29")]
    public void CopyFields(ICharacterController characterController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600439D token=0x600439D RVA=0x1D0EE90");
    }

    [Token(Token = "0x600439E")]
    [Address(RVA = "0x1D0EEA0", Offset = "0x1D0D8A0", VA = "0x181D0EEA0", Slot = "30")]
    public void CopyFields(CharacterControllerFootprint footprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600439E token=0x600439E RVA=0x1D0EEA0");
    }

    [Token(Token = "0x600439F")]
    [Address(RVA = "0x1D0EEE0", Offset = "0x1D0D8E0", VA = "0x181D0EEE0", Slot = "31")]
    public CharacterControllerFootprint GetFootprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600439F token=0x600439F RVA=0x1D0EEE0");
    }

    [Token(Token = "0x60043A0")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "32")]
    public Collider GetCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043A0 token=0x60043A0 RVA=0x765DD0");
    }

    [Token(Token = "0x60043A2")]
    [Address(RVA = "0x1D73A30", Offset = "0x1D72430", VA = "0x181D73A30")]
    private void CalculateVelocity(Vector3 currentPoint, Vector3 destinationPoint, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043A2 token=0x60043A2 RVA=0x1D73A30");
    }

    [Token(Token = "0x60043A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public void SetEnableVerticalDepenetration(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043A3 token=0x60043A3 RVA=0x6C2000");
    }
}
