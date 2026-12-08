// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022DB")]
public class LegsView : MonoBehaviour
{
    [Token(Token = "0x400C82E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _isRightLeg;

    [Token(Token = "0x400C82F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _holster;

    [Token(Token = "0x17001FDB")]
    public bool IsRightLegHolster
    {
        [Token(Token = "0x600DF2A")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600DF2A nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isRightLeg;
        }
    }

    [Token(Token = "0x600DF2B")]
    [Address(RVA = "0xC5CA10", Offset = "0xC5B410", VA = "0x180C5CA10")]
    public void SetHolster(PlayerBody playerBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF2B token=0x600DF2B RVA=0xC5CA10");
    }

    [Token(Token = "0x600DF2C")]
    [Address(RVA = "0xC5CA40", Offset = "0xC5B440", VA = "0x180C5CA40")]
    public LegsView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF2C token=0x600DF2C RVA=0xC5CA40");
    }
}
