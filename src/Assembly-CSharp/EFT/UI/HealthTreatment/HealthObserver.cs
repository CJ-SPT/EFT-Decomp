// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.UI.HealthTreatment;

[Token(Token = "0x2003D2A")]
public sealed class HealthObserver : HealthFactorObserver
{
    [Token(Token = "0x4013BCF")]
    [FieldOffset(Offset = "0x40")]
    public readonly Dictionary<EBodyPart, float> ValuesToHeal;

    [Token(Token = "0x17003ADD")]
    public override EHealthFactorType FactorType
    {
        [Token(Token = "0x60173BB")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173BB token=0x60173BB RVA=0xB5B000"); }
    }

    [Token(Token = "0x17003ADE")]
    protected override float HealPrice
    {
        [Token(Token = "0x60173BC")]
        [Address(RVA = "0x178D4D0", Offset = "0x178BED0", VA = "0x18178D4D0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173BC token=0x60173BC RVA=0x178D4D0"); }
    }

    [Token(Token = "0x60173BD")]
    [Address(RVA = "0x178D4F0", Offset = "0x178BEF0", VA = "0x18178D4F0", Slot = "20")]
    public override void Store(HealthTreatmentData treatmentData, out float cost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173BD token=0x60173BD RVA=0x178D4F0");
    }

    [Token(Token = "0x60173BE")]
    [Address(RVA = "0x178D720", Offset = "0x178C120", VA = "0x18178D720", Slot = "17")]
    protected override float GetValueToHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173BE token=0x60173BE RVA=0x178D720");
    }

    [Token(Token = "0x60173BF")]
    [Address(RVA = "0x178DA80", Offset = "0x178C480", VA = "0x18178DA80", Slot = "18")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173BF token=0x60173BF RVA=0x178DA80");
    }

    [Token(Token = "0x60173C0")]
    [Address(RVA = "0x178DB20", Offset = "0x178C520", VA = "0x18178DB20", Slot = "19")]
    protected override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173C0 token=0x60173C0 RVA=0x178DB20");
    }

    [Token(Token = "0x60173C1")]
    [Address(RVA = "0x178D180", Offset = "0x178BB80", VA = "0x18178D180")]
    private void HealthChangeHandler(EBodyPart bodyPart, float delta, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173C1 token=0x60173C1 RVA=0x178D180");
    }

    [Token(Token = "0x60173C2")]
    [Address(RVA = "0x178DBC0", Offset = "0x178C5C0", VA = "0x18178DBC0")]
    public HealthObserver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060173C2 token=0x60173C2 RVA=0x178DBC0");
    }
}
