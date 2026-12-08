// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x2001511")]
public class InteractionEffector
{
    [Token(Token = "0x4008064")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private FullBodyBipedEffector effectorType__BackingField;

    [Token(Token = "0x4008065")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private bool isPaused__BackingField;

    [Token(Token = "0x4008066")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private InteractionObject interactionObject__BackingField;

    [Token(Token = "0x4008067")]
    [FieldOffset(Offset = "0x20")]
    private Poser poser;

    [Token(Token = "0x4008068")]
    [FieldOffset(Offset = "0x28")]
    private IKEffector effector;

    [Token(Token = "0x4008069")]
    [FieldOffset(Offset = "0x30")]
    private float timer;

    [Token(Token = "0x400806A")]
    [FieldOffset(Offset = "0x34")]
    private float length;

    [Token(Token = "0x400806B")]
    [FieldOffset(Offset = "0x38")]
    private float weight;

    [Token(Token = "0x400806C")]
    [FieldOffset(Offset = "0x3C")]
    private float fadeInSpeed;

    [Token(Token = "0x400806D")]
    [FieldOffset(Offset = "0x40")]
    private float defaultPositionWeight;

    [Token(Token = "0x400806E")]
    [FieldOffset(Offset = "0x44")]
    private float defaultRotationWeight;

    [Token(Token = "0x400806F")]
    [FieldOffset(Offset = "0x48")]
    private float defaultPull;

    [Token(Token = "0x4008070")]
    [FieldOffset(Offset = "0x4C")]
    private float defaultReach;

    [Token(Token = "0x4008071")]
    [FieldOffset(Offset = "0x50")]
    private float defaultPush;

    [Token(Token = "0x4008072")]
    [FieldOffset(Offset = "0x54")]
    private float defaultPushParent;

    [Token(Token = "0x4008073")]
    [FieldOffset(Offset = "0x58")]
    private float resetTimer;

    [Token(Token = "0x4008074")]
    [FieldOffset(Offset = "0x5C")]
    private bool positionWeightUsed;

    [Token(Token = "0x4008075")]
    [FieldOffset(Offset = "0x5D")]
    private bool rotationWeightUsed;

    [Token(Token = "0x4008076")]
    [FieldOffset(Offset = "0x5E")]
    private bool pullUsed;

    [Token(Token = "0x4008077")]
    [FieldOffset(Offset = "0x5F")]
    private bool reachUsed;

    [Token(Token = "0x4008078")]
    [FieldOffset(Offset = "0x60")]
    private bool pushUsed;

    [Token(Token = "0x4008079")]
    [FieldOffset(Offset = "0x61")]
    private bool pushParentUsed;

    [Token(Token = "0x400807A")]
    [FieldOffset(Offset = "0x62")]
    private bool pickedUp;

    [Token(Token = "0x400807B")]
    [FieldOffset(Offset = "0x63")]
    private bool defaults;

    [Token(Token = "0x400807C")]
    [FieldOffset(Offset = "0x64")]
    private bool pickUpOnPostFBBIK;

    [Token(Token = "0x400807D")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 pickUpPosition;

    [Token(Token = "0x400807E")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 pausePositionRelative;

    [Token(Token = "0x400807F")]
    [FieldOffset(Offset = "0x80")]
    private Quaternion pickUpRotation;

    [Token(Token = "0x4008080")]
    [FieldOffset(Offset = "0x90")]
    private Quaternion pauseRotationRelative;

    [Token(Token = "0x4008081")]
    [FieldOffset(Offset = "0xA0")]
    private InteractionTarget interactionTarget;

    [Token(Token = "0x4008082")]
    [FieldOffset(Offset = "0xA8")]
    private Transform target;

    [Token(Token = "0x4008083")]
    [FieldOffset(Offset = "0xB0")]
    private List<bool> triggered;

    [Token(Token = "0x4008084")]
    [FieldOffset(Offset = "0xB8")]
    private InteractionSystem interactionSystem;

    [Token(Token = "0x4008085")]
    [FieldOffset(Offset = "0xC0")]
    private bool started;

    [Token(Token = "0x17001402")]
    public FullBodyBipedEffector effectorType
    {
        [Token(Token = "0x6008899")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008899 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.effectorType__BackingField;
        }
        [Token(Token = "0x600889A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600889A nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.effectorType__BackingField = value;
        }
    }

    [Token(Token = "0x17001403")]
    public bool isPaused
    {
        [Token(Token = "0x600889B")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600889B nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isPaused__BackingField;
        }
        [Token(Token = "0x600889C")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600889C nativeRVA=0xBFB2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.isPaused__BackingField = value;
        }
    }

    [Token(Token = "0x17001404")]
    public InteractionObject interactionObject
    {
        [Token(Token = "0x600889D")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600889D nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.interactionObject__BackingField;
        }
        [Token(Token = "0x600889E")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600889E token=0x600889E RVA=0x759C30"); }
    }

    [Token(Token = "0x17001405")]
    public bool inInteraction
    {
        [Token(Token = "0x600889F")]
        [Address(RVA = "0x23EEF20", Offset = "0x23ED920", VA = "0x1823EEF20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600889F token=0x600889F RVA=0x23EEF20"); }
    }

    [Token(Token = "0x17001406")]
    public float progress
    {
        [Token(Token = "0x60088A8")]
        [Address(RVA = "0x23F15A0", Offset = "0x23EFFA0", VA = "0x1823F15A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A8 token=0x60088A8 RVA=0x23F15A0"); }
    }

    [Token(Token = "0x60088A0")]
    [Address(RVA = "0x23EEFF0", Offset = "0x23ED9F0", VA = "0x1823EEFF0")]
    public InteractionEffector(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A0 token=0x60088A0 RVA=0x23EEFF0");
    }

    [Token(Token = "0x60088A1")]
    [Address(RVA = "0x23EF0C0", Offset = "0x23EDAC0", VA = "0x1823EF0C0")]
    public void Initiate(InteractionSystem interactionSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A1 token=0x60088A1 RVA=0x23EF0C0");
    }

    [Token(Token = "0x60088A2")]
    [Address(RVA = "0x23EF280", Offset = "0x23EDC80", VA = "0x1823EF280")]
    private void StoreDefaults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A2 token=0x60088A2 RVA=0x23EF280");
    }

    [Token(Token = "0x60088A3")]
    [Address(RVA = "0x23EF420", Offset = "0x23EDE20", VA = "0x1823EF420")]
    public bool ResetToDefaults(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A3 token=0x60088A3 RVA=0x23EF420");
    }

    [Token(Token = "0x60088A4")]
    [Address(RVA = "0x23EF880", Offset = "0x23EE280", VA = "0x1823EF880")]
    public bool Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A4 token=0x60088A4 RVA=0x23EF880");
    }

    [Token(Token = "0x60088A5")]
    [Address(RVA = "0x23EFC60", Offset = "0x23EE660", VA = "0x1823EFC60")]
    public bool Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A5 token=0x60088A5 RVA=0x23EFC60");
    }

    [Token(Token = "0x60088A6")]
    [Address(RVA = "0x23EFCC0", Offset = "0x23EE6C0", VA = "0x1823EFCC0")]
    public bool Start(InteractionObject interactionObject, string tag, float fadeInTime, bool interrupt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A6 token=0x60088A6 RVA=0x23EFCC0");
    }

    [Token(Token = "0x60088A7")]
    [Address(RVA = "0x23F07E0", Offset = "0x23EF1E0", VA = "0x1823F07E0")]
    public void Update(Transform root, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A7 token=0x60088A7 RVA=0x23F07E0");
    }

    [Token(Token = "0x60088A9")]
    [Address(RVA = "0x23F15E0", Offset = "0x23EFFE0", VA = "0x1823F15E0")]
    private void TriggerUntriggeredEvents(bool checkTime, out bool pickUp, out bool pause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088A9 token=0x60088A9 RVA=0x23F15E0");
    }

    [Token(Token = "0x60088AA")]
    [Address(RVA = "0x23F18F0", Offset = "0x23F02F0", VA = "0x1823F18F0")]
    private void PickUp(Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088AA token=0x60088AA RVA=0x23F18F0");
    }

    [Token(Token = "0x60088AB")]
    [Address(RVA = "0x23F1CC0", Offset = "0x23F06C0", VA = "0x1823F1CC0")]
    public bool Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088AB token=0x60088AB RVA=0x23F1CC0");
    }

    [Token(Token = "0x60088AC")]
    [Address(RVA = "0x23F20F0", Offset = "0x23F0AF0", VA = "0x1823F20F0")]
    public void OnPostFBBIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088AC token=0x60088AC RVA=0x23F20F0");
    }
}
