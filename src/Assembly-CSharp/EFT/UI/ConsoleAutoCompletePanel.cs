// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Console.Core;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200368E")]
public class ConsoleAutoCompletePanel : MonoBehaviour
{
    [Token(Token = "0x4011761")]
    private const int MAX_ITEMS_HARD_LIMIT = 30;

    [Token(Token = "0x4011762")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _container;

    [Token(Token = "0x4011763")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ConsoleAutoCompleteItem _prefabItem;

    [Token(Token = "0x4011764")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _documentationContainer;

    [Token(Token = "0x4011765")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private TMP_Text _documentation;

    [Token(Token = "0x4011766")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<AutoCompleteItem> m_OnSelect;

    [Token(Token = "0x4011767")]
    [FieldOffset(Offset = "0x48")]
    private int _selectedIndex;

    [Token(Token = "0x4011768")]
    [FieldOffset(Offset = "0x50")]
    private List<(AutoCompleteItem, ConsoleAutoCompleteItem)> _items;

    [Token(Token = "0x14000424")]
    public event Action<AutoCompleteItem> OnSelect
    {
        [Token(Token = "0x6014E32")]
        [Address(RVA = "0x142D870", Offset = "0x142C270", VA = "0x18142D870")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E32 token=0x6014E32 RVA=0x142D870"); }
        [Token(Token = "0x6014E33")]
        [Address(RVA = "0x142D980", Offset = "0x142C380", VA = "0x18142D980")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E33 token=0x6014E33 RVA=0x142D980"); }
    }

    [Token(Token = "0x6014E34")]
    [Address(RVA = "0x142DA90", Offset = "0x142C490", VA = "0x18142DA90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E34 token=0x6014E34 RVA=0x142DA90");
    }

    [Token(Token = "0x6014E35")]
    [Address(RVA = "0x142DB90", Offset = "0x142C590", VA = "0x18142DB90")]
    public void UpdateList(AutoCompleteItem[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E35 token=0x6014E35 RVA=0x142DB90");
    }

    [Token(Token = "0x6014E36")]
    [Address(RVA = "0x142E4C0", Offset = "0x142CEC0", VA = "0x18142E4C0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E36 token=0x6014E36 RVA=0x142E4C0");
    }

    [Token(Token = "0x6014E37")]
    [Address(RVA = "0x142E6D0", Offset = "0x142D0D0", VA = "0x18142E6D0")]
    private void UpdateSelectedIndicator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E37 token=0x6014E37 RVA=0x142E6D0");
    }

    [Token(Token = "0x6014E38")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ConsoleAutoCompletePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E38 token=0x6014E38 RVA=0x6C3700");
    }
}
