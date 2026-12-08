// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DE1")]
public sealed class FailedInventoryResult : IResult
{
    [Token(Token = "0x400F5C4")]
    [FieldOffset(Offset = "0x10")]
    private readonly InventoryError _inventoryError;

    [Token(Token = "0x17002C08")]
    public bool Failed
    {
        [Token(Token = "0x6011AF9")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06011AF9 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002C09")]
    public bool Succeed
    {
        [Token(Token = "0x6011AFA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06011AFA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002C0A")]
    public int ErrorCode
    {
        [Token(Token = "0x6011AFB")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06011AFB nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x17002C0B")]
    public string Error
    {
        [Token(Token = "0x6011AFC")]
        [Address(RVA = "0x10847F0", Offset = "0x10831F0", VA = "0x1810847F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AFC token=0x6011AFC RVA=0x10847F0"); }
    }

    [Token(Token = "0x6011AFD")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public FailedInventoryResult(InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AFD token=0x6011AFD RVA=0x700780");
    }
}
