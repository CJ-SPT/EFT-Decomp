// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Grayscale;

[Serializable]
[Token(Token = "0x200027F")]
public class GrayscaleSettings
{
    [Token(Token = "0x4001102")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _colorMultiplier;

    [Token(Token = "0x4001103")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x170006A7")]
    public Shader Shader
    {
        [Token(Token = "0x60010D1")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060010D1 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170006A8")]
    public float ColorMultiplier
    {
        [Token(Token = "0x60010D2")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x060010D2 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorMultiplier;
        }
    }

    [Token(Token = "0x60010D3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GrayscaleSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010D3 token=0x60010D3 RVA=0x6C2000");
    }
}
