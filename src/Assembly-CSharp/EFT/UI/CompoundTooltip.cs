// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CED")]
public class CompoundTooltip : Tooltip
{
    [Serializable]
    [Token(Token = "0x2003CEE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013ADD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013ADE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<CompoundTooltipHeader> _003C_003E9__5_0;

        [Token(Token = "0x4013ADF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action<CompoundTooltipText> _003C_003E9__5_1;

        [Token(Token = "0x60172B8")]
        [Address(RVA = "0x177BFC0", Offset = "0x177A9C0", VA = "0x18177BFC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172B8 token=0x60172B8 RVA=0x177BFC0");
        }

        [Token(Token = "0x60172B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172B9 token=0x60172B9 RVA=0x6C2000");
        }

        [Token(Token = "0x60172BA")]
        [Address(RVA = "0x177C060", Offset = "0x177AA60", VA = "0x18177C060")]
        internal void _003CCreateBlocks_003Eb__5_0(CompoundTooltipHeader s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172BA token=0x60172BA RVA=0x177C060");
        }

        [Token(Token = "0x60172BB")]
        [Address(RVA = "0x177C060", Offset = "0x177AA60", VA = "0x18177C060")]
        internal void _003CCreateBlocks_003Eb__5_1(CompoundTooltipText s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172BB token=0x60172BB RVA=0x177C060");
        }
    }

    [Token(Token = "0x4013AD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CompoundTooltipHeader _header;

    [Token(Token = "0x4013ADA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CompoundTooltipText _bodyText;

    [Token(Token = "0x4013ADB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly List<CompoundTooltipHeader> _headersList;

    [Token(Token = "0x4013ADC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly List<CompoundTooltipText> _bodyTextList;

    [Token(Token = "0x60172B4")]
    [Address(RVA = "0x177B3D0", Offset = "0x1779DD0", VA = "0x18177B3D0")]
    public void Show(
        List<CompoundTooltipTextBlockInfo> textInfos,
        [Optional] [DefaultParameterValue(0f)] float delay,
        [Optional] float? maxWidth
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172B4 token=0x60172B4 RVA=0x177B3D0");
    }

    [Token(Token = "0x60172B5")]
    [Address(RVA = "0x177B480", Offset = "0x1779E80", VA = "0x18177B480")]
    private void CreateBlocks(int blocksNeeded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172B5 token=0x60172B5 RVA=0x177B480");
    }

    [Token(Token = "0x60172B6")]
    [Address(RVA = "0x177BC20", Offset = "0x177A620", VA = "0x18177BC20")]
    private void FillRows(List<CompoundTooltipTextBlockInfo> textInfos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172B6 token=0x60172B6 RVA=0x177BC20");
    }

    [Token(Token = "0x60172B7")]
    [Address(RVA = "0x177BE40", Offset = "0x177A840", VA = "0x18177BE40")]
    public CompoundTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172B7 token=0x60172B7 RVA=0x177BE40");
    }
}
