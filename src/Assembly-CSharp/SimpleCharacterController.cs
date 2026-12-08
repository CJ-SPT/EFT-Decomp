// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008D1")]
[ExecuteInEditMode]
public class SimpleCharacterController : MonoBehaviour, ICharacterController
{
    [Token(Token = "0x20008D2")]
    public class CollidersArray
    {
        [Token(Token = "0x20008D3")]
        public struct CollisionInfo
        {
            [Token(Token = "0x4003333")]
            [FieldOffset(Offset = "0x0")]
            public bool IsOverlapped;
        }

        [Token(Token = "0x400332F")]
        [FieldOffset(Offset = "0x10")]
        public Collider[] colliders;

        [Token(Token = "0x4003330")]
        [FieldOffset(Offset = "0x18")]
        public CollisionInfo[] collisionInfos;

        [Token(Token = "0x4003331")]
        [FieldOffset(Offset = "0x20")]
        public int count;

        [Token(Token = "0x4003332")]
        [FieldOffset(Offset = "0x28")]
        public List<Collider> seepColliders;

        [Token(Token = "0x6003E3D")]
        [Address(RVA = "0x1D0FEB0", Offset = "0x1D0E8B0", VA = "0x181D0FEB0")]
        public CollidersArray(int capacity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E3D token=0x6003E3D RVA=0x1D0FEB0");
        }
    }

    [Token(Token = "0x4003300")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _movementTransform;

    [Token(Token = "0x4003301")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CapsuleCollider _mainCollider;

    [Token(Token = "0x4003302")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Collider[] _colliders;

    [Token(Token = "0x4003303")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private LayerMask _collisionMask;

    [Token(Token = "0x4003304")]
    private const int _maxNeighboursColliders = 64;

    [Token(Token = "0x4003305")]
    [FieldOffset(Offset = "0x3C")]
    [Header("Settings")]
    [SerializeField]
    private float _castHalo;

    [Token(Token = "0x4003306")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _groundDotThreshold;

    [Token(Token = "0x4003307")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _maxDepenetrationDistance;

    [Token(Token = "0x4003308")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _maxDepenetrationDistanceResolve;

    [Token(Token = "0x4003309")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _snapGroundDenepentrationToUp;

    [Token(Token = "0x400330A")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _fixedDeltaDistance;

    [Token(Token = "0x400330B")]
    [FieldOffset(Offset = "0x54")]
    [Header("Speed Limit")]
    [SerializeField]
    private float _speedLimit;

    [Token(Token = "0x400330C")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _sqrSpeedLimit;

    [Token(Token = "0x400330D")]
    [FieldOffset(Offset = "0x5C")]
    [Header("Resolve Tightness")]
    [SerializeField]
    private float _tightDotThreshold;

    [Token(Token = "0x400330E")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private int _maxIterationsToResolveTightness;

    [Token(Token = "0x400330F")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private float _feelingTightMaxMotion;

    [Token(Token = "0x4003310")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private int _finePositionsToRemember;

    [Token(Token = "0x4003311")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private bool _isSeepingActive;

    [Token(Token = "0x4003312")]
    [FieldOffset(Offset = "0x70")]
    [Header("Stepping")]
    [SerializeField]
    private float _canStandUpRising;

    [Token(Token = "0x4003313")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private float _canStepUpExpanse;

    [Token(Token = "0x4003314")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _stepUpDumpPercent;

    [Token(Token = "0x4003315")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _canStandUpObstacleHeight;

    [Token(Token = "0x4003316")]
    private const float _stepOffestAddition = 0.17f;

    [Token(Token = "0x4003317")]
    [FieldOffset(Offset = "0x80")]
    [Header("Huunity Depenetration Bug")]
    [SerializeField]
    private bool _resolveHuunityDepenetrationBug;

    [Token(Token = "0x4003318")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _depenetrationBugRayAddition;

    [Token(Token = "0x4003319")]
    [FieldOffset(Offset = "0x88")]
    [Header("Alerts")]
    [SerializeField]
    private int _maxCycleCountToHalt;

    [Token(Token = "0x400331A")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 _lastFinePosition;

    [Token(Token = "0x400331B")]
    [FieldOffset(Offset = "0x98")]
    private int _finePositionsInARow;

    [Token(Token = "0x400331C")]
    [FieldOffset(Offset = "0x9C")]
    private bool _finePositionRemembered;

    [Token(Token = "0x400331D")]
    [FieldOffset(Offset = "0x9D")]
    private bool _isEnabledVerticalDepenetration;

    [Token(Token = "0x400331E")]
    [FieldOffset(Offset = "0xA0")]
    private HashSet<Collider> _noSpeedLimitCollisionColliders;

    [Token(Token = "0x400331F")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private bool IsSpeedLimitWasEnabledAtTheFrame__BackingField;

    [Token(Token = "0x4003320")]
    [FieldOffset(Offset = "0xA9")]
    [CompilerGenerated]
    private bool IsMoveIgnored__BackingField;

    [Token(Token = "0x4003321")]
    [FieldOffset(Offset = "0xB0")]
    private CollidersArray[] _neighboursColliders;

    [Token(Token = "0x4003322")]
    [FieldOffset(Offset = "0xB8")]
    private RaycastHit[] _raycastHits;

    [Token(Token = "0x4003323")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 _currentPosition;

    [Token(Token = "0x4003324")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action<float> m_OnHeightChanged;

    [Token(Token = "0x4003325")]
    [FieldOffset(Offset = "0xD8")]
    private bool _isGrounded;

    [Token(Token = "0x4003326")]
    [FieldOffset(Offset = "0xD9")]
    private bool _isAbsoluteGrounded;

    [Token(Token = "0x4003327")]
    [FieldOffset(Offset = "0xDC")]
    private float _skinWidth;

    [Token(Token = "0x4003328")]
    [FieldOffset(Offset = "0xE0")]
    private float _slopLimit;

    [Token(Token = "0x4003329")]
    [FieldOffset(Offset = "0xE4")]
    [Header("Other")]
    [SerializeField]
    private float _slopLimitDot;

    [Token(Token = "0x400332A")]
    [FieldOffset(Offset = "0xE8")]
    private float _stepOffset;

    [Token(Token = "0x400332B")]
    [FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private float _stepOffsetInternal;

    [Token(Token = "0x400332C")]
    [FieldOffset(Offset = "0xF0")]
    private Vector3 _velocity;

    [Token(Token = "0x400332D")]
    [FieldOffset(Offset = "0xFC")]
    private Vector3 _surfaceNormalAccordingToCapsule;

    [Token(Token = "0x400332E")]
    [FieldOffset(Offset = "0x108")]
    private Func<Collider, int> _canSeepThroughDelegate;

    [Token(Token = "0x170009F0")]
    public bool IsSpeedLimitWasEnabledAtTheFrame
    {
        [Token(Token = "0x6003DEB")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003DEB nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpeedLimitWasEnabledAtTheFrame__BackingField;
        }
        [Token(Token = "0x6003DEC")]
        [Address(RVA = "0x8C3F20", Offset = "0x8C2920", VA = "0x1808C3F20", Slot = "39")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003DEC nativeRVA=0x8C3F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpeedLimitWasEnabledAtTheFrame__BackingField = value;
        }
    }

    [Token(Token = "0x170009F1")]
    public bool IsMoveIgnored
    {
        [Token(Token = "0x6003DED")]
        [Address(RVA = "0x8D4310", Offset = "0x8D2D10", VA = "0x1808D4310")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003DED nativeRVA=0x8D4310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMoveIgnored__BackingField;
        }
        [Token(Token = "0x6003DEE")]
        [Address(RVA = "0xAFFBE0", Offset = "0xAFE5E0", VA = "0x180AFFBE0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003DEE nativeRVA=0xAFFBE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMoveIgnored__BackingField = value;
        }
    }

    [Token(Token = "0x170009F2")]
    public bool SupportDepenetration
    {
        [Token(Token = "0x6003DEF")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "34")]
        get
        {
            // Reimplemented token=0x06003DEF nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170009F3")]
    public float SpeedLimit
    {
        [Token(Token = "0x6003DF1")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30", Slot = "36")]
        get
        {
            // Reimplemented token=0x06003DF1 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._speedLimit;
        }
        [Token(Token = "0x6003DF2")]
        [Address(RVA = "0x1D09C70", Offset = "0x1D08670", VA = "0x181D09C70", Slot = "37")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF2 token=0x6003DF2 RVA=0x1D09C70"); }
    }

    [Token(Token = "0x170009F4")]
    public bool isEnabled
    {
        [Token(Token = "0x6003DF5")]
        [Address(RVA = "0x1D09EC0", Offset = "0x1D088C0", VA = "0x181D09EC0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF5 token=0x6003DF5 RVA=0x1D09EC0"); }
        [Token(Token = "0x6003DF6")]
        [Address(RVA = "0x1D09F60", Offset = "0x1D08960", VA = "0x181D09F60", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF6 token=0x6003DF6 RVA=0x1D09F60"); }
    }

    [Token(Token = "0x170009F5")]
    public Vector3 center
    {
        [Token(Token = "0x6003DF7")]
        [Address(RVA = "0x1D09F80", Offset = "0x1D08980", VA = "0x181D09F80", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF7 token=0x6003DF7 RVA=0x1D09F80"); }
        [Token(Token = "0x6003DF8")]
        [Address(RVA = "0x1D0A050", Offset = "0x1D08A50", VA = "0x181D0A050", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF8 token=0x6003DF8 RVA=0x1D0A050"); }
    }

    [Token(Token = "0x170009F6")]
    public CollisionFlags collisionFlags
    {
        [Token(Token = "0x6003DF9")]
        [Address(RVA = "0x1D0A100", Offset = "0x1D08B00", VA = "0x181D0A100", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF9 token=0x6003DF9 RVA=0x1D0A100"); }
        [Token(Token = "0x6003DFA")]
        [Address(RVA = "0x1D0A140", Offset = "0x1D08B40", VA = "0x181D0A140")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DFA token=0x6003DFA RVA=0x1D0A140"); }
    }

    [Token(Token = "0x170009F7")]
    public bool detectCollisions
    {
        [Token(Token = "0x6003DFB")]
        [Address(RVA = "0x1D0A180", Offset = "0x1D08B80", VA = "0x181D0A180", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DFB token=0x6003DFB RVA=0x1D0A180"); }
        [Token(Token = "0x6003DFC")]
        [Address(RVA = "0x1D0A1C0", Offset = "0x1D08BC0", VA = "0x181D0A1C0", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DFC token=0x6003DFC RVA=0x1D0A1C0"); }
    }

    [Token(Token = "0x170009F8")]
    public float height
    {
        [Token(Token = "0x6003DFD")]
        [Address(RVA = "0x1D0A200", Offset = "0x1D08C00", VA = "0x181D0A200", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DFD token=0x6003DFD RVA=0x1D0A200"); }
        [Token(Token = "0x6003DFE")]
        [Address(RVA = "0x1D0A2A0", Offset = "0x1D08CA0", VA = "0x181D0A2A0", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DFE token=0x6003DFE RVA=0x1D0A2A0"); }
    }

    [Token(Token = "0x170009F9")]
    public bool isGrounded
    {
        [Token(Token = "0x6003DFF")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860", Slot = "13")]
        get
        {
            // Reimplemented token=0x06003DFF nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isGrounded;
        }
        [Token(Token = "0x6003E00")]
        [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
        private set
        {
            // Reimplemented token=0x06003E00 nativeRVA=0xAF52B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isGrounded = value;
        }
    }

    [Token(Token = "0x170009FA")]
    public float skinWidth
    {
        [Token(Token = "0x6003E01")]
        [Address(RVA = "0x1A9A4F0", Offset = "0x1A98EF0", VA = "0x181A9A4F0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06003E01 nativeRVA=0x1A9A4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._skinWidth;
        }
        [Token(Token = "0x6003E02")]
        [Address(RVA = "0x1D0A300", Offset = "0x1D08D00", VA = "0x181D0A300", Slot = "15")]
        set
        {
            // Reimplemented token=0x06003E02 nativeRVA=0x1D0A300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._skinWidth = value;
        }
    }

    [Token(Token = "0x170009FB")]
    public float radius
    {
        [Token(Token = "0x6003E03")]
        [Address(RVA = "0x1D0A310", Offset = "0x1D08D10", VA = "0x181D0A310", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E03 token=0x6003E03 RVA=0x1D0A310"); }
        [Token(Token = "0x6003E04")]
        [Address(RVA = "0x1D0A3B0", Offset = "0x1D08DB0", VA = "0x181D0A3B0", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E04 token=0x6003E04 RVA=0x1D0A3B0"); }
    }

    [Token(Token = "0x170009FC")]
    public float slopeLimit
    {
        [Token(Token = "0x6003E05")]
        [Address(RVA = "0xFCDAE0", Offset = "0xFCC4E0", VA = "0x180FCDAE0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06003E05 nativeRVA=0xFCDAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._slopLimit;
        }
        [Token(Token = "0x6003E06")]
        [Address(RVA = "0x1D0A3D0", Offset = "0x1D08DD0", VA = "0x181D0A3D0", Slot = "19")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E06 token=0x6003E06 RVA=0x1D0A3D0"); }
    }

    [Token(Token = "0x170009FD")]
    public float stepOffset
    {
        [Token(Token = "0x6003E07")]
        [Address(RVA = "0xFCDB40", Offset = "0xFCC540", VA = "0x180FCDB40", Slot = "20")]
        get
        {
            // Reimplemented token=0x06003E07 nativeRVA=0xFCDB40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stepOffset;
        }
        [Token(Token = "0x6003E08")]
        [Address(RVA = "0x1D0A400", Offset = "0x1D08E00", VA = "0x181D0A400", Slot = "21")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E08 token=0x6003E08 RVA=0x1D0A400"); }
    }

    [Token(Token = "0x170009FE")]
    public Vector3 velocity
    {
        [Token(Token = "0x6003E09")]
        [Address(RVA = "0x1D0A420", Offset = "0x1D08E20", VA = "0x181D0A420", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E09 token=0x6003E09 RVA=0x1D0A420"); }
        [Token(Token = "0x6003E0A")]
        [Address(RVA = "0x1D0A440", Offset = "0x1D08E40", VA = "0x181D0A440")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E0A token=0x6003E0A RVA=0x1D0A440"); }
    }

    [Token(Token = "0x170009FF")]
    public Rigidbody attachedRigidbody
    {
        [Token(Token = "0x6003E0B")]
        [Address(RVA = "0x1D0A460", Offset = "0x1D08E60", VA = "0x181D0A460", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E0B token=0x6003E0B RVA=0x1D0A460"); }
        [Token(Token = "0x6003E0C")]
        [Address(RVA = "0x1D0A4A0", Offset = "0x1D08EA0", VA = "0x181D0A4A0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E0C token=0x6003E0C RVA=0x1D0A4A0"); }
    }

    [Token(Token = "0x17000A00")]
    public Bounds bounds
    {
        [Token(Token = "0x6003E0D")]
        [Address(RVA = "0x1D0A4E0", Offset = "0x1D08EE0", VA = "0x181D0A4E0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E0D token=0x6003E0D RVA=0x1D0A4E0"); }
        [Token(Token = "0x6003E0E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E0E token=0x6003E0E RVA=0x6C2000"); }
    }

    [Token(Token = "0x17000A01")]
    public float contactOffset
    {
        [Token(Token = "0x6003E0F")]
        [Address(RVA = "0x1D0A5C0", Offset = "0x1D08FC0", VA = "0x181D0A5C0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E0F token=0x6003E0F RVA=0x1D0A5C0"); }
        [Token(Token = "0x6003E10")]
        [Address(RVA = "0x1D0A660", Offset = "0x1D09060", VA = "0x181D0A660", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E10 token=0x6003E10 RVA=0x1D0A660"); }
    }

    [Token(Token = "0x17000A02")]
    public Vector3 surfaceNormalAccordingToCapsule
    {
        [Token(Token = "0x6003E11")]
        [Address(RVA = "0x1D0A680", Offset = "0x1D09080", VA = "0x181D0A680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E11 token=0x6003E11 RVA=0x1D0A680"); }
        [Token(Token = "0x6003E12")]
        [Address(RVA = "0x1D0A6A0", Offset = "0x1D090A0", VA = "0x181D0A6A0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E12 token=0x6003E12 RVA=0x1D0A6A0"); }
    }

    [Token(Token = "0x17000A03")]
    private bool IsSeepingActive
    {
        [Token(Token = "0x6003E13")]
        [Address(RVA = "0x1D0A6C0", Offset = "0x1D090C0", VA = "0x181D0A6C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E13 token=0x6003E13 RVA=0x1D0A6C0"); }
    }

    [Token(Token = "0x17000A04")]
    public bool ShouldStickToGround
    {
        [Token(Token = "0x6003E34")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "33")]
        get
        {
            // Reimplemented token=0x06003E34 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x140000AA")]
    public event Action<float> OnHeightChanged
    {
        [Token(Token = "0x6003DF3")]
        [Address(RVA = "0x1D09C80", Offset = "0x1D08680", VA = "0x181D09C80", Slot = "40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF3 token=0x6003DF3 RVA=0x1D09C80"); }
        [Token(Token = "0x6003DF4")]
        [Address(RVA = "0x1D09DA0", Offset = "0x1D087A0", VA = "0x181D09DA0", Slot = "41")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF4 token=0x6003DF4 RVA=0x1D09DA0"); }
    }

    [Token(Token = "0x6003DF0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public void SetSteerDirection(Vector3 steerDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003DF0 token=0x6003DF0 RVA=0x6C2000");
    }

    [Token(Token = "0x6003E14")]
    [Address(RVA = "0x1D0A6E0", Offset = "0x1D090E0", VA = "0x181D0A6E0")]
    public void Init(
        Transform movementTransform,
        Collider[] colliders,
        CapsuleCollider mainCollider,
        float fixedDeltaDistance,
        LayerMask collisionMask,
        float stepOffset,
        float slopeLimit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E14 token=0x6003E14 RVA=0x1D0A6E0");
    }

    [Token(Token = "0x6003E15")]
    [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
    public void RegisterCanSeepThroughDelegate(Func<Collider, int> canSeepThroughDelegate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E15 token=0x6003E15 RVA=0x723090");
    }

    [Token(Token = "0x6003E16")]
    [Address(RVA = "0x1D0A810", Offset = "0x1D09210", VA = "0x181D0A810")]
    public void AddNoSpeedLimitCollisionColliders(IEnumerable<Collider> colliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E16 token=0x6003E16 RVA=0x1D0A810");
    }

    [Token(Token = "0x6003E17")]
    [Address(RVA = "0x1D0AA40", Offset = "0x1D09440", VA = "0x181D0AA40")]
    public void RemoveNoSpeedLimitCollisionColliders(IEnumerable<Collider> colliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E17 token=0x6003E17 RVA=0x1D0AA40");
    }

    [Token(Token = "0x6003E18")]
    [Address(RVA = "0x1D0AC50", Offset = "0x1D09650", VA = "0x181D0AC50")]
    private void SetColliders(Collider[] colliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E18 token=0x6003E18 RVA=0x1D0AC50");
    }

    [Token(Token = "0x6003E19")]
    [Address(RVA = "0x1D0AE90", Offset = "0x1D09890", VA = "0x181D0AE90", Slot = "27")]
    public CollisionFlags Move(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E19 token=0x6003E19 RVA=0x1D0AE90");
    }

    [Token(Token = "0x6003E1A")]
    [Address(RVA = "0x1D0B440", Offset = "0x1D09E40", VA = "0x181D0B440")]
    private void CheckSpeedLimit(Vector3 startPosition, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E1A token=0x6003E1A RVA=0x1D0B440");
    }

    [Token(Token = "0x6003E1B")]
    [Address(RVA = "0x1D0B780", Offset = "0x1D0A180", VA = "0x181D0B780")]
    private bool IsOverlappedWithNoSpeedLimitCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E1B token=0x6003E1B RVA=0x1D0B780");
    }

    [Token(Token = "0x6003E1C")]
    [Address(RVA = "0x1D0B8D0", Offset = "0x1D0A2D0", VA = "0x181D0B8D0")]
    private bool IsOverlappedWithNeighbourCollider(LayerMask layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E1C token=0x6003E1C RVA=0x1D0B8D0");
    }

    [Token(Token = "0x6003E1D")]
    [Address(RVA = "0x1D0BA00", Offset = "0x1D0A400", VA = "0x181D0BA00")]
    private void SingleMove(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E1D token=0x6003E1D RVA=0x1D0BA00");
    }

    [Token(Token = "0x6003E1E")]
    [Address(RVA = "0x1D0BD40", Offset = "0x1D0A740", VA = "0x181D0BD40")]
    private int ResolvePenetration(
        Vector3 desiredPoint,
        bool updateNeighbours,
        bool doSnapToGround,
        out Vector3 resolvedPoint,
        out bool feelingTightMain
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E1E token=0x6003E1E RVA=0x1D0BD40");
    }

    [Token(Token = "0x6003E1F")]
    [Address(RVA = "0x1D0C310", Offset = "0x1D0AD10", VA = "0x181D0C310")]
    private int ResolvePenetration(
        Collider collider,
        CollidersArray neighboursColliders,
        Vector3 desiredPoint,
        float snapGroundDenepentrationToUp,
        bool updateNeighbours,
        out Vector3 resolvedPoint,
        out Vector3 surfaceNormal,
        out bool feelingTight
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E1F token=0x6003E1F RVA=0x1D0C310");
    }

    [Token(Token = "0x6003E20")]
    [Address(RVA = "0x1D0CB80", Offset = "0x1D0B580", VA = "0x181D0CB80")]
    private void UpdateNeighboursColliders(Collider collider, CollidersArray neighboursColliders, Vector3 desiredPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E20 token=0x6003E20 RVA=0x1D0CB80");
    }

    [Token(Token = "0x6003E21")]
    [Address(RVA = "0x1D0CFF0", Offset = "0x1D0B9F0", VA = "0x181D0CFF0")]
    private bool IsColliderIgnored(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E21 token=0x6003E21 RVA=0x1D0CFF0");
    }

    [Token(Token = "0x6003E22")]
    [Address(RVA = "0x1D0D1C0", Offset = "0x1D0BBC0", VA = "0x181D0D1C0")]
    private void ClearSeepColliders(CollidersArray neighboursColliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E22 token=0x6003E22 RVA=0x1D0D1C0");
    }

    [Token(Token = "0x6003E23")]
    [Address(RVA = "0x1D0D410", Offset = "0x1D0BE10", VA = "0x181D0D410")]
    private void FindCollidersForSeep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E23 token=0x6003E23 RVA=0x1D0D410");
    }

    [Token(Token = "0x6003E24")]
    [Address(RVA = "0x1D0D6B0", Offset = "0x1D0C0B0", VA = "0x181D0D6B0")]
    private void FindCollidersForSeep(CollidersArray collidersArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E24 token=0x6003E24 RVA=0x1D0D6B0");
    }

    [Token(Token = "0x6003E25")]
    [Address(RVA = "0x1D0D8C0", Offset = "0x1D0C2C0", VA = "0x181D0D8C0")]
    private int GetSeepLayerLevel(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E25 token=0x6003E25 RVA=0x1D0D8C0");
    }

    [Token(Token = "0x6003E26")]
    [Address(RVA = "0x1D0D8F0", Offset = "0x1D0C2F0", VA = "0x181D0D8F0")]
    private void CalculateVelocity(Vector3 currentPoint, Vector3 destinationPoint, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E26 token=0x6003E26 RVA=0x1D0D8F0");
    }

    [Token(Token = "0x6003E27")]
    [Address(RVA = "0x1D0D950", Offset = "0x1D0C350", VA = "0x181D0D950")]
    private Vector3 TryToStepUp(Vector3 startPoint, Vector3 motion, Vector3 desiredPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E27 token=0x6003E27 RVA=0x1D0D950");
    }

    [Token(Token = "0x6003E28")]
    [Address(RVA = "0x1D0DBF0", Offset = "0x1D0C5F0", VA = "0x181D0DBF0")]
    private bool FindSomethingToStepUp(Vector3 startPoint, Vector3 forwardDirection, float forwardDistance, out RaycastHit bestHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E28 token=0x6003E28 RVA=0x1D0DBF0");
    }

    [Token(Token = "0x6003E29")]
    [Address(RVA = "0x1D0E400", Offset = "0x1D0CE00", VA = "0x181D0E400")]
    private bool Raycast(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, out RaycastHit bestHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E29 token=0x6003E29 RVA=0x1D0E400");
    }

    [Token(Token = "0x6003E2A")]
    [Address(RVA = "0x1D0E650", Offset = "0x1D0D050", VA = "0x181D0E650")]
    private bool CanStandAt(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E2A token=0x6003E2A RVA=0x1D0E650");
    }

    [Token(Token = "0x6003E2B")]
    [Address(RVA = "0x1D0E8F0", Offset = "0x1D0D2F0", VA = "0x181D0E8F0")]
    private Vector3 ResolveUnityDepenetrationBug(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E2B token=0x6003E2B RVA=0x1D0E8F0");
    }

    [Token(Token = "0x6003E2C")]
    [Address(RVA = "0x1D0ECE0", Offset = "0x1D0D6E0", VA = "0x181D0ECE0")]
    private bool HasOverlap(int count, RaycastHit[] colliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E2C token=0x6003E2C RVA=0x1D0ECE0");
    }

    [Token(Token = "0x6003E2D")]
    [Address(RVA = "0x1D0EDA0", Offset = "0x1D0D7A0", VA = "0x181D0EDA0")]
    private bool HasOverlap(int count, Collider[] colliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E2D token=0x6003E2D RVA=0x1D0EDA0");
    }

    [Token(Token = "0x6003E2E")]
    [Address(RVA = "0x1D0EE40", Offset = "0x1D0D840", VA = "0x181D0EE40", Slot = "42")]
    public void SetEnableVerticalDepenetration(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E2E token=0x6003E2E RVA=0x1D0EE40");
    }

    [Token(Token = "0x6003E2F")]
    [Address(RVA = "0x1D0EE50", Offset = "0x1D0D850", VA = "0x181D0EE50", Slot = "28")]
    public bool SimpleMove(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E2F token=0x6003E2F RVA=0x1D0EE50");
    }

    [Token(Token = "0x6003E30")]
    [Address(RVA = "0x1D0EE90", Offset = "0x1D0D890", VA = "0x181D0EE90", Slot = "29")]
    public void CopyFields(ICharacterController characterController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E30 token=0x6003E30 RVA=0x1D0EE90");
    }

    [Token(Token = "0x6003E31")]
    [Address(RVA = "0x1D0EEA0", Offset = "0x1D0D8A0", VA = "0x181D0EEA0", Slot = "30")]
    public void CopyFields(CharacterControllerFootprint footprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E31 token=0x6003E31 RVA=0x1D0EEA0");
    }

    [Token(Token = "0x6003E32")]
    [Address(RVA = "0x1D0EEE0", Offset = "0x1D0D8E0", VA = "0x181D0EEE0", Slot = "31")]
    public CharacterControllerFootprint GetFootprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E32 token=0x6003E32 RVA=0x1D0EEE0");
    }

    [Token(Token = "0x6003E33")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "32")]
    public Collider GetCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E33 token=0x6003E33 RVA=0x7246A0");
    }

    [Token(Token = "0x6003E35")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("UNITY_EDITOR")]
    private void DebugLog(string message, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E35 token=0x6003E35 RVA=0x6C2000");
    }

    [Token(Token = "0x6003E36")]
    [Conditional("UNITY_EDITOR")]
    private void DebugLabel<T>(string name, T msg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E36 token=0x6003E36 RVA=unavailable");
    }

    [Token(Token = "0x6003E37")]
    [Address(RVA = "0x1D0EF20", Offset = "0x1D0D920", VA = "0x181D0EF20")]
    public void SeTightDotThreshold(float degrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E37 token=0x6003E37 RVA=0x1D0EF20");
    }

    [Token(Token = "0x6003E38")]
    [Address(RVA = "0x1D0EF50", Offset = "0x1D0D950", VA = "0x181D0EF50")]
    public void SetSnapGroundDenepentrationToUpInDegrees(float degrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E38 token=0x6003E38 RVA=0x1D0EF50");
    }

    [Token(Token = "0x6003E39")]
    [Address(RVA = "0x1D0EF80", Offset = "0x1D0D980", VA = "0x181D0EF80")]
    public void SeGroundDotThreshold(float degrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E39 token=0x6003E39 RVA=0x1D0EF80");
    }

    [Token(Token = "0x6003E3A")]
    [Address(RVA = "0x1D0A3D0", Offset = "0x1D08DD0", VA = "0x181D0A3D0")]
    public void SeSlotLimitDot(float degrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E3A token=0x6003E3A RVA=0x1D0A3D0");
    }

    [Token(Token = "0x6003E3B")]
    [Address(RVA = "0x1D0EFB0", Offset = "0x1D0D9B0", VA = "0x181D0EFB0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E3B token=0x6003E3B RVA=0x1D0EFB0");
    }

    [Token(Token = "0x6003E3C")]
    [Address(RVA = "0x1D0FCB0", Offset = "0x1D0E6B0", VA = "0x181D0FCB0")]
    public SimpleCharacterController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E3C token=0x6003E3C RVA=0x1D0FCB0");
    }
}
