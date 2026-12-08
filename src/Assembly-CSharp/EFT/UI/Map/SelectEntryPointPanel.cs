// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Map;

[Token(Token = "0x20040E3")]
public class SelectEntryPointPanel : UIElement
{
    [Token(Token = "0x40151DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _randomPointObject;

    [Token(Token = "0x40151DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _selectedPointObject;

    [Token(Token = "0x40151E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _entryPointIndex;

    [Token(Token = "0x40151E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _entryPointLabel;

    [Token(Token = "0x40151E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Button _middleButton;

    [Token(Token = "0x40151E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _leftButton;

    [Token(Token = "0x40151E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _rightButton;

    [Token(Token = "0x40151E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private SelectEntryPointController _selectEntryPointController;

    [Token(Token = "0x40151E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Action<EntryPoint> _onSelected;

    [Token(Token = "0x17003DB3")]
    public EntryPoint SelectedPoint
    {
        [Token(Token = "0x6018C02")]
        [Address(RVA = "0x199EA60", Offset = "0x199D460", VA = "0x18199EA60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C02 token=0x6018C02 RVA=0x199EA60"); }
    }

    [Token(Token = "0x6018C03")]
    [Address(RVA = "0x199EA90", Offset = "0x199D490", VA = "0x18199EA90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C03 token=0x6018C03 RVA=0x199EA90");
    }

    [Token(Token = "0x6018C04")]
    [Address(RVA = "0x199EC90", Offset = "0x199D690", VA = "0x18199EC90")]
    public void Show(bool allowSelection, EntryPoint[] points, [Optional] Action<EntryPoint> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C04 token=0x6018C04 RVA=0x199EC90");
    }

    [Token(Token = "0x6018C05")]
    [Address(RVA = "0x199F0A0", Offset = "0x199DAA0", VA = "0x18199F0A0")]
    private void SelectPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C05 token=0x6018C05 RVA=0x199F0A0");
    }

    [Token(Token = "0x6018C06")]
    [Address(RVA = "0x199F1B0", Offset = "0x199DBB0", VA = "0x18199F1B0")]
    private void SelectNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C06 token=0x6018C06 RVA=0x199F1B0");
    }

    [Token(Token = "0x6018C07")]
    [Address(RVA = "0x199F2B0", Offset = "0x199DCB0", VA = "0x18199F2B0")]
    public void Select(EntryPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C07 token=0x6018C07 RVA=0x199F2B0");
    }

    [Token(Token = "0x6018C08")]
    [Address(RVA = "0x199F310", Offset = "0x199DD10", VA = "0x18199F310")]
    private void RefreshView(EntryPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C08 token=0x6018C08 RVA=0x199F310");
    }

    [Token(Token = "0x6018C09")]
    [Address(RVA = "0x199F490", Offset = "0x199DE90", VA = "0x18199F490", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C09 token=0x6018C09 RVA=0x199F490");
    }

    [Token(Token = "0x6018C0A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SelectEntryPointPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C0A token=0x6018C0A RVA=0xBD6320");
    }
}
