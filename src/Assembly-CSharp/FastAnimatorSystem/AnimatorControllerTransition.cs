// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013E4")]
public sealed class AnimatorControllerTransition : AbstractState, IParameterValueChangedListener
{
    [Token(Token = "0x4007916")]
    [FieldOffset(Offset = "0x30")]
    public readonly AbstractAnimatorControllerState DestinationState;

    [Token(Token = "0x4007917")]
    [FieldOffset(Offset = "0x38")]
    public readonly AbstractAnimatorControllerState SourceState;

    [Token(Token = "0x4007918")]
    [FieldOffset(Offset = "0x40")]
    public readonly bool IsMuted;

    [Token(Token = "0x4007919")]
    [FieldOffset(Offset = "0x41")]
    public readonly bool IsSolo;

    [Token(Token = "0x400791A")]
    [FieldOffset(Offset = "0x42")]
    public readonly bool IsFixedDuration;

    [Token(Token = "0x400791B")]
    [FieldOffset(Offset = "0x44")]
    public readonly float ExitTimeNormalized;

    [Token(Token = "0x400791C")]
    [FieldOffset(Offset = "0x48")]
    public readonly float Duration;

    [Token(Token = "0x400791D")]
    [FieldOffset(Offset = "0x4C")]
    public readonly bool HasExitTime;

    [Token(Token = "0x400791E")]
    [FieldOffset(Offset = "0x50")]
    public readonly float NormalizedDestinationStateOffset;

    [Token(Token = "0x400791F")]
    [FieldOffset(Offset = "0x58")]
    public readonly TransitionCondition[] Conditions;

    [Token(Token = "0x4007920")]
    [FieldOffset(Offset = "0x60")]
    public readonly ETransitionInterruptionSource InterruptionSource;

    [Token(Token = "0x4007921")]
    [FieldOffset(Offset = "0x64")]
    public readonly bool IsOrderedInterruption;

    [Token(Token = "0x4007922")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private int OrderIndex__BackingField;

    [Token(Token = "0x4007923")]
    [FieldOffset(Offset = "0x6C")]
    private bool _isDirty;

    [Token(Token = "0x4007924")]
    [FieldOffset(Offset = "0x6D")]
    private bool _cachedValue;

    [Token(Token = "0x170012F2")]
    public int OrderIndex
    {
        [Token(Token = "0x60080EA")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060080EA nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OrderIndex__BackingField;
        }
        [Token(Token = "0x60080EB")]
        [Address(RVA = "0x8F0E70", Offset = "0x8EF870", VA = "0x1808F0E70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060080EB nativeRVA=0x8F0E70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OrderIndex__BackingField = value;
        }
    }

    [Token(Token = "0x60080EC")]
    [Address(RVA = "0x2330710", Offset = "0x232F110", VA = "0x182330710", Slot = "6")]
    public override void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080EC token=0x60080EC RVA=0x2330710");
    }

    [Token(Token = "0x60080ED")]
    [Address(RVA = "0x2330720", Offset = "0x232F120", VA = "0x182330720")]
    public AnimatorControllerTransition(
        string name,
        int hash,
        AbstractAnimatorControllerState sourceState,
        AbstractAnimatorControllerState destinationState,
        bool isMuted,
        bool isSolo,
        bool isFixedDuration,
        float exitTimeNormalized,
        float duration,
        bool hasExitTime,
        float normalizedDestinationStateOffset,
        TransitionCondition[] conditions,
        ETransitionInterruptionSource interruptionSource,
        bool isOrderedInterruption
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080ED token=0x60080ED RVA=0x2330720");
    }

    [Token(Token = "0x60080EE")]
    [Address(RVA = "0x23309D0", Offset = "0x232F3D0", VA = "0x1823309D0")]
    internal bool CheckConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080EE token=0x60080EE RVA=0x23309D0");
    }

    [Token(Token = "0x60080EF")]
    [Address(RVA = "0x2330B30", Offset = "0x232F530", VA = "0x182330B30")]
    private bool InternalCheckConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080EF token=0x60080EF RVA=0x2330B30");
    }

    [Token(Token = "0x60080F0")]
    [Address(RVA = "0x2330C50", Offset = "0x232F650", VA = "0x182330C50")]
    internal bool IsTimeForTransition(float startFrameTime, float endFrameTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F0 token=0x60080F0 RVA=0x2330C50");
    }

    [Token(Token = "0x60080F1")]
    [Address(RVA = "0x2330D20", Offset = "0x232F720", VA = "0x182330D20")]
    public void ResetTriggeredTriggers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F1 token=0x60080F1 RVA=0x2330D20");
    }

    [Token(Token = "0x60080F2")]
    [Address(RVA = "0x2330DE0", Offset = "0x232F7E0", VA = "0x182330DE0")]
    public void MarkDependentParameterDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F2 token=0x60080F2 RVA=0x2330DE0");
    }

    [Token(Token = "0x60080F3")]
    [Address(RVA = "0x2330E00", Offset = "0x232F800", VA = "0x182330E00", Slot = "5")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F3 token=0x60080F3 RVA=0x2330E00");
    }

    [Token(Token = "0x60080F4")]
    [Address(RVA = "0x2330F00", Offset = "0x232F900", VA = "0x182330F00", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F4 token=0x60080F4 RVA=0x2330F00");
    }

    [Token(Token = "0x60080F5")]
    [Address(RVA = "0x2330DE0", Offset = "0x232F7E0", VA = "0x182330DE0", Slot = "7")]
    public void OnParameterValueChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F5 token=0x60080F5 RVA=0x2330DE0");
    }

    [Token(Token = "0x60080F6")]
    [Address(RVA = "0x2331160", Offset = "0x232FB60", VA = "0x182331160")]
    private string SettingToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F6 token=0x60080F6 RVA=0x2331160");
    }
}
