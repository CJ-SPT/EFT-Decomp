// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationSystem;
using FastAnimatorSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace DefaultNamespace;

[Token(Token = "0x2001012")]
[IgnoreInFastAnimationSystem]
public class LayerWeightStateController : StateMachineBehaviour, IStateBehaviour
{
    [Token(Token = "0x4006413")]
    [FieldOffset(Offset = "0x18")]
    public int TargetLayerIndex;

    [Token(Token = "0x4006414")]
    [FieldOffset(Offset = "0x1C")]
    public float StartValue;

    [Token(Token = "0x4006415")]
    [FieldOffset(Offset = "0x20")]
    public float EndValue;

    [Token(Token = "0x4006416")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve LayerWeight;

    [Token(Token = "0x4006417")]
    [FieldOffset(Offset = "0x30")]
    private UnityAnimatorWrapper _animatorWrapper;

    [Token(Token = "0x6006BCF")]
    [Address(RVA = "0x21773A0", Offset = "0x2175DA0", VA = "0x1821773A0", Slot = "4")]
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BCF token=0x6006BCF RVA=0x21773A0");
    }

    [Token(Token = "0x6006BD0")]
    [Address(RVA = "0x21773E0", Offset = "0x2175DE0", VA = "0x1821773E0", Slot = "5")]
    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD0 token=0x6006BD0 RVA=0x21773E0");
    }

    [Token(Token = "0x6006BD1")]
    [Address(RVA = "0x21774A0", Offset = "0x2175EA0", VA = "0x1821774A0", Slot = "6")]
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD1 token=0x6006BD1 RVA=0x21774A0");
    }

    [Token(Token = "0x6006BD2")]
    [Address(RVA = "0x21774E0", Offset = "0x2175EE0", VA = "0x1821774E0")]
    private void Init(Animator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD2 token=0x6006BD2 RVA=0x21774E0");
    }

    [Token(Token = "0x6006BD3")]
    [Address(RVA = "0x2177580", Offset = "0x2175F80", VA = "0x182177580")]
    public LayerWeightStateController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD3 token=0x6006BD3 RVA=0x2177580");
    }
}
