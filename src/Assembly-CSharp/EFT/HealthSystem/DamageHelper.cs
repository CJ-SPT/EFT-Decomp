// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C87")]
public static class DamageHelper
{
    [Token(Token = "0x400F249")]
    [FieldOffset(Offset = "0x0")]
    public static EHealthFactorType[] HealthFactors;

    [Token(Token = "0x400F24A")]
    [FieldOffset(Offset = "0x8")]
    public static readonly DamageInfo UndefinedDamage;

    [Token(Token = "0x400F24B")]
    [FieldOffset(Offset = "0xE8")]
    public static readonly DamageInfo FallDamage;

    [Token(Token = "0x400F24C")]
    [FieldOffset(Offset = "0x1C8")]
    public static readonly DamageInfo PoisonDamage;

    [Token(Token = "0x400F24D")]
    [FieldOffset(Offset = "0x2A8")]
    public static readonly DamageInfo LethalPoisonDamage;

    [Token(Token = "0x400F24E")]
    [FieldOffset(Offset = "0x388")]
    public static readonly DamageInfo LightBleedingDamage;

    [Token(Token = "0x400F24F")]
    [FieldOffset(Offset = "0x468")]
    public static readonly DamageInfo HeavyBleedingDamage;

    [Token(Token = "0x400F250")]
    [FieldOffset(Offset = "0x548")]
    public static readonly DamageInfo DehydrationDamage;

    [Token(Token = "0x400F251")]
    [FieldOffset(Offset = "0x628")]
    public static readonly DamageInfo ExhaustionDamage;

    [Token(Token = "0x400F252")]
    [FieldOffset(Offset = "0x708")]
    public static readonly DamageInfo RadiationDamage;

    [Token(Token = "0x400F253")]
    [FieldOffset(Offset = "0x7E8")]
    public static readonly DamageInfo TearGasDamage;

    [Token(Token = "0x400F254")]
    [FieldOffset(Offset = "0x8C8")]
    public static readonly DamageInfo MedKitUse;

    [Token(Token = "0x400F255")]
    [FieldOffset(Offset = "0x9A8")]
    public static readonly DamageInfo Existence;

    [Token(Token = "0x400F256")]
    [FieldOffset(Offset = "0xA88")]
    public static readonly DamageInfo StimulatorUse;

    [Token(Token = "0x400F257")]
    [FieldOffset(Offset = "0xB68")]
    private static readonly EDamageType Bleeding;

    [Token(Token = "0x400F258")]
    [FieldOffset(Offset = "0xB6C")]
    private static readonly EDamageType SelfInflictedDamage;

    [Token(Token = "0x400F259")]
    [FieldOffset(Offset = "0xB70")]
    private static readonly EDamageType WeaponDamage;

    [Token(Token = "0x400F25A")]
    [FieldOffset(Offset = "0xB74")]
    private static readonly EDamageType EnemiesDamage;

    [Token(Token = "0x400F25B")]
    [FieldOffset(Offset = "0xB78")]
    private static readonly EDamageType EnvironmentalDamage;

    [Token(Token = "0x6011554")]
    [Address(RVA = "0x10339C0", Offset = "0x10323C0", VA = "0x1810339C0")]
    public static bool IsSelfInflicted(this EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011554 token=0x6011554 RVA=0x10339C0");
    }

    [Token(Token = "0x6011555")]
    [Address(RVA = "0x1033A20", Offset = "0x1032420", VA = "0x181033A20")]
    public static bool IsWeaponInduced(this EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011555 token=0x6011555 RVA=0x1033A20");
    }

    [Token(Token = "0x6011556")]
    [Address(RVA = "0x1033A80", Offset = "0x1032480", VA = "0x181033A80")]
    public static bool IsEnemyDamage(this EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011556 token=0x6011556 RVA=0x1033A80");
    }

    [Token(Token = "0x6011557")]
    [Address(RVA = "0x1033AE0", Offset = "0x10324E0", VA = "0x181033AE0")]
    public static bool IsBleeding(this EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011557 token=0x6011557 RVA=0x1033AE0");
    }

    [Token(Token = "0x6011558")]
    [Address(RVA = "0x1033B40", Offset = "0x1032540", VA = "0x181033B40")]
    public static bool IsEnvironmental(this EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011558 token=0x6011558 RVA=0x1033B40");
    }

    [Token(Token = "0x6011559")]
    [Address(RVA = "0x1033BA0", Offset = "0x10325A0", VA = "0x181033BA0")]
    static DamageHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011559 token=0x6011559 RVA=0x1033BA0");
    }
}
