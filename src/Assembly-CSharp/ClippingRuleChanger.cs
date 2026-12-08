// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BC7")]
public class ClippingRuleChanger : MonoBehaviour
{
    [Token(Token = "0x4004698")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EClippingCustoms _clippingCustoms;

    [Token(Token = "0x17000CDB")]
    public EClippingCustoms GetClippingCustoms
    {
        [Token(Token = "0x6005347")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06005347 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clippingCustoms;
        }
    }

    [Token(Token = "0x6005348")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ClippingRuleChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005348 token=0x6005348 RVA=0x6C3700");
    }
}
