// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C54")]
public interface IStimulatorBuff : IStimulatorDebuff
{
    [Token(Token = "0x17002A7F")]
    bool Active
    {
        [Token(Token = "0x6011504")]
        get;
    }

    [Token(Token = "0x17002A80")]
    float Value
    {
        [Token(Token = "0x6011505")]
        get;
    }

    [Token(Token = "0x17002A81")]
    EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings
    {
        [Token(Token = "0x6011506")]
        get;
    }

    [Token(Token = "0x17002A82")]
    EBodyPart BodyPart
    {
        [Token(Token = "0x6011507")]
        get;
    }

    [Token(Token = "0x17002A83")]
    Type BuffType
    {
        [Token(Token = "0x6011508")]
        get;
    }

    [Token(Token = "0x17002A84")]
    string BuffName
    {
        [Token(Token = "0x6011509")]
        get;
    }

    [Token(Token = "0x17002A85")]
    float WholeTime
    {
        [Token(Token = "0x601150A")]
        get;
        [Token(Token = "0x601150B")]
        set;
    }

    [Token(Token = "0x601150C")]
    void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skills);
}
