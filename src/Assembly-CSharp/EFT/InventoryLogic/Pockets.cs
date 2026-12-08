// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F13")]
public class Pockets : SearchableItem
{
    [Token(Token = "0x17002DC3")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x60120F3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x060120F3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60120F4")]
    [Address(RVA = "0x10E0FF0", Offset = "0x10DF9F0", VA = "0x1810E0FF0")]
    public Pockets(string id, PocketsTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060120F4 token=0x60120F4 RVA=0x10E0FF0");
    }
}
