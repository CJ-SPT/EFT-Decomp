// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Dialogs;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036AD")]
public sealed class TextGameStatsGroupElement : UIElement
{
    [Token(Token = "0x40117FC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _titleText;

    [Token(Token = "0x40117FD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _variablesContainer;

    [Token(Token = "0x40117FE")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextGameStatsVariableElement _variableTemplate;

    [Token(Token = "0x40117FF")]
    [FieldOffset(Offset = "0x88")]
    private List<TextGameStatsVariableElement> _variableElements;

    [Token(Token = "0x4011800")]
    [FieldOffset(Offset = "0x90")]
    private Queue<TextGameStatsVariableElement> _variableElementsPool;

    [Token(Token = "0x4011801")]
    [FieldOffset(Offset = "0x98")]
    private ISaveStateStorage _variableStorage;

    [Token(Token = "0x6014EE1")]
    [Address(RVA = "0x143E240", Offset = "0x143CC40", VA = "0x18143E240")]
    public void SetupGroup(StatGroup group, ISaveStateStorage variableValues)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE1 token=0x6014EE1 RVA=0x143E240");
    }

    [Token(Token = "0x6014EE2")]
    [Address(RVA = "0x143E5F0", Offset = "0x143CFF0", VA = "0x18143E5F0")]
    private void CreateVariableElement(StatVariable variable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE2 token=0x6014EE2 RVA=0x143E5F0");
    }

    [Token(Token = "0x6014EE3")]
    [Address(RVA = "0x143E940", Offset = "0x143D340", VA = "0x18143E940")]
    private void ClearVariables()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE3 token=0x6014EE3 RVA=0x143E940");
    }

    [Token(Token = "0x6014EE4")]
    [Address(RVA = "0x143EBF0", Offset = "0x143D5F0", VA = "0x18143EBF0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE4 token=0x6014EE4 RVA=0x143EBF0");
    }

    [Token(Token = "0x6014EE5")]
    [Address(RVA = "0x143EC40", Offset = "0x143D640", VA = "0x18143EC40")]
    public TextGameStatsGroupElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE5 token=0x6014EE5 RVA=0x143EC40");
    }
}
