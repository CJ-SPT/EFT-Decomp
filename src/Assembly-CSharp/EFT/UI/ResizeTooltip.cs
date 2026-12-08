// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A1F")]
public class ResizeTooltip : UIElement
{
    [Token(Token = "0x4012C1C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _oldTiles;

    [Token(Token = "0x4012C1D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ColorBlinker _newTiles;

    [Token(Token = "0x4012C1E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _upArrow;

    [Token(Token = "0x4012C1F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _rightArrow;

    [Token(Token = "0x4012C20")]
    private const int TileSize = 10;

    [Token(Token = "0x4012C21")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Color BadColor;

    [Token(Token = "0x4012C22")]
    [FieldOffset(Offset = "0x90")]
    private Vector2 _tooltipOffset;

    [Token(Token = "0x4012C23")]
    [FieldOffset(Offset = "0x98")]
    private RectTransform _parentTooltip;

    [Token(Token = "0x60163B0")]
    [Address(RVA = "0x1609CE0", Offset = "0x16086E0", VA = "0x181609CE0")]
    public void Show(IntVec2 oldSize, IntVec2 newSize, Vector2 tooltipOffset, RectTransform parentTooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B0 token=0x60163B0 RVA=0x1609CE0");
    }

    [Token(Token = "0x60163B1")]
    [Address(RVA = "0x160A0D0", Offset = "0x1608AD0", VA = "0x18160A0D0")]
    private static IntVec2 GetTileSize(IntVec2 cellSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B1 token=0x60163B1 RVA=0x160A0D0");
    }

    [Token(Token = "0x60163B2")]
    [Address(RVA = "0x160A130", Offset = "0x1608B30", VA = "0x18160A130")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B2 token=0x60163B2 RVA=0x160A130");
    }

    [Token(Token = "0x60163B3")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ResizeTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B3 token=0x60163B3 RVA=0xBD6320");
    }

    [Token(Token = "0x60163B4")]
    [Address(RVA = "0x160A350", Offset = "0x1608D50", VA = "0x18160A350")]
    static ResizeTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B4 token=0x60163B4 RVA=0x160A350");
    }
}
