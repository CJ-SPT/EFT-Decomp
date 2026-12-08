// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036AF")]
public sealed class TextGameStatsPanel : UIElement
{
    [Token(Token = "0x401180D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Transform _groupsContainer;

    [Token(Token = "0x401180E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextGameStatsGroupElement _groupTemplate;

    [Token(Token = "0x401180F")]
    [FieldOffset(Offset = "0x0")]
    private static TextGameStatsData _baseStatsData;

    [Token(Token = "0x4011810")]
    [FieldOffset(Offset = "0x80")]
    private List<TextGameStatsGroupElement> _groupElements;

    [Token(Token = "0x4011811")]
    [FieldOffset(Offset = "0x88")]
    private Queue<TextGameStatsGroupElement> _groupElementsPool;

    [Token(Token = "0x4011812")]
    [FieldOffset(Offset = "0x90")]
    private ClientDialogController _dialogController;

    [Token(Token = "0x4011813")]
    [FieldOffset(Offset = "0x98")]
    private readonly Dictionary<MongoID, int> _lastVariableValues;

    [Token(Token = "0x4011814")]
    [FieldOffset(Offset = "0xA0")]
    private Dictionary<MongoID, int> _currentVariableValues;

    [Token(Token = "0x6014EE8")]
    [Address(RVA = "0x1440830", Offset = "0x143F230", VA = "0x181440830")]
    public void Show(ClientDialogController dialogController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE8 token=0x6014EE8 RVA=0x1440830");
    }

    [Token(Token = "0x6014EE9")]
    [Address(RVA = "0x1440AD0", Offset = "0x143F4D0", VA = "0x181440AD0")]
    private void OnDialogChanged(BaseTraderDialog dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EE9 token=0x6014EE9 RVA=0x1440AD0");
    }

    [Token(Token = "0x6014EEA")]
    [Address(RVA = "0x1440B30", Offset = "0x143F530", VA = "0x181440B30")]
    private bool HasChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EEA token=0x6014EEA RVA=0x1440B30");
    }

    [Token(Token = "0x6014EEB")]
    [Address(RVA = "0x14412F0", Offset = "0x143FCF0", VA = "0x1814412F0")]
    private static void InitializeMockData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EEB token=0x6014EEB RVA=0x14412F0");
    }

    [Token(Token = "0x6014EEC")]
    [Address(RVA = "0x14413D0", Offset = "0x143FDD0", VA = "0x1814413D0")]
    private void RefreshPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EEC token=0x6014EEC RVA=0x14413D0");
    }

    [Token(Token = "0x6014EED")]
    [Address(RVA = "0x14413F0", Offset = "0x143FDF0", VA = "0x1814413F0")]
    private void ClearGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EED token=0x6014EED RVA=0x14413F0");
    }

    [Token(Token = "0x6014EEE")]
    [Address(RVA = "0x14416A0", Offset = "0x14400A0", VA = "0x1814416A0")]
    private void InstantiateGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EEE token=0x6014EEE RVA=0x14416A0");
    }

    [Token(Token = "0x6014EEF")]
    [Address(RVA = "0x1441B90", Offset = "0x1440590", VA = "0x181441B90")]
    private TextGameStatsGroupElement CreateGroupElement(StatGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EEF token=0x6014EEF RVA=0x1441B90");
    }

    [Token(Token = "0x6014EF0")]
    [Address(RVA = "0x1441E80", Offset = "0x1440880", VA = "0x181441E80")]
    public TextGameStatsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF0 token=0x6014EF0 RVA=0x1441E80");
    }

    [Token(Token = "0x6014EF1")]
    [Address(RVA = "0x1442100", Offset = "0x1440B00", VA = "0x181442100")]
    [CompilerGenerated]
    private void _003CShow_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF1 token=0x6014EF1 RVA=0x1442100");
    }
}
