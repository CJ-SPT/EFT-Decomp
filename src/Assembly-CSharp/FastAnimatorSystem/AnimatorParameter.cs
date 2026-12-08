// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013DB")]
public class AnimatorParameter : AnimatorValue
{
    [Token(Token = "0x40078F4")]
    [FieldOffset(Offset = "0x20")]
    public readonly bool IsControlledByAnimationCurve;

    [Token(Token = "0x40078F5")]
    [FieldOffset(Offset = "0x28")]
    public readonly string Name;

    [Token(Token = "0x40078F6")]
    [FieldOffset(Offset = "0x30")]
    public readonly int NameHash;

    [Token(Token = "0x40078F7")]
    [FieldOffset(Offset = "0x34")]
    public readonly bool DefaultBoolValue;

    [Token(Token = "0x40078F8")]
    [FieldOffset(Offset = "0x38")]
    public readonly float DefaultFloatValue;

    [Token(Token = "0x40078F9")]
    [FieldOffset(Offset = "0x3C")]
    public readonly int DefaultIntValue;

    [Token(Token = "0x40078FA")]
    [FieldOffset(Offset = "0x40")]
    private List<IParameterValueChangedListener> _valueListeners;

    [Token(Token = "0x40078FB")]
    [FieldOffset(Offset = "0x48")]
    internal FastAnimatorController _parentAnimatorController;

    [Token(Token = "0x60080A7")]
    [Address(RVA = "0x232D800", Offset = "0x232C200", VA = "0x18232D800")]
    public AnimatorParameter(
        string name,
        EAnimatorValueType valueType,
        int nameHash,
        bool isControlledByAnimationCurve,
        float defaultFloatValue,
        int defaultIntValue,
        bool defaultBoolValue
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A7 token=0x60080A7 RVA=0x232D800");
    }

    [Token(Token = "0x60080A8")]
    [Address(RVA = "0x232D960", Offset = "0x232C360", VA = "0x18232D960", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A8 token=0x60080A8 RVA=0x232D960");
    }

    [Token(Token = "0x60080A9")]
    [Address(RVA = "0x232DAA0", Offset = "0x232C4A0", VA = "0x18232DAA0")]
    public void AddValueListener(IParameterValueChangedListener valueListener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A9 token=0x60080A9 RVA=0x232DAA0");
    }

    [Token(Token = "0x60080AA")]
    [Address(RVA = "0x232DB90", Offset = "0x232C590", VA = "0x18232DB90")]
    public void RemoveValueListener(IParameterValueChangedListener valueListener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080AA token=0x60080AA RVA=0x232DB90");
    }

    [Token(Token = "0x60080AB")]
    [Address(RVA = "0x232DBF0", Offset = "0x232C5F0", VA = "0x18232DBF0", Slot = "5")]
    protected override void ValueChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080AB token=0x60080AB RVA=0x232DBF0");
    }

    [Token(Token = "0x60080AC")]
    [Address(RVA = "0x232DD70", Offset = "0x232C770", VA = "0x18232DD70", Slot = "6")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080AC token=0x60080AC RVA=0x232DD70");
    }
}
