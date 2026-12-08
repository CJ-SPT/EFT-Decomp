// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BA2")]
public sealed class QuestsScreen : UIElement
{
    [Token(Token = "0x401340C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private QuestView _questView;

    [Token(Token = "0x401340D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private QuestsListView _questsListView;

    [Token(Token = "0x6016B30")]
    [Address(RVA = "0x16B4B50", Offset = "0x16B3550", VA = "0x1816B4B50")]
    public void Show(IEftSession backendSession, InventoryController inventoryController, QuestController questController, Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B30 token=0x6016B30 RVA=0x16B4B50");
    }

    [Token(Token = "0x6016B31")]
    [Address(RVA = "0x16B4BE0", Offset = "0x16B35E0", VA = "0x1816B4BE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B31 token=0x6016B31 RVA=0x16B4BE0");
    }

    [Token(Token = "0x6016B32")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public QuestsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B32 token=0x6016B32 RVA=0xBD6320");
    }
}
