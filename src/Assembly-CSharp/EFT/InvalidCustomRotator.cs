// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BAB")]
public sealed class InvalidCustomRotator : ICustomRotator
{
    [Token(Token = "0x17001B1F")]
    public bool IsValid
    {
        [Token(Token = "0x600B53C")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600B53C nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600B53D")]
    [Address(RVA = "0x8709B0", Offset = "0x86F3B0", VA = "0x1808709B0", Slot = "5")]
    public Quaternion GetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B53D token=0x600B53D RVA=0x8709B0");
    }

    [Token(Token = "0x600B53E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InvalidCustomRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B53E token=0x600B53E RVA=0x6C2000");
    }
}
