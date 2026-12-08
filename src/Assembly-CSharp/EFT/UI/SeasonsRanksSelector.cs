// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A52")]
public class SeasonsRanksSelector : UIElement
{
    [Token(Token = "0x4012D64")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private List<SeasonsRanksSelectorItem> _items;

    [Token(Token = "0x4012D65")]
    [FieldOffset(Offset = "0x78")]
    private int _playerRank;

    [Token(Token = "0x4012D66")]
    [FieldOffset(Offset = "0x7C")]
    private int _selectedRank;

    [Token(Token = "0x4012D67")]
    [FieldOffset(Offset = "0x80")]
    private Action<int> _rankSelectedAction;

    [Token(Token = "0x17003986")]
    private static SeasonsRanksConfig Config
    {
        [Token(Token = "0x60164B7")]
        [Address(RVA = "0x1623470", Offset = "0x1621E70", VA = "0x181623470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164B7 token=0x60164B7 RVA=0x1623470"); }
    }

    [Token(Token = "0x60164B8")]
    [Address(RVA = "0x16234A0", Offset = "0x1621EA0", VA = "0x1816234A0")]
    public void Show(int playerRank, int selectedRank, Action<int> rankSelectedAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164B8 token=0x60164B8 RVA=0x16234A0");
    }

    [Token(Token = "0x60164B9")]
    [Address(RVA = "0x1623820", Offset = "0x1622220", VA = "0x181623820")]
    public void Select(int rank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164B9 token=0x60164B9 RVA=0x1623820");
    }

    [Token(Token = "0x60164BA")]
    [Address(RVA = "0x1623830", Offset = "0x1622230", VA = "0x181623830")]
    private void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164BA token=0x60164BA RVA=0x1623830");
    }

    [Token(Token = "0x60164BB")]
    [Address(RVA = "0x1623B40", Offset = "0x1622540", VA = "0x181623B40")]
    private int GetLoopedRank(int rank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164BB token=0x60164BB RVA=0x1623B40");
    }

    [Token(Token = "0x60164BC")]
    [Address(RVA = "0x1623BE0", Offset = "0x16225E0", VA = "0x181623BE0")]
    private void SelectHandler(int rankIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164BC token=0x60164BC RVA=0x1623BE0");
    }

    [Token(Token = "0x60164BD")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SeasonsRanksSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164BD token=0x60164BD RVA=0xBD6320");
    }
}
