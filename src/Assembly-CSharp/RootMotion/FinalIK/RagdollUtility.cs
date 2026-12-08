// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001527")]
[RequireComponent(typeof(Animator))]
public class RagdollUtility : MonoBehaviour
{
    [Token(Token = "0x2001528")]
    public class Rigidbone
    {
        [Token(Token = "0x4008109")]
        [FieldOffset(Offset = "0x10")]
        public Rigidbody r;

        [Token(Token = "0x400810A")]
        [FieldOffset(Offset = "0x18")]
        public Transform t;

        [Token(Token = "0x400810B")]
        [FieldOffset(Offset = "0x20")]
        public Collider collider;

        [Token(Token = "0x400810C")]
        [FieldOffset(Offset = "0x28")]
        public Joint joint;

        [Token(Token = "0x400810D")]
        [FieldOffset(Offset = "0x30")]
        public Rigidbody c;

        [Token(Token = "0x400810E")]
        [FieldOffset(Offset = "0x38")]
        public bool updateAnchor;

        [Token(Token = "0x400810F")]
        [FieldOffset(Offset = "0x3C")]
        public Vector3 deltaPosition;

        [Token(Token = "0x4008110")]
        [FieldOffset(Offset = "0x48")]
        public Quaternion deltaRotation;

        [Token(Token = "0x4008111")]
        [FieldOffset(Offset = "0x58")]
        public float deltaTime;

        [Token(Token = "0x4008112")]
        [FieldOffset(Offset = "0x5C")]
        public Vector3 lastPosition;

        [Token(Token = "0x4008113")]
        [FieldOffset(Offset = "0x68")]
        public Quaternion lastRotation;

        [Token(Token = "0x6008957")]
        [Address(RVA = "0x2402190", Offset = "0x2400B90", VA = "0x182402190")]
        public Rigidbone(Rigidbody r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008957 token=0x6008957 RVA=0x2402190");
        }

        [Token(Token = "0x6008958")]
        [Address(RVA = "0x2402670", Offset = "0x2401070", VA = "0x182402670")]
        public void RecordVelocity()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008958 token=0x6008958 RVA=0x2402670");
        }

        [Token(Token = "0x6008959")]
        [Address(RVA = "0x24029E0", Offset = "0x24013E0", VA = "0x1824029E0")]
        public void WakeUp(float velocityWeight, float angularVelocityWeight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008959 token=0x6008959 RVA=0x24029E0");
        }
    }

    [Token(Token = "0x2001529")]
    public class Child
    {
        [Token(Token = "0x4008114")]
        [FieldOffset(Offset = "0x10")]
        public Transform t;

        [Token(Token = "0x4008115")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 localPosition;

        [Token(Token = "0x4008116")]
        [FieldOffset(Offset = "0x24")]
        public Quaternion localRotation;

        [Token(Token = "0x600895A")]
        [Address(RVA = "0x2402FB0", Offset = "0x24019B0", VA = "0x182402FB0")]
        public Child(Transform transform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600895A token=0x600895A RVA=0x2402FB0");
        }

        [Token(Token = "0x600895B")]
        [Address(RVA = "0x2403170", Offset = "0x2401B70", VA = "0x182403170")]
        public void FixTransform(float weight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600895B token=0x600895B RVA=0x2403170");
        }

        [Token(Token = "0x600895C")]
        [Address(RVA = "0x2403630", Offset = "0x2402030", VA = "0x182403630")]
        public void StoreLocalState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600895C token=0x600895C RVA=0x2403630");
        }
    }

    [Token(Token = "0x200152A")]
    [CompilerGenerated]
    private sealed class _003CDisableRagdollSmooth_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008117")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008118")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008119")]
        [FieldOffset(Offset = "0x20")]
        public RagdollUtility _003C_003E4__this;

        [Token(Token = "0x17001412")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008960")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008960 token=0x6008960 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001413")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008962")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008962 token=0x6008962 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600895D")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDisableRagdollSmooth_003Ed__21(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600895D token=0x600895D RVA=0x6C2010");
        }

        [Token(Token = "0x600895E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600895E token=0x600895E RVA=0x6C2000");
        }

        [Token(Token = "0x600895F")]
        [Address(RVA = "0x24037A0", Offset = "0x24021A0", VA = "0x1824037A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600895F token=0x600895F RVA=0x24037A0");
        }

        [Token(Token = "0x6008961")]
        [Address(RVA = "0x2403BF0", Offset = "0x24025F0", VA = "0x182403BF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008961 token=0x6008961 RVA=0x2403BF0");
        }
    }

    [Token(Token = "0x40080F9")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("If you have multiple IK components, then this should be the one that solves last each frame.")]
    public IK ik;

    [Token(Token = "0x40080FA")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("How long does it take to blend from ragdoll to animation?")]
    public float ragdollToAnimationTime;

    [Token(Token = "0x40080FB")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("If true, IK can be used on top of physical ragdoll simulation.")]
    public bool applyIkOnRagdoll;

    [Token(Token = "0x40080FC")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("How much velocity transfer from animation to ragdoll?")]
    public float applyVelocity;

    [Token(Token = "0x40080FD")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("How much angular velocity to transfer from animation to ragdoll?")]
    public float applyAngularVelocity;

    [Token(Token = "0x40080FE")]
    [FieldOffset(Offset = "0x38")]
    private Animator animator;

    [Token(Token = "0x40080FF")]
    [FieldOffset(Offset = "0x40")]
    private Rigidbone[] rigidbones;

    [Token(Token = "0x4008100")]
    [FieldOffset(Offset = "0x48")]
    private Child[] children;

    [Token(Token = "0x4008101")]
    [FieldOffset(Offset = "0x50")]
    private bool enableRagdollFlag;

    [Token(Token = "0x4008102")]
    [FieldOffset(Offset = "0x54")]
    private AnimatorUpdateMode animatorUpdateMode;

    [Token(Token = "0x4008103")]
    [FieldOffset(Offset = "0x58")]
    private IK[] allIKComponents;

    [Token(Token = "0x4008104")]
    [FieldOffset(Offset = "0x60")]
    private bool[] fixTransforms;

    [Token(Token = "0x4008105")]
    [FieldOffset(Offset = "0x68")]
    private float ragdollWeight;

    [Token(Token = "0x4008106")]
    [FieldOffset(Offset = "0x6C")]
    private float ragdollWeightV;

    [Token(Token = "0x4008107")]
    [FieldOffset(Offset = "0x70")]
    private bool fixedFrame;

    [Token(Token = "0x4008108")]
    [FieldOffset(Offset = "0x78")]
    private bool[] disabledIKComponents;

    [Token(Token = "0x17001410")]
    private bool isRagdoll
    {
        [Token(Token = "0x6008950")]
        [Address(RVA = "0x2401380", Offset = "0x23FFD80", VA = "0x182401380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008950 token=0x6008950 RVA=0x2401380"); }
    }

    [Token(Token = "0x17001411")]
    private bool ikUsed
    {
        [Token(Token = "0x6008952")]
        [Address(RVA = "0x2401850", Offset = "0x2400250", VA = "0x182401850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008952 token=0x6008952 RVA=0x2401850"); }
    }

    [Token(Token = "0x6008945")]
    [Address(RVA = "0x23FFE40", Offset = "0x23FE840", VA = "0x1823FFE40")]
    public void EnableRagdoll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008945 token=0x6008945 RVA=0x23FFE40");
    }

    [Token(Token = "0x6008946")]
    [Address(RVA = "0x23FFE70", Offset = "0x23FE870", VA = "0x1823FFE70")]
    public void DisableRagdoll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008946 token=0x6008946 RVA=0x23FFE70");
    }

    [Token(Token = "0x6008947")]
    [Address(RVA = "0x23FFF40", Offset = "0x23FE940", VA = "0x1823FFF40")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008947 token=0x6008947 RVA=0x23FFF40");
    }

    [Token(Token = "0x6008948")]
    [Address(RVA = "0x2400820", Offset = "0x23FF220", VA = "0x182400820")]
    [IteratorStateMachine(typeof(_003CDisableRagdollSmooth_003Ed__21))]
    private IEnumerator DisableRagdollSmooth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008948 token=0x6008948 RVA=0x2400820");
    }

    [Token(Token = "0x6008949")]
    [Address(RVA = "0x24008C0", Offset = "0x23FF2C0", VA = "0x1824008C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008949 token=0x6008949 RVA=0x24008C0");
    }

    [Token(Token = "0x600894A")]
    [Address(RVA = "0x2400CA0", Offset = "0x23FF6A0", VA = "0x182400CA0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600894A token=0x600894A RVA=0x2400CA0");
    }

    [Token(Token = "0x600894B")]
    [Address(RVA = "0x2400CE0", Offset = "0x23FF6E0", VA = "0x182400CE0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600894B token=0x600894B RVA=0x2400CE0");
    }

    [Token(Token = "0x600894C")]
    [Address(RVA = "0x2400E20", Offset = "0x23FF820", VA = "0x182400E20")]
    private void AfterLastIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600894C token=0x600894C RVA=0x2400E20");
    }

    [Token(Token = "0x600894D")]
    [Address(RVA = "0x2400E70", Offset = "0x23FF870", VA = "0x182400E70")]
    private void AfterAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600894D token=0x600894D RVA=0x2400E70");
    }

    [Token(Token = "0x600894E")]
    [Address(RVA = "0x2400EB0", Offset = "0x23FF8B0", VA = "0x182400EB0")]
    private void OnFinalPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600894E token=0x600894E RVA=0x2400EB0");
    }

    [Token(Token = "0x600894F")]
    [Address(RVA = "0x2400EF0", Offset = "0x23FF8F0", VA = "0x182400EF0")]
    private void RagdollEnabler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600894F token=0x600894F RVA=0x2400EF0");
    }

    [Token(Token = "0x6008951")]
    [Address(RVA = "0x2401480", Offset = "0x23FFE80", VA = "0x182401480")]
    private void RecordVelocities()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008951 token=0x6008951 RVA=0x2401480");
    }

    [Token(Token = "0x6008953")]
    [Address(RVA = "0x2401AA0", Offset = "0x24004A0", VA = "0x182401AA0")]
    private void StoreLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008953 token=0x6008953 RVA=0x2401AA0");
    }

    [Token(Token = "0x6008954")]
    [Address(RVA = "0x2401C70", Offset = "0x2400670", VA = "0x182401C70")]
    private void FixTransforms(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008954 token=0x6008954 RVA=0x2401C70");
    }

    [Token(Token = "0x6008955")]
    [Address(RVA = "0x2401CE0", Offset = "0x24006E0", VA = "0x182401CE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008955 token=0x6008955 RVA=0x2401CE0");
    }

    [Token(Token = "0x6008956")]
    [Address(RVA = "0x2401EF0", Offset = "0x24008F0", VA = "0x182401EF0")]
    public RagdollUtility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008956 token=0x6008956 RVA=0x2401EF0");
    }
}
