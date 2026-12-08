// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001343")]
public class GPUInstancerSpatialPartitioningData<T>
    where T : GPUInstancerCell
{
    [Token(Token = "0x4007640")]
    [FieldOffset(Offset = "0x0")]
    public int cellRowAndCollumnCountPerTerrain;

    [Token(Token = "0x4007641")]
    [FieldOffset(Offset = "0x0")]
    public List<T> activeCellList;

    [Token(Token = "0x4007642")]
    [FieldOffset(Offset = "0x0")]
    private Dictionary<int, T> _cellHashList;

    [Token(Token = "0x4007643")]
    [FieldOffset(Offset = "0x0")]
    private List<T> _cellList;

    [Token(Token = "0x6007CBC")]
    public GPUInstancerSpatialPartitioningData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CBC token=0x6007CBC RVA=unavailable");
    }

    [Token(Token = "0x6007CBD")]
    public void AddCell(T cell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CBD token=0x6007CBD RVA=unavailable");
    }

    [Token(Token = "0x6007CBE")]
    public bool GetCell(int hash, out T cell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CBE token=0x6007CBE RVA=unavailable");
    }

    [Token(Token = "0x6007CBF")]
    public List<T> GetCellList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CBF token=0x6007CBF RVA=unavailable");
    }

    [Token(Token = "0x6007CC0")]
    public void GetCell(T cell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CC0 token=0x6007CC0 RVA=unavailable");
    }

    [Token(Token = "0x6007CC1")]
    public bool IsActiveCellUpdateRequired(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CC1 token=0x6007CC1 RVA=unavailable");
    }

    [Token(Token = "0x6007CC2")]
    public bool CalculateActiveCells(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007CC2 token=0x6007CC2 RVA=unavailable");
    }
}
