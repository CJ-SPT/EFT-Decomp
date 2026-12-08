// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001538")]
public class HitReaction : OffsetModifier
{
    [Serializable]
    [Token(Token = "0x2001539")]
    public abstract class HitPoint
    {
        [Token(Token = "0x4008152")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Just for visual clarity, not used at all")]
        public string name;

        [Token(Token = "0x4008153")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("Linking this hit point to a collider")]
        public Collider collider;

        [Token(Token = "0x4008154")]
        [FieldOffset(Offset = "0x20")]
        public EBodyPartColliderType[] colliderTypes;

        [Token(Token = "0x4008155")]
        [FieldOffset(Offset = "0x28")]
        public EBodyPart[] bodyParts;

        [Token(Token = "0x4008156")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Only used if this hit point gets hit when already processing another hit")]
        [SerializeField]
        private float crossFadeTime;

        [Token(Token = "0x4008157")]
        [FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private float crossFader__BackingField;

        [Token(Token = "0x4008158")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private float timer__BackingField;

        [Token(Token = "0x4008159")]
        [FieldOffset(Offset = "0x3C")]
        [CompilerGenerated]
        private Vector3 force__BackingField;

        [Token(Token = "0x400815A")]
        [FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private Vector3 point__BackingField;

        [Token(Token = "0x400815B")]
        [FieldOffset(Offset = "0x54")]
        private float length;

        [Token(Token = "0x400815C")]
        [FieldOffset(Offset = "0x58")]
        private float crossFadeSpeed;

        [Token(Token = "0x400815D")]
        [FieldOffset(Offset = "0x5C")]
        private float lastTime;

        [Token(Token = "0x1700141B")]
        protected float crossFader
        {
            [Token(Token = "0x60089B2")]
            [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060089B2 nativeRVA=0xCE5970.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.crossFader__BackingField;
            }
            [Token(Token = "0x60089B3")]
            [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060089B3 nativeRVA=0xE7E640.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.crossFader__BackingField = value;
            }
        }

        [Token(Token = "0x1700141C")]
        protected float timer
        {
            [Token(Token = "0x60089B4")]
            [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060089B4 nativeRVA=0x715F00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.timer__BackingField;
            }
            [Token(Token = "0x60089B5")]
            [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060089B5 nativeRVA=0x715F10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.timer__BackingField = value;
            }
        }

        [Token(Token = "0x1700141D")]
        protected Vector3 force
        {
            [Token(Token = "0x60089B6")]
            [Address(RVA = "0x22BCD20", Offset = "0x22BB720", VA = "0x1822BCD20")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089B6 token=0x60089B6 RVA=0x22BCD20"); }
            [Token(Token = "0x60089B7")]
            [Address(RVA = "0x22BCD40", Offset = "0x22BB740", VA = "0x1822BCD40")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089B7 token=0x60089B7 RVA=0x22BCD40");
            }
        }

        [Token(Token = "0x1700141E")]
        protected Vector3 point
        {
            [Token(Token = "0x60089B8")]
            [Address(RVA = "0xFCDD10", Offset = "0xFCC710", VA = "0x180FCDD10")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089B8 token=0x60089B8 RVA=0xFCDD10"); }
            [Token(Token = "0x60089B9")]
            [Address(RVA = "0xFCDD30", Offset = "0xFCC730", VA = "0x180FCDD30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089B9 token=0x60089B9 RVA=0xFCDD30"); }
        }

        [Token(Token = "0x60089BA")]
        [Address(RVA = "0x240B530", Offset = "0x2409F30", VA = "0x18240B530")]
        public void Hit(Vector3 force, Vector3 point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089BA token=0x60089BA RVA=0x240B530");
        }

        [Token(Token = "0x60089BB")]
        [Address(RVA = "0x240B660", Offset = "0x240A060", VA = "0x18240B660")]
        public void Apply(IKSolverFullBodyBiped solver, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089BB token=0x60089BB RVA=0x240B660");
        }

        [Token(Token = "0x60089BC")]
        protected abstract float GetLength();

        [Token(Token = "0x60089BD")]
        protected abstract void CrossFadeStart();

        [Token(Token = "0x60089BE")]
        protected abstract void OnApply(IKSolverFullBodyBiped solver, float weight);

        [Token(Token = "0x60089BF")]
        [Address(RVA = "0x240B7A0", Offset = "0x240A1A0", VA = "0x18240B7A0")]
        protected HitPoint()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089BF token=0x60089BF RVA=0x240B7A0");
        }
    }

    [Serializable]
    [Token(Token = "0x200153A")]
    public class HitPointEffector : HitPoint
    {
        [Serializable]
        [Token(Token = "0x200153B")]
        public class EffectorLink
        {
            [Token(Token = "0x4008161")]
            [FieldOffset(Offset = "0x10")]
            [Tooltip("The FBBIK effector type")]
            public FullBodyBipedEffector effector;

            [Token(Token = "0x4008162")]
            [FieldOffset(Offset = "0x14")]
            [Tooltip("The weight of this effector (could also be negative)")]
            public float weight;

            [Token(Token = "0x4008163")]
            [FieldOffset(Offset = "0x18")]
            private Vector3 lastValue;

            [Token(Token = "0x4008164")]
            [FieldOffset(Offset = "0x24")]
            private Vector3 current;

            [Token(Token = "0x60089C4")]
            [Address(RVA = "0x240BE10", Offset = "0x240A810", VA = "0x18240BE10")]
            public void Apply(IKSolverFullBodyBiped solver, Vector3 offset, float crossFader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C4 token=0x60089C4 RVA=0x240BE10");
            }

            [Token(Token = "0x60089C5")]
            [Address(RVA = "0x240BF00", Offset = "0x240A900", VA = "0x18240BF00")]
            public void CrossFadeStart()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C5 token=0x60089C5 RVA=0x240BF00");
            }

            [Token(Token = "0x60089C6")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public EffectorLink()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C6 token=0x60089C6 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400815E")]
        [FieldOffset(Offset = "0x60")]
        [Tooltip("Offset magnitude in the direction of the hit force")]
        public AnimationCurve offsetInForceDirection;

        [Token(Token = "0x400815F")]
        [FieldOffset(Offset = "0x68")]
        [Tooltip("Offset magnitude in the direction of character.up")]
        public AnimationCurve offsetInUpDirection;

        [Token(Token = "0x4008160")]
        [FieldOffset(Offset = "0x70")]
        [Tooltip("Linking this offset to the FBBIK effectors")]
        public EffectorLink[] effectorLinks;

        [Token(Token = "0x60089C0")]
        [Address(RVA = "0x240B7B0", Offset = "0x240A1B0", VA = "0x18240B7B0", Slot = "4")]
        protected override float GetLength()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C0 token=0x60089C0 RVA=0x240B7B0");
        }

        [Token(Token = "0x60089C1")]
        [Address(RVA = "0x240B9F0", Offset = "0x240A3F0", VA = "0x18240B9F0", Slot = "5")]
        protected override void CrossFadeStart()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C1 token=0x60089C1 RVA=0x240B9F0");
        }

        [Token(Token = "0x60089C2")]
        [Address(RVA = "0x240BA50", Offset = "0x240A450", VA = "0x18240BA50", Slot = "6")]
        protected override void OnApply(IKSolverFullBodyBiped solver, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C2 token=0x60089C2 RVA=0x240BA50");
        }

        [Token(Token = "0x60089C3")]
        [Address(RVA = "0x240B7A0", Offset = "0x240A1A0", VA = "0x18240B7A0")]
        public HitPointEffector()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C3 token=0x60089C3 RVA=0x240B7A0");
        }
    }

    [Serializable]
    [Token(Token = "0x200153C")]
    public class HitPointBone : HitPoint
    {
        [Serializable]
        [Token(Token = "0x200153D")]
        public class BoneLink
        {
            [Token(Token = "0x4008168")]
            [FieldOffset(Offset = "0x10")]
            [Tooltip("Reference to the bone that this hit point rotates")]
            public Transform bone;

            [Token(Token = "0x4008169")]
            [FieldOffset(Offset = "0x18")]
            [Tooltip("Weight of rotating the bone")]
            [Range(0f, 1f)]
            public float weight;

            [Token(Token = "0x400816A")]
            [FieldOffset(Offset = "0x1C")]
            private Quaternion lastValue;

            [Token(Token = "0x400816B")]
            [FieldOffset(Offset = "0x2C")]
            private Quaternion current;

            [Token(Token = "0x60089CB")]
            [Address(RVA = "0x240C520", Offset = "0x240AF20", VA = "0x18240C520")]
            public void Apply(IKSolverFullBodyBiped solver, Quaternion offset, float crossFader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089CB token=0x60089CB RVA=0x240C520");
            }

            [Token(Token = "0x60089CC")]
            [Address(RVA = "0x240C900", Offset = "0x240B300", VA = "0x18240C900")]
            public void CrossFadeStart()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089CC token=0x60089CC RVA=0x240C900");
            }

            [Token(Token = "0x60089CD")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public BoneLink()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089CD token=0x60089CD RVA=0x6C2000");
            }
        }

        [Token(Token = "0x4008165")]
        [FieldOffset(Offset = "0x60")]
        [Tooltip("The angle to rotate the bone around it's rigidbody's world center of mass")]
        public AnimationCurve aroundCenterOfMass;

        [Token(Token = "0x4008166")]
        [FieldOffset(Offset = "0x68")]
        [Tooltip("Linking this hit point to bone(s)")]
        public BoneLink[] boneLinks;

        [Token(Token = "0x4008167")]
        [FieldOffset(Offset = "0x70")]
        private Rigidbody rigidbody;

        [Token(Token = "0x60089C7")]
        [Address(RVA = "0x240BF20", Offset = "0x240A920", VA = "0x18240BF20", Slot = "4")]
        protected override float GetLength()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C7 token=0x60089C7 RVA=0x240BF20");
        }

        [Token(Token = "0x60089C8")]
        [Address(RVA = "0x240C000", Offset = "0x240AA00", VA = "0x18240C000", Slot = "5")]
        protected override void CrossFadeStart()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C8 token=0x60089C8 RVA=0x240C000");
        }

        [Token(Token = "0x60089C9")]
        [Address(RVA = "0x240C050", Offset = "0x240AA50", VA = "0x18240C050", Slot = "6")]
        protected override void OnApply(IKSolverFullBodyBiped solver, float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089C9 token=0x60089C9 RVA=0x240C050");
        }

        [Token(Token = "0x60089CA")]
        [Address(RVA = "0x240B7A0", Offset = "0x240A1A0", VA = "0x18240B7A0")]
        public HitPointBone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089CA token=0x60089CA RVA=0x240B7A0");
        }
    }

    [Token(Token = "0x400814D")]
    [FieldOffset(Offset = "0x38")]
    public List<HitPoint> Recoil;

    [Token(Token = "0x400814E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private HitPointEffector[] effectorHitPointsRecoil;

    [Token(Token = "0x400814F")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private HitPointBone[] boneHitPointsRecoil;

    [Token(Token = "0x4008150")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Hit points for the FBBIK effectors")]
    public HitPointEffector[] effectorHitPoints;

    [Token(Token = "0x4008151")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip(" Hit points for bones without an effector, such as the head")]
    public HitPointBone[] boneHitPoints;

    [Token(Token = "0x60089AE")]
    [Address(RVA = "0x240ACA0", Offset = "0x24096A0", VA = "0x18240ACA0", Slot = "4")]
    protected override void OnModifyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089AE token=0x60089AE RVA=0x240ACA0");
    }

    [Token(Token = "0x60089AF")]
    [Address(RVA = "0x240AF00", Offset = "0x2409900", VA = "0x18240AF00", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089AF token=0x60089AF RVA=0x240AF00");
    }

    [Token(Token = "0x60089B0")]
    [Address(RVA = "0x240AFE0", Offset = "0x24099E0", VA = "0x18240AFE0")]
    public void Hit(EBodyPartColliderType colliderType, EBodyPart bodyPart, Vector3 force, Vector3 point, bool any = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089B0 token=0x60089B0 RVA=0x240AFE0");
    }

    [Token(Token = "0x60089B1")]
    [Address(RVA = "0x240B440", Offset = "0x2409E40", VA = "0x18240B440")]
    public HitReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089B1 token=0x60089B1 RVA=0x240B440");
    }
}
