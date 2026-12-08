// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013FA")]
public sealed class TransitionCondition : IDisposable
{
    [Token(Token = "0x20013FB")]
    private delegate bool ConditionCheckDelegate(AnimatorParameter animatorParameter, AnimatorValue threshold);

    [Token(Token = "0x20013FC")]
    public enum EConditionModes
    {
        [Token(Token = "0x4007985")]
        Equal,

        [Token(Token = "0x4007986")]
        NotEqual,

        [Token(Token = "0x4007987")]
        GreaterThan,

        [Token(Token = "0x4007988")]
        LessThan,
    }

    [Token(Token = "0x20013FD")]
    private enum EConditionDelegateType
    {
        [Token(Token = "0x400798A")]
        EqualInt,

        [Token(Token = "0x400798B")]
        EqualBool,

        [Token(Token = "0x400798C")]
        EqualTrigger,

        [Token(Token = "0x400798D")]
        GreaterThanInt,

        [Token(Token = "0x400798E")]
        GreaterThanFloat,

        [Token(Token = "0x400798F")]
        LessThanInt,

        [Token(Token = "0x4007990")]
        LessThanFloat,

        [Token(Token = "0x4007991")]
        NotEqualInt,

        [Token(Token = "0x4007992")]
        Length,
    }

    [Token(Token = "0x400797F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ConditionCheckDelegate[] _conditionCheckDelegates;

    [Token(Token = "0x4007980")]
    [FieldOffset(Offset = "0x10")]
    public readonly AnimatorParameter Parameter;

    [Token(Token = "0x4007981")]
    [FieldOffset(Offset = "0x18")]
    public readonly AnimatorValue Threshold;

    [Token(Token = "0x4007982")]
    [FieldOffset(Offset = "0x20")]
    public readonly EConditionModes ConditionMode;

    [Token(Token = "0x4007983")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _conditionDelegateType;

    [Token(Token = "0x60081E5")]
    [Address(RVA = "0x233FCD0", Offset = "0x233E6D0", VA = "0x18233FCD0")]
    static TransitionCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E5 token=0x60081E5 RVA=0x233FCD0");
    }

    [Token(Token = "0x60081E6")]
    [Address(RVA = "0x2340090", Offset = "0x233EA90", VA = "0x182340090")]
    private static bool EqualInt(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E6 token=0x60081E6 RVA=0x2340090");
    }

    [Token(Token = "0x60081E7")]
    [Address(RVA = "0x23400D0", Offset = "0x233EAD0", VA = "0x1823400D0")]
    private static bool NotEqualInt(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E7 token=0x60081E7 RVA=0x23400D0");
    }

    [Token(Token = "0x60081E8")]
    [Address(RVA = "0x2340110", Offset = "0x233EB10", VA = "0x182340110")]
    private static bool EqualBool(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E8 token=0x60081E8 RVA=0x2340110");
    }

    [Token(Token = "0x60081E9")]
    [Address(RVA = "0x2340160", Offset = "0x233EB60", VA = "0x182340160")]
    private static bool EqualTrigger(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E9 token=0x60081E9 RVA=0x2340160");
    }

    [Token(Token = "0x60081EA")]
    [Address(RVA = "0x2340190", Offset = "0x233EB90", VA = "0x182340190")]
    private static bool GreaterThanInt(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081EA token=0x60081EA RVA=0x2340190");
    }

    [Token(Token = "0x60081EB")]
    [Address(RVA = "0x23401D0", Offset = "0x233EBD0", VA = "0x1823401D0")]
    private static bool GreaterThanFloat(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081EB token=0x60081EB RVA=0x23401D0");
    }

    [Token(Token = "0x60081EC")]
    [Address(RVA = "0x2340210", Offset = "0x233EC10", VA = "0x182340210")]
    private static bool LessThanInt(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081EC token=0x60081EC RVA=0x2340210");
    }

    [Token(Token = "0x60081ED")]
    [Address(RVA = "0x2340250", Offset = "0x233EC50", VA = "0x182340250")]
    private static bool LessThanFloat(AnimatorParameter animatorParameter, AnimatorValue threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081ED token=0x60081ED RVA=0x2340250");
    }

    [Token(Token = "0x60081EE")]
    [Address(RVA = "0x2340290", Offset = "0x233EC90", VA = "0x182340290")]
    public TransitionCondition(AnimatorParameter parameter, AnimatorValue threshold, EConditionModes conditionMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081EE token=0x60081EE RVA=0x2340290");
    }

    [Token(Token = "0x60081EF")]
    [Address(RVA = "0x23403D0", Offset = "0x233EDD0", VA = "0x1823403D0")]
    private static EConditionDelegateType CreateConditionCheckDelegate(
        EConditionModes conditionMode,
        AnimatorParameter parameter,
        AnimatorValue threshold
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081EF token=0x60081EF RVA=0x23403D0");
    }

    [Token(Token = "0x60081F0")]
    [Address(RVA = "0x2340820", Offset = "0x233F220", VA = "0x182340820")]
    public bool CheckThreshold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081F0 token=0x60081F0 RVA=0x2340820");
    }

    [Token(Token = "0x60081F1")]
    [Address(RVA = "0x23408C0", Offset = "0x233F2C0", VA = "0x1823408C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081F1 token=0x60081F1 RVA=0x23408C0");
    }

    [Token(Token = "0x60081F2")]
    [Address(RVA = "0x2340B10", Offset = "0x233F510", VA = "0x182340B10", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081F2 token=0x60081F2 RVA=0x2340B10");
    }
}
