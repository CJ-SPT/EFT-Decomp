// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014C2")]
public class CharacterThirdPerson : CharacterBase
{
    [Serializable]
    [Token(Token = "0x20014C3")]
    public enum MoveMode
    {
        [Token(Token = "0x4007E2C")]
        Directional,

        [Token(Token = "0x4007E2D")]
        Strafe,
    }

    [Token(Token = "0x20014C4")]
    public struct AnimState
    {
        [Token(Token = "0x4007E2E")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 moveDirection;

        [Token(Token = "0x4007E2F")]
        [FieldOffset(Offset = "0xC")]
        public bool jump;

        [Token(Token = "0x4007E30")]
        [FieldOffset(Offset = "0xD")]
        public bool crouch;

        [Token(Token = "0x4007E31")]
        [FieldOffset(Offset = "0xE")]
        public bool onGround;

        [Token(Token = "0x4007E32")]
        [FieldOffset(Offset = "0xF")]
        public bool isStrafing;

        [Token(Token = "0x4007E33")]
        [FieldOffset(Offset = "0x10")]
        public float yVelocity;
    }

    [Token(Token = "0x4007DFD")]
    [FieldOffset(Offset = "0x68")]
    [Header("References")]
    [SerializeField]
    private CharacterAnimationBase characterAnimation;

    [Token(Token = "0x4007DFE")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private UserControlThirdPerson userControl;

    [Token(Token = "0x4007DFF")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CameraController cam;

    [Token(Token = "0x4007E00")]
    [FieldOffset(Offset = "0x80")]
    [Header("Movement")]
    public MoveMode moveMode;

    [Token(Token = "0x4007E01")]
    [FieldOffset(Offset = "0x84")]
    public bool smoothPhysics;

    [Token(Token = "0x4007E02")]
    [FieldOffset(Offset = "0x88")]
    public float smoothAccelerationTime;

    [Token(Token = "0x4007E03")]
    [FieldOffset(Offset = "0x8C")]
    public float linearAccelerationSpeed;

    [Token(Token = "0x4007E04")]
    [FieldOffset(Offset = "0x90")]
    public float platformFriction;

    [Token(Token = "0x4007E05")]
    [FieldOffset(Offset = "0x94")]
    public float groundStickyEffect;

    [Token(Token = "0x4007E06")]
    [FieldOffset(Offset = "0x98")]
    public float maxVerticalVelocityOnGround;

    [Token(Token = "0x4007E07")]
    [FieldOffset(Offset = "0x9C")]
    public float velocityToGroundTangentWeight;

    [Token(Token = "0x4007E08")]
    [FieldOffset(Offset = "0xA0")]
    [Header("Rotation")]
    public bool lookInCameraDirection;

    [Token(Token = "0x4007E09")]
    [FieldOffset(Offset = "0xA4")]
    public float turnSpeed;

    [Token(Token = "0x4007E0A")]
    [FieldOffset(Offset = "0xA8")]
    public float stationaryTurnSpeedMlp;

    [Token(Token = "0x4007E0B")]
    [FieldOffset(Offset = "0xAC")]
    [Header("Jumping and Falling")]
    public float airSpeed;

    [Token(Token = "0x4007E0C")]
    [FieldOffset(Offset = "0xB0")]
    public float airControl;

    [Token(Token = "0x4007E0D")]
    [FieldOffset(Offset = "0xB4")]
    public float jumpPower;

    [Token(Token = "0x4007E0E")]
    [FieldOffset(Offset = "0xB8")]
    public float jumpRepeatDelayTime;

    [Token(Token = "0x4007E0F")]
    [FieldOffset(Offset = "0xBC")]
    [Header("Wall Running")]
    [SerializeField]
    private LayerMask wallRunLayers;

    [Token(Token = "0x4007E10")]
    [FieldOffset(Offset = "0xC0")]
    public float wallRunMaxLength;

    [Token(Token = "0x4007E11")]
    [FieldOffset(Offset = "0xC4")]
    public float wallRunMinMoveMag;

    [Token(Token = "0x4007E12")]
    [FieldOffset(Offset = "0xC8")]
    public float wallRunMinVelocityY;

    [Token(Token = "0x4007E13")]
    [FieldOffset(Offset = "0xCC")]
    public float wallRunRotationSpeed;

    [Token(Token = "0x4007E14")]
    [FieldOffset(Offset = "0xD0")]
    public float wallRunMaxRotationAngle;

    [Token(Token = "0x4007E15")]
    [FieldOffset(Offset = "0xD4")]
    public float wallRunWeightSpeed;

    [Token(Token = "0x4007E16")]
    [FieldOffset(Offset = "0xD8")]
    [Header("Crouching")]
    public float crouchCapsuleScaleMlp;

    [Token(Token = "0x4007E17")]
    [FieldOffset(Offset = "0xDC")]
    [CompilerGenerated]
    private bool onGround__BackingField;

    [Token(Token = "0x4007E18")]
    [FieldOffset(Offset = "0xE0")]
    public AnimState animState;

    [Token(Token = "0x4007E19")]
    [FieldOffset(Offset = "0xF4")]
    private Vector3 moveDirection;

    [Token(Token = "0x4007E1A")]
    [FieldOffset(Offset = "0x100")]
    private Animator animator;

    [Token(Token = "0x4007E1B")]
    [FieldOffset(Offset = "0x108")]
    private Vector3 normal;

    [Token(Token = "0x4007E1C")]
    [FieldOffset(Offset = "0x114")]
    private Vector3 platformVelocity;

    [Token(Token = "0x4007E1D")]
    [FieldOffset(Offset = "0x120")]
    private RaycastHit hit;

    [Token(Token = "0x4007E1E")]
    [FieldOffset(Offset = "0x150")]
    private float jumpLeg;

    [Token(Token = "0x4007E1F")]
    [FieldOffset(Offset = "0x154")]
    private float jumpEndTime;

    [Token(Token = "0x4007E20")]
    [FieldOffset(Offset = "0x158")]
    private float forwardMlp;

    [Token(Token = "0x4007E21")]
    [FieldOffset(Offset = "0x15C")]
    private float groundDistance;

    [Token(Token = "0x4007E22")]
    [FieldOffset(Offset = "0x160")]
    private float lastAirTime;

    [Token(Token = "0x4007E23")]
    [FieldOffset(Offset = "0x164")]
    private float stickyForce;

    [Token(Token = "0x4007E24")]
    [FieldOffset(Offset = "0x168")]
    private Vector3 wallNormal;

    [Token(Token = "0x4007E25")]
    [FieldOffset(Offset = "0x174")]
    private Vector3 moveDirectionVelocity;

    [Token(Token = "0x4007E26")]
    [FieldOffset(Offset = "0x180")]
    private float wallRunWeight;

    [Token(Token = "0x4007E27")]
    [FieldOffset(Offset = "0x184")]
    private float lastWallRunWeight;

    [Token(Token = "0x4007E28")]
    [FieldOffset(Offset = "0x188")]
    private Vector3 fixedDeltaPosition;

    [Token(Token = "0x4007E29")]
    [FieldOffset(Offset = "0x194")]
    private bool fixedFrame;

    [Token(Token = "0x4007E2A")]
    [FieldOffset(Offset = "0x198")]
    private float wallRunEndTime;

    [Token(Token = "0x170013B0")]
    public bool onGround
    {
        [Token(Token = "0x60085BA")]
        [Address(RVA = "0x12BEDC0", Offset = "0x12BD7C0", VA = "0x1812BEDC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060085BA nativeRVA=0x12BEDC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.onGround__BackingField;
        }
        [Token(Token = "0x60085BB")]
        [Address(RVA = "0x12BEDD0", Offset = "0x12BD7D0", VA = "0x1812BEDD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060085BB nativeRVA=0x12BEDD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.onGround__BackingField = value;
        }
    }

    [Token(Token = "0x60085BC")]
    [Address(RVA = "0x238BDC0", Offset = "0x238A7C0", VA = "0x18238BDC0", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085BC token=0x60085BC RVA=0x238BDC0");
    }

    [Token(Token = "0x60085BD")]
    [Address(RVA = "0x238BF80", Offset = "0x238A980", VA = "0x18238BF80")]
    private void OnAnimatorMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085BD token=0x60085BD RVA=0x238BF80");
    }

    [Token(Token = "0x60085BE")]
    [Address(RVA = "0x238C070", Offset = "0x238AA70", VA = "0x18238C070", Slot = "4")]
    public override void Move(Vector3 deltaPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085BE token=0x60085BE RVA=0x238C070");
    }

    [Token(Token = "0x60085BF")]
    [Address(RVA = "0x238C0C0", Offset = "0x238AAC0", VA = "0x18238C0C0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085BF token=0x60085BF RVA=0x238C0C0");
    }

    [Token(Token = "0x60085C0")]
    [Address(RVA = "0x238C530", Offset = "0x238AF30", VA = "0x18238C530", Slot = "7")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C0 token=0x60085C0 RVA=0x238C530");
    }

    [Token(Token = "0x60085C1")]
    [Address(RVA = "0x238C660", Offset = "0x238B060", VA = "0x18238C660", Slot = "8")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C1 token=0x60085C1 RVA=0x238C660");
    }

    [Token(Token = "0x60085C2")]
    [Address(RVA = "0x238C7B0", Offset = "0x238B1B0", VA = "0x18238C7B0")]
    private void MoveFixed(Vector3 deltaPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C2 token=0x60085C2 RVA=0x238C7B0");
    }

    [Token(Token = "0x60085C3")]
    [Address(RVA = "0x238D240", Offset = "0x238BC40", VA = "0x18238D240")]
    private void WallRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C3 token=0x60085C3 RVA=0x238D240");
    }

    [Token(Token = "0x60085C4")]
    [Address(RVA = "0x238E030", Offset = "0x238CA30", VA = "0x18238E030")]
    private bool CanWallRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C4 token=0x60085C4 RVA=0x238E030");
    }

    [Token(Token = "0x60085C5")]
    [Address(RVA = "0x238E200", Offset = "0x238CC00", VA = "0x18238E200")]
    private Vector3 GetMoveDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C5 token=0x60085C5 RVA=0x238E200");
    }

    [Token(Token = "0x60085C6")]
    [Address(RVA = "0x238E6A0", Offset = "0x238D0A0", VA = "0x18238E6A0", Slot = "9")]
    protected virtual void Rotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C6 token=0x60085C6 RVA=0x238E6A0");
    }

    [Token(Token = "0x60085C7")]
    [Address(RVA = "0x238E970", Offset = "0x238D370", VA = "0x18238E970")]
    private Vector3 GetForwardDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C7 token=0x60085C7 RVA=0x238E970");
    }

    [Token(Token = "0x60085C8")]
    [Address(RVA = "0x238ED00", Offset = "0x238D700", VA = "0x18238ED00", Slot = "10")]
    protected virtual bool Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C8 token=0x60085C8 RVA=0x238ED00");
    }

    [Token(Token = "0x60085C9")]
    [Address(RVA = "0x238EFC0", Offset = "0x238D9C0", VA = "0x18238EFC0")]
    private void GroundCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085C9 token=0x60085C9 RVA=0x238EFC0");
    }

    [Token(Token = "0x60085CA")]
    [Address(RVA = "0x238F6D0", Offset = "0x238E0D0", VA = "0x18238F6D0")]
    public CharacterThirdPerson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085CA token=0x60085CA RVA=0x238F6D0");
    }
}
