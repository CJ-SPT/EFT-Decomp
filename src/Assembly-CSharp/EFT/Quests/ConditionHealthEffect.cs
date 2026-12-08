// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20041B7")]
[Obfuscation(Exclude = true)]
public sealed class ConditionHealthEffect : Condition
{
    [Token(Token = "0x40154F7")]
    [FieldOffset(Offset = "0xE0")]
    public ConditionComparer time;

    [Token(Token = "0x40154F8")]
    [FieldOffset(Offset = "0xE8")]
    public ConditionComparer hydration;

    [Token(Token = "0x40154F9")]
    [FieldOffset(Offset = "0xF0")]
    public ConditionComparer energy;

    [Token(Token = "0x40154FA")]
    [FieldOffset(Offset = "0xF8")]
    public BodyPartsWithEffects[] bodyPartsWithEffects;

    [Token(Token = "0x6019063")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionHealthEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019063 token=0x6019063 RVA=0x19D0F40");
    }
}
