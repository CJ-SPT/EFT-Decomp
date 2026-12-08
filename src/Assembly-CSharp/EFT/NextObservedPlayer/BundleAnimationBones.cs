// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Animations;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A6E")]
public sealed class BundleAnimationBones
{
    [Serializable]
    [Token(Token = "0x2002A6F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400EA0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x6010922")]
        [Address(RVA = "0xF60E40", Offset = "0xF5F840", VA = "0x180F60E40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010922 token=0x6010922 RVA=0xF60E40");
        }

        [Token(Token = "0x6010923")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010923 token=0x6010923 RVA=0x6C2000");
        }

        [Token(Token = "0x6010924")]
        [Address(RVA = "0xF60EE0", Offset = "0xF5F8E0", VA = "0x180F60EE0")]
        internal void _003C_002Ecctor_003Eb__212_0(ObservedPlayerView observedPlayerView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010924 token=0x6010924 RVA=0xF60EE0");
        }

        [Token(Token = "0x6010925")]
        [Address(RVA = "0xF61170", Offset = "0xF5FB70", VA = "0x180F61170")]
        internal void _003C_002Ecctor_003Eb__212_1(ObservedPlayerView observedPlayerView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010925 token=0x6010925 RVA=0xF61170");
        }

        [Token(Token = "0x6010926")]
        [Address(RVA = "0xF61730", Offset = "0xF60130", VA = "0x180F61730")]
        internal void _003C_002Ecctor_003Eb__212_2(ObservedPlayerView observedPlayerView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010926 token=0x6010926 RVA=0xF61730");
        }

        [Token(Token = "0x6010927")]
        [Address(RVA = "0xF61E60", Offset = "0xF60860", VA = "0x180F61E60")]
        internal void _003C_002Ecctor_003Eb__212_3(ObservedPlayerView observedPlayerView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010927 token=0x6010927 RVA=0xF61E60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A70")]
    [CompilerGenerated]
    private struct _003CSetStationaryWeaponOnSpawn_003Ed__197 : IAsyncStateMachine
    {
        [Token(Token = "0x400EA0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EA0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EA0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Weapon weapon;

        [Token(Token = "0x400EA0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BundleAnimationBones _003C_003E4__this;

        [Token(Token = "0x400EA0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400EA10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6010928")]
        [Address(RVA = "0xF62680", Offset = "0xF61080", VA = "0x180F62680", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010928 token=0x6010928 RVA=0xF62680");
        }

        [Token(Token = "0x6010929")]
        [Address(RVA = "0xF62BD0", Offset = "0xF615D0", VA = "0x180F62BD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010929 token=0x6010929 RVA=0xF62BD0");
        }
    }

    [Token(Token = "0x400E98D")]
    private const string COMPASS_RESOURCE_PATH = "assets/content/weapons/additional_hands/item_compass.bundle";

    [Token(Token = "0x400E98E")]
    private const float RANGEFINDER_AIM_SPEED = 2f;

    [Token(Token = "0x400E98F")]
    private const float WEAPON_POS_SMOOTH_RATE = 14f;

    [Token(Token = "0x400E990")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Action<ObservedPlayerView> HandsRotationFunction;

    [Token(Token = "0x400E991")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly ObservedPlayerView _observedPlayerView;

    [Token(Token = "0x400E992")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly PlayerBones _bodyBones;

    [Token(Token = "0x400E993")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IAnimator _bodyAnimator;

    [Token(Token = "0x400E994")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly HandPoser[] _handPosers;

    [Token(Token = "0x400E995")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly LimbIK[] _limbs;

    [Token(Token = "0x400E996")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly TwistRelax[] _twistBones;

    [Token(Token = "0x400E997")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private WeaponPrefab _itemObject;

    [Token(Token = "0x400E998")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Transform[] _elbowBends;

    [Token(Token = "0x400E999")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Transform[] _markers;

    [Token(Token = "0x400E99A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Transform[] _gripReferences;

    [Token(Token = "0x400E99B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Transform[] _ikTargets;

    [Token(Token = "0x400E99C")]
    private const int CURVE_CACHE_CAPACITY = 24;

    [Token(Token = "0x400E99D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _curveCacheFrame;

    [Token(Token = "0x400E99E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private int _curveCacheCount;

    [Token(Token = "0x400E99F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly int[] _curveCacheHashes;

    [Token(Token = "0x400E9A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly float[] _curveCacheValues;

    [Token(Token = "0x400E9A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _hasAnimatorPropBones;

    [Token(Token = "0x400E9A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x89")]
    private bool _hasProp;

    [Token(Token = "0x400E9A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8A")]
    private bool _propActive;

    [Token(Token = "0x400E9A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8B")]
    private bool _compassInstantiated;

    [Token(Token = "0x400E9A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private CompassArrow _compassArrow;

    [Token(Token = "0x400E9A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Transform _propBone;

    [Token(Token = "0x400E9A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private ContainerCollectionView _containerCollectionView;

    [Token(Token = "0x400E9A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private float _utilityLayerWeight;

    [Token(Token = "0x400E9A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private float _leftStanceLayerWeight;

    [Token(Token = "0x400E9AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private ObservedPlayerLeftStanceController _leftStanceController;

    [Token(Token = "0x400E9AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _hasWeaponRotationSample;

    [Token(Token = "0x400E9AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private StationaryWeapon _stationaryWeapon;

    [Token(Token = "0x400E9AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private bool _canUpdateStationaryWeapon;

    [Token(Token = "0x400E9AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Transform[] _animatorPropTransforms;

    [Token(Token = "0x400E9AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Transform[] _propTransforms;

    [Token(Token = "0x400E9B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private TransformLinks _handsHierarchy;

    [Token(Token = "0x400E9B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private GameObject CameraContainer__BackingField;

    [Token(Token = "0x400E9B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private readonly CameraContainerRotator _btrCameraContainerRotator;

    [Token(Token = "0x400E9B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private readonly BtrSideRotator _btrSideRotator;

    [Token(Token = "0x400E9B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly InvalidCustomRotator _invalidBtrCameraRotator;

    [Token(Token = "0x400E9B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private ICustomRotator _btrCameraRotator;

    [Token(Token = "0x400E9B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private EPlayerBtrState _btrCameraRotatorState;

    [Token(Token = "0x400E9B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private ProceduralWeaponAnimation ProceduralWeaponAnimation__BackingField;

    [Token(Token = "0x400E9B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Transform _vestMarker;

    [Token(Token = "0x400E9B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Vector2 UtilityLayerRange;

    [Token(Token = "0x400E9BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private float UtilityLayerLerpSpeed;

    [Token(Token = "0x400E9BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    private float _lsLayerLerpSpeed;

    [Token(Token = "0x400E9BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private bool HaveStationalWeapon__BackingField;

    [Token(Token = "0x400E9BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private IAnimator _underbarrelFastAnimator;

    [Token(Token = "0x400E9BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private bool _needUseHandBone;

    [Token(Token = "0x400E9BF")]
    private const int SCENE_IK_MAX_PLAYERS = 255;

    [Token(Token = "0x400E9C0")]
    private const int SCENE_IK_LIMBS_PER_PLAYER = 2;

    [Token(Token = "0x400E9C1")]
    private const int SCENE_IK_MAX_ENTRIES = 510;

    [Token(Token = "0x400E9C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static NativeArray<float3> _sceneIkMarkerPositions;

    [Token(Token = "0x400E9C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static NativeArray<quaternion> _sceneIkMarkerRotations;

    [Token(Token = "0x400E9C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static NativeArray<float3> _sceneIkGripReferencePositions;

    [Token(Token = "0x400E9C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static NativeArray<float3> _sceneIkTargetPositions;

    [Token(Token = "0x400E9C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private static NativeArray<quaternion> _sceneIkTargetRotations;

    [Token(Token = "0x400E9C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private static NativeArray<byte> _sceneIkMarkerValid;

    [Token(Token = "0x400E9C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private static NativeArray<byte> _sceneIkGripReferenceValid;

    [Token(Token = "0x400E9C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private static NativeArray<byte> _sceneIkTargetValid;

    [Token(Token = "0x400E9CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private static NativeArray<byte> _sceneIkLimbActive;

    [Token(Token = "0x400E9CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private static NativeArray<float> _sceneIkDistanceToCamera;

    [Token(Token = "0x400E9CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private static NativeArray<byte> _sceneIkInteractionValid;

    [Token(Token = "0x400E9CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private static NativeArray<float3> _sceneIkInteractionTargetPosition;

    [Token(Token = "0x400E9CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private static NativeArray<quaternion> _sceneIkInteractionTargetRotation;

    [Token(Token = "0x400E9CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private static NativeArray<float> _sceneIkInteractionBlend;

    [Token(Token = "0x400E9D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private static NativeArray<float3> _sceneIkResultPositions;

    [Token(Token = "0x400E9D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private static NativeArray<quaternion> _sceneIkResultRotations;

    [Token(Token = "0x400E9D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private static NativeArray<float> _sceneIkResultGripWeights;

    [Token(Token = "0x400E9D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private static NativeArray<byte> _sceneIkShouldSetGripWeight;

    [Token(Token = "0x400E9D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private static NativeArray<byte> _sceneIkResultValid;

    [Token(Token = "0x400E9D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private static NativeArray<byte> _sceneIkUseParallelLimbSolver;

    [Token(Token = "0x400E9D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private static NativeArray<float3> _sceneIkBone1Positions;

    [Token(Token = "0x400E9D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private static NativeArray<float3> _sceneIkBone2Positions;

    [Token(Token = "0x400E9D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private static NativeArray<float3> _sceneIkBone3Positions;

    [Token(Token = "0x400E9D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private static NativeArray<quaternion> _sceneIkBone1Rotations;

    [Token(Token = "0x400E9DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private static NativeArray<quaternion> _sceneIkBone2Rotations;

    [Token(Token = "0x400E9DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private static NativeArray<quaternion> _sceneIkBone3Rotations;

    [Token(Token = "0x400E9DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private static NativeArray<quaternion> _sceneIkBone1TargetToLocal;

    [Token(Token = "0x400E9DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private static NativeArray<quaternion> _sceneIkBone2TargetToLocal;

    [Token(Token = "0x400E9DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private static NativeArray<float3> _sceneIkBone1DefaultLocalBendNormals;

    [Token(Token = "0x400E9DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private static NativeArray<float3> _sceneIkBone2DefaultLocalBendNormals;

    [Token(Token = "0x400E9E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private static NativeArray<float3> _sceneIkSolverBendNormals;

    [Token(Token = "0x400E9E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private static NativeArray<float> _sceneIkSolverMaintainRotationWeights;

    [Token(Token = "0x400E9E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private static NativeArray<quaternion> _sceneIkSolverMaintainRotationReferences;

    [Token(Token = "0x400E9E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private static NativeArray<float> _sceneIkSolverIkPositionWeights;

    [Token(Token = "0x400E9E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private static NativeArray<float> _sceneIkSolverIkRotationWeights;

    [Token(Token = "0x400E9E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private static NativeArray<byte> _sceneIkSolverDirectHierarchy;

    [Token(Token = "0x400E9E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private static NativeArray<byte> _sceneIkBone2ChildOfBone1;

    [Token(Token = "0x400E9E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private static NativeArray<byte> _sceneIkBone3ChildOfBone1;

    [Token(Token = "0x400E9E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    private static NativeArray<byte> _sceneIkBone3ChildOfBone2;

    [Token(Token = "0x400E9E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private static NativeArray<quaternion> _sceneIkSolvedBone1Rotations;

    [Token(Token = "0x400E9EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    private static NativeArray<quaternion> _sceneIkSolvedBone2Rotations;

    [Token(Token = "0x400E9EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    private static NativeArray<quaternion> _sceneIkSolvedBone3Rotations;

    [Token(Token = "0x400E9EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    private static NativeArray<byte> _sceneIkSolvedValid;

    [Token(Token = "0x400E9ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    private static NativeArray<quaternion> _sceneIkApplyRotations1;

    [Token(Token = "0x400E9EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    private static NativeArray<quaternion> _sceneIkApplyRotations2;

    [Token(Token = "0x400E9EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    private static NativeArray<quaternion> _sceneIkApplyRotations3;

    [Token(Token = "0x400E9F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    private static TransformAccessArray _sceneIkApplyTransforms1;

    [Token(Token = "0x400E9F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    private static TransformAccessArray _sceneIkApplyTransforms2;

    [Token(Token = "0x400E9F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    private static TransformAccessArray _sceneIkApplyTransforms3;

    [Token(Token = "0x400E9F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    private static readonly Transform[] _sceneIkBone1Transforms;

    [Token(Token = "0x400E9F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    private static readonly Transform[] _sceneIkBone2Transforms;

    [Token(Token = "0x400E9F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    private static readonly Transform[] _sceneIkBone3Transforms;

    [Token(Token = "0x400E9F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    private static readonly int[] _sceneIkApplyEntryIndices;

    [Token(Token = "0x400E9F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    private static readonly BundleAnimationBones[] _sceneIkBundles;

    [Token(Token = "0x400E9F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x320")]
    private static int _sceneIkBundleCount;

    [Token(Token = "0x400E9F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x324")]
    private static int _sceneIkUsers;

    [Token(Token = "0x400E9FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    private static bool _sceneIkInitialized;

    [Token(Token = "0x400E9FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private float _firstPersonRightHand;

    [Token(Token = "0x400E9FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private float _firstPersonLeftHand;

    [Token(Token = "0x400E9FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    private float _thirdPersonWeaponRootAuthority;

    [Token(Token = "0x400E9FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private float _manualDistance;

    [Token(Token = "0x400E9FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private int _sceneIkBatchIndex;

    [Token(Token = "0x400EA00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private float _shoulderVel;

    [Token(Token = "0x400EA01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x164")]
    private float _smoothLW;

    [Token(Token = "0x400EA02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private GripPose LeftHandInteractionTarget;

    [Token(Token = "0x400EA03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private readonly Player.BetterValueBlender ThirdIkWeight;

    [Token(Token = "0x400EA04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x330")]
    public static Action<ObservedPlayerView> DefaultRotationFunction;

    [Token(Token = "0x400EA05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    public static Action<ObservedPlayerView> UtesRotationFunction;

    [Token(Token = "0x400EA06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    public static Action<ObservedPlayerView> AGSRotationFunction;

    [Token(Token = "0x400EA07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Vector3 _weaponMountingPos;

    [Token(Token = "0x400EA08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x348")]
    public static Action<ObservedPlayerView> MountingRotationFunction;

    [Token(Token = "0x400EA09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private GameObject _itemInHands;

    [Token(Token = "0x17002810")]
    private BifacialTransform BodyTransform
    {
        [Token(Token = "0x60108D5")]
        [Address(RVA = "0xF50AD0", Offset = "0xF4F4D0", VA = "0x180F50AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108D5 token=0x60108D5 RVA=0xF50AD0"); }
    }

    [Token(Token = "0x17002811")]
    private GameObject CameraContainer
    {
        [Token(Token = "0x60108D6")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060108D6 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CameraContainer__BackingField;
        }
        [Token(Token = "0x60108D7")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108D7 token=0x60108D7 RVA=0x722ED0"); }
    }

    [Token(Token = "0x17002812")]
    public HandPoser[] HandPosers
    {
        [Token(Token = "0x60108D8")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060108D8 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handPosers;
        }
    }

    [Token(Token = "0x17002813")]
    public ProceduralWeaponAnimation ProceduralWeaponAnimation
    {
        [Token(Token = "0x60108D9")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060108D9 nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProceduralWeaponAnimation__BackingField;
        }
        [Token(Token = "0x60108DA")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108DA token=0x60108DA RVA=0x723150"); }
    }

    [Token(Token = "0x17002814")]
    public TransformLinks HandsHierarchy
    {
        [Token(Token = "0x60108DB")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        get
        {
            // Reimplemented token=0x060108DB nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsHierarchy;
        }
    }

    [Token(Token = "0x17002815")]
    public StationaryWeapon StationaryWeapon
    {
        [Token(Token = "0x60108DC")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get
        {
            // Reimplemented token=0x060108DC nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stationaryWeapon;
        }
    }

    [Token(Token = "0x17002816")]
    public ObservedPlayerLeftStanceController LeftStanceController
    {
        [Token(Token = "0x60108DD")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x060108DD nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leftStanceController;
        }
    }

    [Token(Token = "0x17002817")]
    public Transform[] HandMarkers
    {
        [Token(Token = "0x60108DE")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060108DE nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._markers;
        }
    }

    [Token(Token = "0x17002818")]
    public bool HaveStationalWeapon
    {
        [Token(Token = "0x60108DF")]
        [Address(RVA = "0xD330F0", Offset = "0xD31AF0", VA = "0x180D330F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060108DF nativeRVA=0xD330F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveStationalWeapon__BackingField;
        }
        [Token(Token = "0x60108E0")]
        [Address(RVA = "0xD33100", Offset = "0xD31B00", VA = "0x180D33100")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060108E0 nativeRVA=0xD33100.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveStationalWeapon__BackingField = value;
        }
    }

    [Token(Token = "0x17002819")]
    public IAnimator BodyAnimator
    {
        [Token(Token = "0x60108E1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060108E1 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bodyAnimator;
        }
    }

    [Token(Token = "0x1700281A")]
    public IAnimator UnderbarrelWeaponArmsAnimator
    {
        [Token(Token = "0x60108E2")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        get
        {
            // Reimplemented token=0x060108E2 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underbarrelFastAnimator;
        }
    }

    [Token(Token = "0x60108E3")]
    [Address(RVA = "0xF50AF0", Offset = "0xF4F4F0", VA = "0x180F50AF0")]
    public BundleAnimationBones(PlayerBones bodyBones, IAnimator bodyAnimator, ObservedPlayerView observedPlayerView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E3 token=0x60108E3 RVA=0xF50AF0");
    }

    [Token(Token = "0x60108E4")]
    [Address(RVA = "0xF51510", Offset = "0xF4FF10", VA = "0x180F51510")]
    private static void EnsureSceneIkData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E4 token=0x60108E4 RVA=0xF51510");
    }

    [Token(Token = "0x60108E5")]
    [Address(RVA = "0xF525F0", Offset = "0xF50FF0", VA = "0x180F525F0")]
    private static void DisposeSceneIkData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E5 token=0x60108E5 RVA=0xF525F0");
    }

    [Token(Token = "0x60108E6")]
    [Address(RVA = "0xF52F80", Offset = "0xF51980", VA = "0x180F52F80")]
    public static void BeginSceneIkBatchFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E6 token=0x60108E6 RVA=0xF52F80");
    }

    [Token(Token = "0x60108E7")]
    [Address(RVA = "0xF53100", Offset = "0xF51B00", VA = "0x180F53100")]
    public void UpdatePersonGrip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E7 token=0x60108E7 RVA=0xF53100");
    }

    [Token(Token = "0x60108E8")]
    [Address(RVA = "0xF539E0", Offset = "0xF523E0", VA = "0x180F539E0")]
    public void UpdateSpectatingState(bool isSpectateTarget, bool isAlive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E8 token=0x60108E8 RVA=0xF539E0");
    }

    [Token(Token = "0x60108E9")]
    [Address(RVA = "0xF53BA0", Offset = "0xF525A0", VA = "0x180F53BA0")]
    public void Apply(ObservedPlayerMovementModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108E9 token=0x60108E9 RVA=0xF53BA0");
    }

    [Token(Token = "0x60108EA")]
    [Address(RVA = "0xF53DF0", Offset = "0xF527F0", VA = "0x180F53DF0")]
    public void ChangeHandsItem(WeaponPrefab itemObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108EA token=0x60108EA RVA=0xF53DF0");
    }

    [Token(Token = "0x60108EB")]
    [Address(RVA = "0xF546A0", Offset = "0xF530A0", VA = "0x180F546A0")]
    public void ManualUpdatePreIk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108EB token=0x60108EB RVA=0xF546A0");
    }

    [Token(Token = "0x60108EC")]
    [Address(RVA = "0xF55620", Offset = "0xF54020", VA = "0x180F55620")]
    public void ManualUpdatePostIk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108EC token=0x60108EC RVA=0xF55620");
    }

    [Token(Token = "0x60108ED")]
    [Address(RVA = "0xF55770", Offset = "0xF54170", VA = "0x180F55770")]
    public void CulledUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108ED token=0x60108ED RVA=0xF55770");
    }

    [Token(Token = "0x60108EE")]
    [Address(RVA = "0xF564C0", Offset = "0xF54EC0", VA = "0x180F564C0")]
    public void ShiftWeaponRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108EE token=0x60108EE RVA=0xF564C0");
    }

    [Token(Token = "0x60108EF")]
    [Address(RVA = "0xF56580", Offset = "0xF54F80", VA = "0x180F56580")]
    public void ShiftWeaponRoot(Transform targetTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108EF token=0x60108EF RVA=0xF56580");
    }

    [Token(Token = "0x60108F0")]
    [Address(RVA = "0xF56790", Offset = "0xF55190", VA = "0x180F56790")]
    private void LookHandsRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F0 token=0x60108F0 RVA=0xF56790");
    }

    [Token(Token = "0x60108F1")]
    [Address(RVA = "0xF56B10", Offset = "0xF55510", VA = "0x180F56B10")]
    private Quaternion GetCameraContainerRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F1 token=0x60108F1 RVA=0xF56B10");
    }

    [Token(Token = "0x60108F2")]
    [Address(RVA = "0xF56D70", Offset = "0xF55770", VA = "0x180F56D70")]
    private bool IsBtrCameraRotatorState(EPlayerBtrState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F2 token=0x60108F2 RVA=0xF56D70");
    }

    [Token(Token = "0x60108F3")]
    [Address(RVA = "0xF56D90", Offset = "0xF55790", VA = "0x180F56D90")]
    private void SyncBtrCameraRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F3 token=0x60108F3 RVA=0xF56D90");
    }

    [Token(Token = "0x60108F4")]
    [Address(RVA = "0xF56FC0", Offset = "0xF559C0", VA = "0x180F56FC0")]
    private void ResetBtrCameraRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F4 token=0x60108F4 RVA=0xF56FC0");
    }

    [Token(Token = "0x60108F5")]
    [Address(RVA = "0xF57030", Offset = "0xF55A30", VA = "0x180F57030")]
    public void ApplyBtrExitLook(Vector3 start, Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F5 token=0x60108F5 RVA=0xF57030");
    }

    [Token(Token = "0x60108F6")]
    [Address(RVA = "0xF57490", Offset = "0xF55E90", VA = "0x180F57490")]
    public void Shoot(Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F6 token=0x60108F6 RVA=0xF57490");
    }

    [Token(Token = "0x60108F7")]
    [Address(RVA = "0xF57520", Offset = "0xF55F20", VA = "0x180F57520")]
    private float GetCurveValue(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F7 token=0x60108F7 RVA=0xF57520");
    }

    [Token(Token = "0x60108F8")]
    [Address(RVA = "0xF576E0", Offset = "0xF560E0", VA = "0x180F576E0")]
    private void SetVestMarker(TransformLinks links)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F8 token=0x60108F8 RVA=0xF576E0");
    }

    [Token(Token = "0x60108F9")]
    [Address(RVA = "0xF57780", Offset = "0xF56180", VA = "0x180F57780")]
    public void MouseLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108F9 token=0x60108F9 RVA=0xF57780");
    }

    [Token(Token = "0x60108FA")]
    [Address(RVA = "0xF577B0", Offset = "0xF561B0", VA = "0x180F577B0")]
    public void InitHandsContainer(bool weaponInHands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108FA token=0x60108FA RVA=0xF577B0");
    }

    [Token(Token = "0x60108FB")]
    [Address(RVA = "0xF57B70", Offset = "0xF56570", VA = "0x180F57B70")]
    public void UpdateUnderbarrelBones(bool launcherEnable, WeaponPrefab weaponPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108FB token=0x60108FB RVA=0xF57B70");
    }

    [Token(Token = "0x60108FC")]
    [Address(RVA = "0xF57D10", Offset = "0xF56710", VA = "0x180F57D10")]
    public void UpdateBonesOnWeaponChange(TransformLinks links)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108FC token=0x60108FC RVA=0xF57D10");
    }

    [Token(Token = "0x60108FD")]
    [Address(RVA = "0xF58130", Offset = "0xF56B30", VA = "0x180F58130")]
    public void InitPlayerControllerVariables()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108FD token=0x60108FD RVA=0xF58130");
    }

    [Token(Token = "0x60108FE")]
    [Address(RVA = "0xF58250", Offset = "0xF56C50", VA = "0x180F58250")]
    public void InitLeftStanceController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108FE token=0x60108FE RVA=0xF58250");
    }

    [Token(Token = "0x60108FF")]
    [Address(RVA = "0xF583C0", Offset = "0xF56DC0", VA = "0x180F583C0")]
    private Vector3 SoftenObservedWeaponPositionalRecoil(Vector3 weaponRootLocalPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108FF token=0x60108FF RVA=0xF583C0");
    }

    [Token(Token = "0x6010900")]
    [Address(RVA = "0xF585E0", Offset = "0xF56FE0", VA = "0x180F585E0")]
    private void ApplyTorsoReactionWeaponCounterRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010900 token=0x6010900 RVA=0xF585E0");
    }

    [Token(Token = "0x6010901")]
    [Address(RVA = "0xF58C60", Offset = "0xF57660", VA = "0x180F58C60")]
    private void AdjustElbows(float curveWeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010901 token=0x6010901 RVA=0xF58C60");
    }

    [Token(Token = "0x6010902")]
    [Address(RVA = "0xF59610", Offset = "0xF58010", VA = "0x180F59610")]
    private void RegisterSceneIkInput(float distance2Camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010902 token=0x6010902 RVA=0xF59610");
    }

    [Token(Token = "0x6010903")]
    [Address(RVA = "0xF5A2A0", Offset = "0xF58CA0", VA = "0x180F5A2A0")]
    public static void ExecuteSceneIkBatchFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010903 token=0x6010903 RVA=0xF5A2A0");
    }

    [Token(Token = "0x6010904")]
    [Address(RVA = "0xF5AB40", Offset = "0xF59540", VA = "0x180F5AB40")]
    private static void PrepareSceneIkLimbSolveInput(int entryCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010904 token=0x6010904 RVA=0xF5AB40");
    }

    [Token(Token = "0x6010905")]
    [Address(RVA = "0xF5AC00", Offset = "0xF59600", VA = "0x180F5AC00")]
    private void PrepareSceneIkLimbSolveInput(int entryIndex, int limbIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010905 token=0x6010905 RVA=0xF5AC00");
    }

    [Token(Token = "0x6010906")]
    [Address(RVA = "0xF5BD70", Offset = "0xF5A770", VA = "0x180F5BD70")]
    private void ApplySceneIkResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010906 token=0x6010906 RVA=0xF5BD70");
    }

    [Token(Token = "0x6010907")]
    [Address(RVA = "0xF5BFF0", Offset = "0xF5A9F0", VA = "0x180F5BFF0")]
    private void IkApply(float d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010907 token=0x6010907 RVA=0xF5BFF0");
    }

    [Token(Token = "0x6010908")]
    [Address(RVA = "0xF5C0E0", Offset = "0xF5AAE0", VA = "0x180F5C0E0")]
    public void CreateCompass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010908 token=0x6010908 RVA=0xF5C0E0");
    }

    [Token(Token = "0x6010909")]
    [Address(RVA = "0xF5C400", Offset = "0xF5AE00", VA = "0x180F5C400")]
    private void UpdateCompassController(GameObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010909 token=0x6010909 RVA=0xF5C400");
    }

    [Token(Token = "0x601090A")]
    [Address(RVA = "0xF5C910", Offset = "0xF5B310", VA = "0x180F5C910")]
    public void SetPropVisibility(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601090A token=0x601090A RVA=0xF5C910");
    }

    [Token(Token = "0x601090B")]
    [Address(RVA = "0xF5CC30", Offset = "0xF5B630", VA = "0x180F5CC30")]
    public void PropUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601090B token=0x601090B RVA=0xF5CC30");
    }

    [Token(Token = "0x601090C")]
    [Address(RVA = "0xF5D740", Offset = "0xF5C140", VA = "0x180F5D740")]
    private void PlayerAnimStateChanged(EPlayerState previousState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601090C token=0x601090C RVA=0xF5D740");
    }

    [Token(Token = "0x601090D")]
    [Address(RVA = "0xF5D7E0", Offset = "0xF5C1E0", VA = "0x180F5D7E0")]
    public void SpawnInHands(Item item, string parentBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601090D token=0x601090D RVA=0xF5D7E0");
    }

    [Token(Token = "0x601090E")]
    [Address(RVA = "0xF5E470", Offset = "0xF5CE70", VA = "0x180F5E470")]
    public void UnspawnInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601090E token=0x601090E RVA=0xF5E470");
    }

    [Token(Token = "0x601090F")]
    [Address(RVA = "0xF5E5D0", Offset = "0xF5CFD0", VA = "0x180F5E5D0")]
    private void EnterToStationaryWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601090F token=0x601090F RVA=0xF5E5D0");
    }

    [Token(Token = "0x6010910")]
    [Address(RVA = "0xF5E850", Offset = "0xF5D250", VA = "0x180F5E850")]
    public void ExitFromStationaryWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010910 token=0x6010910 RVA=0xF5E850");
    }

    [Token(Token = "0x6010911")]
    [Address(RVA = "0xF5EA80", Offset = "0xF5D480", VA = "0x180F5EA80")]
    public void UpdateStationaryWeaponPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010911 token=0x6010911 RVA=0xF5EA80");
    }

    [Token(Token = "0x6010912")]
    [Address(RVA = "0xF5EC80", Offset = "0xF5D680", VA = "0x180F5EC80")]
    [AsyncStateMachine(typeof(_003CSetStationaryWeaponOnSpawn_003Ed__197))]
    public Task SetStationaryWeaponOnSpawn(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010912 token=0x6010912 RVA=0xF5EC80");
    }

    [Token(Token = "0x6010913")]
    [Address(RVA = "0xF5EE90", Offset = "0xF5D890", VA = "0x180F5EE90")]
    public void SetStationaryWeapon(SetStationaryWeaponCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010913 token=0x6010913 RVA=0xF5EE90");
    }

    [Token(Token = "0x6010914")]
    [Address(RVA = "0xF5F3F0", Offset = "0xF5DDF0", VA = "0x180F5F3F0")]
    private static Slot FindSlotByFullId(Weapon weapon, string fullId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010914 token=0x6010914 RVA=0xF5F3F0");
    }

    [Token(Token = "0x6010915")]
    [Address(RVA = "0xF5F5E0", Offset = "0xF5DFE0", VA = "0x180F5F5E0")]
    public void EnterMountingState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010915 token=0x6010915 RVA=0xF5F5E0");
    }

    [Token(Token = "0x6010916")]
    [Address(RVA = "0xF5F690", Offset = "0xF5E090", VA = "0x180F5F690")]
    public void ExitMountingState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010916 token=0x6010916 RVA=0xF5F690");
    }

    [Token(Token = "0x6010917")]
    [Address(RVA = "0xF5F740", Offset = "0xF5E140", VA = "0x180F5F740")]
    public void ApplyDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010917 token=0x6010917 RVA=0xF5F740");
    }

    [Token(Token = "0x6010918")]
    [Address(RVA = "0xF5F820", Offset = "0xF5E220", VA = "0x180F5F820")]
    public void SetIKInteract(GripPose grip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010918 token=0x6010918 RVA=0xF5F820");
    }

    [Token(Token = "0x6010919")]
    [Address(RVA = "0xF5F8F0", Offset = "0xF5E2F0", VA = "0x180F5F8F0")]
    public void UpdateIKInteract(float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010919 token=0x6010919 RVA=0xF5F8F0");
    }

    [Token(Token = "0x601091A")]
    [Address(RVA = "0xF5F920", Offset = "0xF5E320", VA = "0x180F5F920")]
    public void ClearIKInteract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601091A token=0x601091A RVA=0xF5F920");
    }

    [Token(Token = "0x601091B")]
    [Address(RVA = "0xF5F9E0", Offset = "0xF5E3E0", VA = "0x180F5F9E0")]
    private void ChangeHandsItemWithStationaryWeapon((Item, WeaponPrefab) prevState, (Item, WeaponPrefab) newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601091B token=0x601091B RVA=0xF5F9E0");
    }

    [Token(Token = "0x601091C")]
    [Address(RVA = "0xF5FBB0", Offset = "0xF5E5B0", VA = "0x180F5FBB0")]
    public void StationaryWeaponFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601091C token=0x601091C RVA=0xF5FBB0");
    }

    [Token(Token = "0x601091D")]
    [Address(RVA = "0xF5FCA0", Offset = "0xF5E6A0", VA = "0x180F5FCA0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601091D token=0x601091D RVA=0xF5FCA0");
    }

    [Token(Token = "0x601091E")]
    [Address(RVA = "0xF5FE60", Offset = "0xF5E860", VA = "0x180F5FE60")]
    public void SetAnimatorLeftStanceToCacheValueInIdleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601091E token=0x601091E RVA=0xF5FE60");
    }

    [Token(Token = "0x601091F")]
    [Address(RVA = "0xF5FEC0", Offset = "0xF5E8C0", VA = "0x180F5FEC0")]
    private void ForceAnimatorLeftStance(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601091F token=0x601091F RVA=0xF5FEC0");
    }

    [Token(Token = "0x6010920")]
    [Address(RVA = "0xF5FF80", Offset = "0xF5E980", VA = "0x180F5FF80")]
    private void AdjustUtilityLayerWeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010920 token=0x6010920 RVA=0xF5FF80");
    }

    [Token(Token = "0x6010921")]
    [Address(RVA = "0xF60410", Offset = "0xF5EE10", VA = "0x180F60410")]
    static BundleAnimationBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010921 token=0x6010921 RVA=0xF60410");
    }
}
