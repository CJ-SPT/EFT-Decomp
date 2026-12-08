// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E40")]
public class BarrelTemplate : MasterModTemplate, IBarrelComponentTemplate
{
    [Token(Token = "0x400F722")]
    [FieldOffset(Offset = "0x1A0")]
    public bool IsSilencer;

    [Token(Token = "0x400F723")]
    [FieldOffset(Offset = "0x1A4")]
    public float DurabilityBurnModificator;

    [Token(Token = "0x400F724")]
    [FieldOffset(Offset = "0x1A8")]
    public float HeatFactor;

    [Token(Token = "0x400F725")]
    [FieldOffset(Offset = "0x1AC")]
    public float CoolFactor;

    [Token(Token = "0x400F726")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static float MaxCenterOfImpact__BackingField;

    [Token(Token = "0x400F727")]
    [FieldOffset(Offset = "0x1B0")]
    public float CenterOfImpact;

    [Token(Token = "0x400F728")]
    [FieldOffset(Offset = "0x1B4")]
    public float ShotgunDispersion;

    [Token(Token = "0x400F729")]
    [FieldOffset(Offset = "0x1B8")]
    public float DeviationMax;

    [Token(Token = "0x400F72A")]
    [FieldOffset(Offset = "0x1BC")]
    public float DeviationCurve;

    [Token(Token = "0x17002C8D")]
    public static float MaxCenterOfImpact
    {
        [Token(Token = "0x6011CDE")]
        [Address(RVA = "0x10B9330", Offset = "0x10B7D30", VA = "0x1810B9330")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CDE token=0x6011CDE RVA=0x10B9330"); }
        [Token(Token = "0x6011CDF")]
        [Address(RVA = "0x10B9370", Offset = "0x10B7D70", VA = "0x1810B9370")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CDF token=0x6011CDF RVA=0x10B9370"); }
    }

    [Token(Token = "0x17002C8E")]
    private float EFT_002EInventoryLogic_002EIBarrelComponentTemplate_002ECenterOfImpact
    {
        [Token(Token = "0x6011CE0")]
        [Address(RVA = "0x10B93C0", Offset = "0x10B7DC0", VA = "0x1810B93C0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06011CE0 nativeRVA=0x10B93C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CenterOfImpact;
        }
    }

    [Token(Token = "0x17002C8F")]
    private float EFT_002EInventoryLogic_002EIBarrelComponentTemplate_002EShotgunDispersion
    {
        [Token(Token = "0x6011CE1")]
        [Address(RVA = "0x879AC0", Offset = "0x8784C0", VA = "0x180879AC0", Slot = "13")]
        get
        {
            // Reimplemented token=0x06011CE1 nativeRVA=0x879AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShotgunDispersion;
        }
    }

    [Token(Token = "0x17002C90")]
    private float EFT_002EInventoryLogic_002EIBarrelComponentTemplate_002EDeviationMax
    {
        [Token(Token = "0x6011CE2")]
        [Address(RVA = "0x879AE0", Offset = "0x8784E0", VA = "0x180879AE0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06011CE2 nativeRVA=0x879AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeviationMax;
        }
    }

    [Token(Token = "0x17002C91")]
    private float EFT_002EInventoryLogic_002EIBarrelComponentTemplate_002EDeviationCurve
    {
        [Token(Token = "0x6011CE3")]
        [Address(RVA = "0x10B93D0", Offset = "0x10B7DD0", VA = "0x1810B93D0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06011CE3 nativeRVA=0x10B93D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeviationCurve;
        }
    }

    [Token(Token = "0x6011CE4")]
    [Address(RVA = "0x10B93E0", Offset = "0x10B7DE0", VA = "0x1810B93E0", Slot = "10")]
    public override void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CE4 token=0x6011CE4 RVA=0x10B93E0");
    }

    [Token(Token = "0x6011CE5")]
    [Address(RVA = "0x109CBC0", Offset = "0x109B5C0", VA = "0x18109CBC0")]
    public BarrelTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CE5 token=0x6011CE5 RVA=0x109CBC0");
    }
}
