// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013F7")]
public class FastLayerInfo
{
    [Token(Token = "0x4007973")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private AbstractAnimatorControllerState CurrentState__BackingField;

    [Token(Token = "0x4007974")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private AnimatorControllerTransition Transition__BackingField;

    [Token(Token = "0x4007975")]
    [FieldOffset(Offset = "0x20")]
    private float _prevCurrentAbsTime;

    [Token(Token = "0x4007976")]
    [FieldOffset(Offset = "0x24")]
    private float _cachedCurrentNormalizedTime;

    [Token(Token = "0x4007977")]
    [FieldOffset(Offset = "0x28")]
    public float CurrentStateAbsoluteTime;

    [Token(Token = "0x4007978")]
    [FieldOffset(Offset = "0x2C")]
    public float TransitionAbsTime;

    [Token(Token = "0x4007979")]
    [FieldOffset(Offset = "0x30")]
    public float DestinationStateAbsoluteTime;

    [Token(Token = "0x400797A")]
    [FieldOffset(Offset = "0x34")]
    private float _prevDestinationAbsTime;

    [Token(Token = "0x400797B")]
    [FieldOffset(Offset = "0x38")]
    private float _cachedDestinationNormalizedTime;

    [Token(Token = "0x400797C")]
    [FieldOffset(Offset = "0x40")]
    public AbstractState ForcePlayState;

    [Token(Token = "0x400797D")]
    [FieldOffset(Offset = "0x48")]
    public float ForcePlayStateNT;

    [Token(Token = "0x1700131C")]
    public AbstractAnimatorControllerState CurrentState
    {
        [Token(Token = "0x60081D7")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060081D7 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentState__BackingField;
        }
        [Token(Token = "0x60081D8")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081D8 token=0x60081D8 RVA=0x700780"); }
    }

    [Token(Token = "0x1700131D")]
    public AnimatorControllerTransition Transition
    {
        [Token(Token = "0x60081D9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060081D9 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Transition__BackingField;
        }
        [Token(Token = "0x60081DA")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081DA token=0x60081DA RVA=0x759C30"); }
    }

    [Token(Token = "0x1700131E")]
    public AbstractAnimatorControllerState DestinationState
    {
        [Token(Token = "0x60081DB")]
        [Address(RVA = "0x233F680", Offset = "0x233E080", VA = "0x18233F680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081DB token=0x60081DB RVA=0x233F680"); }
    }

    [Token(Token = "0x1700131F")]
    public float CurrentStateNormalizedTime
    {
        [Token(Token = "0x60081DC")]
        [Address(RVA = "0x233F6A0", Offset = "0x233E0A0", VA = "0x18233F6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081DC token=0x60081DC RVA=0x233F6A0"); }
    }

    [Token(Token = "0x17001320")]
    public float TransitionAbsDuration
    {
        [Token(Token = "0x60081DD")]
        [Address(RVA = "0x233F710", Offset = "0x233E110", VA = "0x18233F710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081DD token=0x60081DD RVA=0x233F710"); }
    }

    [Token(Token = "0x17001321")]
    public float DestinationStateNormalizedTime
    {
        [Token(Token = "0x60081DE")]
        [Address(RVA = "0x233F770", Offset = "0x233E170", VA = "0x18233F770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081DE token=0x60081DE RVA=0x233F770"); }
    }

    [Token(Token = "0x60081DF")]
    [Address(RVA = "0x233F7F0", Offset = "0x233E1F0", VA = "0x18233F7F0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081DF token=0x60081DF RVA=0x233F7F0");
    }

    [Token(Token = "0x60081E0")]
    [Address(RVA = "0x233FB10", Offset = "0x233E510", VA = "0x18233FB10")]
    private static float ConvertAbsTimeToNormalized(AbstractAnimatorControllerState state, float absoluteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E0 token=0x60081E0 RVA=0x233FB10");
    }

    [Token(Token = "0x60081E1")]
    [Address(RVA = "0x233FB40", Offset = "0x233E540", VA = "0x18233FB40")]
    public FastLayerInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081E1 token=0x60081E1 RVA=0x233FB40");
    }
}
