// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ED4")]
public sealed class SlotViewHeader : ButtonFeedback
{
    [Token(Token = "0x401455C")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<bool> m_OnSelected;

    [Token(Token = "0x401455D")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _arrow;

    [Token(Token = "0x401455E")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _backgroundSelected;

    [Token(Token = "0x401455F")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _backgroundIdle;

    [Token(Token = "0x4014560")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _arrowSelected;

    [Token(Token = "0x4014561")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _arrowIdle;

    [Token(Token = "0x4014562")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _headerText;

    [Token(Token = "0x4014563")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Color _idleColor;

    [Token(Token = "0x4014564")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Color _selectedColor;

    [Token(Token = "0x4014565")]
    [FieldOffset(Offset = "0x100")]
    private bool _isSelected;

    [Token(Token = "0x17003C40")]
    public override bool Interactable
    {
        [Token(Token = "0x6017EC3")]
        [Address(RVA = "0x1485540", Offset = "0x1483F40", VA = "0x181485540", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC3 token=0x6017EC3 RVA=0x1485540"); }
        [Token(Token = "0x6017EC4")]
        [Address(RVA = "0x148D080", Offset = "0x148BA80", VA = "0x18148D080", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC4 token=0x6017EC4 RVA=0x148D080"); }
    }

    [Token(Token = "0x140004DF")]
    public event Action<bool> OnSelected
    {
        [Token(Token = "0x6017EC1")]
        [Address(RVA = "0x18517F0", Offset = "0x18501F0", VA = "0x1818517F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC1 token=0x6017EC1 RVA=0x18517F0"); }
        [Token(Token = "0x6017EC2")]
        [Address(RVA = "0x1851910", Offset = "0x1850310", VA = "0x181851910")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC2 token=0x6017EC2 RVA=0x1851910"); }
    }

    [Token(Token = "0x6017EC5")]
    [Address(RVA = "0x1851A30", Offset = "0x1850430", VA = "0x181851A30")]
    public void Show(string header, bool canBeSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC5 token=0x6017EC5 RVA=0x1851A30");
    }

    [Token(Token = "0x6017EC6")]
    [Address(RVA = "0x1851BD0", Offset = "0x18505D0", VA = "0x181851BD0")]
    public void SetSelected(bool selected, bool sendCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC6 token=0x6017EC6 RVA=0x1851BD0");
    }

    [Token(Token = "0x6017EC7")]
    [Address(RVA = "0x1851DB0", Offset = "0x18507B0", VA = "0x181851DB0")]
    private void SetSelectedVisual(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC7 token=0x6017EC7 RVA=0x1851DB0");
    }

    [Token(Token = "0x6017EC8")]
    [Address(RVA = "0x1851E70", Offset = "0x1850870", VA = "0x181851E70", Slot = "27")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC8 token=0x6017EC8 RVA=0x1851E70");
    }

    [Token(Token = "0x6017EC9")]
    [Address(RVA = "0x1851EC0", Offset = "0x18508C0", VA = "0x181851EC0", Slot = "29")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EC9 token=0x6017EC9 RVA=0x1851EC0");
    }

    [Token(Token = "0x6017ECA")]
    [Address(RVA = "0x1851F20", Offset = "0x1850920", VA = "0x181851F20", Slot = "31")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ECA token=0x6017ECA RVA=0x1851F20");
    }

    [Token(Token = "0x6017ECB")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public SlotViewHeader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017ECB token=0x6017ECB RVA=0xD95F80");
    }
}
