// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022D9")]
public sealed class HoodedDress : MonoBehaviour
{
    [Token(Token = "0x400C829")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject[] _hooded;

    [Token(Token = "0x400C82A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject[] _notHooded;

    [Token(Token = "0x400C82B")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsHooded__BackingField;

    [Token(Token = "0x17001FDA")]
    public bool IsHooded
    {
        [Token(Token = "0x600DF21")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DF21 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsHooded__BackingField;
        }
        [Token(Token = "0x600DF22")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600DF22 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsHooded__BackingField = value;
        }
    }

    [Token(Token = "0x600DF23")]
    [Address(RVA = "0xC5C3F0", Offset = "0xC5ADF0", VA = "0x180C5C3F0")]
    public void SetHooded(bool hooded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF23 token=0x600DF23 RVA=0xC5C3F0");
    }

    [Token(Token = "0x600DF24")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HoodedDress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF24 token=0x600DF24 RVA=0x6C3700");
    }
}
