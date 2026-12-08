// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200385E")]
public sealed class GridSpanLayoutGroup : LayoutGroup
{
    [Token(Token = "0x4012275")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Vector2 _cellSize;

    [Token(Token = "0x4012276")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Vector2 _spacing;

    [Token(Token = "0x4012277")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private int _columns;

    [Token(Token = "0x4012278")]
    [FieldOffset(Offset = "0x78")]
    private readonly List<RectInt> _occupiedCells;

    [Token(Token = "0x601591E")]
    [Address(RVA = "0x150AB20", Offset = "0x1509520", VA = "0x18150AB20", Slot = "28")]
    public override void CalculateLayoutInputHorizontal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601591E token=0x601591E RVA=0x150AB20");
    }

    [Token(Token = "0x601591F")]
    [Address(RVA = "0x150ABF0", Offset = "0x15095F0", VA = "0x18150ABF0", Slot = "29")]
    public override void CalculateLayoutInputVertical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601591F token=0x601591F RVA=0x150ABF0");
    }

    [Token(Token = "0x6015920")]
    [Address(RVA = "0x150ACD0", Offset = "0x15096D0", VA = "0x18150ACD0", Slot = "37")]
    public override void SetLayoutHorizontal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015920 token=0x6015920 RVA=0x150ACD0");
    }

    [Token(Token = "0x6015921")]
    [Address(RVA = "0x150ACD0", Offset = "0x15096D0", VA = "0x18150ACD0", Slot = "38")]
    public override void SetLayoutVertical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015921 token=0x6015921 RVA=0x150ACD0");
    }

    [Token(Token = "0x6015922")]
    [Address(RVA = "0x150ACE0", Offset = "0x15096E0", VA = "0x18150ACE0")]
    private int GetRequiredRows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015922 token=0x6015922 RVA=0x150ACE0");
    }

    [Token(Token = "0x6015923")]
    [Address(RVA = "0x150AF90", Offset = "0x1509990", VA = "0x18150AF90")]
    private void Arrange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015923 token=0x6015923 RVA=0x150AF90");
    }

    [Token(Token = "0x6015924")]
    [Address(RVA = "0x150B4A0", Offset = "0x1509EA0", VA = "0x18150B4A0")]
    private RectInt FindFreeCell(int columns, int rows)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015924 token=0x6015924 RVA=0x150B4A0");
    }

    [Token(Token = "0x6015925")]
    [Address(RVA = "0x150B670", Offset = "0x150A070", VA = "0x18150B670")]
    private bool IntersectsOccupied(RectInt cell)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015925 token=0x6015925 RVA=0x150B670");
    }

    [Token(Token = "0x6015926")]
    [Address(RVA = "0x150B790", Offset = "0x150A190", VA = "0x18150B790")]
    private static Vector2Int GetSize(RectTransform child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015926 token=0x6015926 RVA=0x150B790");
    }

    [Token(Token = "0x6015927")]
    [Address(RVA = "0x150B880", Offset = "0x150A280", VA = "0x18150B880")]
    public GridSpanLayoutGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015927 token=0x6015927 RVA=0x150B880");
    }
}
