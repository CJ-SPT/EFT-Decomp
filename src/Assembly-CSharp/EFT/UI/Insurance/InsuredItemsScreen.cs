// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Insurance;

[Token(Token = "0x20040A1")]
public class InsuredItemsScreen : UIElement
{
    [Serializable]
    [Token(Token = "0x20040A2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401506C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401506D")]
        [FieldOffset(Offset = "0x8")]
        public static Action<InsuredItem, InsuredItemPanel> _003C_003E9__5_0;

        [Token(Token = "0x6018A85")]
        [Address(RVA = "0x197C0E0", Offset = "0x197AAE0", VA = "0x18197C0E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A85 token=0x6018A85 RVA=0x197C0E0");
        }

        [Token(Token = "0x6018A86")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A86 token=0x6018A86 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A87")]
        [Address(RVA = "0x197C180", Offset = "0x197AB80", VA = "0x18197C180")]
        internal void _003CShow_003Eb__5_0(InsuredItem item, InsuredItemPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A87 token=0x6018A87 RVA=0x197C180");
        }
    }

    [Token(Token = "0x4015067")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _insuredItemsCount;

    [Token(Token = "0x4015068")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private InsuredItemPanel _insuredItemPanel;

    [Token(Token = "0x4015069")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _insuredItemsContainer;

    [Token(Token = "0x401506A")]
    [FieldOffset(Offset = "0x88")]
    private BindableViewList<InsuredItem, InsuredItemPanel> _viewList;

    [Token(Token = "0x401506B")]
    [FieldOffset(Offset = "0x90")]
    private InsuranceCompany _insurance;

    [Token(Token = "0x6018A82")]
    [Address(RVA = "0x197BBC0", Offset = "0x197A5C0", VA = "0x18197BBC0")]
    public void Show(InsuranceCompany insurance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A82 token=0x6018A82 RVA=0x197BBC0");
    }

    [Token(Token = "0x6018A83")]
    [Address(RVA = "0x197BFB0", Offset = "0x197A9B0", VA = "0x18197BFB0")]
    private void SetInsuredItemsCountLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A83 token=0x6018A83 RVA=0x197BFB0");
    }

    [Token(Token = "0x6018A84")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public InsuredItemsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A84 token=0x6018A84 RVA=0xBD6320");
    }
}
