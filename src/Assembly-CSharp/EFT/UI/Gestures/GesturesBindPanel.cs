// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F94")]
public sealed class GesturesBindPanel : UIElement
{
    [Token(Token = "0x40149EB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GesturesQuickPanel _gesturesQuickPanel;

    [Token(Token = "0x40149EC")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GesturesBindItem _leftTemplate;

    [Token(Token = "0x40149ED")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GesturesBindItem _rightTemplate;

    [Token(Token = "0x40149EE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _leftContainer;

    [Token(Token = "0x40149EF")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _rightContainer;

    [NonSerialized]
    [Token(Token = "0x40149F0")]
    [FieldOffset(Offset = "0x98")]
    public readonly BindableEvent<int> OnItemSelected;

    [Token(Token = "0x40149F1")]
    [FieldOffset(Offset = "0xA0")]
    private readonly List<GesturesBindItem> _bindItems;

    [Token(Token = "0x17003CB5")]
    public IReadOnlyList<GesturesBindItem> Items
    {
        [Token(Token = "0x6018403")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018403 token=0x6018403 RVA=0x702D50"); }
    }

    [Token(Token = "0x6018404")]
    [Address(RVA = "0x18DE710", Offset = "0x18DD110", VA = "0x1818DE710")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018404 token=0x6018404 RVA=0x18DE710");
    }

    [Token(Token = "0x6018405")]
    [Address(RVA = "0x18DE770", Offset = "0x18DD170", VA = "0x1818DE770")]
    public void Show(GestureCommands binds, ColorMap colorMap, HashSet<EPhraseTrigger> availablePhrases)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018405 token=0x6018405 RVA=0x18DE770");
    }

    [Token(Token = "0x6018406")]
    [Address(RVA = "0x18DEBE0", Offset = "0x18DD5E0", VA = "0x1818DEBE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018406 token=0x6018406 RVA=0x18DEBE0");
    }

    [Token(Token = "0x6018407")]
    [Address(RVA = "0x18DEC30", Offset = "0x18DD630", VA = "0x1818DEC30")]
    private void ItemClickedHandler(GestureBaseItem.PointerClick click)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018407 token=0x6018407 RVA=0x18DEC30");
    }

    [Token(Token = "0x6018408")]
    [Address(RVA = "0x18DECA0", Offset = "0x18DD6A0", VA = "0x1818DECA0")]
    private void ClearBindItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018408 token=0x6018408 RVA=0x18DECA0");
    }

    [Token(Token = "0x6018409")]
    [Address(RVA = "0x18DEE10", Offset = "0x18DD810", VA = "0x1818DEE10")]
    public GesturesBindPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018409 token=0x6018409 RVA=0x18DEE10");
    }
}
