// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002ED4")]
public class LockableContainerTemplate : CompoundItemTemplate, ILockableComponentTemplate
{
    [Token(Token = "0x400F88A")]
    [FieldOffset(Offset = "0x170")]
    public string[] KeyIds;

    [Token(Token = "0x17002D6A")]
    private string[] EFT_002EInventoryLogic_002EILockableComponentTemplate_002EKeyIds
    {
        [Token(Token = "0x6011FCF")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06011FCF nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KeyIds;
        }
    }

    [Token(Token = "0x6011FD0")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public LockableContainerTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FD0 token=0x6011FD0 RVA=0x1099E60");
    }
}
