// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace AnimationEventSystem;

[Serializable]
[Token(Token = "0x2001480")]
public class AnimationEventsContainer : ICloneable
{
    [Token(Token = "0x2001481")]
    private class AnimatorEventsControllerLogger : AbstractLogger
    {
        [Token(Token = "0x2001482")]
        private struct LoggedInfo
        {
            [Token(Token = "0x4007CD7")]
            [FieldOffset(Offset = "0x0")]
            public int stateHash;

            [Token(Token = "0x4007CD8")]
            [FieldOffset(Offset = "0x4")]
            public EUpdateType UpdateType;
        }

        [Token(Token = "0x4007CD6")]
        [FieldOffset(Offset = "0x48")]
        private LoggedInfo _previousLoggedInfo;

        [Token(Token = "0x6008418")]
        [Address(RVA = "0x2366A80", Offset = "0x2365480", VA = "0x182366A80")]
        public AnimatorEventsControllerLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008418 token=0x6008418 RVA=0x2366A80");
        }

        [Token(Token = "0x6008419")]
        [Address(RVA = "0x2366B00", Offset = "0x2365500", VA = "0x182366B00")]
        public void LogEventsCheck(
            IAnimator animator,
            in AnimatorStateInfoWrapper stateInfo,
            int layerIndex,
            EUpdateType updateType,
            float previousNormalizedTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008419 token=0x6008419 RVA=0x2366B00");
        }

        [Token(Token = "0x600841A")]
        [Address(RVA = "0x2367200", Offset = "0x2365C00", VA = "0x182367200")]
        private bool IsLogEnabledAndTimeToLog(in AnimatorStateInfoWrapper stateInfo, EUpdateType updateType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600841A token=0x600841A RVA=0x2367200");
        }

        [Token(Token = "0x600841B")]
        [Address(RVA = "0x2367220", Offset = "0x2365C20", VA = "0x182367220")]
        public void DebugAnimatorsSwitch(
            IAnimator previousAnimator,
            IAnimator animator,
            in AnimatorStateInfoWrapper stateInfo,
            int layerIndex,
            EUpdateType updateType
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600841B token=0x600841B RVA=0x2367220");
        }

        [Token(Token = "0x600841C")]
        [Address(RVA = "0x23674C0", Offset = "0x2365EC0", VA = "0x1823674C0")]
        public void LogEventTimeCheck(AnimationEvent animationEvent, float previousNormalizedTime, float normalizedTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600841C token=0x600841C RVA=0x23674C0");
        }
    }

    [Token(Token = "0x2001483")]
    public enum EUpdateType
    {
        [Token(Token = "0x4007CDA")]
        OnEnter,

        [Token(Token = "0x4007CDB")]
        OnUpdate,

        [Token(Token = "0x4007CDC")]
        OnExit,
    }

    [Token(Token = "0x4007CCD")]
    private const float ALMOST_ONE = 0.99999f;

    [Token(Token = "0x4007CCE")]
    private const float A_BIT_GREATER_THAN_ONE = 1.00001f;

    [Token(Token = "0x4007CCF")]
    private const float MIN_DIFF = 1E-05f;

    [Token(Token = "0x4007CD0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly AnimatorEventsControllerLogger Logger;

    [Token(Token = "0x4007CD1")]
    [FieldOffset(Offset = "0x10")]
    private bool _previousLoop;

    [Token(Token = "0x4007CD2")]
    [FieldOffset(Offset = "0x14")]
    private float _previousNormalizedTime;

    [Token(Token = "0x4007CD3")]
    [FieldOffset(Offset = "0x18")]
    private IAnimator _previousAnimator;

    [Token(Token = "0x4007CD4")]
    [FieldOffset(Offset = "0x20")]
    private IAnimationEventsConsumer _eventsConsumer;

    [Token(Token = "0x4007CD5")]
    [FieldOffset(Offset = "0x28")]
    private bool _hasEventsAndConsumerCache;

    [Token(Token = "0x600840B")]
    [Address(RVA = "0xF0FA40", Offset = "0xF0E440", VA = "0x180F0FA40", Slot = "5")]
    public virtual void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600840B token=0x600840B RVA=0xF0FA40");
    }

    [Token(Token = "0x600840C")]
    [Address(RVA = "0x2365C00", Offset = "0x2364600", VA = "0x182365C00")]
    public void SetEventsConsumer([NotNull] IAnimationEventsConsumer consumer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600840C token=0x600840C RVA=0x2365C00");
    }

    [Token(Token = "0x600840D")]
    [Address(RVA = "0x2365C60", Offset = "0x2364660", VA = "0x182365C60")]
    public void UnsetEventsConsumer([NotNull] IAnimationEventsConsumer consumer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600840D token=0x600840D RVA=0x2365C60");
    }

    [Token(Token = "0x600840E")]
    [Address(RVA = "0x2365E40", Offset = "0x2364840", VA = "0x182365E40", Slot = "4")]
    public object Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600840E token=0x600840E RVA=0x2365E40");
    }

    [Token(Token = "0x600840F")]
    [Address(RVA = "0x2365E80", Offset = "0x2364880", VA = "0x182365E80")]
    public void OnStateEnter(
        IAnimator animator,
        in AnimatorStateInfoWrapper stateInfo,
        int layerIndex,
        List<AnimationEvent> animationEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600840F token=0x600840F RVA=0x2365E80");
    }

    [Token(Token = "0x6008410")]
    [Address(RVA = "0x2365EB0", Offset = "0x23648B0", VA = "0x182365EB0")]
    public void OnStateUpdate(
        IAnimator animator,
        in AnimatorStateInfoWrapper stateInfo,
        int layerIndex,
        List<AnimationEvent> animationEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008410 token=0x6008410 RVA=0x2365EB0");
    }

    [Token(Token = "0x6008411")]
    [Address(RVA = "0x2365EE0", Offset = "0x23648E0", VA = "0x182365EE0")]
    public void OnStateExit(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, List<AnimationEvent> animationEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008411 token=0x6008411 RVA=0x2365EE0");
    }

    [Token(Token = "0x6008412")]
    [Address(RVA = "0x2365F10", Offset = "0x2364910", VA = "0x182365F10")]
    private void CheckEvents(
        IAnimator animator,
        in AnimatorStateInfoWrapper stateInfo,
        int layerIndex,
        EUpdateType updateType,
        List<AnimationEvent> animationEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008412 token=0x6008412 RVA=0x2365F10");
    }

    [Token(Token = "0x6008413")]
    [Address(RVA = "0x2366360", Offset = "0x2364D60", VA = "0x182366360")]
    private bool HasConsumerAndEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008413 token=0x6008413 RVA=0x2366360");
    }

    [Token(Token = "0x6008414")]
    [Address(RVA = "0x2366370", Offset = "0x2364D70", VA = "0x182366370")]
    private void CheckEventsTime(
        IAnimator animator,
        in AnimatorStateInfoWrapper stateInfo,
        float previousNormalizedTime,
        float normalizedTime,
        List<AnimationEvent> animationEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008414 token=0x6008414 RVA=0x2366370");
    }

    [Token(Token = "0x6008415")]
    [Address(RVA = "0x2366870", Offset = "0x2365270", VA = "0x182366870")]
    private void FireEvent(AnimationEvent @event, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008415 token=0x6008415 RVA=0x2366870");
    }

    [Token(Token = "0x6008416")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AnimationEventsContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008416 token=0x6008416 RVA=0x6C2000");
    }

    [Token(Token = "0x6008417")]
    [Address(RVA = "0x2366960", Offset = "0x2365360", VA = "0x182366960")]
    static AnimationEventsContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008417 token=0x6008417 RVA=0x2366960");
    }
}
