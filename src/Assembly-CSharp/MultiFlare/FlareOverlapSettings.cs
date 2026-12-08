// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Serializable]
[Token(Token = "0x2000F3E")]
public class FlareOverlapSettings : BatchSettings
{
    [Token(Token = "0x4005F14")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _maxNeighborCount;

    [Token(Token = "0x4005F15")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _searchRange;

    [Token(Token = "0x4005F16")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _maxScaleMultiplier;

    [Token(Token = "0x17000FE7")]
    public int MaxNeighborCount
    {
        [Token(Token = "0x6006723")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06006723 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxNeighborCount;
        }
    }

    [Token(Token = "0x17000FE8")]
    public float SearchRange
    {
        [Token(Token = "0x6006724")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06006724 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._searchRange;
        }
    }

    [Token(Token = "0x17000FE9")]
    public float MaxScaleMultiplier
    {
        [Token(Token = "0x6006725")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06006725 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxScaleMultiplier;
        }
    }

    [Token(Token = "0x6006726")]
    [Address(RVA = "0x20D4800", Offset = "0x20D3200", VA = "0x1820D4800")]
    public FlareOverlapSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006726 token=0x6006726 RVA=0x20D4800");
    }
}
