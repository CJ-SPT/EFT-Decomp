// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace AnimationEventSystem;

[Serializable]
[Token(Token = "0x2001490")]
public sealed class EventCondition : ICloneable
{
    [Token(Token = "0x2001491")]
    private delegate bool ConditionDelegate(EventCondition condition, IAnimator animator);

    [Token(Token = "0x2001492")]
    private enum EConditionType
    {
        [Token(Token = "0x4007D0A")]
        None = -1,

        [Token(Token = "0x4007D0B")]
        IntEqual,

        [Token(Token = "0x4007D0C")]
        IntNotEqual,

        [Token(Token = "0x4007D0D")]
        IntGreaterThan,

        [Token(Token = "0x4007D0E")]
        IntLessThan,

        [Token(Token = "0x4007D0F")]
        IntGreaterEqualThan,

        [Token(Token = "0x4007D10")]
        IntLessEqualThan,

        [Token(Token = "0x4007D11")]
        FloatGreaterThan,

        [Token(Token = "0x4007D12")]
        FloatLessThan,

        [Token(Token = "0x4007D13")]
        BoolEqual,

        [Token(Token = "0x4007D14")]
        EConditionTypeEnumsCount,
    }

    [Token(Token = "0x4007D00")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ConditionDelegate[] _CONDITION_DELEGATES;

    [Token(Token = "0x4007D01")]
    [FieldOffset(Offset = "0x10")]
    public bool BoolValue;

    [Token(Token = "0x4007D02")]
    [FieldOffset(Offset = "0x14")]
    public float FloatValue;

    [Token(Token = "0x4007D03")]
    [FieldOffset(Offset = "0x18")]
    public int IntValue;

    [Token(Token = "0x4007D04")]
    [FieldOffset(Offset = "0x20")]
    public string ParameterName;

    [Token(Token = "0x4007D05")]
    [FieldOffset(Offset = "0x28")]
    private int _cachedNameHash;

    [Token(Token = "0x4007D06")]
    [FieldOffset(Offset = "0x2C")]
    private EConditionType _conditionMode;

    [Token(Token = "0x4007D07")]
    [FieldOffset(Offset = "0x30")]
    public EEventConditionParamTypes ConditionParamType;

    [Token(Token = "0x4007D08")]
    [FieldOffset(Offset = "0x34")]
    public EEventConditionModes ConditionMode;

    [Token(Token = "0x600844B")]
    [Address(RVA = "0x236AF60", Offset = "0x2369960", VA = "0x18236AF60")]
    static EventCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600844B token=0x600844B RVA=0x236AF60");
    }

    [Token(Token = "0x600844C")]
    [Address(RVA = "0x236B380", Offset = "0x2369D80", VA = "0x18236B380")]
    private static bool CheckBoolEqual(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600844C token=0x600844C RVA=0x236B380");
    }

    [Token(Token = "0x600844D")]
    [Address(RVA = "0x236B3F0", Offset = "0x2369DF0", VA = "0x18236B3F0")]
    private static bool CheckFloatLessThan(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600844D token=0x600844D RVA=0x236B3F0");
    }

    [Token(Token = "0x600844E")]
    [Address(RVA = "0x236B460", Offset = "0x2369E60", VA = "0x18236B460")]
    private static bool CheckFloatGreaterThan(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600844E token=0x600844E RVA=0x236B460");
    }

    [Token(Token = "0x600844F")]
    [Address(RVA = "0x236B4D0", Offset = "0x2369ED0", VA = "0x18236B4D0")]
    private static bool CheckIntLessEqualThan(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600844F token=0x600844F RVA=0x236B4D0");
    }

    [Token(Token = "0x6008450")]
    [Address(RVA = "0x236B540", Offset = "0x2369F40", VA = "0x18236B540")]
    private static bool CheckIntGreaterEqualThan(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008450 token=0x6008450 RVA=0x236B540");
    }

    [Token(Token = "0x6008451")]
    [Address(RVA = "0x236B5B0", Offset = "0x2369FB0", VA = "0x18236B5B0")]
    private static bool CheckIntLessThan(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008451 token=0x6008451 RVA=0x236B5B0");
    }

    [Token(Token = "0x6008452")]
    [Address(RVA = "0x236B620", Offset = "0x236A020", VA = "0x18236B620")]
    private static bool CheckIntGreaterThan(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008452 token=0x6008452 RVA=0x236B620");
    }

    [Token(Token = "0x6008453")]
    [Address(RVA = "0x236B690", Offset = "0x236A090", VA = "0x18236B690")]
    private static bool CheckIntNotEqual(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008453 token=0x6008453 RVA=0x236B690");
    }

    [Token(Token = "0x6008454")]
    [Address(RVA = "0x236B700", Offset = "0x236A100", VA = "0x18236B700")]
    private static bool CheckIntEqual(EventCondition condition, IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008454 token=0x6008454 RVA=0x236B700");
    }

    [Token(Token = "0x6008455")]
    [Address(RVA = "0x236B770", Offset = "0x236A170", VA = "0x18236B770")]
    public bool IsSucceed(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008455 token=0x6008455 RVA=0x236B770");
    }

    [Token(Token = "0x6008456")]
    [Address(RVA = "0x236B8F0", Offset = "0x236A2F0", VA = "0x18236B8F0")]
    public string ToString(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008456 token=0x6008456 RVA=0x236B8F0");
    }

    [Token(Token = "0x6008457")]
    [Address(RVA = "0x236BA00", Offset = "0x236A400", VA = "0x18236BA00")]
    private void InitConditionDelegate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008457 token=0x6008457 RVA=0x236BA00");
    }

    [Token(Token = "0x6008458")]
    [Address(RVA = "0x236BAA0", Offset = "0x236A4A0", VA = "0x18236BAA0", Slot = "4")]
    public object Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008458 token=0x6008458 RVA=0x236BAA0");
    }

    [Token(Token = "0x6008459")]
    [Address(RVA = "0x236BB60", Offset = "0x236A560", VA = "0x18236BB60")]
    public void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008459 token=0x6008459 RVA=0x236BB60");
    }

    [Token(Token = "0x600845A")]
    [Address(RVA = "0x236BC60", Offset = "0x236A660", VA = "0x18236BC60")]
    public void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600845A token=0x600845A RVA=0x236BC60");
    }

    [Token(Token = "0x600845B")]
    [Address(RVA = "0x236BDB0", Offset = "0x236A7B0", VA = "0x18236BDB0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600845B token=0x600845B RVA=0x236BDB0");
    }

    [Token(Token = "0x600845C")]
    [Address(RVA = "0x236BF40", Offset = "0x236A940", VA = "0x18236BF40", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600845C token=0x600845C RVA=0x236BF40");
    }

    [Token(Token = "0x600845D")]
    [Address(RVA = "0x236C000", Offset = "0x236AA00", VA = "0x18236C000")]
    protected bool Equals(EventCondition other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600845D token=0x600845D RVA=0x236C000");
    }

    [Token(Token = "0x600845E")]
    [Address(RVA = "0x236C0E0", Offset = "0x236AAE0", VA = "0x18236C0E0")]
    public EventCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600845E token=0x600845E RVA=0x236C0E0");
    }
}
