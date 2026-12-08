// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationEventSystem;
using AnimationSystem;
using FastAnimatorSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BB0")]
[IgnoreInFastAnimationSystem]
public class LActionState : StateMachineBehaviour, IStateBehaviour
{
    [Token(Token = "0x2000BB1")]
    public class LActionStateContext
    {
        [Token(Token = "0x40045F6")]
        [FieldOffset(Offset = "0x10")]
        private bool _fired;

        [Token(Token = "0x40045F7")]
        [FieldOffset(Offset = "0x11")]
        private bool _increase;

        [Token(Token = "0x40045F8")]
        [FieldOffset(Offset = "0x14")]
        private int _layerIndex;

        [Token(Token = "0x40045F9")]
        [FieldOffset(Offset = "0x18")]
        private bool _ready;

        [Token(Token = "0x40045FA")]
        [FieldOffset(Offset = "0x20")]
        private readonly AnimationCurve _layerWeight;

        [Token(Token = "0x40045FB")]
        [FieldOffset(Offset = "0x28")]
        private readonly float _startTreshold;

        [Token(Token = "0x60052D7")]
        [Address(RVA = "0x1EAF140", Offset = "0x1EADB40", VA = "0x181EAF140")]
        public LActionStateContext(LActionSetup setup)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D7 token=0x60052D7 RVA=0x1EAF140");
        }

        [Token(Token = "0x60052D8")]
        [Address(RVA = "0x1EAF1C0", Offset = "0x1EADBC0", VA = "0x181EAF1C0")]
        public LActionStateContext(AnimationCurve layerWeight, float startTreshold)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D8 token=0x60052D8 RVA=0x1EAF1C0");
        }

        [Token(Token = "0x60052D9")]
        [Address(RVA = "0x1EAF230", Offset = "0x1EADC30", VA = "0x181EAF230")]
        public void OnStateEnter(IAnimator animator, AnimatorStateInfoWrapper stateInfo, int layerIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D9 token=0x60052D9 RVA=0x1EAF230");
        }

        [Token(Token = "0x60052DA")]
        [Address(RVA = "0x1EAF430", Offset = "0x1EADE30", VA = "0x181EAF430")]
        public void OnStateUpdate(IAnimator animator, AnimatorStateInfoWrapper stateInfo, int layerIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052DA token=0x60052DA RVA=0x1EAF430");
        }

        [Token(Token = "0x60052DB")]
        [Address(RVA = "0x1EAF730", Offset = "0x1EAE130", VA = "0x181EAF730")]
        public void OnStateExit(IAnimator animator, AnimatorStateInfoWrapper stateInfo, int layerIndex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052DB token=0x60052DB RVA=0x1EAF730");
        }
    }

    [Token(Token = "0x40045F2")]
    [FieldOffset(Offset = "0x18")]
    private UnityAnimatorWrapper _animatorWrapper;

    [Token(Token = "0x40045F3")]
    [FieldOffset(Offset = "0x20")]
    public AnimatorControllerStaticData StaticData;

    [Token(Token = "0x40045F4")]
    [FieldOffset(Offset = "0x28")]
    public int LActionSetupId;

    [Token(Token = "0x40045F5")]
    [FieldOffset(Offset = "0x30")]
    private LActionStateContext _context;

    [Token(Token = "0x17000CC7")]
    public LActionSetup Setup
    {
        [Token(Token = "0x60052D0")]
        [Address(RVA = "0x1EAEBE0", Offset = "0x1EAD5E0", VA = "0x181EAEBE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D0 token=0x60052D0 RVA=0x1EAEBE0"); }
    }

    [Token(Token = "0x17000CC8")]
    private LActionStateContext Context
    {
        [Token(Token = "0x60052D1")]
        [Address(RVA = "0x1EAEC60", Offset = "0x1EAD660", VA = "0x181EAEC60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D1 token=0x60052D1 RVA=0x1EAEC60"); }
    }

    [Token(Token = "0x60052D2")]
    [Address(RVA = "0x1EAEE20", Offset = "0x1EAD820", VA = "0x181EAEE20", Slot = "4")]
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D2 token=0x60052D2 RVA=0x1EAEE20");
    }

    [Token(Token = "0x60052D3")]
    [Address(RVA = "0x1EAEEF0", Offset = "0x1EAD8F0", VA = "0x181EAEEF0", Slot = "5")]
    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D3 token=0x60052D3 RVA=0x1EAEEF0");
    }

    [Token(Token = "0x60052D4")]
    [Address(RVA = "0x1EAEFC0", Offset = "0x1EAD9C0", VA = "0x181EAEFC0", Slot = "6")]
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D4 token=0x60052D4 RVA=0x1EAEFC0");
    }

    [Token(Token = "0x60052D5")]
    [Address(RVA = "0x1EAF090", Offset = "0x1EADA90", VA = "0x181EAF090")]
    private void Init(Animator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D5 token=0x60052D5 RVA=0x1EAF090");
    }

    [Token(Token = "0x60052D6")]
    [Address(RVA = "0x1EAF130", Offset = "0x1EADB30", VA = "0x181EAF130")]
    public LActionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052D6 token=0x60052D6 RVA=0x1EAF130");
    }
}
