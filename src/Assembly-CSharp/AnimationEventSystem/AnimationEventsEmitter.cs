// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace AnimationEventSystem;

[Token(Token = "0x2001485")]
public class AnimationEventsEmitter : IAnimationEventsConsumer, IDisposable
{
    [Token(Token = "0x2001486")]
    public class AnimationEventsEmitterLogger : AbstractLogger
    {
        [Token(Token = "0x4007CE5")]
        [FieldOffset(Offset = "0x48")]
        private readonly AnimationEventsEmitter _animationEventsEmitter;

        [Token(Token = "0x4007CE6")]
        [FieldOffset(Offset = "0x50")]
        private readonly string _animControllerName;

        [Token(Token = "0x4007CE7")]
        [FieldOffset(Offset = "0x58")]
        private readonly string _distinctId;

        [Token(Token = "0x600842D")]
        [Address(RVA = "0x2368D70", Offset = "0x2367770", VA = "0x182368D70")]
        public AnimationEventsEmitterLogger(AnimationEventsEmitter animationEventsEmitter, string distinctId = "undefined")
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600842D token=0x600842D RVA=0x2368D70");
        }

        [Token(Token = "0x600842E")]
        [Address(RVA = "0x2368F60", Offset = "0x2367960", VA = "0x182368F60")]
        public void WarnNoHandler(string functionName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600842E token=0x600842E RVA=0x2368F60");
        }

        [Token(Token = "0x600842F")]
        [Address(RVA = "0x2369080", Offset = "0x2367A80", VA = "0x182369080")]
        public void TraceEventTestPassed(
            AnimationEvent e,
            bool conditionsPassed,
            float normalizedTime,
            IAnimator animator,
            in AnimatorStateInfoWrapper stateInfo
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600842F token=0x600842F RVA=0x2369080");
        }

        [Token(Token = "0x6008430")]
        [Address(RVA = "0x2369B90", Offset = "0x2368590", VA = "0x182369B90")]
        public void EventPuttedToDelayedEventsQueue(
            AnimationEvent e,
            IAnimator animator,
            in AnimatorStateInfoWrapper stateInfo,
            float normalizedTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008430 token=0x6008430 RVA=0x2369B90");
        }
    }

    [Token(Token = "0x2001487")]
    public enum EEmitType
    {
        [Token(Token = "0x4007CE9")]
        EmitOnAnimatorUpdate,

        [Token(Token = "0x4007CEA")]
        EmitOnDemand,
    }

    [Token(Token = "0x2001488")]
    private struct DelayedEventInfo
    {
        [Token(Token = "0x4007CEB")]
        [FieldOffset(Offset = "0x0")]
        public readonly IAnimator Animator;

        [Token(Token = "0x4007CEC")]
        [FieldOffset(Offset = "0x8")]
        public readonly float NormalizedTime;

        [Token(Token = "0x4007CED")]
        [FieldOffset(Offset = "0x10")]
        public readonly AnimationEvent AnimationEvent;

        [Token(Token = "0x4007CEE")]
        [FieldOffset(Offset = "0x18")]
        public readonly AnimatorStateInfoWrapper StateInfo;

        [Token(Token = "0x6008431")]
        [Address(RVA = "0x2369F30", Offset = "0x2368930", VA = "0x182369F30")]
        public DelayedEventInfo(
            AnimationEvent animationEvent,
            IAnimator animator,
            in AnimatorStateInfoWrapper stateInfo,
            float normalizedTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008431 token=0x6008431 RVA=0x2369F30");
        }
    }

    [Token(Token = "0x4007CDD")]
    [FieldOffset(Offset = "0x10")]
    private AnimationEventsEmitterLogger _logger;

    [Token(Token = "0x4007CDE")]
    [FieldOffset(Offset = "0x18")]
    private IAnimator _animator;

    [Token(Token = "0x4007CDF")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<int, AnimationEventParameter> m_OnEventAction;

    [Token(Token = "0x4007CE0")]
    [FieldOffset(Offset = "0x28")]
    private EEmitType _emitType;

    [Token(Token = "0x4007CE1")]
    [FieldOffset(Offset = "0x30")]
    private readonly Queue<DelayedEventInfo> _delayedEvents;

    [Token(Token = "0x4007CE2")]
    [FieldOffset(Offset = "0x38")]
    private HashSet<IEventBehaviour> _animationEventsStateBehaviours;

    [Token(Token = "0x4007CE3")]
    [FieldOffset(Offset = "0x40")]
    private AnimationEventsSequenceData _eventsSequenceData;

    [Token(Token = "0x4007CE4")]
    [FieldOffset(Offset = "0x48")]
    private List<IEventBehaviour> _eventBehaviours;

    [Token(Token = "0x1700137C")]
    public AnimationEventsSequenceData EventsSequenceData
    {
        [Token(Token = "0x6008420")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06008420 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._eventsSequenceData;
        }
    }

    [Token(Token = "0x1400015E")]
    public event Action<int, AnimationEventParameter> OnEventAction
    {
        [Token(Token = "0x600841E")]
        [Address(RVA = "0x2367720", Offset = "0x2366120", VA = "0x182367720")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600841E token=0x600841E RVA=0x2367720"); }
        [Token(Token = "0x600841F")]
        [Address(RVA = "0x2367830", Offset = "0x2366230", VA = "0x182367830")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600841F token=0x600841F RVA=0x2367830"); }
    }

    [Token(Token = "0x6008421")]
    [Address(RVA = "0x2367940", Offset = "0x2366340", VA = "0x182367940")]
    public void SetAnimator(IAnimator animator, EEmitType emitType, string distinctId = "undefined", bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008421 token=0x6008421 RVA=0x2367940");
    }

    [Token(Token = "0x6008422")]
    [Address(RVA = "0x2367B00", Offset = "0x2366500", VA = "0x182367B00")]
    public void RemoveBindedAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008422 token=0x6008422 RVA=0x2367B00");
    }

    [Token(Token = "0x6008423")]
    [Address(RVA = "0x2367B70", Offset = "0x2366570", VA = "0x182367B70", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008423 token=0x6008423 RVA=0x2367B70");
    }

    [Token(Token = "0x6008424")]
    [Address(RVA = "0x2367B80", Offset = "0x2366580", VA = "0x182367B80")]
    public void SubscribeToAnimatorEvent(IEventBehaviour behaviour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008424 token=0x6008424 RVA=0x2367B80");
    }

    [Token(Token = "0x6008425")]
    [Address(RVA = "0x2367C80", Offset = "0x2366680", VA = "0x182367C80")]
    public void UnsubscribeToAnimatorEvent(IEventBehaviour behaviour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008425 token=0x6008425 RVA=0x2367C80");
    }

    [Token(Token = "0x6008426")]
    [Address(RVA = "0x2367D10", Offset = "0x2366710", VA = "0x182367D10")]
    private void SubscribeToAnimatorEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008426 token=0x6008426 RVA=0x2367D10");
    }

    [Token(Token = "0x6008427")]
    [Address(RVA = "0x2367DB0", Offset = "0x23667B0", VA = "0x182367DB0")]
    private void UnsubscribeEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008427 token=0x6008427 RVA=0x2367DB0");
    }

    [Token(Token = "0x6008428")]
    [Address(RVA = "0x2368030", Offset = "0x2366A30", VA = "0x182368030", Slot = "4")]
    private void AnimationEventSystem_002EIAnimationEventsConsumer_002EReceiveEvent(
        AnimationEvent animationEvent,
        IAnimator animator,
        in AnimatorStateInfoWrapper animatorStateInfo,
        float normalizedTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008428 token=0x6008428 RVA=0x2368030");
    }

    [Token(Token = "0x6008429")]
    [Address(RVA = "0x2368190", Offset = "0x2366B90", VA = "0x182368190")]
    private void SendEvent(string functionName, int functionNameHash, AnimationEventParameter parameter, int stateShortNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008429 token=0x6008429 RVA=0x2368190");
    }

    [Token(Token = "0x600842A")]
    [Address(RVA = "0x2368320", Offset = "0x2366D20", VA = "0x182368320")]
    public void EmitEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600842A token=0x600842A RVA=0x2368320");
    }

    [Token(Token = "0x600842B")]
    [Address(RVA = "0x23685E0", Offset = "0x2366FE0", VA = "0x1823685E0")]
    private void FireEventIfConditionsPassed(
        AnimationEvent @event,
        IAnimator animator,
        in AnimatorStateInfoWrapper stateInfo,
        float normalizedTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600842B token=0x600842B RVA=0x23685E0");
    }

    [Token(Token = "0x600842C")]
    [Address(RVA = "0x23688C0", Offset = "0x23672C0", VA = "0x1823688C0")]
    public AnimationEventsEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600842C token=0x600842C RVA=0x23688C0");
    }
}
