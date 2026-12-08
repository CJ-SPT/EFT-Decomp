// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013EF")]
public abstract class AbstractAnimatorControllerState : AbstractState, IParameterValueChangedListener
{
    [Token(Token = "0x400793B")]
    [FieldOffset(Offset = "0x30")]
    internal AbstractStateMachine _parentStateMachine;

    [Token(Token = "0x400793C")]
    [FieldOffset(Offset = "0x38")]
    internal List<AnimatorControllerTransition> _outTransitions;

    [Token(Token = "0x400793D")]
    [FieldOffset(Offset = "0x40")]
    internal readonly float SpeedMultiplier;

    [Token(Token = "0x400793E")]
    [FieldOffset(Offset = "0x48")]
    internal readonly AnimatorParameter SpeedAnimatorParameterMultiplier;

    [Token(Token = "0x400793F")]
    [FieldOffset(Offset = "0x50")]
    public List<AnimatorControllerTransition> _outTransitions__WITH_EXIT_TIME;

    [Token(Token = "0x4007940")]
    [FieldOffset(Offset = "0x58")]
    private bool _hasSuccedConditions__WITH_EXIT_TIME;

    [Token(Token = "0x4007941")]
    [FieldOffset(Offset = "0x60")]
    public List<AnimatorControllerTransition> _outTransitions__NO_EXIT_TIME;

    [Token(Token = "0x4007942")]
    [FieldOffset(Offset = "0x68")]
    private bool _hasSuccedConditions__NO_EXIT_TIME;

    [Token(Token = "0x4007943")]
    [FieldOffset(Offset = "0x69")]
    private bool _isTransitionConditionsDirty;

    [Token(Token = "0x4007944")]
    [FieldOffset(Offset = "0x6A")]
    private bool _isMotionDurationDirty;

    [Token(Token = "0x4007945")]
    [FieldOffset(Offset = "0x6C")]
    private float _cachedMotionDuration;

    [Token(Token = "0x17001303")]
    public abstract bool Loop
    {
        [Token(Token = "0x6008137")]
        get;
    }

    [Token(Token = "0x17001304")]
    public int OutTransitionsCount
    {
        [Token(Token = "0x600813B")]
        [Address(RVA = "0x2333C00", Offset = "0x2332600", VA = "0x182333C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600813B token=0x600813B RVA=0x2333C00"); }
    }

    [Token(Token = "0x17001305")]
    protected abstract float RealMotionDuration
    {
        [Token(Token = "0x600813D")]
        get;
    }

    [Token(Token = "0x17001306")]
    public float Real
    {
        [Token(Token = "0x600813E")]
        [Address(RVA = "0x8F3160", Offset = "0x8F1B60", VA = "0x1808F3160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600813E token=0x600813E RVA=0x8F3160"); }
    }

    [Token(Token = "0x17001307")]
    public float MotionDuration
    {
        [Token(Token = "0x600813F")]
        [Address(RVA = "0x2333CD0", Offset = "0x23326D0", VA = "0x182333CD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600813F token=0x600813F RVA=0x2333CD0"); }
    }

    [Token(Token = "0x17001308")]
    public AbstractStateMachine ParentStateMachine
    {
        [Token(Token = "0x6008140")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06008140 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._parentStateMachine;
        }
    }

    [Token(Token = "0x6008138")]
    [Address(RVA = "0x23337C0", Offset = "0x23321C0", VA = "0x1823337C0", Slot = "6")]
    public override void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008138 token=0x6008138 RVA=0x23337C0");
    }

    [Token(Token = "0x6008139")]
    [Address(RVA = "0x2333910", Offset = "0x2332310", VA = "0x182333910")]
    protected AbstractAnimatorControllerState(
        string name,
        int hash,
        List<AnimatorControllerTransition> outTransitions,
        float speedMultiplier,
        AnimatorParameter speedAnimatorParameterMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008139 token=0x6008139 RVA=0x2333910");
    }

    [Token(Token = "0x600813A")]
    [Address(RVA = "0x2333B40", Offset = "0x2332540", VA = "0x182333B40")]
    protected AbstractAnimatorControllerState(
        string name,
        int hash,
        float speedMultiplier,
        AnimatorParameter speedAnimatorParameterMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600813A token=0x600813A RVA=0x2333B40");
    }

    [Token(Token = "0x600813C")]
    [Address(RVA = "0x2333C50", Offset = "0x2332650", VA = "0x182333C50")]
    public AnimatorControllerTransition GetOutTransition(int outTransitionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600813C token=0x600813C RVA=0x2333C50");
    }

    [Token(Token = "0x6008141")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    public IEnumerable<AnimatorControllerTransition> GetOutTransitions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008141 token=0x6008141 RVA=0x72C150");
    }

    [Token(Token = "0x6008142")]
    [Address(RVA = "0x2333DC0", Offset = "0x23327C0", VA = "0x182333DC0")]
    public void OnStateEnter(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008142 token=0x6008142 RVA=0x2333DC0");
    }

    [Token(Token = "0x6008143")]
    [Address(RVA = "0x2333E80", Offset = "0x2332880", VA = "0x182333E80")]
    public void OnStateUpdate(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008143 token=0x6008143 RVA=0x2333E80");
    }

    [Token(Token = "0x6008144")]
    [Address(RVA = "0x2333F40", Offset = "0x2332940", VA = "0x182333F40")]
    public void OnStateExit(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008144 token=0x6008144 RVA=0x2333F40");
    }

    [Token(Token = "0x6008145")]
    [Address(RVA = "0x2334000", Offset = "0x2332A00", VA = "0x182334000")]
    public void OnStateMove(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008145 token=0x6008145 RVA=0x2334000");
    }

    [Token(Token = "0x6008146")]
    [Address(RVA = "0x23340C0", Offset = "0x2332AC0", VA = "0x1823340C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008146 token=0x6008146 RVA=0x23340C0");
    }

    [Token(Token = "0x6008147")]
    [Address(RVA = "0x2334380", Offset = "0x2332D80", VA = "0x182334380", Slot = "7")]
    public void OnParameterValueChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008147 token=0x6008147 RVA=0x2334380");
    }

    [Token(Token = "0x6008148")]
    [Address(RVA = "0x2334390", Offset = "0x2332D90", VA = "0x182334390")]
    public AnimatorControllerTransition GetInterruptedTriggeredTransition(
        AbstractAnimatorControllerState current,
        AbstractAnimatorControllerState next,
        float currentStateAbsTime,
        float nextStateAbsTime,
        float dt,
        AnimatorControllerTransition currentTransition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008148 token=0x6008148 RVA=0x2334390");
    }

    [Token(Token = "0x6008149")]
    [Address(RVA = "0x2334680", Offset = "0x2333080", VA = "0x182334680")]
    public AnimatorControllerTransition GetTriggeredTransition(float absoluteStartFrameTime, float absoluteEndFrameTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008149 token=0x6008149 RVA=0x2334680");
    }

    [Token(Token = "0x600814A")]
    [Address(RVA = "0x2334870", Offset = "0x2333270", VA = "0x182334870")]
    private bool IsOrderedInterruptionFailed(AnimatorControllerTransition currentTransition, AnimatorControllerTransition transition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600814A token=0x600814A RVA=0x2334870");
    }

    [Token(Token = "0x600814B")]
    [Address(RVA = "0x23348C0", Offset = "0x23332C0", VA = "0x1823348C0", Slot = "5")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600814B token=0x600814B RVA=0x23348C0");
    }

    [Token(Token = "0x600814C")]
    [Address(RVA = "0x2334380", Offset = "0x2332D80", VA = "0x182334380")]
    public void MarkDependentParameterDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600814C token=0x600814C RVA=0x2334380");
    }

    [Token(Token = "0x600814D")]
    [Address(RVA = "0x2334C70", Offset = "0x2333670", VA = "0x182334C70")]
    public void MarkTransitionDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600814D token=0x600814D RVA=0x2334C70");
    }
}
