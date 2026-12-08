// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CF8")]
public class RelativeHealthValue : HealthValue
{
    [Token(Token = "0x400F315")]
    [FieldOffset(Offset = "0x30")]
    private float _immutableValue;

    [Token(Token = "0x400F316")]
    [FieldOffset(Offset = "0x34")]
    private float _valueModifier;

    [Token(Token = "0x17002AC0")]
    public override float Current
    {
        [Token(Token = "0x6011632")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011632 token=0x6011632 RVA=0x7262B0"); }
        [Token(Token = "0x6011633")]
        [Address(RVA = "0x103E100", Offset = "0x103CB00", VA = "0x18103E100", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011633 token=0x6011633 RVA=0x103E100"); }
    }

    [Token(Token = "0x6011634")]
    [Address(RVA = "0x103E140", Offset = "0x103CB40", VA = "0x18103E140")]
    public RelativeHealthValue(float cur, float max, float min = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011634 token=0x6011634 RVA=0x103E140");
    }

    [Token(Token = "0x6011635")]
    [Address(RVA = "0x103E160", Offset = "0x103CB60", VA = "0x18103E160")]
    public RelativeHealthValue(Profile.HealthInfo.ValueInfo valueInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011635 token=0x6011635 RVA=0x103E160");
    }
}
