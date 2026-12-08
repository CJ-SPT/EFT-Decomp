// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.CameraControl;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Animations;

[Token(Token = "0x200299A")]
public class ProceduralWeaponAnimation : MonoBehaviour
{
    [Token(Token = "0x200299B")]
    public class TiltCalulator
    {
        [Token(Token = "0x400E621")]
        private const float x0 = 0.3f;

        [Token(Token = "0x400E622")]
        private const float y0 = 0.1f;

        [Token(Token = "0x400E623")]
        private const float y1 = 1f;

        [Token(Token = "0x400E624")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static Vector3 a;

        [Token(Token = "0x400E625")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        private static Vector3 b;

        [Token(Token = "0x400E626")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private static Vector3 c;

        [Token(Token = "0x400E627")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        private static Vector3 normal;

        [Token(Token = "0x400E628")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private static float shift;

        [Token(Token = "0x6010369")]
        [Address(RVA = "0xF01580", Offset = "0xEFFF80", VA = "0x180F01580")]
        public static float GetValue(float speed, float height)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010369 token=0x6010369 RVA=0xF01580");
        }

        [Token(Token = "0x601036A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TiltCalulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601036A token=0x601036A RVA=0x6C2000");
        }

        [Token(Token = "0x601036B")]
        [Address(RVA = "0xF01620", Offset = "0xF00020", VA = "0x180F01620")]
        static TiltCalulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601036B token=0x601036B RVA=0xF01620");
        }
    }

    [Token(Token = "0x200299C")]
    public class SightNBone
    {
        [Token(Token = "0x400E629")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SightComponent Mod;

        [Token(Token = "0x400E62A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Transform Bone;

        [Token(Token = "0x400E62B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ScopePrefabCache ScopePrefabCache;

        [Token(Token = "0x400E62C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SightComponent ScopePrefabOwner;

        [Token(Token = "0x400E62D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int Depth;

        [Token(Token = "0x400E62E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float Rotation;

        [Token(Token = "0x400E62F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float LeftStanceRotation;

        [Token(Token = "0x400E630")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public bool AlignIfAvailable;

        [Token(Token = "0x400E631")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3D")]
        public bool BoneRelatesToOptics;

        [Token(Token = "0x400E632")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float EyeGuardShift;

        [Token(Token = "0x1700274F")]
        public bool UsesOpticCamera
        {
            [Token(Token = "0x601036C")]
            [Address(RVA = "0xF017D0", Offset = "0xF001D0", VA = "0x180F017D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601036C token=0x601036C RVA=0xF017D0"); }
        }

        [Token(Token = "0x17002750")]
        public bool IsOptic
        {
            [Token(Token = "0x601036D")]
            [Address(RVA = "0xF01900", Offset = "0xF00300", VA = "0x180F01900")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601036D token=0x601036D RVA=0xF01900"); }
        }

        [Token(Token = "0x601036E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SightNBone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601036E token=0x601036E RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200299D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400E633")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x601036F")]
        [Address(RVA = "0xF01A20", Offset = "0xF00420", VA = "0x180F01A20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601036F token=0x601036F RVA=0xF01A20");
        }

        [Token(Token = "0x6010370")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010370 token=0x6010370 RVA=0x6C2000");
        }

        [Token(Token = "0x6010371")]
        [Address(RVA = "0xF01AC0", Offset = "0xF004C0", VA = "0x180F01AC0")]
        internal int _003C_002Ecctor_003Eb__397_0(Slot x, Slot y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010371 token=0x6010371 RVA=0xF01AC0");
        }
    }

    [Token(Token = "0x200299E")]
    [CompilerGenerated]
    private sealed class _003CFovResetLoop_003Ed__387 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E634")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E635")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E636")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProceduralWeaponAnimation _003C_003E4__this;

        [Token(Token = "0x17002751")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6010376")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010376 token=0x6010376 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002752")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6010378")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010378 token=0x6010378 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6010372")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFovResetLoop_003Ed__387(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010372 token=0x6010372 RVA=0x6C2010");
        }

        [Token(Token = "0x6010373")]
        [Address(RVA = "0xF01C30", Offset = "0xF00630", VA = "0x180F01C30", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010373 token=0x6010373 RVA=0xF01C30");
        }

        [Token(Token = "0x6010374")]
        [Address(RVA = "0xF01D20", Offset = "0xF00720", VA = "0x180F01D20", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010374 token=0x6010374 RVA=0xF01D20");
        }

        [Token(Token = "0x6010375")]
        [Address(RVA = "0xF02090", Offset = "0xF00A90", VA = "0x180F02090")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010375 token=0x6010375 RVA=0xF02090");
        }

        [Token(Token = "0x6010377")]
        [Address(RVA = "0xF02110", Offset = "0xF00B10", VA = "0x180F02110", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010377 token=0x6010377 RVA=0xF02110");
        }
    }

    [Token(Token = "0x200299F")]
    [CompilerGenerated]
    private sealed class _003CHandShakeCoroutine_003Ed__395 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E637")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E638")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E639")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProceduralWeaponAnimation _003C_003E4__this;

        [Token(Token = "0x400E63A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float duration;

        [Token(Token = "0x400E63B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float tremorIntensity;

        [Token(Token = "0x400E63C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float curveFrequency;

        [Token(Token = "0x400E63D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float curveIntensity;

        [Token(Token = "0x17002753")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601037C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601037C token=0x601037C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002754")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601037E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601037E token=0x601037E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6010379")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CHandShakeCoroutine_003Ed__395(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010379 token=0x6010379 RVA=0x6C2010");
        }

        [Token(Token = "0x601037A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601037A token=0x601037A RVA=0x6C2000");
        }

        [Token(Token = "0x601037B")]
        [Address(RVA = "0xF02150", Offset = "0xF00B50", VA = "0x180F02150", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601037B token=0x601037B RVA=0xF02150");
        }

        [Token(Token = "0x601037D")]
        [Address(RVA = "0xF022D0", Offset = "0xF00CD0", VA = "0x180F022D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601037D token=0x601037D RVA=0xF022D0");
        }
    }

    [Token(Token = "0x400E56C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly WaitForEndOfFrame _waitForEndOfFrame;

    [Token(Token = "0x400E56D")]
    private const float PITCH_TOLERANCE = 0.1f;

    [Token(Token = "0x400E56E")]
    public const string MOD_CAMERA_BONE = "mod_aim_camera";

    [Token(Token = "0x400E56F")]
    public const string LAUNCHER_CAMERA_BONE = "launcher_0_aim_camera";

    [Token(Token = "0x400E570")]
    public const string LINE_OF_SIGHT_P0 = "mod_align_rear";

    [Token(Token = "0x400E571")]
    public const string LINE_OF_SIGHT_P1 = "mod_align_front";

    [Token(Token = "0x400E572")]
    public const string CAMERA_BONE = "aim_camera";

    [Token(Token = "0x400E573")]
    private const string BIPOD_GROUND_BONE = "bipod_ground";

    [Token(Token = "0x400E574")]
    private const int SCOPE_ROTATION_RANGE = 55;

    [Token(Token = "0x400E575")]
    private const float AGS_HEIGHT_STEP = 0.5f;

    [Token(Token = "0x400E576")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<bool> m_OnCurrentOpticUpdate;

    [Token(Token = "0x400E577")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Vector3 WeaponLocalPosition;

    [Token(Token = "0x400E578")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public Vector3 WeaponLocalRotation;

    [Token(Token = "0x400E579")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public PlayerSpring HandsContainer;

    [Token(Token = "0x400E57A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public GameObject CameraContainer;

    [Token(Token = "0x400E57B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [EnumBitMask(typeof(EProceduralAnimationMask))]
    public EProceduralAnimationMask Mask;

    [Token(Token = "0x400E57C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public BreathEffector Breath;

    [Token(Token = "0x400E57D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public WalkEffector Walk;

    [Token(Token = "0x400E57E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public MotionEffector MotionReact;

    [Token(Token = "0x400E57F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public ForceEffector ForceReact;

    [Token(Token = "0x400E580")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public ShotEffector Shootingg;

    [Token(Token = "0x400E581")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public TurnAwayEffector TurnAway;

    [Token(Token = "0x400E582")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public CustomEffector CustomEffector;

    [Token(Token = "0x400E583")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public HandShakeEffector HandShakeEffector;

    [Token(Token = "0x400E584")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public WeaponAiming WeaponAiming;

    [Token(Token = "0x400E585")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public Vector3 Offset;

    [Token(Token = "0x400E586")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    public Vector2 AgsDeltaHeightRange;

    [Token(Token = "0x400E587")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private float _overweight;

    [Token(Token = "0x400E588")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly Quaternion _rotation90deg;

    [Token(Token = "0x400E589")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private ContainerCollectionView _ccv;

    [Token(Token = "0x400E58A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private bool IsObservedPlayer__BackingField;

    [Token(Token = "0x400E58B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Transform _launcherWeaponRootBone;

    [Token(Token = "0x400E58C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Transform _launcherPropBone;

    [Token(Token = "0x400E58D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Transform _launcherScope;

    [Token(Token = "0x400E58E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private float _cachedUnderbarrelSightAngle;

    [Token(Token = "0x400E58F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    private float _cachedUnderbarrelSightPosition;

    [Token(Token = "0x400E590")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private float _lineOfSightDeltaAngle;

    [Token(Token = "0x400E591")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
    private float _currentLineOfSightDeltaAngle;

    [Token(Token = "0x400E592")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public Vector2 _cameraShiftToLineOfSight;

    [Token(Token = "0x400E593")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Transform _bone0;

    [Token(Token = "0x400E594")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Transform _bone1;

    [Token(Token = "0x400E595")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private bool _hasPairOfIronSightTransforms;

    [Token(Token = "0x400E596")]
    private const float NoButtShift = 0.05f;

    [Token(Token = "0x400E597")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public List<SightNBone> ScopeAimTransforms;

    [Token(Token = "0x400E598")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public float WeaponFlipSpeed;

    [Token(Token = "0x400E599")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x12C")]
    public float CameraSmoothTime;

    [Token(Token = "0x400E59A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Vector3 vel;

    [Token(Token = "0x400E59B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    private Quaternion _scopeRotation;

    [Token(Token = "0x400E59C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private Quaternion _targetScopeRotation;

    [Token(Token = "0x400E59D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private float _targetScopeRotationDeg;

    [Token(Token = "0x400E59E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private IFirearmAnimationDataRepresenter _firearmAnimationData;

    [Token(Token = "0x400E59F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Player.FirearmController _firearmController;

    [Token(Token = "0x400E5A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private float _leftStanceCurrentCurveValue;

    [Token(Token = "0x400E5A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x174")]
    [SerializeField]
    private bool _crankRecoil;

    [Token(Token = "0x400E5A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x175")]
    private bool _isAiming;

    [Token(Token = "0x400E5A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x176")]
    private bool _sprinting;

    [Token(Token = "0x400E5A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x177")]
    public bool _shouldMoveWeaponCloser;

    [Token(Token = "0x400E5A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Vector3 _stationaryWeaponRootBaseLocalPosition;

    [Token(Token = "0x400E5A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x184")]
    private bool _folded;

    [Token(Token = "0x400E5A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private Vector3 _vCameraTarget;

    [Token(Token = "0x400E5A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x194")]
    public Vector3 RotationCameraOffset;

    [Token(Token = "0x400E5A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    public EPointOfView _pointOfView;

    [Token(Token = "0x400E5AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private Func<float> _aimingInSpeedMultiplier;

    [Token(Token = "0x400E5AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private Func<float> _aimingOutSpeedMultiplier;

    [Token(Token = "0x400E5AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private float _aimingSpeed;

    [Token(Token = "0x400E5AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1BC")]
    private float _overweightAimingMultiplier;

    [Token(Token = "0x400E5AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    public WeaponPrefab.AimPlane _currentAimingPlane;

    [Token(Token = "0x400E5AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    public WeaponPrefab.AimPlane _farPlane;

    [Token(Token = "0x400E5B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private readonly List<SightNBone> _optics;

    [Token(Token = "0x400E5B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private readonly List<Slot> _sightSlotsBuffer;

    [Token(Token = "0x400E5B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private readonly List<ProtrudableComponent> _slotProtrudablesBuffer;

    [Token(Token = "0x400E5B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private readonly List<ProtrudableComponent> _allProtrudablesBuffer;

    [Token(Token = "0x400E5B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Comparison<Slot> _slotNameComparer;

    [Token(Token = "0x400E5B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private Vector3 _cameraByFOVOffset;

    [Token(Token = "0x400E5B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1FC")]
    public float _fovCompensatoryDistance;

    [Token(Token = "0x400E5B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private float _maxScopeDepthAndAimPlaneDelta;

    [Token(Token = "0x400E5B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x204")]
    private float _previousPitch;

    [Token(Token = "0x400E5B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    public float _agsDeltaHeight;

    [Token(Token = "0x400E5BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20C")]
    private Quaternion _cameraIdenity;

    [Token(Token = "0x400E5BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21C")]
    private Quaternion _rotationOffset;

    [Token(Token = "0x400E5BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x22C")]
    private float _compensatoryScale;

    [Token(Token = "0x400E5BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    public Vector3 _shotDirection;

    [Token(Token = "0x400E5BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x23C")]
    private float _blindfireStrength;

    [Token(Token = "0x400E5BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    public Vector3 TacticalReloadStiffnes;

    [Token(Token = "0x400E5C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24C")]
    public float TacticalReloadPosition;

    [Token(Token = "0x400E5C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private Player.ValueBlenderDelay _tacticalReload;

    [Token(Token = "0x400E5C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [Tooltip(
        "Диапазон возможной скорости, с которой камера будет доворачиваться до угла задирания оружия, активизируется при автоматическом огне"
    )]
    public Vector2 CameraToWeaponAngleSpeedRange;

    [Token(Token = "0x400E5C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [Tooltip("Шаг роста скорости, с которой камера будет доворачиваться до угла задирания оружия, активизируется при автоматическом огне")]
    public float CameraToWeaponAngleStep;

    [Token(Token = "0x400E5C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x264")]
    public float CameraSmoothSteady;

    [Token(Token = "0x400E5C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    public float CameraSmoothRecoil;

    [Token(Token = "0x400E5C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x26C")]
    public float MountingCameraSmoothRecoilMultiplier;

    [Token(Token = "0x400E5C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    public float BipodCameraSmoothRecoilMultiplier;

    [Token(Token = "0x400E5C8")]
    private const float CameraSmoothTransitionDelay = 0.2f;

    [Token(Token = "0x400E5C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x274")]
    public float CameraSmoothOut;

    [Token(Token = "0x400E5CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    public float MountingCameraSpeed;

    [Token(Token = "0x400E5CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    public Action AvailableScopesChanged;

    [Token(Token = "0x400E5CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    private float _cameraRecoilLerpTempSpeed;

    [Token(Token = "0x400E5CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28C")]
    private Quaternion _previousCameraTargetRotation;

    [Token(Token = "0x400E5CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x29C")]
    private Quaternion _currentRecoilCameraRotate;

    [Token(Token = "0x400E5CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    private Coroutine _fovResetLoop;

    [Token(Token = "0x400E5D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    private bool _fovResetArmed;

    [Token(Token = "0x400E5D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2BC")]
    private int _fovApplyFrame;

    [Token(Token = "0x400E5D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    private Player _fovAdjustmentsPlayer;

    [Token(Token = "0x400E5D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private ObservedPlayerView _fovAdjustmentsObservedPlayer;

    [Token(Token = "0x400E5D4")]
    private const float ScopeDefaultStateAngleRotation = 180f;

    [Token(Token = "0x400E5D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    public Player.BetterValueBlender CameraSmoothBlender;

    [Token(Token = "0x400E5D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    public Vector3 AimSwayMax;

    [Token(Token = "0x400E5D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E4")]
    public Vector3 AimSwayMin;

    [Token(Token = "0x400E5D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    public float SwayFalloff;

    [Token(Token = "0x400E5D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F4")]
    public float AimSwayStartsThreshold;

    [Token(Token = "0x400E5DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    public float AimSwayMaxThreshold;

    [Token(Token = "0x400E5DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2FC")]
    private float _aimSwayStrength;

    [Token(Token = "0x400E5DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    private Vector3 _aimSwayDirection;

    [Token(Token = "0x400E5DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    private Player.ValueBlender _aimSwayBlender;

    [Token(Token = "0x400E5DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    public Vector3 PlayerBonesThirdRootOffset;

    [Token(Token = "0x400E5DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x324")]
    public Quaternion PlayerBonesThirdRootRotationOffset;

    [Token(Token = "0x400E5E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x334")]
    private Vector3 _prediction;

    [Token(Token = "0x400E5E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    private Quaternion _local;

    [Token(Token = "0x400E5E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    private Quaternion _temporaryRotation;

    [Token(Token = "0x400E5E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x360")]
    private Quaternion _aimingRotation;

    [Token(Token = "0x400E5E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x370")]
    private Vector3 _temporaryPosition;

    [Token(Token = "0x400E5E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x37C")]
    private float _animatorPoseBlend;

    [Token(Token = "0x400E5E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x380")]
    private int _pose;

    [Token(Token = "0x400E5E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x384")]
    private bool _isGrenadeMode;

    [Token(Token = "0x400E5E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x385")]
    private bool _isLeftStance;

    [Token(Token = "0x400E5E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x386")]
    private bool _isBipodState;

    [Token(Token = "0x400E5EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x388")]
    private readonly Player.ValueBlender _grenadeLauncherBlender;

    [Token(Token = "0x400E5EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x390")]
    public float SmoothedTilt;

    [Token(Token = "0x400E5EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x394")]
    public float PossibleTilt;

    [Token(Token = "0x400E5ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x398")]
    public float _launcherZeroZ;

    [Token(Token = "0x400E5EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39C")]
    public float _launcherRotationZeroX;

    [Token(Token = "0x400E5EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A0")]
    public Vector3 RotationZeroSum;

    [Token(Token = "0x400E5F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3AC")]
    public Vector3 PositionZeroSum;

    [Token(Token = "0x400E5F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B8")]
    public Player.BetterValueBlender BlindfireBlender;

    [Token(Token = "0x400E5F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C0")]
    public Player.ValueBlender TiltBlender;

    [Token(Token = "0x400E5F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C8")]
    public Vector3 BlindFireOffset;

    [Token(Token = "0x400E5F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D4")]
    public Vector3 BlindFireRotation;

    [Token(Token = "0x400E5F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E0")]
    public Vector3 BlindFireCamera;

    [Token(Token = "0x400E5F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3EC")]
    public Vector3 SideFireOffset;

    [Token(Token = "0x400E5F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F8")]
    public Vector3 SideFireRotation;

    [Token(Token = "0x400E5F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x404")]
    public Vector3 SideFireCamera;

    [Token(Token = "0x400E5F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x410")]
    public float Pitch;

    [Token(Token = "0x400E5FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x414")]
    public float AimingDisplacementStr;

    [Token(Token = "0x400E5FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x418")]
    private float _weight;

    [Token(Token = "0x400E5FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x41C")]
    private float _ergonomicWeight;

    [Token(Token = "0x400E5FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x420")]
    private float _swayStrength;

    [Token(Token = "0x400E5FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x424")]
    private float _displacementStr;

    [Token(Token = "0x400E5FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x428")]
    private float _aimingWeight;

    [Token(Token = "0x400E600")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x42C")]
    private float _currentScopeWeight;

    [Token(Token = "0x400E601")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x430")]
    private Vector3 _currentTargetScopeBonePos;

    [Token(Token = "0x400E602")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x43C")]
    private Vector3 _lastScopePos;

    [Token(Token = "0x400E603")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x448")]
    public Vector3 BlindFireEndPosition;

    [Token(Token = "0x400E604")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x454")]
    private bool _tacticalReloadAvailable;

    [Token(Token = "0x400E605")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x455")]
    private bool _updateCalibration;

    [Token(Token = "0x400E606")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x458")]
    [CompilerGenerated]
    private Action m_OnPreCollision;

    [Token(Token = "0x400E607")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x460")]
    private Vector3 _headRotationVec;

    [Token(Token = "0x400E608")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x470")]
    private SkillManager.WeaponBuffsInfo _buffInfo;

    [Token(Token = "0x400E609")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x478")]
    private Vector3 _localCalibratePoint;

    [Token(Token = "0x400E60A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x488")]
    private IProceduralAnimationStrategy _strategy;

    [Token(Token = "0x400E60B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x490")]
    private bool _adjustCollimatorsToTrajectory;

    [Token(Token = "0x400E60C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x498")]
    private Action _unbindScopeCycle;

    [Token(Token = "0x400E60D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A0")]
    private Vector3 _localAimShift;

    [Token(Token = "0x400E60E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4AC")]
    private readonly float _aimLeftStanceAdditionalOffset;

    [Token(Token = "0x400E60F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B0")]
    private Action _fovEvent;

    [Token(Token = "0x400E610")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B8")]
    private Coroutine _handShakeCoroutine;

    [Token(Token = "0x400E611")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C0")]
    public bool BlockOverrideWeaponTransformParameters;

    [Token(Token = "0x400E612")]
    private const float WEAPON_TRANSFORM_OVERRIDE_BLEND_DURATION = 0.25f;

    [Token(Token = "0x400E613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C4")]
    private float _weaponTransformOverrideWeight;

    [Token(Token = "0x400E614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C8")]
    [CompilerGenerated]
    private bool IsMountedState__BackingField;

    [Token(Token = "0x400E615")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C9")]
    [CompilerGenerated]
    private bool IsVerticalMounting__BackingField;

    [Token(Token = "0x400E616")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D0")]
    [CompilerGenerated]
    private OpticSight CurrentOpticSight__BackingField;

    [Token(Token = "0x400E617")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D8")]
    [CompilerGenerated]
    private OpticSight ScreenOpticSight__BackingField;

    [Token(Token = "0x400E618")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E0")]
    [CompilerGenerated]
    private bool OverlappingAllowsBlindfire__BackingField;

    [Token(Token = "0x400E619")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E1")]
    [CompilerGenerated]
    private bool ShotNeedsFovAdjustments__BackingField;

    [Token(Token = "0x400E61A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E4")]
    private float _swayFactor;

    [Token(Token = "0x400E61B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E8")]
    private bool _isT;

    [Token(Token = "0x400E61C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4EC")]
    private Vector3 _blindFireRotation;

    [Token(Token = "0x400E61D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4F8")]
    private Vector3 _blindFirePosition;

    [Token(Token = "0x400E61E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x508")]
    public List<(AnimatorPose Pose, float Time, bool Active)> ActiveBlends;

    [Token(Token = "0x400E61F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x510")]
    [SerializeField]
    private Vector3 vector;

    [Token(Token = "0x400E620")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x520")]
    private WeaponPrefab.AimPlane _scopeFarPlane;

    [Token(Token = "0x17002725")]
    public bool IsObservedPlayer
    {
        [Token(Token = "0x60102BD")]
        [Address(RVA = "0x7D23B0", Offset = "0x7D0DB0", VA = "0x1807D23B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102BD nativeRVA=0x7D23B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsObservedPlayer__BackingField;
        }
        [Token(Token = "0x60102BE")]
        [Address(RVA = "0x7D23C0", Offset = "0x7D0DC0", VA = "0x1807D23C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060102BE nativeRVA=0x7D23C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsObservedPlayer__BackingField = value;
        }
    }

    [Token(Token = "0x17002726")]
    public float LeftStanceCurrentCurveValue
    {
        [Token(Token = "0x60102BF")]
        [Address(RVA = "0x879120", Offset = "0x877B20", VA = "0x180879120")]
        get
        {
            // Reimplemented token=0x060102BF nativeRVA=0x879120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leftStanceCurrentCurveValue;
        }
    }

    [Token(Token = "0x17002727")]
    private bool InLeftStance
    {
        [Token(Token = "0x60102C0")]
        [Address(RVA = "0xEE5300", Offset = "0xEE3D00", VA = "0x180EE5300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C0 token=0x60102C0 RVA=0xEE5300"); }
    }

    [Token(Token = "0x17002728")]
    public Vector3 VCameraTarget
    {
        [Token(Token = "0x60102C1")]
        [Address(RVA = "0xEE5320", Offset = "0xEE3D20", VA = "0x180EE5320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C1 token=0x60102C1 RVA=0xEE5320"); }
    }

    [Token(Token = "0x17002729")]
    private float FarAimPlane
    {
        [Token(Token = "0x60102C2")]
        [Address(RVA = "0xEE5340", Offset = "0xEE3D40", VA = "0x180EE5340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C2 token=0x60102C2 RVA=0xEE5340"); }
    }

    [Token(Token = "0x1700272A")]
    public Vector3 ShotDirection
    {
        [Token(Token = "0x60102C3")]
        [Address(RVA = "0xEE5370", Offset = "0xEE3D70", VA = "0x180EE5370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C3 token=0x60102C3 RVA=0xEE5370"); }
    }

    [Token(Token = "0x1700272B")]
    private float HeadBobbing
    {
        [Token(Token = "0x60102C4")]
        [Address(RVA = "0xEE5390", Offset = "0xEE3D90", VA = "0x180EE5390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C4 token=0x60102C4 RVA=0xEE5390"); }
    }

    [Token(Token = "0x1700272C")]
    [CanBeNull]
    public SightComponent CurrentAimingMod
    {
        [Token(Token = "0x60102C7")]
        [Address(RVA = "0xEE5690", Offset = "0xEE4090", VA = "0x180EE5690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C7 token=0x60102C7 RVA=0xEE5690"); }
    }

    [Token(Token = "0x1700272D")]
    public int AimIndex
    {
        [Token(Token = "0x60102C8")]
        [Address(RVA = "0xEE5700", Offset = "0xEE4100", VA = "0x180EE5700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C8 token=0x60102C8 RVA=0xEE5700"); }
    }

    [Token(Token = "0x1700272E")]
    public Transform AimPointParent
    {
        [Token(Token = "0x60102C9")]
        [Address(RVA = "0xEE5790", Offset = "0xEE4190", VA = "0x180EE5790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C9 token=0x60102C9 RVA=0xEE5790"); }
    }

    [Token(Token = "0x1700272F")]
    public float AimingSpeed
    {
        [Token(Token = "0x60102CA")]
        [Address(RVA = "0x879AE0", Offset = "0x8784E0", VA = "0x180879AE0")]
        get
        {
            // Reimplemented token=0x060102CA nativeRVA=0x879AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._aimingSpeed;
        }
    }

    [Token(Token = "0x17002730")]
    public float AimSwayStrength
    {
        [Token(Token = "0x60102CB")]
        [Address(RVA = "0xEE57C0", Offset = "0xEE41C0", VA = "0x180EE57C0")]
        get
        {
            // Reimplemented token=0x060102CB nativeRVA=0xEE57C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._aimSwayStrength;
        }
    }

    [Token(Token = "0x17002731")]
    public bool CrankRecoil
    {
        [Token(Token = "0x60102CC")]
        [Address(RVA = "0xEE57D0", Offset = "0xEE41D0", VA = "0x180EE57D0")]
        get
        {
            // Reimplemented token=0x060102CC nativeRVA=0xEE57D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._crankRecoil;
        }
        [Token(Token = "0x60102CD")]
        [Address(RVA = "0xEE57E0", Offset = "0xEE41E0", VA = "0x180EE57E0")]
        set
        {
            // Reimplemented token=0x060102CD nativeRVA=0xEE57E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._crankRecoil = value;
        }
    }

    [Token(Token = "0x17002732")]
    public bool WalkEffectorEnabled
    {
        [Token(Token = "0x60102CE")]
        [Address(RVA = "0xEE57F0", Offset = "0xEE41F0", VA = "0x180EE57F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102CE token=0x60102CE RVA=0xEE57F0"); }
    }

    [Token(Token = "0x17002733")]
    public bool DrawEffectorEnabled
    {
        [Token(Token = "0x60102CF")]
        [Address(RVA = "0xEE5900", Offset = "0xEE4300", VA = "0x180EE5900")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102CF token=0x60102CF RVA=0xEE5900"); }
    }

    [Token(Token = "0x17002734")]
    public bool HandShakeEffectorEnabled
    {
        [Token(Token = "0x60102D0")]
        [Address(RVA = "0xEE5920", Offset = "0xEE4320", VA = "0x180EE5920")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D0 token=0x60102D0 RVA=0xEE5920"); }
    }

    [Token(Token = "0x17002735")]
    private Vector3 Scale
    {
        [Token(Token = "0x60102D1")]
        [Address(RVA = "0xEE59E0", Offset = "0xEE43E0", VA = "0x180EE59E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D1 token=0x60102D1 RVA=0xEE59E0"); }
    }

    [Token(Token = "0x17002736")]
    private float FieldOfView
    {
        [Token(Token = "0x60102D2")]
        [Address(RVA = "0xEE5A00", Offset = "0xEE4400", VA = "0x180EE5A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D2 token=0x60102D2 RVA=0xEE5A00"); }
    }

    [Token(Token = "0x17002737")]
    public GlobalConfiguration.AimingConfiguration Aiming
    {
        [Token(Token = "0x60102D3")]
        [Address(RVA = "0xEE5AB0", Offset = "0xEE44B0", VA = "0x180EE5AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D3 token=0x60102D3 RVA=0xEE5AB0"); }
    }

    [Token(Token = "0x17002738")]
    public bool Sprint
    {
        [Token(Token = "0x60102D4")]
        [Address(RVA = "0xEE5B20", Offset = "0xEE4520", VA = "0x180EE5B20")]
        get
        {
            // Reimplemented token=0x060102D4 nativeRVA=0xEE5B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sprinting;
        }
        [Token(Token = "0x60102D5")]
        [Address(RVA = "0xEE5B30", Offset = "0xEE4530", VA = "0x180EE5B30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D5 token=0x60102D5 RVA=0xEE5B30"); }
    }

    [Token(Token = "0x17002739")]
    public bool IsAiming
    {
        [Token(Token = "0x60102D6")]
        [Address(RVA = "0xEE5BF0", Offset = "0xEE45F0", VA = "0x180EE5BF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D6 token=0x60102D6 RVA=0xEE5BF0"); }
        [Token(Token = "0x60102D7")]
        [Address(RVA = "0xEE5C50", Offset = "0xEE4650", VA = "0x180EE5C50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D7 token=0x60102D7 RVA=0xEE5C50"); }
    }

    [Token(Token = "0x1700273A")]
    public int Pose
    {
        [Token(Token = "0x60102D9")]
        [Address(RVA = "0xEE5F80", Offset = "0xEE4980", VA = "0x180EE5F80")]
        get
        {
            // Reimplemented token=0x060102D9 nativeRVA=0xEE5F80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pose;
        }
        [Token(Token = "0x60102D8")]
        [Address(RVA = "0xEE5F70", Offset = "0xEE4970", VA = "0x180EE5F70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102D8 token=0x60102D8 RVA=0xEE5F70"); }
    }

    [Token(Token = "0x1700273B")]
    public bool LeftStance
    {
        [Token(Token = "0x60102DB")]
        [Address(RVA = "0xEE5FA0", Offset = "0xEE49A0", VA = "0x180EE5FA0")]
        get
        {
            // Reimplemented token=0x060102DB nativeRVA=0xEE5FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isLeftStance;
        }
        [Token(Token = "0x60102DA")]
        [Address(RVA = "0xEE5F90", Offset = "0xEE4990", VA = "0x180EE5F90")]
        set
        {
            // Reimplemented token=0x060102DA nativeRVA=0xEE5F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isLeftStance = value;
        }
    }

    [Token(Token = "0x1700273C")]
    public bool IsMountedState
    {
        [Token(Token = "0x60102DD")]
        [Address(RVA = "0xEE5FC0", Offset = "0xEE49C0", VA = "0x180EE5FC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102DD nativeRVA=0xEE5FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMountedState__BackingField;
        }
        [Token(Token = "0x60102DC")]
        [Address(RVA = "0xEE5FB0", Offset = "0xEE49B0", VA = "0x180EE5FB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060102DC nativeRVA=0xEE5FB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMountedState__BackingField = value;
        }
    }

    [Token(Token = "0x1700273D")]
    public bool IsVerticalMounting
    {
        [Token(Token = "0x60102DF")]
        [Address(RVA = "0xEE5FE0", Offset = "0xEE49E0", VA = "0x180EE5FE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102DF nativeRVA=0xEE5FE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVerticalMounting__BackingField;
        }
        [Token(Token = "0x60102DE")]
        [Address(RVA = "0xEE5FD0", Offset = "0xEE49D0", VA = "0x180EE5FD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060102DE nativeRVA=0xEE5FD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVerticalMounting__BackingField = value;
        }
    }

    [Token(Token = "0x1700273E")]
    public bool IsBipodUsed
    {
        [Token(Token = "0x60102E1")]
        [Address(RVA = "0xEE60B0", Offset = "0xEE4AB0", VA = "0x180EE60B0")]
        get
        {
            // Reimplemented token=0x060102E1 nativeRVA=0xEE60B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isBipodState;
        }
        [Token(Token = "0x60102E0")]
        [Address(RVA = "0xEE5FF0", Offset = "0xEE49F0", VA = "0x180EE5FF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102E0 token=0x60102E0 RVA=0xEE5FF0"); }
    }

    [Token(Token = "0x1700273F")]
    public float ExternalHeadRotation
    {
        [Token(Token = "0x60102E2")]
        [Address(RVA = "0xEE60C0", Offset = "0xEE4AC0", VA = "0x180EE60C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102E2 token=0x60102E2 RVA=0xEE60C0"); }
    }

    [Token(Token = "0x17002740")]
    public float IntensityByPoseLevel
    {
        [Token(Token = "0x60102E3")]
        [Address(RVA = "0xEE6100", Offset = "0xEE4B00", VA = "0x180EE6100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102E3 token=0x60102E3 RVA=0xEE6100"); }
    }

    [Token(Token = "0x17002741")]
    public float IntensityByAiming
    {
        [Token(Token = "0x60102E4")]
        [Address(RVA = "0xEE6130", Offset = "0xEE4B30", VA = "0x180EE6130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102E4 token=0x60102E4 RVA=0xEE6130"); }
    }

    [Token(Token = "0x17002742")]
    public OpticSight CurrentOpticSight
    {
        [Token(Token = "0x60102E5")]
        [Address(RVA = "0x890DD0", Offset = "0x88F7D0", VA = "0x180890DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102E5 nativeRVA=0x890DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentOpticSight__BackingField;
        }
        [Token(Token = "0x60102E6")]
        [Address(RVA = "0xEE61B0", Offset = "0xEE4BB0", VA = "0x180EE61B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102E6 token=0x60102E6 RVA=0xEE61B0"); }
    }

    [Token(Token = "0x17002743")]
    public OpticSight ScreenOpticSight
    {
        [Token(Token = "0x60102E7")]
        [Address(RVA = "0xEE6210", Offset = "0xEE4C10", VA = "0x180EE6210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102E7 nativeRVA=0xEE6210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScreenOpticSight__BackingField;
        }
        [Token(Token = "0x60102E8")]
        [Address(RVA = "0xEE6220", Offset = "0xEE4C20", VA = "0x180EE6220")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102E8 token=0x60102E8 RVA=0xEE6220"); }
    }

    [Token(Token = "0x17002744")]
    public EPointOfView PointOfView
    {
        [Token(Token = "0x60102E9")]
        [Address(RVA = "0xEE6280", Offset = "0xEE4C80", VA = "0x180EE6280")]
        get
        {
            // Reimplemented token=0x060102E9 nativeRVA=0xEE6280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pointOfView;
        }
        [Token(Token = "0x60102EA")]
        [Address(RVA = "0xEE6290", Offset = "0xEE4C90", VA = "0x180EE6290")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102EA token=0x60102EA RVA=0xEE6290"); }
    }

    [Token(Token = "0x17002745")]
    public bool FirstPersonPointOfView
    {
        [Token(Token = "0x60102EB")]
        [Address(RVA = "0xEE63D0", Offset = "0xEE4DD0", VA = "0x180EE63D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102EB token=0x60102EB RVA=0xEE63D0"); }
    }

    [Token(Token = "0x17002746")]
    public bool IsGrenadeLauncher
    {
        [Token(Token = "0x60102ED")]
        [Address(RVA = "0xEE6450", Offset = "0xEE4E50", VA = "0x180EE6450")]
        get
        {
            // Reimplemented token=0x060102ED nativeRVA=0xEE6450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isGrenadeMode;
        }
        [Token(Token = "0x60102EC")]
        [Address(RVA = "0xEE63E0", Offset = "0xEE4DE0", VA = "0x180EE63E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102EC token=0x60102EC RVA=0xEE63E0"); }
    }

    [Token(Token = "0x17002747")]
    public bool OverlappingAllowsBlindfire
    {
        [Token(Token = "0x60102EE")]
        [Address(RVA = "0xEE6460", Offset = "0xEE4E60", VA = "0x180EE6460")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102EE nativeRVA=0xEE6460.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OverlappingAllowsBlindfire__BackingField;
        }
        [Token(Token = "0x60102EF")]
        [Address(RVA = "0xEE6470", Offset = "0xEE4E70", VA = "0x180EE6470")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060102EF nativeRVA=0xEE6470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OverlappingAllowsBlindfire__BackingField = value;
        }
    }

    [Token(Token = "0x17002748")]
    private float Overlap
    {
        [Token(Token = "0x60102F0")]
        [Address(RVA = "0xEE6480", Offset = "0xEE4E80", VA = "0x180EE6480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102F0 token=0x60102F0 RVA=0xEE6480"); }
    }

    [Token(Token = "0x17002749")]
    public SightNBone CurrentScope
    {
        [Token(Token = "0x60102F1")]
        [Address(RVA = "0xEE64A0", Offset = "0xEE4EA0", VA = "0x180EE64A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102F1 token=0x60102F1 RVA=0xEE64A0"); }
    }

    [Token(Token = "0x1700274A")]
    public float Overweight
    {
        [Token(Token = "0x60102F2")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        get
        {
            // Reimplemented token=0x060102F2 nativeRVA=0x8B3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overweight;
        }
        [Token(Token = "0x60102F3")]
        [Address(RVA = "0xEE6550", Offset = "0xEE4F50", VA = "0x180EE6550")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102F3 token=0x60102F3 RVA=0xEE6550"); }
    }

    [Token(Token = "0x1700274B")]
    public bool TacticalReload
    {
        [Token(Token = "0x60102F5")]
        [Address(RVA = "0xEE66E0", Offset = "0xEE50E0", VA = "0x180EE66E0")]
        get
        {
            // Reimplemented token=0x060102F5 nativeRVA=0xEE66E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tacticalReloadAvailable;
        }
        [Token(Token = "0x60102F4")]
        [Address(RVA = "0xEE66D0", Offset = "0xEE50D0", VA = "0x180EE66D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102F4 token=0x60102F4 RVA=0xEE66D0"); }
    }

    [Token(Token = "0x1700274C")]
    public float VisorStepFrequency
    {
        [Token(Token = "0x60102F6")]
        [Address(RVA = "0xEE66F0", Offset = "0xEE50F0", VA = "0x180EE66F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102F6 token=0x60102F6 RVA=0xEE66F0"); }
    }

    [Token(Token = "0x1700274D")]
    public bool ShotNeedsFovAdjustments
    {
        [Token(Token = "0x60102F7")]
        [Address(RVA = "0xEE6780", Offset = "0xEE5180", VA = "0x180EE6780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060102F7 nativeRVA=0xEE6780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShotNeedsFovAdjustments__BackingField;
        }
        [Token(Token = "0x60102F8")]
        [Address(RVA = "0xEE6790", Offset = "0xEE5190", VA = "0x180EE6790")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060102F8 nativeRVA=0xEE6790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShotNeedsFovAdjustments__BackingField = value;
        }
    }

    [Token(Token = "0x1700274E")]
    public float AimingLerpSpeed
    {
        [Token(Token = "0x6010314")]
        [Address(RVA = "0xEEABB0", Offset = "0xEE95B0", VA = "0x180EEABB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010314 token=0x6010314 RVA=0xEEABB0"); }
    }

    [Token(Token = "0x14000331")]
    public event Action<bool> OnCurrentOpticUpdate
    {
        [Token(Token = "0x60102BB")]
        [Address(RVA = "0xEE50E0", Offset = "0xEE3AE0", VA = "0x180EE50E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102BB token=0x60102BB RVA=0xEE50E0"); }
        [Token(Token = "0x60102BC")]
        [Address(RVA = "0xEE51F0", Offset = "0xEE3BF0", VA = "0x180EE51F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102BC token=0x60102BC RVA=0xEE51F0"); }
    }

    [Token(Token = "0x14000332")]
    public event Action OnPreCollision
    {
        [Token(Token = "0x60102C5")]
        [Address(RVA = "0xEE5490", Offset = "0xEE3E90", VA = "0x180EE5490")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C5 token=0x60102C5 RVA=0xEE5490"); }
        [Token(Token = "0x60102C6")]
        [Address(RVA = "0xEE5590", Offset = "0xEE3F90", VA = "0x180EE5590")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102C6 token=0x60102C6 RVA=0xEE5590"); }
    }

    [Token(Token = "0x60102F9")]
    [Address(RVA = "0xEE67A0", Offset = "0xEE51A0", VA = "0x180EE67A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102F9 token=0x60102F9 RVA=0xEE67A0");
    }

    [Token(Token = "0x60102FA")]
    [Address(RVA = "0x7D23C0", Offset = "0x7D0DC0", VA = "0x1807D23C0")]
    public void SetAffiliationWithObservedPlayer(bool isObservedPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102FA token=0x60102FA RVA=0x7D23C0");
    }

    [Token(Token = "0x60102FB")]
    [Address(RVA = "0xEE6900", Offset = "0xEE5300", VA = "0x180EE6900")]
    private void OnFovChange(int fov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102FB token=0x60102FB RVA=0xEE6900");
    }

    [Token(Token = "0x60102FC")]
    [Address(RVA = "0xEE6A70", Offset = "0xEE5470", VA = "0x180EE6A70")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102FC token=0x60102FC RVA=0xEE6A70");
    }

    [Token(Token = "0x60102FD")]
    [Address(RVA = "0xEE6BE0", Offset = "0xEE55E0", VA = "0x180EE6BE0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102FD token=0x60102FD RVA=0xEE6BE0");
    }

    [Token(Token = "0x60102FE")]
    [Address(RVA = "0xEE6C40", Offset = "0xEE5640", VA = "0x180EE6C40")]
    public void SetMountingData(bool isMounting, bool isVerticalMounting = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102FE token=0x60102FE RVA=0xEE6C40");
    }

    [Token(Token = "0x60102FF")]
    [Address(RVA = "0xEE6D50", Offset = "0xEE5750", VA = "0x180EE6D50")]
    private void UpdateOptics(bool scopesModeUpdated = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102FF token=0x60102FF RVA=0xEE6D50");
    }

    [Token(Token = "0x6010300")]
    [Address(RVA = "0xEE6EB0", Offset = "0xEE58B0", VA = "0x180EE6EB0")]
    private void UpdateOpticSights(bool scopesModeUpdated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010300 token=0x6010300 RVA=0xEE6EB0");
    }

    [Token(Token = "0x6010301")]
    [Address(RVA = "0xEE7C10", Offset = "0xEE6610", VA = "0x180EE7C10")]
    private void CalibrateSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010301 token=0x6010301 RVA=0xEE7C10");
    }

    [Token(Token = "0x6010302")]
    [Address(RVA = "0xEE7C20", Offset = "0xEE6620", VA = "0x180EE7C20")]
    public void PreCalibrate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010302 token=0x6010302 RVA=0xEE7C20");
    }

    [Token(Token = "0x6010303")]
    [Address(RVA = "0xEE7C40", Offset = "0xEE6640", VA = "0x180EE7C40")]
    public void Calibrate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010303 token=0x6010303 RVA=0xEE7C40");
    }

    [Token(Token = "0x6010304")]
    [Address(RVA = "0xEE7CD0", Offset = "0xEE66D0", VA = "0x180EE7CD0")]
    public void CalculateLocalSightTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010304 token=0x6010304 RVA=0xEE7CD0");
    }

    [Token(Token = "0x6010305")]
    [Address(RVA = "0xEE8000", Offset = "0xEE6A00", VA = "0x180EE8000")]
    private void RotateCurrentScopeToCorrectDistanceAngle(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010305 token=0x6010305 RVA=0xEE8000");
    }

    [Token(Token = "0x6010306")]
    [Address(RVA = "0xEE8130", Offset = "0xEE6B30", VA = "0x180EE8130")]
    private Vector3 GetWorldCalibrationPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010306 token=0x6010306 RVA=0xEE8130");
    }

    [Token(Token = "0x6010307")]
    [Address(RVA = "0xEE8610", Offset = "0xEE7010", VA = "0x180EE8610")]
    private void OpticLookAt(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010307 token=0x6010307 RVA=0xEE8610");
    }

    [Token(Token = "0x6010308")]
    [Address(RVA = "0xEE8900", Offset = "0xEE7300", VA = "0x180EE8900")]
    private void OpticLookAtGlobal(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010308 token=0x6010308 RVA=0xEE8900");
    }

    [Token(Token = "0x6010309")]
    [Address(RVA = "0xEE8DB0", Offset = "0xEE77B0", VA = "0x180EE8DB0")]
    private void CollimatorLookAt(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010309 token=0x6010309 RVA=0xEE8DB0");
    }

    [Token(Token = "0x601030A")]
    [Address(RVA = "0xEE9100", Offset = "0xEE7B00", VA = "0x180EE9100")]
    public void OpticCalibrationSwitchUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601030A token=0x601030A RVA=0xEE9100");
    }

    [Token(Token = "0x601030B")]
    [Address(RVA = "0xEE9150", Offset = "0xEE7B50", VA = "0x180EE9150")]
    public void OpticCalibrationSwitchDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601030B token=0x601030B RVA=0xEE9150");
    }

    [Token(Token = "0x601030C")]
    [Address(RVA = "0xEE91A0", Offset = "0xEE7BA0", VA = "0x180EE91A0")]
    public void OpticCalibrationSwitch(bool isUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601030C token=0x601030C RVA=0xEE91A0");
    }

    [Token(Token = "0x601030D")]
    [Address(RVA = "0xEE9440", Offset = "0xEE7E40", VA = "0x180EE9440")]
    public void OnScopesModeUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601030D token=0x601030D RVA=0xEE9440");
    }

    [Token(Token = "0x601030E")]
    [Address(RVA = "0xEE94A0", Offset = "0xEE7EA0", VA = "0x180EE94A0")]
    public void ClearPreviousWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601030E token=0x601030E RVA=0xEE94A0");
    }

    [Token(Token = "0x601030F")]
    [Address(RVA = "0xEE96D0", Offset = "0xEE80D0", VA = "0x180EE96D0")]
    internal void InitWeaponData(
        IFirearmAnimationDataRepresenter firearms,
        IWeapon weapon,
        WeaponPrefab wp,
        SkillManager.WeaponBuffsInfo buffInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601030F token=0x601030F RVA=0xEE96D0");
    }

    [Token(Token = "0x6010310")]
    [Address(RVA = "0xEEA210", Offset = "0xEE8C10", VA = "0x180EEA210")]
    private void InitAimingWeaponData(WeaponTemplate weaponTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010310 token=0x6010310 RVA=0xEEA210");
    }

    [Token(Token = "0x6010311")]
    [Address(RVA = "0xEEA620", Offset = "0xEE9020", VA = "0x180EEA620")]
    internal void InitAimPlanes(WeaponPrefab wp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010311 token=0x6010311 RVA=0xEEA620");
    }

    [Token(Token = "0x6010312")]
    [Address(RVA = "0xEEA980", Offset = "0xEE9380", VA = "0x180EEA980")]
    public void UpdateSwaySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010312 token=0x6010312 RVA=0xEEA980");
    }

    [Token(Token = "0x6010313")]
    [Address(RVA = "0xEEAAB0", Offset = "0xEE94B0", VA = "0x180EEAAB0")]
    public void PhysicalConditionUpdated(EPhysicalCondition updated, EPhysicalCondition full)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010313 token=0x6010313 RVA=0xEEAAB0");
    }

    [Token(Token = "0x6010315")]
    [Address(RVA = "0xEEACF0", Offset = "0xEE96F0", VA = "0x180EEACF0")]
    public void UpdateWeaponVariables()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010315 token=0x6010315 RVA=0xEEACF0");
    }

    [Token(Token = "0x6010316")]
    [Address(RVA = "0xEEB2A0", Offset = "0xEE9CA0", VA = "0x180EEB2A0")]
    public void CheckShouldMoveWeaponCloser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010316 token=0x6010316 RVA=0xEEB2A0");
    }

    [Token(Token = "0x6010317")]
    [Address(RVA = "0xEEB8E0", Offset = "0xEEA2E0", VA = "0x180EEB8E0")]
    public void ManualSetVariables(float aimingSpeed, float aimSwayStrength, float overweight, float ergonomicWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010317 token=0x6010317 RVA=0xEEB8E0");
    }

    [Token(Token = "0x6010318")]
    [Address(RVA = "0xEEB940", Offset = "0xEEA340", VA = "0x180EEB940")]
    public void SetLauncherWeaponBone(Transform weaponRoot, Transform propBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010318 token=0x6010318 RVA=0xEEB940");
    }

    [Token(Token = "0x6010319")]
    [Address(RVA = "0xEEBAC0", Offset = "0xEEA4C0", VA = "0x180EEBAC0")]
    public void UpdateWeaponBoneByLauncherWeaponBone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010319 token=0x6010319 RVA=0xEEBAC0");
    }

    [Token(Token = "0x601031A")]
    [Address(RVA = "0xEEBDC0", Offset = "0xEEA7C0", VA = "0x180EEBDC0")]
    public void InitTransforms(TransformLinks hierarchy, [Optional] ContainerCollectionView ccv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601031A token=0x601031A RVA=0xEEBDC0");
    }

    [Token(Token = "0x601031B")]
    [Address(RVA = "0xEEC7E0", Offset = "0xEEB1E0", VA = "0x180EEC7E0")]
    public void FindMountingPoint(TransformLinks hierarchy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601031B token=0x601031B RVA=0xEEC7E0");
    }

    [Token(Token = "0x601031C")]
    [Address(RVA = "0xEECB50", Offset = "0xEEB550", VA = "0x180EECB50")]
    public void FindBipodMountingPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601031C token=0x601031C RVA=0xEECB50");
    }

    [Token(Token = "0x601031D")]
    [Address(RVA = "0xEED3A0", Offset = "0xEEBDA0", VA = "0x180EED3A0")]
    public void UpdateBipodData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601031D token=0x601031D RVA=0xEED3A0");
    }

    [Token(Token = "0x601031E")]
    [Address(RVA = "0xEED550", Offset = "0xEEBF50", VA = "0x180EED550")]
    public void FindAimTransformsWithoutSights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601031E token=0x601031E RVA=0xEED550");
    }

    [Token(Token = "0x601031F")]
    [Address(RVA = "0xEED780", Offset = "0xEEC180", VA = "0x180EED780")]
    public void FindUnderbarrelWeaponSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601031F token=0x601031F RVA=0xEED780");
    }

    [Token(Token = "0x6010320")]
    [Address(RVA = "0xEEDA20", Offset = "0xEEC420", VA = "0x180EEDA20")]
    public void ResetScopeRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010320 token=0x6010320 RVA=0xEEDA20");
    }

    [Token(Token = "0x6010321")]
    [Address(RVA = "0xEEDA80", Offset = "0xEEC480", VA = "0x180EEDA80")]
    public void FindAimTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010321 token=0x6010321 RVA=0xEEDA80");
    }

    [Token(Token = "0x6010322")]
    [Address(RVA = "0xEEF8E0", Offset = "0xEEE2E0", VA = "0x180EEF8E0")]
    private void CheckUnderbarrelSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010322 token=0x6010322 RVA=0xEEF8E0");
    }

    [Token(Token = "0x6010323")]
    [Address(RVA = "0xEEF900", Offset = "0xEEE300", VA = "0x180EEF900")]
    private void UpdateSightsAfterNewCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010323 token=0x6010323 RVA=0xEEF900");
    }

    [Token(Token = "0x6010324")]
    [Address(RVA = "0xEEFB70", Offset = "0xEEE570", VA = "0x180EEFB70")]
    private void RestoreIronSightAlignment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010324 token=0x6010324 RVA=0xEEFB70");
    }

    [Token(Token = "0x6010325")]
    [Address(RVA = "0xEEFC20", Offset = "0xEEE620", VA = "0x180EEFC20")]
    [ContextMenu("align collimator")]
    private void AlignArcTrajectoryToCollimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010325 token=0x6010325 RVA=0xEEFC20");
    }

    [Token(Token = "0x6010326")]
    [Address(RVA = "0xEF0160", Offset = "0xEEEB60", VA = "0x180EF0160")]
    private void AlignIronSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010326 token=0x6010326 RVA=0xEF0160");
    }

    [Token(Token = "0x6010327")]
    [Address(RVA = "0xEF0C30", Offset = "0xEEF630", VA = "0x180EF0C30")]
    [ContextMenu("Align")]
    private void FindAlignSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010327 token=0x6010327 RVA=0xEF0C30");
    }

    [Token(Token = "0x6010328")]
    [Address(RVA = "0xEF10C0", Offset = "0xEEFAC0", VA = "0x180EF10C0")]
    private bool ScopeRotationWithinLimits(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010328 token=0x6010328 RVA=0xEF10C0");
    }

    [Token(Token = "0x6010329")]
    [Address(RVA = "0xEF1150", Offset = "0xEEFB50", VA = "0x180EF1150")]
    public void UpdateTacticalReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010329 token=0x6010329 RVA=0xEF1150");
    }

    [Token(Token = "0x601032A")]
    [Address(RVA = "0xEF1270", Offset = "0xEEFC70", VA = "0x180EF1270")]
    public void ZeroAdjustments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601032A token=0x601032A RVA=0xEF1270");
    }

    [Token(Token = "0x601032B")]
    [Address(RVA = "0xEF14F0", Offset = "0xEEFEF0", VA = "0x180EF14F0")]
    public void BlendAnimatorPose(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601032B token=0x601032B RVA=0xEF14F0");
    }

    [Token(Token = "0x601032C")]
    [Address(RVA = "0xEF1880", Offset = "0xEF0280", VA = "0x180EF1880")]
    private void UpdateCustomEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601032C token=0x601032C RVA=0xEF1880");
    }

    [Token(Token = "0x601032D")]
    [Address(RVA = "0xEF1930", Offset = "0xEF0330", VA = "0x180EF1930")]
    public void ApplyPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601032D token=0x601032D RVA=0xEF1930");
    }

    [Token(Token = "0x601032E")]
    [Address(RVA = "0xEF1CC0", Offset = "0xEF06C0", VA = "0x180EF1CC0")]
    public void ApplyWeaponTransformOverride(float dt, bool overrideWeaponTransformParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601032E token=0x601032E RVA=0xEF1CC0");
    }

    [Token(Token = "0x601032F")]
    [Address(RVA = "0xEF22C0", Offset = "0xEF0CC0", VA = "0x180EF22C0")]
    public void ApplyStationaryWeaponPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601032F token=0x601032F RVA=0xEF22C0");
    }

    [Token(Token = "0x6010330")]
    [Address(RVA = "0xEF24A0", Offset = "0xEF0EA0", VA = "0x180EF24A0")]
    public void RotateAround(Transform t, Vector3 worldPivot, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010330 token=0x6010330 RVA=0xEF24A0");
    }

    [Token(Token = "0x6010331")]
    [Address(RVA = "0xEF2EF0", Offset = "0xEF18F0", VA = "0x180EF2EF0")]
    public void DeferredRotateWithCustomOrder(Transform t, Vector3 worldPivot, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010331 token=0x6010331 RVA=0xEF2EF0");
    }

    [Token(Token = "0x6010332")]
    [Address(RVA = "0xEF3700", Offset = "0xEF2100", VA = "0x180EF3700")]
    public void DeferredRotate(Transform t, Vector3 worldPivot, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010332 token=0x6010332 RVA=0xEF3700");
    }

    [Token(Token = "0x6010333")]
    [Address(RVA = "0xEF3B10", Offset = "0xEF2510", VA = "0x180EF3B10")]
    public void ApplyComplexRotation(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010333 token=0x6010333 RVA=0xEF3B10");
    }

    [Token(Token = "0x6010334")]
    [Address(RVA = "0xEF48A0", Offset = "0xEF32A0", VA = "0x180EF48A0")]
    private void ApplyAimingRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010334 token=0x6010334 RVA=0xEF48A0");
    }

    [Token(Token = "0x6010335")]
    [Address(RVA = "0xEF4D00", Offset = "0xEF3700", VA = "0x180EF4D00")]
    public void ApplyAimingAlignment(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010335 token=0x6010335 RVA=0xEF4D00");
    }

    [Token(Token = "0x6010336")]
    [Address(RVA = "0xEF4F00", Offset = "0xEF3900", VA = "0x180EF4F00")]
    public void ApplySimpleRotation(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010336 token=0x6010336 RVA=0xEF4F00");
    }

    [Token(Token = "0x6010337")]
    [Address(RVA = "0xEF5620", Offset = "0xEF4020", VA = "0x180EF5620")]
    public void ApplyTacticalReloadTransformations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010337 token=0x6010337 RVA=0xEF5620");
    }

    [Token(Token = "0x6010338")]
    [Address(RVA = "0xEF5F10", Offset = "0xEF4910", VA = "0x180EF5F10")]
    public void AvoidObstacles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010338 token=0x6010338 RVA=0xEF5F10");
    }

    [Token(Token = "0x6010339")]
    [Address(RVA = "0xEF62E0", Offset = "0xEF4CE0", VA = "0x180EF62E0")]
    public void SetStrategy(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010339 token=0x6010339 RVA=0xEF62E0");
    }

    [Token(Token = "0x601033A")]
    [Address(RVA = "0xEF6410", Offset = "0xEF4E10", VA = "0x180EF6410")]
    public void SetStrategy(IProceduralAnimationStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601033A token=0x601033A RVA=0xEF6410");
    }

    [Token(Token = "0x601033B")]
    [Address(RVA = "0xEF65A0", Offset = "0xEF4FA0", VA = "0x180EF65A0")]
    public void SetHeadRotation(Vector3 headRot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601033B token=0x601033B RVA=0xEF65A0");
    }

    [Token(Token = "0x601033C")]
    [Address(RVA = "0xEF65C0", Offset = "0xEF4FC0", VA = "0x180EF65C0")]
    public Vector3 GetHeadRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601033C token=0x601033C RVA=0xEF65C0");
    }

    [Token(Token = "0x601033D")]
    [Address(RVA = "0xEF65F0", Offset = "0xEF4FF0", VA = "0x180EF65F0")]
    public void StationaryCamera(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601033D token=0x601033D RVA=0xEF65F0");
    }

    [Token(Token = "0x601033E")]
    [Address(RVA = "0xEF7300", Offset = "0xEF5D00", VA = "0x180EF7300")]
    public void MountedWeaponCamera(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601033E token=0x601033E RVA=0xEF7300");
    }

    [Token(Token = "0x601033F")]
    [Address(RVA = "0xEF89B0", Offset = "0xEF73B0", VA = "0x180EF89B0")]
    public void AdjustOpticsPAG17()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601033F token=0x601033F RVA=0xEF89B0");
    }

    [Token(Token = "0x6010340")]
    [Address(RVA = "0xEF9040", Offset = "0xEF7A40", VA = "0x180EF9040")]
    public void CalculateCameraPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010340 token=0x6010340 RVA=0xEF9040");
    }

    [Token(Token = "0x6010341")]
    [Address(RVA = "0xEFA740", Offset = "0xEF9140", VA = "0x180EFA740")]
    private bool CheckAutoFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010341 token=0x6010341 RVA=0xEFA740");
    }

    [Token(Token = "0x6010342")]
    [Address(RVA = "0xEFA840", Offset = "0xEF9240", VA = "0x180EFA840")]
    public void LerpCamera(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010342 token=0x6010342 RVA=0xEFA840");
    }

    [Token(Token = "0x6010343")]
    [Address(RVA = "0xEFB730", Offset = "0xEFA130", VA = "0x180EFB730")]
    public void ResetCameraRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010343 token=0x6010343 RVA=0xEFB730");
    }

    [Token(Token = "0x6010344")]
    [Address(RVA = "0xEFB7F0", Offset = "0xEFA1F0", VA = "0x180EFB7F0")]
    private void AddHandRecoilRotateToCamera(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010344 token=0x6010344 RVA=0xEFB7F0");
    }

    [Token(Token = "0x6010345")]
    [Address(RVA = "0xEFC580", Offset = "0xEFAF80", VA = "0x180EFC580")]
    private void FindCameraDepth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010345 token=0x6010345 RVA=0xEFC580");
    }

    [Token(Token = "0x6010346")]
    [Address(RVA = "0xEFCA40", Offset = "0xEFB440", VA = "0x180EFCA40")]
    private float AimTransformDepth(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010346 token=0x6010346 RVA=0xEFCA40");
    }

    [Token(Token = "0x6010347")]
    [Address(RVA = "0xEFCC90", Offset = "0xEFB690", VA = "0x180EFCC90")]
    private void UpdateFarPlane()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010347 token=0x6010347 RVA=0xEFCC90");
    }

    [Token(Token = "0x6010348")]
    [Address(RVA = "0xEFD1A0", Offset = "0xEFBBA0", VA = "0x180EFD1A0")]
    public void UpdateCameraFovForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010348 token=0x6010348 RVA=0xEFD1A0");
    }

    [Token(Token = "0x6010349")]
    [Address(RVA = "0xEFD1B0", Offset = "0xEFBBB0", VA = "0x180EFD1B0")]
    private void OnAimOrPoseChanged(bool scopesModeUpdated = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010349 token=0x6010349 RVA=0xEFD1B0");
    }

    [Token(Token = "0x601034A")]
    [Address(RVA = "0xEFD530", Offset = "0xEFBF30", VA = "0x180EFD530")]
    public void UpdateSwayFactors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601034A token=0x601034A RVA=0xEFD530");
    }

    [Token(Token = "0x601034B")]
    [Address(RVA = "0xEFD740", Offset = "0xEFC140", VA = "0x180EFD740")]
    public void ProcessEffectors(
        float deltaTime,
        int nFixedFrames,
        Vector3 motion,
        Vector3 velocity,
        bool overrideWeaponTransformParameters = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601034B token=0x601034B RVA=0xEFD740");
    }

    [Token(Token = "0x601034C")]
    [Address(RVA = "0xEFD9A0", Offset = "0xEFC3A0", VA = "0x180EFD9A0")]
    public void LateTransformations(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601034C token=0x601034C RVA=0xEFD9A0");
    }

    [Token(Token = "0x601034D")]
    [Address(RVA = "0xEFDA70", Offset = "0xEFC470", VA = "0x180EFDA70")]
    public void SetLeftStanceCurrentCurveValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601034D token=0x601034D RVA=0xEFDA70");
    }

    [Token(Token = "0x601034E")]
    [Address(RVA = "0xEFDA80", Offset = "0xEFC480", VA = "0x180EFDA80")]
    public void Shoot(float str = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601034E token=0x601034E RVA=0xEFDA80");
    }

    [Token(Token = "0x601034F")]
    [Address(RVA = "0xEFDBA0", Offset = "0xEFC5A0", VA = "0x180EFDBA0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601034F token=0x601034F RVA=0xEFDBA0");
    }

    [Token(Token = "0x6010350")]
    [Address(RVA = "0xEFDC90", Offset = "0xEFC690", VA = "0x180EFDC90")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010350 token=0x6010350 RVA=0xEFDC90");
    }

    [Token(Token = "0x6010351")]
    [Address(RVA = "0xEFDCF0", Offset = "0xEFC6F0", VA = "0x180EFDCF0")]
    public void ResetSpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010351 token=0x6010351 RVA=0xEFDCF0");
    }

    [Token(Token = "0x6010352")]
    [Address(RVA = "0xEFDE80", Offset = "0xEFC880", VA = "0x180EFDE80")]
    public void ResetOptics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010352 token=0x6010352 RVA=0xEFDE80");
    }

    [Token(Token = "0x6010353")]
    [Address(RVA = "0xEFE310", Offset = "0xEFCD10", VA = "0x180EFE310")]
    private void UpdateCurrentScopeRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010353 token=0x6010353 RVA=0xEFE310");
    }

    [Token(Token = "0x6010354")]
    [Address(RVA = "0xEFE540", Offset = "0xEFCF40", VA = "0x180EFE540")]
    public void SetFovParams(float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010354 token=0x6010354 RVA=0xEFE540");
    }

    [Token(Token = "0x6010355")]
    [Address(RVA = "0xEFE5C0", Offset = "0xEFCFC0", VA = "0x180EFE5C0")]
    internal void CycleScopes(int currentScopeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010355 token=0x6010355 RVA=0xEFE5C0");
    }

    [Token(Token = "0x6010356")]
    [Address(RVA = "0xEFEB80", Offset = "0xEFD580", VA = "0x180EFEB80")]
    public void StartBlindFire(int blindfire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010356 token=0x6010356 RVA=0xEFEB80");
    }

    [Token(Token = "0x6010357")]
    [Address(RVA = "0xEFEBC0", Offset = "0xEFD5C0", VA = "0x180EFEBC0")]
    public void ResetFovAdjustments(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010357 token=0x6010357 RVA=0xEFEBC0");
    }

    [Token(Token = "0x6010358")]
    [Address(RVA = "0xEFEC20", Offset = "0xEFD620", VA = "0x180EFEC20")]
    public void ResetFovAdjustments(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010358 token=0x6010358 RVA=0xEFEC20");
    }

    [Token(Token = "0x6010359")]
    [Address(RVA = "0xEFEC80", Offset = "0xEFD680", VA = "0x180EFEC80")]
    public void StartFovCoroutine(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010359 token=0x6010359 RVA=0xEFEC80");
    }

    [Token(Token = "0x601035A")]
    [Address(RVA = "0xEFEE10", Offset = "0xEFD810", VA = "0x180EFEE10")]
    public void StartFovCoroutine(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601035A token=0x601035A RVA=0xEFEE10");
    }

    [Token(Token = "0x601035B")]
    [Address(RVA = "0xEFEFA0", Offset = "0xEFD9A0", VA = "0x180EFEFA0")]
    private void EnsureFovResetLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601035B token=0x601035B RVA=0xEFEFA0");
    }

    [Token(Token = "0x601035C")]
    [Address(RVA = "0xEFF0D0", Offset = "0xEFDAD0", VA = "0x180EFF0D0")]
    private void StopFovResetLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601035C token=0x601035C RVA=0xEFF0D0");
    }

    [Token(Token = "0x601035D")]
    [Address(RVA = "0xEFF230", Offset = "0xEFDC30", VA = "0x180EFF230")]
    [IteratorStateMachine(typeof(_003CFovResetLoop_003Ed__387))]
    private IEnumerator FovResetLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601035D token=0x601035D RVA=0xEFF230");
    }

    [Token(Token = "0x601035E")]
    [Address(RVA = "0xEFF2D0", Offset = "0xEFDCD0", VA = "0x180EFF2D0")]
    public void AgsCalibrate(bool calibrate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601035E token=0x601035E RVA=0xEFF2D0");
    }

    [Token(Token = "0x601035F")]
    [Address(RVA = "0xEFF540", Offset = "0xEFDF40", VA = "0x180EFF540")]
    public void UpdatePossibleTilt(float smoothedCharacterMovementSpeed, float smoothedPoseLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601035F token=0x601035F RVA=0xEFF540");
    }

    [Token(Token = "0x6010360")]
    [Address(RVA = "0xEFF640", Offset = "0xEFE040", VA = "0x180EFF640")]
    public void UpdateAimWeight(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010360 token=0x6010360 RVA=0xEFF640");
    }

    [Token(Token = "0x6010361")]
    [Address(RVA = "0xEFF740", Offset = "0xEFE140", VA = "0x180EFF740")]
    public void UpdateCurrentScopeBoneTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010361 token=0x6010361 RVA=0xEFF740");
    }

    [Token(Token = "0x6010362")]
    [Address(RVA = "0xEFF8E0", Offset = "0xEFE2E0", VA = "0x180EFF8E0")]
    public void AssignAnimatorPose(AnimatorPose animatorPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010362 token=0x6010362 RVA=0xEFF8E0");
    }

    [Token(Token = "0x6010363")]
    [Address(RVA = "0xEFFE10", Offset = "0xEFE810", VA = "0x180EFFE10")]
    public void ObservedCalibration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010363 token=0x6010363 RVA=0xEFFE10");
    }

    [Token(Token = "0x6010364")]
    [Address(RVA = "0xEFFF10", Offset = "0xEFE910", VA = "0x180EFFF10")]
    public void StartHandShake(float lackOfStamina, float fullStaminaCost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010364 token=0x6010364 RVA=0xEFFF10");
    }

    [Token(Token = "0x6010365")]
    [Address(RVA = "0xF00120", Offset = "0xEFEB20", VA = "0x180F00120")]
    [IteratorStateMachine(typeof(_003CHandShakeCoroutine_003Ed__395))]
    private IEnumerator HandShakeCoroutine(float duration, float tremorIntensity, float curveFrequency, float curveIntensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010365 token=0x6010365 RVA=0xF00120");
    }

    [Token(Token = "0x6010366")]
    [Address(RVA = "0xF00200", Offset = "0xEFEC00", VA = "0x180F00200")]
    public ProceduralWeaponAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010366 token=0x6010366 RVA=0xF00200");
    }

    [Token(Token = "0x6010367")]
    [Address(RVA = "0xF010F0", Offset = "0xEFFAF0", VA = "0x180F010F0")]
    static ProceduralWeaponAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010367 token=0x6010367 RVA=0xF010F0");
    }

    [Token(Token = "0x6010368")]
    [Address(RVA = "0xF012B0", Offset = "0xEFFCB0", VA = "0x180F012B0")]
    [CompilerGenerated]
    private float _003CUpdateWeaponVariables_003Eb__308_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010368 token=0x6010368 RVA=0xF012B0");
    }
}
