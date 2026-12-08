// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BD9")]
[Flags]
public enum EPhysicalCondition
{
    [Token(Token = "0x400A224")]
    None = 0,

    [Token(Token = "0x400A225")]
    OnPainkillers = 1,

    [Token(Token = "0x400A226")]
    LeftLegDamaged = 2,

    [Token(Token = "0x400A227")]
    RightLegDamaged = 4,

    [Token(Token = "0x400A228")]
    ProneDisabled = 8,

    [Token(Token = "0x400A229")]
    LeftArmDamaged = 0x10,

    [Token(Token = "0x400A22A")]
    RightArmDamaged = 0x20,

    [Token(Token = "0x400A22B")]
    Tremor = 0x40,

    [Token(Token = "0x400A22C")]
    UsingMeds = 0x80,

    [Token(Token = "0x400A22D")]
    HealingLegs = 0x100,

    [Token(Token = "0x400A22E")]
    JumpDisabled = 0x200,

    [Token(Token = "0x400A22F")]
    SprintDisabled = 0x400,

    [Token(Token = "0x400A230")]
    ProneMovementDisabled = 0x800,

    [Token(Token = "0x400A231")]
    Panic = 0x1000,
}
