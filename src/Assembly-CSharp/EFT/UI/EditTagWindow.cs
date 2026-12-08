// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20038DC")]
public sealed class EditTagWindow : Window<EditTagWindowContext>, IRemoveHandler, IItemRelatedView
{
    [Token(Token = "0x401244F")]
    private const string SYMBOLS_COUNTER_TEMPLATE = "{0}/{1}";

    [Token(Token = "0x4012450")]
    private const string CONTAINER_TAG_TEMPLATE = "container tag";

    [Token(Token = "0x4012451")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ValidationInputField _tagInput;

    [Token(Token = "0x4012452")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _simbolsCounter;

    [Token(Token = "0x4012453")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _saveButtonSpawner;

    [Token(Token = "0x4012454")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _containerTagLabel;

    [Token(Token = "0x4012455")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TagColorsPanel _colorsPanel;

    [Token(Token = "0x4012456")]
    [FieldOffset(Offset = "0xE8")]
    private TagComponent _tag;

    [Token(Token = "0x4012457")]
    [FieldOffset(Offset = "0xF0")]
    private IItemOwner _owner;

    [Token(Token = "0x4012458")]
    [FieldOffset(Offset = "0xF8")]
    private ColorView _selectedColorView;

    [Token(Token = "0x4012459")]
    [FieldOffset(Offset = "0x100")]
    private int _selectedColorIndex;

    [Token(Token = "0x6015BF8")]
    [Address(RVA = "0x1544260", Offset = "0x1542C60", VA = "0x181544260")]
    public static Color GetColor(int colorIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BF8 token=0x6015BF8 RVA=0x1544260");
    }

    [Token(Token = "0x6015BF9")]
    [Address(RVA = "0x1544330", Offset = "0x1542D30", VA = "0x181544330")]
    public EditTagWindowContext Show(TagComponent tagComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BF9 token=0x6015BF9 RVA=0x1544330");
    }

    [Token(Token = "0x6015BFA")]
    [Address(RVA = "0x1544870", Offset = "0x1543270", VA = "0x181544870", Slot = "41")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BFA token=0x6015BFA RVA=0x1544870");
    }

    [Token(Token = "0x6015BFB")]
    [Address(RVA = "0x1544890", Offset = "0x1543290", VA = "0x181544890")]
    private void TagTextChange(string newText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BFB token=0x6015BFB RVA=0x1544890");
    }

    [Token(Token = "0x6015BFC")]
    [Address(RVA = "0x15449B0", Offset = "0x15433B0", VA = "0x1815449B0")]
    private void ColorSelectedHandler(ColorView cell, int colorIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BFC token=0x6015BFC RVA=0x15449B0");
    }

    [Token(Token = "0x6015BFD")]
    [Address(RVA = "0x1544B50", Offset = "0x1543550", VA = "0x181544B50")]
    private void Save()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BFD token=0x6015BFD RVA=0x1544B50");
    }

    [Token(Token = "0x6015BFE")]
    [Address(RVA = "0x1544DD0", Offset = "0x15437D0", VA = "0x181544DD0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BFE token=0x6015BFE RVA=0x1544DD0");
    }

    [Token(Token = "0x6015BFF")]
    [Address(RVA = "0x1544EB0", Offset = "0x15438B0", VA = "0x181544EB0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BFF token=0x6015BFF RVA=0x1544EB0");
    }

    [Token(Token = "0x6015C00")]
    [Address(RVA = "0x1544FD0", Offset = "0x15439D0", VA = "0x181544FD0")]
    public EditTagWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C00 token=0x6015C00 RVA=0x1544FD0");
    }
}
