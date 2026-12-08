// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E81")]
public class FaceCoverTemplate : ArmoredEquipmentTemplate, IFaceCoverMaskComponentTemplate
{
    [Token(Token = "0x400F77B")]
    [FieldOffset(Offset = "0x1D0")]
    public bool IsHalfMask;

    [Token(Token = "0x400F77C")]
    [FieldOffset(Offset = "0x1D4")]
    public FaceCoverMaskComponent.EFaceCoverMask FaceCoverMask;

    [Token(Token = "0x400F77D")]
    [FieldOffset(Offset = "0x1D8")]
    public float MaskSize;

    [Token(Token = "0x17002CCA")]
    private FaceCoverMaskComponent.EFaceCoverMask EFT_002EInventoryLogic_002EIFaceCoverMaskComponentTemplate_002EMask
    {
        [Token(Token = "0x6011DA4")]
        [Address(RVA = "0x10C0860", Offset = "0x10BF260", VA = "0x1810C0860", Slot = "37")]
        get
        {
            // Reimplemented token=0x06011DA4 nativeRVA=0x10C0860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FaceCoverMask;
        }
    }

    [Token(Token = "0x17002CCB")]
    private float EFT_002EInventoryLogic_002EIFaceCoverMaskComponentTemplate_002EMaskSize
    {
        [Token(Token = "0x6011DA5")]
        [Address(RVA = "0x10C0870", Offset = "0x10BF270", VA = "0x1810C0870", Slot = "38")]
        get
        {
            // Reimplemented token=0x06011DA5 nativeRVA=0x10C0870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaskSize;
        }
    }

    [Token(Token = "0x6011DA6")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public FaceCoverTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DA6 token=0x6011DA6 RVA=0x1099E60");
    }
}
