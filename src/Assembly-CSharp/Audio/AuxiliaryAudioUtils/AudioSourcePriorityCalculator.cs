// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio.AuxiliaryAudioUtils;

[Token(Token = "0x2001219")]
public class AudioSourcePriorityCalculator
{
    [Token(Token = "0x4006EED")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly int HighAudioSourcePriority__BackingField;

    [Token(Token = "0x4006EEE")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly int MedAudioSourcePriority__BackingField;

    [Token(Token = "0x4006EEF")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly int LowAudioSourcePriority__BackingField;

    [Token(Token = "0x4006EF0")]
    [FieldOffset(Offset = "0x20")]
    private readonly int[] _priorities;

    [Token(Token = "0x17001209")]
    public int HighAudioSourcePriority
    {
        [Token(Token = "0x6007690")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007690 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HighAudioSourcePriority__BackingField;
        }
    }

    [Token(Token = "0x1700120A")]
    public int MedAudioSourcePriority
    {
        [Token(Token = "0x6007691")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007691 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MedAudioSourcePriority__BackingField;
        }
    }

    [Token(Token = "0x1700120B")]
    public int LowAudioSourcePriority
    {
        [Token(Token = "0x6007692")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007692 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LowAudioSourcePriority__BackingField;
        }
    }

    [Token(Token = "0x6007693")]
    [Address(RVA = "0x2230820", Offset = "0x222F220", VA = "0x182230820")]
    public AudioSourcePriorityCalculator(int lowPriority = 256, int medPriority = 128, int highPriority = 64)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007693 token=0x6007693 RVA=0x2230820");
    }

    [Token(Token = "0x6007694")]
    [Address(RVA = "0x2230920", Offset = "0x222F320", VA = "0x182230920")]
    public void SetCustomPriorityRange(int lowPriority, int medPriority, int highPriority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007694 token=0x6007694 RVA=0x2230920");
    }

    [Token(Token = "0x6007695")]
    [Address(RVA = "0x2230970", Offset = "0x222F370", VA = "0x182230970")]
    public int CalculatePriority(float currentDistance, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007695 token=0x6007695 RVA=0x2230970");
    }

    [Token(Token = "0x6007696")]
    [Address(RVA = "0x2230A00", Offset = "0x222F400", VA = "0x182230A00")]
    public int CalculatePrioritySq(float sqrDistanceToListener, float sqrMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007696 token=0x6007696 RVA=0x2230A00");
    }

    [Token(Token = "0x6007697")]
    [Address(RVA = "0x2230AB0", Offset = "0x222F4B0", VA = "0x182230AB0")]
    public float CalculateQualityFactorSq(float currentDistanceSquared, float maxDistanceSquared)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007697 token=0x6007697 RVA=0x2230AB0");
    }

    [Token(Token = "0x6007698")]
    [Address(RVA = "0x2230B00", Offset = "0x222F500", VA = "0x182230B00")]
    public EAudioSourcePriority GetPriority(float currentDistance, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007698 token=0x6007698 RVA=0x2230B00");
    }
}
