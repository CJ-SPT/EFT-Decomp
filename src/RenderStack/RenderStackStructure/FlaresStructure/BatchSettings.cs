// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.FlaresStructure;

[Serializable]
[Token(Token = "0x2000286")]
public class BatchSettings
{
    [Token(Token = "0x4001126")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private int _capacity;

    [Token(Token = "0x4001127")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x170006BA")]
    public int Capacity
    {
        [Token(Token = "0x6001101")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06001101 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x170006BB")]
    public Material Material
    {
        [Token(Token = "0x6001102")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001102 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x6001103")]
    [Address(RVA = "0x4B5FD10", Offset = "0x4B5E710", VA = "0x184B5FD10")]
    public BatchSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001103 token=0x6001103 RVA=0x4B5FD10");
    }
}
