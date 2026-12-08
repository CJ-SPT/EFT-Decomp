// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GradingPostFxStructure;

[Serializable]
[Token(Token = "0x200007A")]
public class ColorBlindConnector
{
    [Token(Token = "0x400038E")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private ColorBlindMode _colorBlindMode;

    [Token(Token = "0x400038F")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Texture2D _texture;

    [Token(Token = "0x17000153")]
    public ColorBlindMode ColorBlindMode
    {
        [Token(Token = "0x6000322")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06000322 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorBlindMode;
        }
    }

    [Token(Token = "0x17000154")]
    public Texture2D Texture
    {
        [Token(Token = "0x6000323")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000323 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x6000324")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ColorBlindConnector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000324 token=0x6000324 RVA=0x6C2000");
    }
}
