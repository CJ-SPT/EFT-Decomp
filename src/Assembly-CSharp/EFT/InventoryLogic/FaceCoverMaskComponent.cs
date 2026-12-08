// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D69")]
public class FaceCoverMaskComponent : ItemComponent
{
    [Token(Token = "0x2002D6A")]
    public enum EFaceCoverMask
    {
        [Token(Token = "0x400F4D1")]
        None,

        [Token(Token = "0x400F4D2")]
        GasMaskOld,

        [Token(Token = "0x400F4D3")]
        Binocular,
    }

    [Token(Token = "0x400F4CF")]
    [FieldOffset(Offset = "0x18")]
    public readonly IFaceCoverMaskComponentTemplate Template;

    [Token(Token = "0x6011900")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public FaceCoverMaskComponent(Item item, IFaceCoverMaskComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011900 token=0x6011900 RVA=0x6FF8D0");
    }
}
