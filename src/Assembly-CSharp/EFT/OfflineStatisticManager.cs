// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CEC")]
public sealed class OfflineStatisticManager : HealthStatisticsManager
{
    [Token(Token = "0x400A9F9")]
    [FieldOffset(Offset = "0x58")]
    private float _fractionalExperience;

    [Token(Token = "0x600BF0D")]
    [Address(RVA = "0x9373A0", Offset = "0x935DA0", VA = "0x1809373A0", Slot = "14")]
    protected override void ShowStatNotification(LocalizationKey localizationKey1, LocalizationKey localizationKey2, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF0D token=0x600BF0D RVA=0x9373A0");
    }

    [Token(Token = "0x600BF0E")]
    [Address(RVA = "0x937430", Offset = "0x935E30", VA = "0x180937430", Slot = "5")]
    protected override void StartDamageHistory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF0E token=0x600BF0E RVA=0x937430");
    }

    [Token(Token = "0x600BF0F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected override void LogDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF0F token=0x600BF0F RVA=0x6C2000");
    }

    [Token(Token = "0x600BF10")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void RemoveOldDamage(EBodyPart bodyPart, float healthDiff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF10 token=0x600BF10 RVA=0x6C2000");
    }

    [Token(Token = "0x600BF11")]
    [Address(RVA = "0x9374B0", Offset = "0x935EB0", VA = "0x1809374B0")]
    public new void EndStatisticsSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF11 token=0x600BF11 RVA=0x9374B0");
    }

    [Token(Token = "0x600BF12")]
    [Address(RVA = "0x9374C0", Offset = "0x935EC0", VA = "0x1809374C0", Slot = "10")]
    protected override void ExperienceGained(float experience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF12 token=0x600BF12 RVA=0x9374C0");
    }

    [Token(Token = "0x600BF13")]
    [Address(RVA = "0x9375F0", Offset = "0x935FF0", VA = "0x1809375F0", Slot = "8")]
    protected override void OnHealthChanged(EBodyPart bodyPart, float diff, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF13 token=0x600BF13 RVA=0x9375F0");
    }

    [Token(Token = "0x600BF14")]
    [Address(RVA = "0x9376B0", Offset = "0x9360B0", VA = "0x1809376B0", Slot = "13")]
    protected override void ShowHealingNotification(float exp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF14 token=0x600BF14 RVA=0x9376B0");
    }

    [Token(Token = "0x600BF15")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public OfflineStatisticManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF15 token=0x600BF15 RVA=0x6C2000");
    }
}
