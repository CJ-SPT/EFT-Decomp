// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CF8")]
public sealed class MultiLineTooltip : Tooltip
{
    [Serializable]
    [Token(Token = "0x2003CF9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013B03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013B04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<MultiLineRow> _003C_003E9__6_0;

        [Token(Token = "0x60172DE")]
        [Address(RVA = "0x177F7F0", Offset = "0x177E1F0", VA = "0x18177F7F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172DE token=0x60172DE RVA=0x177F7F0");
        }

        [Token(Token = "0x60172DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172DF token=0x60172DF RVA=0x6C2000");
        }

        [Token(Token = "0x60172E0")]
        [Address(RVA = "0x177C060", Offset = "0x177AA60", VA = "0x18177C060")]
        internal void _003CCreateRows_003Eb__6_0(MultiLineRow s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172E0 token=0x60172E0 RVA=0x177C060");
        }
    }

    [Token(Token = "0x4013AFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private MultiLineRow _multiLineRow;

    [Token(Token = "0x4013B00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _header;

    [Token(Token = "0x4013B01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _headerIcon;

    [Token(Token = "0x4013B02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly List<MultiLineRow> _rowsSpawned;

    [Token(Token = "0x60172D9")]
    [Address(RVA = "0x177ED70", Offset = "0x177D770", VA = "0x18177ED70")]
    public void Show(
        MultiLineInfo multiLineInfo,
        [Optional] Vector2 offset,
        [Optional] Sprite headerSprite,
        [Optional] Color? headerColor,
        [Optional] float? maxWidth
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172D9 token=0x60172D9 RVA=0x177ED70");
    }

    [Token(Token = "0x60172DA")]
    [Address(RVA = "0x177F0A0", Offset = "0x177DAA0", VA = "0x18177F0A0")]
    private void SetHeader(string header, Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172DA token=0x60172DA RVA=0x177F0A0");
    }

    [Token(Token = "0x60172DB")]
    [Address(RVA = "0x177F280", Offset = "0x177DC80", VA = "0x18177F280")]
    private void CreateRows(int rowsNeededCount, List<MultiLineRow> rowList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172DB token=0x60172DB RVA=0x177F280");
    }

    [Token(Token = "0x60172DC")]
    [Address(RVA = "0x177F660", Offset = "0x177E060", VA = "0x18177F660")]
    private void FillRows(SingleLineInfo[] singleLineInfo, List<MultiLineRow> rowList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172DC token=0x60172DC RVA=0x177F660");
    }

    [Token(Token = "0x60172DD")]
    [Address(RVA = "0x177F720", Offset = "0x177E120", VA = "0x18177F720")]
    public MultiLineTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172DD token=0x60172DD RVA=0x177F720");
    }
}
