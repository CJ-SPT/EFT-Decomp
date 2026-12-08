// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.UI.HealthTreatment;

[Token(Token = "0x2003D27")]
public interface IHealthFactorObserver : IHealthObserver, IDisposable
{
    [Token(Token = "0x17003AD5")]
    float ValueToHeal
    {
        [Token(Token = "0x601739F")]
        get;
    }

    [Token(Token = "0x60173A0")]
    IHealthFactorObserver Clone(Profile profile, OfflineHealthController healthController, Profile.TraderInfo traderInfo);
}
