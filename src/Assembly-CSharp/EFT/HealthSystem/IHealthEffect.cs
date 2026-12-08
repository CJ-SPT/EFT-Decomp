// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C96")]
public interface IHealthEffect
{
    [Token(Token = "0x17002A95")]
    Type Type
    {
        [Token(Token = "0x6011583")]
        get;
    }

    [Token(Token = "0x17002A96")]
    EBodyPart BodyPart
    {
        [Token(Token = "0x6011584")]
        get;
    }

    [Token(Token = "0x17002A97")]
    EEffectState State
    {
        [Token(Token = "0x6011585")]
        get;
    }

    [Token(Token = "0x17002A98")]
    float CurStateTimeLeft
    {
        [Token(Token = "0x6011586")]
        get;
    }

    [Token(Token = "0x17002A99")]
    float WorkStateTime
    {
        [Token(Token = "0x6011587")]
        get;
    }

    [Token(Token = "0x17002A9A")]
    float WholeTime
    {
        [Token(Token = "0x6011588")]
        get;
    }

    [Token(Token = "0x17002A9B")]
    float CurrentStrength
    {
        [Token(Token = "0x6011589")]
        get;
    }

    [Token(Token = "0x17002A9C")]
    float Strength
    {
        [Token(Token = "0x601158A")]
        get;
    }

    [Token(Token = "0x17002A9D")]
    float TimeLeft
    {
        [Token(Token = "0x601158B")]
        get;
    }

    [Token(Token = "0x17002A9E")]
    bool Critical
    {
        [Token(Token = "0x601158C")]
        get;
    }

    [Token(Token = "0x17002A9F")]
    EffectDescription[] DisplayableVariations
    {
        [Token(Token = "0x601158D")]
        get;
    }

    [Token(Token = "0x17002AA0")]
    float OverallDuration
    {
        [Token(Token = "0x601158F")]
        get;
    }

    [Token(Token = "0x17002AA1")]
    bool Existing
    {
        [Token(Token = "0x6011590")]
        get;
    }

    [Token(Token = "0x17002AA2")]
    bool Active
    {
        [Token(Token = "0x6011591")]
        get;
    }

    [Token(Token = "0x17002AA3")]
    bool Residual
    {
        [Token(Token = "0x6011592")]
        get;
    }

    [Token(Token = "0x17002AA4")]
    bool WasPaused
    {
        [Token(Token = "0x6011594")]
        get;
    }

    [Token(Token = "0x601158E")]
    void AddWholeTime(float deltaTime);

    [Token(Token = "0x6011593")]
    void Propagate();
}
