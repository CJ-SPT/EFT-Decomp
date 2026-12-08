// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using PlayerIcons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Arena.UI;

[Token(Token = "0x20016B0")]
public class FaceCardView : MonoBehaviour
{
    [Token(Token = "0x4008794")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _label;

    [Token(Token = "0x4008795")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Toggle _toggle;

    [Token(Token = "0x4008796")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ArenaToggleStateToImageColor _arenaToggleStateToImageColorDictionary;

    [Token(Token = "0x4008797")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<FaceCardColorNode> _stateColors;

    [Token(Token = "0x4008798")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Image[] _glows;

    [Token(Token = "0x4008799")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Image[] _shadows;

    [Token(Token = "0x400879A")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private PlayerIconImage _playerIconImage;

    [Token(Token = "0x400879B")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<int> m__onSelected;

    [Token(Token = "0x400879C")]
    [FieldOffset(Offset = "0x60")]
    private int _callbackValue;

    [Token(Token = "0x400879D")]
    [FieldOffset(Offset = "0x64")]
    private bool _isSelected;

    [Token(Token = "0x1400018C")]
    private event Action<int> _onSelected
    {
        [Token(Token = "0x6009319")]
        [Address(RVA = "0x24D4350", Offset = "0x24D2D50", VA = "0x1824D4350")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009319 token=0x6009319 RVA=0x24D4350"); }
        [Token(Token = "0x600931A")]
        [Address(RVA = "0x24D4460", Offset = "0x24D2E60", VA = "0x1824D4460")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600931A token=0x600931A RVA=0x24D4460"); }
    }

    [Token(Token = "0x600931B")]
    [Address(RVA = "0x24D4570", Offset = "0x24D2F70", VA = "0x1824D4570")]
    public void Init(
        string faceName,
        InventoryEquipment inventoryEquipment,
        BodyCustomization customization,
        ToggleGroup toggleGroup,
        int callbackValue,
        Action<int> callback,
        bool isSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600931B token=0x600931B RVA=0x24D4570");
    }

    [Token(Token = "0x600931C")]
    [Address(RVA = "0x24D48D0", Offset = "0x24D32D0", VA = "0x1824D48D0")]
    private void SetSelected(bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600931C token=0x600931C RVA=0x24D48D0");
    }

    [Token(Token = "0x600931D")]
    [Address(RVA = "0x24D4920", Offset = "0x24D3320", VA = "0x1824D4920")]
    private void PoiterEventHandler(bool isEnter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600931D token=0x600931D RVA=0x24D4920");
    }

    [Token(Token = "0x600931E")]
    [Address(RVA = "0x24D4940", Offset = "0x24D3340", VA = "0x1824D4940")]
    private void SetVisual(EToggleState toggleState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600931E token=0x600931E RVA=0x24D4940");
    }

    [Token(Token = "0x600931F")]
    [Address(RVA = "0x24D4BE0", Offset = "0x24D35E0", VA = "0x1824D4BE0")]
    private void SetListener(Action<int> listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600931F token=0x600931F RVA=0x24D4BE0");
    }

    [Token(Token = "0x6009320")]
    [Address(RVA = "0x24D4D40", Offset = "0x24D3740", VA = "0x1824D4D40")]
    public FaceCardView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009320 token=0x6009320 RVA=0x24D4D40");
    }
}
