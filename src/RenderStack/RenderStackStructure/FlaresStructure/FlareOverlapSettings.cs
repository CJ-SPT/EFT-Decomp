// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.FlaresStructure;

[Serializable]
[Token(Token = "0x2000289")]
public class FlareOverlapSettings : BatchSettings
{
    [Token(Token = "0x4001137")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _maxNeighborCount;

    [Token(Token = "0x4001138")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _searchRange;

    [Token(Token = "0x4001139")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _maxScaleMultiplier;

    [Token(Token = "0x170006D5")]
    public int MaxNeighborCount
    {
        [Token(Token = "0x6001121")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06001121 nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxNeighborCount;
        }
    }

    [Token(Token = "0x170006D6")]
    public float SearchRange
    {
        [Token(Token = "0x6001122")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06001122 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._searchRange;
        }
    }

    [Token(Token = "0x170006D7")]
    public float MaxScaleMultiplier
    {
        [Token(Token = "0x6001123")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06001123 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxScaleMultiplier;
        }
    }

    [Token(Token = "0x6001124")]
    [Address(RVA = "0x4B5FD10", Offset = "0x4B5E710", VA = "0x184B5FD10")]
    public FlareOverlapSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001124 token=0x6001124 RVA=0x4B5FD10");
    }
}
