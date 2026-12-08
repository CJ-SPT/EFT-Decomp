// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20038DD")]
public class TagColorsPanel : MonoBehaviour
{
    [Token(Token = "0x401245A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _cellTemplate;

    [Token(Token = "0x401245B")]
    [FieldOffset(Offset = "0x28")]
    private ColorView[] _cells;

    [Token(Token = "0x401245C")]
    [FieldOffset(Offset = "0x30")]
    private Action<ColorView, int> _onSelected;

    [Token(Token = "0x6015C01")]
    [Address(RVA = "0x1545020", Offset = "0x1543A20", VA = "0x181545020")]
    public void Show(Color[] colors, int selectedIndex, Action<ColorView, int> OnSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C01 token=0x6015C01 RVA=0x1545020");
    }

    [Token(Token = "0x6015C02")]
    [Address(RVA = "0x1545500", Offset = "0x1543F00", VA = "0x181545500")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C02 token=0x6015C02 RVA=0x1545500");
    }

    [Token(Token = "0x6015C03")]
    [Address(RVA = "0x15455F0", Offset = "0x1543FF0", VA = "0x1815455F0")]
    private void CellSelectedHandler(object sender, EventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C03 token=0x6015C03 RVA=0x15455F0");
    }

    [Token(Token = "0x6015C04")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TagColorsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C04 token=0x6015C04 RVA=0x6C3700");
    }
}
