// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DE5")]
public sealed class LocalizedErrorWithKey : LocalizedError
{
    [Token(Token = "0x400F5C6")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _localizationKey;

    [Token(Token = "0x6011B04")]
    [Address(RVA = "0xCC7F00", Offset = "0xCC6900", VA = "0x180CC7F00")]
    public LocalizedErrorWithKey(string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B04 token=0x6011B04 RVA=0xCC7F00");
    }

    [Token(Token = "0x6011B05")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "3")]
    public override string ToString()
    {
        // Reimplemented token=0x06011B05 nativeRVA=0x747140.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._localizationKey;
    }

    [Token(Token = "0x6011B06")]
    [Address(RVA = "0x1034BC0", Offset = "0x10335C0", VA = "0x181034BC0", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B06 token=0x6011B06 RVA=0x1034BC0");
    }
}
