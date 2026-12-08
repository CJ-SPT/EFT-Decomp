// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.UI.HealthTreatment;

[Token(Token = "0x2003D26")]
public interface IHealthObserver : IDisposable
{
    [Token(Token = "0x17003AD1")]
    EHealthFactorType FactorType
    {
        [Token(Token = "0x6017397")]
        get;
    }

    [Token(Token = "0x17003AD2")]
    string TreatmentName
    {
        [Token(Token = "0x6017398")]
        get;
    }

    [Token(Token = "0x17003AD3")]
    float TreatmentCost
    {
        [Token(Token = "0x6017399")]
        get;
    }

    [Token(Token = "0x17003AD4")]
    bool Active
    {
        [Token(Token = "0x601739A")]
        get;
    }

    [Token(Token = "0x601739B")]
    void ApplyTreatment();

    [Token(Token = "0x601739C")]
    void Store(HealthTreatmentData treatmentData, out float cost);

    [Token(Token = "0x601739D")]
    Action Subscribe(Action handler);

    [Token(Token = "0x601739E")]
    void Unsubscribe(Action handler);
}
