// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace UI.InfoWindow;

[Token(Token = "0x2000FD3")]
public sealed class StretchWindow : UIElement
{
    [Token(Token = "0x40062C5")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Vector2 _maxSize;

    [Token(Token = "0x40062C6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private LayoutElement _stretchableObject;

    [Token(Token = "0x40062C7")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _rootTransform;

    [Token(Token = "0x40062C8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Dictionary<StretchArea.EStretchAreaType, StretchArea> _stretchAreas;

    [Token(Token = "0x40062C9")]
    [FieldOffset(Offset = "0x90")]
    private ECursorType? _forcedCursor;

    [Token(Token = "0x40062CA")]
    [FieldOffset(Offset = "0x98")]
    private ECursorType? _regularCursor;

    [Token(Token = "0x6006AAE")]
    [Address(RVA = "0x213D1E0", Offset = "0x213BBE0", VA = "0x18213D1E0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AAE token=0x6006AAE RVA=0x213D1E0");
    }

    [Token(Token = "0x6006AAF")]
    [Address(RVA = "0x213D2B0", Offset = "0x213BCB0", VA = "0x18213D2B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AAF token=0x6006AAF RVA=0x213D2B0");
    }

    [Token(Token = "0x6006AB0")]
    [Address(RVA = "0xCA2AF0", Offset = "0xCA14F0", VA = "0x180CA2AF0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB0 token=0x6006AB0 RVA=0xCA2AF0");
    }

    [Token(Token = "0x6006AB1")]
    [Address(RVA = "0x213D8D0", Offset = "0x213C2D0", VA = "0x18213D8D0")]
    private void ForcedCursorChangeHandler(ECursorType? cursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB1 token=0x6006AB1 RVA=0x213D8D0");
    }

    [Token(Token = "0x6006AB2")]
    [Address(RVA = "0x213D8E0", Offset = "0x213C2E0", VA = "0x18213D8E0")]
    private void CursorChangeHandler(ECursorType? cursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB2 token=0x6006AB2 RVA=0x213D8E0");
    }

    [Token(Token = "0x6006AB3")]
    [Address(RVA = "0x213D8F0", Offset = "0x213C2F0", VA = "0x18213D8F0")]
    private void UpdateCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB3 token=0x6006AB3 RVA=0x213D8F0");
    }

    [Token(Token = "0x6006AB4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public StretchWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AB4 token=0x6006AB4 RVA=0xBD6320");
    }
}
