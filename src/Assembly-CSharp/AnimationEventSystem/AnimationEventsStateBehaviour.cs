// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using AnimationSystem;
using FastAnimatorSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace AnimationEventSystem;

[Token(Token = "0x200148C")]
[StateBehaviorConverter(typeof(AnimationEventsStateBehaviourConverter))]
public class AnimationEventsStateBehaviour : StateMachineBehaviour, IEventBehaviour, IStateBehaviour
{
    [Token(Token = "0x4007CF4")]
    [FieldOffset(Offset = "0x18")]
    public AnimationEventsContainer EventsContainer;

    [Token(Token = "0x4007CF5")]
    [FieldOffset(Offset = "0x20")]
    public string FullName;

    [Token(Token = "0x4007CF6")]
    [FieldOffset(Offset = "0x28")]
    public int FullNameHash;

    [Token(Token = "0x4007CF7")]
    [FieldOffset(Offset = "0x30")]
    public AnimatorControllerStaticData EventsData;

    [Token(Token = "0x4007CF8")]
    [FieldOffset(Offset = "0x38")]
    public int EventsListId;

    [Token(Token = "0x4007CF9")]
    [FieldOffset(Offset = "0x40")]
    private UnityAnimatorWrapper _animatorWrapper;

    [Token(Token = "0x1700137F")]
    [CanBeNull]
    public List<AnimationEvent> AnimationEvents
    {
        [Token(Token = "0x6008438")]
        [Address(RVA = "0x236A3B0", Offset = "0x2368DB0", VA = "0x18236A3B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008438 token=0x6008438 RVA=0x236A3B0"); }
    }

    [Token(Token = "0x17001380")]
    private AnimationEventsContainer AnimationEventSystem_002EIEventBehaviour_002EEventsContainer
    {
        [Token(Token = "0x6008439")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06008439 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventsContainer;
        }
        [Token(Token = "0x600843A")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "19")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600843A token=0x600843A RVA=0x759C30"); }
    }

    [Token(Token = "0x17001381")]
    private int AnimationEventSystem_002EIEventBehaviour_002EFullNameHash
    {
        [Token(Token = "0x600843B")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "20")]
        get
        {
            // Reimplemented token=0x0600843B nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FullNameHash;
        }
    }

    [Token(Token = "0x600843C")]
    [Address(RVA = "0x236A550", Offset = "0x2368F50", VA = "0x18236A550")]
    private void Init(Animator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600843C token=0x600843C RVA=0x236A550");
    }

    [Token(Token = "0x600843D")]
    [Address(RVA = "0x236A5F0", Offset = "0x2368FF0", VA = "0x18236A5F0", Slot = "4")]
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600843D token=0x600843D RVA=0x236A5F0");
    }

    [Token(Token = "0x600843E")]
    [Address(RVA = "0x236A6F0", Offset = "0x23690F0", VA = "0x18236A6F0", Slot = "5")]
    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600843E token=0x600843E RVA=0x236A6F0");
    }

    [Token(Token = "0x600843F")]
    [Address(RVA = "0x236A800", Offset = "0x2369200", VA = "0x18236A800", Slot = "6")]
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600843F token=0x600843F RVA=0x236A800");
    }

    [Token(Token = "0x6008440")]
    [Address(RVA = "0x236A910", Offset = "0x2369310", VA = "0x18236A910")]
    public AnimationEventsStateBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008440 token=0x6008440 RVA=0x236A910");
    }
}
