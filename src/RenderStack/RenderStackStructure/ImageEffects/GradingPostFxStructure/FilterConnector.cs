// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GradingPostFxStructure;

[Serializable]
[Token(Token = "0x200007D")]
public class FilterConnector
{
    [Token(Token = "0x40003B2")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private Filter _filter;

    [Token(Token = "0x40003B3")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Texture2D _texture;

    [Token(Token = "0x17000155")]
    public Filter Filter
    {
        [Token(Token = "0x6000325")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06000325 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._filter;
        }
    }

    [Token(Token = "0x17000156")]
    public Texture2D Texture
    {
        [Token(Token = "0x6000326")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000326 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x6000327")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FilterConnector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000327 token=0x6000327 RVA=0x6C2000");
    }
}
