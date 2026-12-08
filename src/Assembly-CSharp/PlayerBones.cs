// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.WeaponMounting;
using FastAnimatorSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000940")]
public class PlayerBones : MonoBehaviour
{
    [Token(Token = "0x2000941")]
    public struct TransitStruct
    {
        [Token(Token = "0x4003698")]
        [FieldOffset(Offset = "0x0")]
        public ETransitionType type;

        [Token(Token = "0x4003699")]
        [FieldOffset(Offset = "0x8")]
        public AnimationCurve c;

        [Token(Token = "0x400369A")]
        [FieldOffset(Offset = "0x10")]
        public bool executed;
    }

    [Token(Token = "0x2000942")]
    public enum ETransitionType
    {
        [Token(Token = "0x400369C")]
        In,

        [Token(Token = "0x400369D")]
        Out,

        [Token(Token = "0x400369E")]
        None,
    }

    [Token(Token = "0x4003647")]
    [FieldOffset(Offset = "0x20")]
    public Player Player;

    [Token(Token = "0x4003648")]
    [FieldOffset(Offset = "0x28")]
    public PlayableAnimator PlayableAnimator;

    [Token(Token = "0x4003649")]
    [FieldOffset(Offset = "0x30")]
    public WeaponMountingView weaponMountingView;

    [Token(Token = "0x400364A")]
    [FieldOffset(Offset = "0x38")]
    public bool IsObservedPlayer;

    [Token(Token = "0x400364B")]
    [FieldOffset(Offset = "0x40")]
    public Transform Weapon_Root_Third;

    [Token(Token = "0x400364C")]
    [FieldOffset(Offset = "0x48")]
    public Transform Weapon_Root_Anim;

    [Token(Token = "0x400364D")]
    [FieldOffset(Offset = "0x50")]
    public Transform Neck;

    [Token(Token = "0x400364E")]
    [FieldOffset(Offset = "0x58")]
    public Transform Weapon_reference_point;

    [Token(Token = "0x400364F")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 R_Neck;

    [Token(Token = "0x4003650")]
    [FieldOffset(Offset = "0x6C")]
    public Vector3 R_Head;

    [Token(Token = "0x4003651")]
    [FieldOffset(Offset = "0x78")]
    public Vector3 R_Neck_LeftStance;

    [Token(Token = "0x4003652")]
    [FieldOffset(Offset = "0x84")]
    public Vector3 R_Head_LeftStance;

    [Token(Token = "0x4003653")]
    [FieldOffset(Offset = "0x90")]
    public Transform[] Shoulders;

    [Token(Token = "0x4003654")]
    [FieldOffset(Offset = "0x98")]
    public Transform[] Shoulders_Anim;

    [Token(Token = "0x4003655")]
    [FieldOffset(Offset = "0xA0")]
    public Transform[] Upperarms;

    [Token(Token = "0x4003656")]
    [FieldOffset(Offset = "0xA8")]
    public Transform[] Forearms;

    [Token(Token = "0x4003657")]
    [FieldOffset(Offset = "0xB0")]
    public Transform LeftPalm;

    [Token(Token = "0x4003658")]
    [FieldOffset(Offset = "0xB8")]
    public Transform RightPalm;

    [Token(Token = "0x4003659")]
    [FieldOffset(Offset = "0xC0")]
    public Transform LootRaycastOrigin;

    [Token(Token = "0x400365A")]
    [FieldOffset(Offset = "0xC8")]
    public Transform RootJoint;

    [Token(Token = "0x400365B")]
    [FieldOffset(Offset = "0xD0")]
    public Transform VaultingGridRoot;

    [Token(Token = "0x400365C")]
    [FieldOffset(Offset = "0xD8")]
    public Transform WeaponMeleeRoot;

    [Token(Token = "0x400365D")]
    [FieldOffset(Offset = "0xE0")]
    public Transform WeaponPistolRoot;

    [Token(Token = "0x400365E")]
    [FieldOffset(Offset = "0xE8")]
    public Transform WeaponRifleRoot;

    [Token(Token = "0x400365F")]
    [FieldOffset(Offset = "0xF0")]
    public Transform HolsterPrimary;

    [Token(Token = "0x4003660")]
    [FieldOffset(Offset = "0xF8")]
    public Transform HolsterPrimaryAlternative;

    [Token(Token = "0x4003661")]
    [FieldOffset(Offset = "0x100")]
    public Transform HolsterSecondary;

    [Token(Token = "0x4003662")]
    [FieldOffset(Offset = "0x108")]
    public Transform HolsterSecondaryAlternative;

    [Token(Token = "0x4003663")]
    [FieldOffset(Offset = "0x110")]
    public Transform ScabbardTagillaMelee;

    [Token(Token = "0x4003664")]
    [FieldOffset(Offset = "0x118")]
    public Transform HolsterPistol;

    [Token(Token = "0x4003665")]
    [FieldOffset(Offset = "0x120")]
    public Transform LeftLegHolsterPistol;

    [Token(Token = "0x4003666")]
    [FieldOffset(Offset = "0x128")]
    public Transform[] BendGoals;

    [Token(Token = "0x4003667")]
    [FieldOffset(Offset = "0x130")]
    public Transform KickingFoot;

    [Token(Token = "0x4003668")]
    [FieldOffset(Offset = "0x138")]
    public Transform[] FovSpecialTransforms;

    [Token(Token = "0x4003669")]
    [FieldOffset(Offset = "0x140")]
    public BifacialTransform WeaponRoot;

    [Token(Token = "0x400366A")]
    [FieldOffset(Offset = "0x148")]
    public BifacialTransform Ribcage;

    [Token(Token = "0x400366B")]
    [FieldOffset(Offset = "0x150")]
    public BifacialTransform Head;

    [Token(Token = "0x400366C")]
    [FieldOffset(Offset = "0x158")]
    public BifacialTransform LeftShoulder;

    [Token(Token = "0x400366D")]
    [FieldOffset(Offset = "0x160")]
    public BifacialTransform RightShoulder;

    [Token(Token = "0x400366E")]
    [FieldOffset(Offset = "0x168")]
    public BifacialTransform LeftThigh2;

    [Token(Token = "0x400366F")]
    [FieldOffset(Offset = "0x170")]
    public BifacialTransform RightThigh2;

    [Token(Token = "0x4003670")]
    [FieldOffset(Offset = "0x178")]
    public BifacialTransform BodyTransform;

    [Token(Token = "0x4003671")]
    [FieldOffset(Offset = "0x180")]
    public BifacialTransform AnimatedTransform;

    [Token(Token = "0x4003672")]
    [FieldOffset(Offset = "0x188")]
    public BifacialTransform Pelvis;

    [Token(Token = "0x4003673")]
    [FieldOffset(Offset = "0x190")]
    public BifacialTransform LeftThigh1;

    [Token(Token = "0x4003674")]
    [FieldOffset(Offset = "0x198")]
    public BifacialTransform RightThigh1;

    [Token(Token = "0x4003675")]
    [FieldOffset(Offset = "0x1A0")]
    public BifacialTransform Spine3;

    [Token(Token = "0x4003676")]
    [FieldOffset(Offset = "0x1A8")]
    public Vector3 Offset;

    [Token(Token = "0x4003677")]
    [FieldOffset(Offset = "0x1B4")]
    public Quaternion DeltaRotation;

    [Token(Token = "0x4003678")]
    [FieldOffset(Offset = "0x1C8")]
    public BodyPartCollider LeftHandCollider;

    [Token(Token = "0x4003679")]
    [FieldOffset(Offset = "0x1D0")]
    [HideInInspector]
    public BifacialTransform Fireport;

    [Token(Token = "0x400367A")]
    [FieldOffset(Offset = "0x1D8")]
    public BifacialTransform LeftMultiBarrelFireport;

    [Token(Token = "0x400367B")]
    [FieldOffset(Offset = "0x1E0")]
    public BifacialTransform RightMultiBarrelFireport;

    [Token(Token = "0x400367C")]
    [FieldOffset(Offset = "0x1E8")]
    public BifacialTransform[] MultiBarrelsFireports;

    [Token(Token = "0x400367D")]
    [FieldOffset(Offset = "0x1F0")]
    public readonly Dictionary<PlayerBoneType, BifacialTransform> BifacialTransforms;

    [Token(Token = "0x400367E")]
    [FieldOffset(Offset = "0x1F8")]
    public readonly Dictionary<EBodyPartColliderType, BodyPartCollider> BodyPartCollidersDictionary;

    [Token(Token = "0x400367F")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Dictionary<EBodyPartColliderType, EBodyPart> BodyPartCollidersStaticMap;

    [Token(Token = "0x4003680")]
    [FieldOffset(Offset = "0x200")]
    public readonly Dictionary<EArmorPlateCollider, ArmorPlateCollider> ArmorPlateCollidersDict;

    [Token(Token = "0x4003681")]
    [FieldOffset(Offset = "0x208")]
    public Collider[] ArmorColliders;

    [Token(Token = "0x4003682")]
    [FieldOffset(Offset = "0x210")]
    public BodyPartCollider[] BodyPartColliders;

    [Token(Token = "0x4003683")]
    [FieldOffset(Offset = "0x218")]
    public ArmorPlateCollider[] ArmorPlateColliders;

    [Token(Token = "0x4003684")]
    [FieldOffset(Offset = "0x220")]
    public Collider HeadCameraCollider;

    [Token(Token = "0x4003685")]
    [FieldOffset(Offset = "0x228")]
    public readonly HashSet<Collider> BodyPartCollidersHashSet;

    [Token(Token = "0x4003686")]
    [FieldOffset(Offset = "0x230")]
    private AnimationCurve _transitionCurve;

    [Token(Token = "0x4003687")]
    [FieldOffset(Offset = "0x238")]
    private float _transitionTime;

    [Token(Token = "0x4003688")]
    [FieldOffset(Offset = "0x23C")]
    private float _transitionLn;

    [Token(Token = "0x4003689")]
    [FieldOffset(Offset = "0x240")]
    private ETransitionType _transitionType;

    [Token(Token = "0x400368A")]
    [FieldOffset(Offset = "0x248")]
    public AnimationCurve HeadRotationCurve;

    [Token(Token = "0x400368B")]
    [FieldOffset(Offset = "0x250")]
    public Transform Spine1;

    [Token(Token = "0x400368C")]
    [FieldOffset(Offset = "0x258")]
    private TransitStruct _transition;

    [Token(Token = "0x400368D")]
    [FieldOffset(Offset = "0x270")]
    public float HeadChain;

    [Token(Token = "0x400368E")]
    [FieldOffset(Offset = "0x274")]
    public float NeckChain;

    [Token(Token = "0x400368F")]
    [FieldOffset(Offset = "0x278")]
    private float _offsetForRootAimInLeftStance;

    [Token(Token = "0x4003690")]
    [FieldOffset(Offset = "0x27C")]
    private readonly Vector3 _offsterDirrectionForLeftStanceInAim;

    [Token(Token = "0x4003691")]
    [FieldOffset(Offset = "0x288")]
    public float leftStanceRotationAndPositionChangeSpeed;

    [Token(Token = "0x4003692")]
    [FieldOffset(Offset = "0x28C")]
    public float leftStanceReturnBackSpeed;

    [Token(Token = "0x4003693")]
    [FieldOffset(Offset = "0x290")]
    private Quaternion _lastWeaponRotationInLeftStance;

    [Token(Token = "0x4003694")]
    [FieldOffset(Offset = "0x2A0")]
    private Vector3 targetLSPosition;

    [Token(Token = "0x4003695")]
    [FieldOffset(Offset = "0x2AC")]
    private bool _gotFullLeftStanceLastFrame;

    [Token(Token = "0x4003696")]
    [FieldOffset(Offset = "0x2AD")]
    private bool _wasMovingInLsAim;

    [Token(Token = "0x4003697")]
    [FieldOffset(Offset = "0x2B0")]
    private Vector3 _targetLSInAimPosition;

    [Token(Token = "0x60042E3")]
    [Address(RVA = "0x1D68B40", Offset = "0x1D67540", VA = "0x181D68B40")]
    public void RotateHead(float blendValue, Vector3 offset, bool leftStance, float leftStanceCurveValue, bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E3 token=0x60042E3 RVA=0x1D68B40");
    }

    [Token(Token = "0x60042E4")]
    [Address(RVA = "0x1D69A70", Offset = "0x1D68470", VA = "0x181D69A70")]
    public void SetArmorPlateCollidersState(EArmorPlateCollider activeCollidersMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E4 token=0x60042E4 RVA=0x1D69A70");
    }

    [Token(Token = "0x60042E5")]
    [Address(RVA = "0x1D69C70", Offset = "0x1D68670", VA = "0x181D69C70")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E5 token=0x60042E5 RVA=0x1D69C70");
    }

    [Token(Token = "0x60042E6")]
    [Address(RVA = "0x1D6A030", Offset = "0x1D68A30", VA = "0x181D6A030")]
    public void CreateBifacialTransformsCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E6 token=0x60042E6 RVA=0x1D6A030");
    }

    [Token(Token = "0x60042E7")]
    [Address(RVA = "0x1D6A470", Offset = "0x1D68E70", VA = "0x181D6A470")]
    public void EnableBoneImitation(bool useImitation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E7 token=0x60042E7 RVA=0x1D6A470");
    }

    [Token(Token = "0x60042E8")]
    [Address(RVA = "0x1D6A6A0", Offset = "0x1D690A0", VA = "0x181D6A6A0")]
    public void AdjustPistolHolster(Transform holsterTransform, bool isRightLeg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E8 token=0x60042E8 RVA=0x1D6A6A0");
    }

    [Token(Token = "0x60042E9")]
    [Address(RVA = "0x1D6AD00", Offset = "0x1D69700", VA = "0x181D6AD00")]
    public void UpdateImportantBones(TransformLinks tLinks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042E9 token=0x60042E9 RVA=0x1D6AD00");
    }

    [Token(Token = "0x60042EA")]
    [Address(RVA = "0x1D6AE80", Offset = "0x1D69880", VA = "0x181D6AE80")]
    public void UpdateLauncherRightHand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042EA token=0x60042EA RVA=0x1D6AE80");
    }

    [Token(Token = "0x60042EB")]
    [Address(RVA = "0x1D6AFF0", Offset = "0x1D699F0", VA = "0x181D6AFF0")]
    public void SetShoulders(float str, float strRight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042EB token=0x60042EB RVA=0x1D6AFF0");
    }

    [Token(Token = "0x60042EC")]
    [Address(RVA = "0x1D6B3C0", Offset = "0x1D69DC0", VA = "0x181D6B3C0")]
    public void Kinematics(Transform target, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042EC token=0x60042EC RVA=0x1D6B3C0");
    }

    [Token(Token = "0x60042ED")]
    [Address(RVA = "0x1D6BE00", Offset = "0x1D6A800", VA = "0x181D6BE00")]
    public void ShiftWeaponRoot(
        float t,
        EPointOfView pv,
        float thirdPersonAuthority,
        bool armsupdated = false,
        float positionCacheValue = 0f,
        float leftStanceCurveValue = 0f,
        bool inSprint = false,
        bool inLeftStanceAnimValue = false,
        bool inLeftStanceCacheValue = false,
        bool isAiming = false,
        bool isAnimatedInteraction = false,
        bool isLeftHandUsing = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042ED token=0x60042ED RVA=0x1D6BE00");
    }

    [Token(Token = "0x60042EE")]
    [Address(RVA = "0x1D6E270", Offset = "0x1D6CC70", VA = "0x181D6E270")]
    public void ExecuteTransition(ref TransitStruct trans)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042EE token=0x60042EE RVA=0x1D6E270");
    }

    [Token(Token = "0x60042EF")]
    [Address(RVA = "0x1D6E560", Offset = "0x1D6CF60", VA = "0x181D6E560")]
    public void Transit(AnimationCurve c, ETransitionType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042EF token=0x60042EF RVA=0x1D6E560");
    }

    [Token(Token = "0x60042F0")]
    [Address(RVA = "0x1D6E830", Offset = "0x1D6D230", VA = "0x181D6E830")]
    public void IKTransit(ETransitionType eTransitionType, float speed = 4f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042F0 token=0x60042F0 RVA=0x1D6E830");
    }

    [Token(Token = "0x60042F1")]
    [Address(RVA = "0x1D6E950", Offset = "0x1D6D350", VA = "0x181D6E950")]
    public BifacialTransform FindFireport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042F1 token=0x60042F1 RVA=0x1D6E950");
    }

    [Token(Token = "0x60042F2")]
    [Address(RVA = "0x1D6EA10", Offset = "0x1D6D410", VA = "0x181D6EA10")]
    public BifacialTransform[] FindMultiBarrelsFireports(bool isMultiBarrel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042F2 token=0x60042F2 RVA=0x1D6EA10");
    }

    [Token(Token = "0x60042F3")]
    [Address(RVA = "0x1D6ECD0", Offset = "0x1D6D6D0", VA = "0x181D6ECD0")]
    public PlayerBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042F3 token=0x60042F3 RVA=0x1D6ECD0");
    }

    [Token(Token = "0x60042F4")]
    [Address(RVA = "0x1D6F230", Offset = "0x1D6DC30", VA = "0x181D6F230")]
    static PlayerBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042F4 token=0x60042F4 RVA=0x1D6F230");
    }
}
