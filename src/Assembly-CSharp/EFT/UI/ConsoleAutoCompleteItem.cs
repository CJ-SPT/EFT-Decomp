// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Console.Core;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200368D")]
public class ConsoleAutoCompleteItem : MonoBehaviour
{
    [Token(Token = "0x401175C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Color _activeColor;

    [Token(Token = "0x401175D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Color _inactiveColor;

    [Token(Token = "0x401175E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TMP_Text _text;

    [Token(Token = "0x401175F")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4011760")]
    [FieldOffset(Offset = "0x50")]
    private bool _isSelected;

    [Token(Token = "0x170036CF")]
    public bool IsSelected
    {
        [Token(Token = "0x6014E2E")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        get
        {
            // Reimplemented token=0x06014E2E nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isSelected;
        }
        [Token(Token = "0x6014E2F")]
        [Address(RVA = "0x142D7F0", Offset = "0x142C1F0", VA = "0x18142D7F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E2F token=0x6014E2F RVA=0x142D7F0"); }
    }

    [Token(Token = "0x6014E30")]
    [Address(RVA = "0x142D840", Offset = "0x142C240", VA = "0x18142D840")]
    public void Setup(AutoCompleteItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E30 token=0x6014E30 RVA=0x142D840");
    }

    [Token(Token = "0x6014E31")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ConsoleAutoCompleteItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E31 token=0x6014E31 RVA=0x6C3700");
    }
}
