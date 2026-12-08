// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AE7")]
public sealed class MasteringIcon : ItemIconView
{
    [Token(Token = "0x401301F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CustomTextMeshProUGUI _progress;

    [Token(Token = "0x4013020")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _levelUpGlow;

    [Token(Token = "0x4013021")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _mastering;

    [Token(Token = "0x4013022")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CustomTextMeshProUGUI _masteringText;

    [Token(Token = "0x6016754")]
    [Address(RVA = "0x165F6F0", Offset = "0x165E0F0", VA = "0x18165F6F0")]
    public void Show(KeyValuePair<string, Mastering> masteringSkill, Action<bool, PointerEventData> onHover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016754 token=0x6016754 RVA=0x165F6F0");
    }

    [Token(Token = "0x6016755")]
    [Address(RVA = "0x165F810", Offset = "0x165E210", VA = "0x18165F810")]
    public void UpdateProgress(Mastering mastering)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016755 token=0x6016755 RVA=0x165F810");
    }

    [Token(Token = "0x6016756")]
    [Address(RVA = "0x165FAB0", Offset = "0x165E4B0", VA = "0x18165FAB0", Slot = "19")]
    protected override void OnHoverEnd(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016756 token=0x6016756 RVA=0x165FAB0");
    }

    [Token(Token = "0x6016757")]
    [Address(RVA = "0x165A930", Offset = "0x1659330", VA = "0x18165A930")]
    public MasteringIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016757 token=0x6016757 RVA=0x165A930");
    }
}
