// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014DD")]
public class Grounding
{
    [Serializable]
    [Token(Token = "0x20014DE")]
    public enum Quality
    {
        [Token(Token = "0x4007EDF")]
        Fastest,

        [Token(Token = "0x4007EE0")]
        Simple,

        [Token(Token = "0x4007EE1")]
        Best,
    }

    [Token(Token = "0x20014DF")]
    public class Leg
    {
        [Token(Token = "0x4007EE2")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private bool isGrounded__BackingField;

        [Token(Token = "0x4007EE3")]
        [FieldOffset(Offset = "0x14")]
        [CompilerGenerated]
        private Vector3 IKPosition__BackingField;

        [Token(Token = "0x4007EE4")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private Quaternion rotationOffset__BackingField;

        [Token(Token = "0x4007EE5")]
        [FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private bool initiated__BackingField;

        [Token(Token = "0x4007EE6")]
        [FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private float heightFromGround__BackingField;

        [Token(Token = "0x4007EE7")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private Vector3 velocity__BackingField;

        [Token(Token = "0x4007EE8")]
        [FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private Transform transform__BackingField;

        [Token(Token = "0x4007EE9")]
        [FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private float IKOffset__BackingField;

        [Token(Token = "0x4007EEA")]
        [FieldOffset(Offset = "0x58")]
        private Grounding grounding;

        [Token(Token = "0x4007EEB")]
        [FieldOffset(Offset = "0x60")]
        private float lastTime;

        [Token(Token = "0x4007EEC")]
        [FieldOffset(Offset = "0x64")]
        private float deltaTime;

        [Token(Token = "0x4007EED")]
        [FieldOffset(Offset = "0x68")]
        private Vector3 lastPosition;

        [Token(Token = "0x4007EEE")]
        [FieldOffset(Offset = "0x74")]
        private Quaternion toHitNormal;

        [Token(Token = "0x4007EEF")]
        [FieldOffset(Offset = "0x84")]
        private Quaternion r;

        [Token(Token = "0x4007EF0")]
        [FieldOffset(Offset = "0x98")]
        private RaycastHit heelHit;

        [Token(Token = "0x4007EF1")]
        [FieldOffset(Offset = "0xC8")]
        private Vector3 up;

        [Token(Token = "0x170013C3")]
        public bool isGrounded
        {
            [Token(Token = "0x6008684")]
            [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06008684 nativeRVA=0x805030.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.isGrounded__BackingField;
            }
            [Token(Token = "0x6008685")]
            [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06008685 nativeRVA=0x805040.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.isGrounded__BackingField = value;
            }
        }

        [Token(Token = "0x170013C4")]
        public Vector3 IKPosition
        {
            [Token(Token = "0x6008686")]
            [Address(RVA = "0xE7E5C0", Offset = "0xE7CFC0", VA = "0x180E7E5C0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008686 token=0x6008686 RVA=0xE7E5C0"); }
            [Token(Token = "0x6008687")]
            [Address(RVA = "0xEB8E70", Offset = "0xEB7870", VA = "0x180EB8E70")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008687 token=0x6008687 RVA=0xEB8E70"); }
        }

        [Token(Token = "0x170013C5")]
        public Quaternion rotationOffset
        {
            [Token(Token = "0x6008688")]
            [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008688 token=0x6008688 RVA=0x1167500"); }
            [Token(Token = "0x6008689")]
            [Address(RVA = "0x23A4EF0", Offset = "0x23A38F0", VA = "0x1823A4EF0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008689 token=0x6008689 RVA=0x23A4EF0");
            }
        }

        [Token(Token = "0x170013C6")]
        public bool initiated
        {
            [Token(Token = "0x600868A")]
            [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600868A nativeRVA=0x70EAC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.initiated__BackingField;
            }
            [Token(Token = "0x600868B")]
            [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600868B nativeRVA=0x75CC60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.initiated__BackingField = value;
            }
        }

        [Token(Token = "0x170013C7")]
        public float heightFromGround
        {
            [Token(Token = "0x600868C")]
            [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600868C nativeRVA=0xCE5970.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.heightFromGround__BackingField;
            }
            [Token(Token = "0x600868D")]
            [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600868D nativeRVA=0xE7E640.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.heightFromGround__BackingField = value;
            }
        }

        [Token(Token = "0x170013C8")]
        public Vector3 velocity
        {
            [Token(Token = "0x600868E")]
            [Address(RVA = "0xEDC850", Offset = "0xEDB250", VA = "0x180EDC850")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600868E token=0x600868E RVA=0xEDC850"); }
            [Token(Token = "0x600868F")]
            [Address(RVA = "0x1AC3EC0", Offset = "0x1AC28C0", VA = "0x181AC3EC0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600868F token=0x600868F RVA=0x1AC3EC0");
            }
        }

        [Token(Token = "0x170013C9")]
        public Transform transform
        {
            [Token(Token = "0x6008690")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06008690 nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.transform__BackingField;
            }
            [Token(Token = "0x6008691")]
            [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008691 token=0x6008691 RVA=0x718790"); }
        }

        [Token(Token = "0x170013CA")]
        public float IKOffset
        {
            [Token(Token = "0x6008692")]
            [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06008692 nativeRVA=0x8613C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IKOffset__BackingField;
            }
            [Token(Token = "0x6008693")]
            [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06008693 nativeRVA=0x8A9140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IKOffset__BackingField = value;
            }
        }

        [Token(Token = "0x170013CB")]
        public float stepHeightFromGround
        {
            [Token(Token = "0x6008698")]
            [Address(RVA = "0x23A64B0", Offset = "0x23A4EB0", VA = "0x1823A64B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008698 token=0x6008698 RVA=0x23A64B0"); }
        }

        [Token(Token = "0x170013CC")]
        private float rootYOffset
        {
            [Token(Token = "0x60086A1")]
            [Address(RVA = "0x23A77B0", Offset = "0x23A61B0", VA = "0x1823A77B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A1 token=0x60086A1 RVA=0x23A77B0"); }
        }

        [Token(Token = "0x6008694")]
        [Address(RVA = "0x23A4F00", Offset = "0x23A3900", VA = "0x1823A4F00")]
        public void Initiate(Grounding grounding, Transform transform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008694 token=0x6008694 RVA=0x23A4F00");
        }

        [Token(Token = "0x6008695")]
        [Address(RVA = "0x23A51C0", Offset = "0x23A3BC0", VA = "0x1823A51C0")]
        public void OnEnable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008695 token=0x6008695 RVA=0x23A51C0");
        }

        [Token(Token = "0x6008696")]
        [Address(RVA = "0x23A52E0", Offset = "0x23A3CE0", VA = "0x1823A52E0")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008696 token=0x6008696 RVA=0x23A52E0");
        }

        [Token(Token = "0x6008697")]
        [Address(RVA = "0x23A54F0", Offset = "0x23A3EF0", VA = "0x1823A54F0")]
        public void Process()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008697 token=0x6008697 RVA=0x23A54F0");
        }

        [Token(Token = "0x6008699")]
        [Address(RVA = "0x23A64F0", Offset = "0x23A4EF0", VA = "0x1823A64F0")]
        private RaycastHit GetCapsuleHit(Vector3 offsetFromHeel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008699 token=0x6008699 RVA=0x23A64F0");
        }

        [Token(Token = "0x600869A")]
        [Address(RVA = "0x23A6980", Offset = "0x23A5380", VA = "0x1823A6980")]
        private RaycastHit GetRaycastHit(Vector3 offsetFromHeel)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600869A token=0x600869A RVA=0x23A6980");
        }

        [Token(Token = "0x600869B")]
        [Address(RVA = "0x23A6D10", Offset = "0x23A5710", VA = "0x1823A6D10")]
        private Vector3 RotateNormal(Vector3 normal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600869B token=0x600869B RVA=0x23A6D10");
        }

        [Token(Token = "0x600869C")]
        [Address(RVA = "0x23A6E20", Offset = "0x23A5820", VA = "0x1823A6E20")]
        private void SetFootToPoint(Vector3 normal, Vector3 point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600869C token=0x600869C RVA=0x23A6E20");
        }

        [Token(Token = "0x600869D")]
        [Address(RVA = "0x23A6F30", Offset = "0x23A5930", VA = "0x1823A6F30")]
        private void SetFootToPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 heelHitPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600869D token=0x600869D RVA=0x23A6F30");
        }

        [Token(Token = "0x600869E")]
        [Address(RVA = "0x23A73B0", Offset = "0x23A5DB0", VA = "0x1823A73B0")]
        private float GetHeightFromGround(Vector3 hitPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600869E token=0x600869E RVA=0x23A73B0");
        }

        [Token(Token = "0x600869F")]
        [Address(RVA = "0x23A74F0", Offset = "0x23A5EF0", VA = "0x1823A74F0")]
        private void RotateFoot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600869F token=0x600869F RVA=0x23A74F0");
        }

        [Token(Token = "0x60086A0")]
        [Address(RVA = "0x23A75B0", Offset = "0x23A5FB0", VA = "0x1823A75B0")]
        private Quaternion GetRotationOffsetTarget()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A0 token=0x60086A0 RVA=0x23A75B0");
        }

        [Token(Token = "0x60086A2")]
        [Address(RVA = "0x23A79C0", Offset = "0x23A63C0", VA = "0x1823A79C0")]
        public Leg()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A2 token=0x60086A2 RVA=0x23A79C0");
        }
    }

    [Token(Token = "0x20014E0")]
    public class Pelvis
    {
        [Token(Token = "0x4007EF2")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Vector3 IKOffset__BackingField;

        [Token(Token = "0x4007EF3")]
        [FieldOffset(Offset = "0x1C")]
        [CompilerGenerated]
        private float heightOffset__BackingField;

        [Token(Token = "0x4007EF4")]
        [FieldOffset(Offset = "0x20")]
        private Grounding grounding;

        [Token(Token = "0x4007EF5")]
        [FieldOffset(Offset = "0x28")]
        private Vector3 lastRootPosition;

        [Token(Token = "0x4007EF6")]
        [FieldOffset(Offset = "0x34")]
        private float damperF;

        [Token(Token = "0x4007EF7")]
        [FieldOffset(Offset = "0x38")]
        private bool initiated;

        [Token(Token = "0x4007EF8")]
        [FieldOffset(Offset = "0x3C")]
        private float lastTime;

        [Token(Token = "0x170013CD")]
        public Vector3 IKOffset
        {
            [Token(Token = "0x60086A3")]
            [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A3 token=0x60086A3 RVA=0xBDCA10"); }
            [Token(Token = "0x60086A4")]
            [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A4 token=0x60086A4 RVA=0x8220F0"); }
        }

        [Token(Token = "0x170013CE")]
        public float heightOffset
        {
            [Token(Token = "0x60086A5")]
            [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060086A5 nativeRVA=0x8ADD10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.heightOffset__BackingField;
            }
            [Token(Token = "0x60086A6")]
            [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060086A6 nativeRVA=0xE16D00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.heightOffset__BackingField = value;
            }
        }

        [Token(Token = "0x60086A7")]
        [Address(RVA = "0x23A7A20", Offset = "0x23A6420", VA = "0x1823A7A20")]
        public void Initiate(Grounding grounding)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A7 token=0x60086A7 RVA=0x23A7A20");
        }

        [Token(Token = "0x60086A8")]
        [Address(RVA = "0x23A7BB0", Offset = "0x23A65B0", VA = "0x1823A7BB0")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A8 token=0x60086A8 RVA=0x23A7BB0");
        }

        [Token(Token = "0x60086A9")]
        [Address(RVA = "0x23A7D30", Offset = "0x23A6730", VA = "0x1823A7D30")]
        public void OnEnable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086A9 token=0x60086A9 RVA=0x23A7D30");
        }

        [Token(Token = "0x60086AA")]
        [Address(RVA = "0x23A7E70", Offset = "0x23A6870", VA = "0x1823A7E70")]
        public void Process(float lowestOffset, float highestOffset, bool isGrounded)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086AA token=0x60086AA RVA=0x23A7E70");
        }

        [Token(Token = "0x60086AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Pelvis()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060086AB token=0x60086AB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4007EC8")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Layers to ground the character to. Make sure to exclude the layer of the character controller.")]
    public LayerMask layers;

    [Token(Token = "0x4007EC9")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Max step height. Maximum vertical distance of Grounding from the root of the character.")]
    public float maxStep;

    [Token(Token = "0x4007ECA")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("The height offset of the root.")]
    public float heightOffset;

    [Token(Token = "0x4007ECB")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("The speed of moving the feet up/down.")]
    public float footSpeed;

    [Token(Token = "0x4007ECC")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("CapsuleCast radius. Should match approximately with the size of the feet.")]
    public float footRadius;

    [Token(Token = "0x4007ECD")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Amount of velocity based prediction of the foot positions.")]
    public float prediction;

    [Token(Token = "0x4007ECE")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Weight of rotating the feet to the ground normal offset.")]
    [Range(0f, 1f)]
    public float footRotationWeight;

    [Token(Token = "0x4007ECF")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Speed of slerping the feet to their grounded rotations.")]
    public float footRotationSpeed;

    [Token(Token = "0x4007ED0")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Max Foot Rotation Angle. Max angular offset from the foot's rotation.")]
    [Range(0f, 90f)]
    public float maxFootRotationAngle;

    [Token(Token = "0x4007ED1")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip(
        "If true, solver will rotate with the character root so the character can be grounded for example to spherical planets. For performance reasons leave this off unless needed."
    )]
    public bool rotateSolver;

    [Token(Token = "0x4007ED2")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("The speed of moving the character up/down.")]
    public float pelvisSpeed;

    [Token(Token = "0x4007ED3")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Used for smoothing out vertical pelvis movement (range 0 - 1).")]
    [Range(0f, 1f)]
    public float pelvisDamper;

    [Token(Token = "0x4007ED4")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("The weight of lowering the pelvis to the lowest foot.")]
    public float lowerPelvisWeight;

    [Token(Token = "0x4007ED5")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip(
        "The weight of lifting the pelvis to the highest foot. This is useful when you don't want the feet to go too high relative to the body when crouching."
    )]
    public float liftPelvisWeight;

    [Token(Token = "0x4007ED6")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("The radius of the spherecast from the root that determines whether the character root is grounded.")]
    public float rootSphereCastRadius;

    [Token(Token = "0x4007ED7")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip(
        "The raycasting quality. Fastest is a single raycast per foot, Simple is three raycasts, Best is one raycast and a capsule cast per foot."
    )]
    public Quality quality;

    [Token(Token = "0x4007ED8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Leg[] legs__BackingField;

    [Token(Token = "0x4007ED9")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Pelvis pelvis__BackingField;

    [Token(Token = "0x4007EDA")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool isGrounded__BackingField;

    [Token(Token = "0x4007EDB")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Transform root__BackingField;

    [Token(Token = "0x4007EDC")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private RaycastHit rootHit__BackingField;

    [Token(Token = "0x4007EDD")]
    [FieldOffset(Offset = "0xA0")]
    private bool initiated;

    [Token(Token = "0x170013BB")]
    public Leg[] legs
    {
        [Token(Token = "0x600866D")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600866D nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.legs__BackingField;
        }
        [Token(Token = "0x600866E")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600866E token=0x600866E RVA=0x7226F0"); }
    }

    [Token(Token = "0x170013BC")]
    public Pelvis pelvis
    {
        [Token(Token = "0x600866F")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600866F nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.pelvis__BackingField;
        }
        [Token(Token = "0x6008670")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008670 token=0x6008670 RVA=0x722760"); }
    }

    [Token(Token = "0x170013BD")]
    public bool isGrounded
    {
        [Token(Token = "0x6008671")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008671 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isGrounded__BackingField;
        }
        [Token(Token = "0x6008672")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008672 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.isGrounded__BackingField = value;
        }
    }

    [Token(Token = "0x170013BE")]
    public Transform root
    {
        [Token(Token = "0x6008673")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008673 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.root__BackingField;
        }
        [Token(Token = "0x6008674")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008674 token=0x6008674 RVA=0x722840"); }
    }

    [Token(Token = "0x170013BF")]
    public RaycastHit rootHit
    {
        [Token(Token = "0x6008675")]
        [Address(RVA = "0x23A3000", Offset = "0x23A1A00", VA = "0x1823A3000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008675 token=0x6008675 RVA=0x23A3000"); }
        [Token(Token = "0x6008676")]
        [Address(RVA = "0x23A3030", Offset = "0x23A1A30", VA = "0x1823A3030")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008676 token=0x6008676 RVA=0x23A3030"); }
    }

    [Token(Token = "0x170013C0")]
    public bool rootGrounded
    {
        [Token(Token = "0x6008677")]
        [Address(RVA = "0x23A3050", Offset = "0x23A1A50", VA = "0x1823A3050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008677 token=0x6008677 RVA=0x23A3050"); }
    }

    [Token(Token = "0x170013C1")]
    public Vector3 up
    {
        [Token(Token = "0x600867F")]
        [Address(RVA = "0x23A49B0", Offset = "0x23A33B0", VA = "0x1823A49B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600867F token=0x600867F RVA=0x23A49B0"); }
    }

    [Token(Token = "0x170013C2")]
    private bool useRootRotation
    {
        [Token(Token = "0x6008682")]
        [Address(RVA = "0x23A4DD0", Offset = "0x23A37D0", VA = "0x1823A4DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008682 token=0x6008682 RVA=0x23A4DD0"); }
    }

    [Token(Token = "0x6008678")]
    [Address(RVA = "0x23A3070", Offset = "0x23A1A70", VA = "0x1823A3070")]
    public RaycastHit GetRootHit(float maxDistanceMlp = 10f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008678 token=0x6008678 RVA=0x23A3070");
    }

    [Token(Token = "0x6008679")]
    [Address(RVA = "0x23A3710", Offset = "0x23A2110", VA = "0x1823A3710")]
    public bool IsValid(ref string errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008679 token=0x6008679 RVA=0x23A3710");
    }

    [Token(Token = "0x600867A")]
    [Address(RVA = "0x23A3970", Offset = "0x23A2370", VA = "0x1823A3970")]
    public void Initiate(Transform root, Transform[] feet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600867A token=0x600867A RVA=0x23A3970");
    }

    [Token(Token = "0x600867B")]
    [Address(RVA = "0x23A3F20", Offset = "0x23A2920", VA = "0x1823A3F20")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600867B token=0x600867B RVA=0x23A3F20");
    }

    [Token(Token = "0x600867C")]
    [Address(RVA = "0x23A41B0", Offset = "0x23A2BB0", VA = "0x1823A41B0")]
    public Vector3 GetLegsPlaneNormal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600867C token=0x600867C RVA=0x23A41B0");
    }

    [Token(Token = "0x600867D")]
    [Address(RVA = "0x23A4730", Offset = "0x23A3130", VA = "0x1823A4730")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600867D token=0x600867D RVA=0x23A4730");
    }

    [Token(Token = "0x600867E")]
    [Address(RVA = "0x23A4990", Offset = "0x23A3390", VA = "0x1823A4990")]
    public void LogWarning(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600867E token=0x600867E RVA=0x23A4990");
    }

    [Token(Token = "0x6008680")]
    [Address(RVA = "0x23A4A40", Offset = "0x23A3440", VA = "0x1823A4A40")]
    public float GetVerticalOffset(Vector3 p1, Vector3 p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008680 token=0x6008680 RVA=0x23A4A40");
    }

    [Token(Token = "0x6008681")]
    [Address(RVA = "0x23A4C90", Offset = "0x23A3690", VA = "0x1823A4C90")]
    public Vector3 Flatten(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008681 token=0x6008681 RVA=0x23A4C90");
    }

    [Token(Token = "0x6008683")]
    [Address(RVA = "0x23A4EA0", Offset = "0x23A38A0", VA = "0x1823A4EA0")]
    public Grounding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008683 token=0x6008683 RVA=0x23A4EA0");
    }
}
