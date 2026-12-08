// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FCA")]
public sealed class BattlePassPageMarkerView : UIElement
{
    [Token(Token = "0x2003FCB")]
    public enum EPageMarkerState
    {
        [Token(Token = "0x4014B31")]
        Previous,

        [Token(Token = "0x4014B32")]
        Current,

        [Token(Token = "0x4014B33")]
        Next,
    }

    [Token(Token = "0x4014B2D")]
    [FieldOffset(Offset = "0x70")]
    private readonly BindableEvent _onClick;

    [Token(Token = "0x4014B2E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4014B2F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Dictionary<EPageMarkerState, GameObject> _states;

    [Token(Token = "0x17003CD0")]
    public IBindableEvent OnClick
    {
        [Token(Token = "0x601854F")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601854F token=0x601854F RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x6018550")]
    [Address(RVA = "0x18FCF10", Offset = "0x18FB910", VA = "0x1818FCF10")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018550 token=0x6018550 RVA=0x18FCF10");
    }

    [Token(Token = "0x6018551")]
    [Address(RVA = "0x18FD000", Offset = "0x18FBA00", VA = "0x1818FD000")]
    public void SetSelectionState(EPageMarkerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018551 token=0x6018551 RVA=0x18FD000");
    }

    [Token(Token = "0x6018552")]
    [Address(RVA = "0x18FD4E0", Offset = "0x18FBEE0", VA = "0x1818FD4E0")]
    public BattlePassPageMarkerView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018552 token=0x6018552 RVA=0x18FD4E0");
    }
}
