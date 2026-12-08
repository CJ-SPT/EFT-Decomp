// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200020D")]
public class LastCoversSearchData
{
    [Token(Token = "0x40009DD")]
    [FieldOffset(Offset = "0x10")]
    public CoverPointSaveData MaxPoint;

    [Token(Token = "0x40009DE")]
    [FieldOffset(Offset = "0x18")]
    public List<CoverPointSaveData> AllSavePoints;

    [Token(Token = "0x40009DF")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 CenterSearch;

    [Token(Token = "0x40009E0")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private HashSet<CoverPointSaveData> _searchBeforeHide__BackingField;

    [Token(Token = "0x170002B0")]
    public HashSet<CoverPointSaveData> _searchBeforeHide
    {
        [Token(Token = "0x6000B67")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B67 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._searchBeforeHide__BackingField;
        }
        [Token(Token = "0x6000B68")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B68 token=0x6000B68 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6000B69")]
    [Address(RVA = "0x1FDE5F0", Offset = "0x1FDCFF0", VA = "0x181FDE5F0")]
    public LastCoversSearchData(
        CoverPointSaveData MaxPoint,
        List<CoverPointSaveData> AllSavePoints,
        Vector3 CenterSearch,
        HashSet<CoverPointSaveData> SearchBeforeHide
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B69 token=0x6000B69 RVA=0x1FDE5F0");
    }
}
