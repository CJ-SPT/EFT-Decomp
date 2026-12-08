// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035C4")]
public class GroupLootPoint : MonoBehaviour
{
    [Token(Token = "0x40113A5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _weight;

    [Token(Token = "0x1700361A")]
    public float Weight
    {
        [Token(Token = "0x6014A54")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x06014A54 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weight;
        }
        [Token(Token = "0x6014A55")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        set
        {
            // Reimplemented token=0x06014A55 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._weight = value;
        }
    }

    [Token(Token = "0x6014A56")]
    [Address(RVA = "0x13B7800", Offset = "0x13B6200", VA = "0x1813B7800")]
    public WeightedLootPointSpawnPosition AsWeightedLootPointSpawnPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A56 token=0x6014A56 RVA=0x13B7800");
    }

    [Token(Token = "0x6014A57")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A57 token=0x6014A57 RVA=0x6C2000");
    }

    [Token(Token = "0x6014A58")]
    [Address(RVA = "0x13B7BB0", Offset = "0x13B65B0", VA = "0x1813B7BB0")]
    public void ApplyParameters(WeightedLootPointSpawnPosition parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A58 token=0x6014A58 RVA=0x13B7BB0");
    }

    [Token(Token = "0x6014A59")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GroupLootPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A59 token=0x6014A59 RVA=0x6C3700");
    }
}
