// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003B1F")]
public sealed class QuestStringFieldComparer : IComparer<Quest>
{
    [Token(Token = "0x4013129")]
    [FieldOffset(Offset = "0x10")]
    private readonly EQuestsSortType _sortType;

    [Token(Token = "0x401312A")]
    [FieldOffset(Offset = "0x18")]
    private string _xField;

    [Token(Token = "0x401312B")]
    [FieldOffset(Offset = "0x20")]
    private string _yField;

    [Token(Token = "0x401312C")]
    [FieldOffset(Offset = "0x28")]
    private readonly bool _checkNull;

    [Token(Token = "0x6016832")]
    [Address(RVA = "0x16748D0", Offset = "0x16732D0", VA = "0x1816748D0")]
    public QuestStringFieldComparer(EQuestsSortType sortType, bool checkNull = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016832 token=0x6016832 RVA=0x16748D0");
    }

    [Token(Token = "0x6016833")]
    [Address(RVA = "0x16748E0", Offset = "0x16732E0", VA = "0x1816748E0", Slot = "4")]
    public int Compare(Quest x, Quest y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016833 token=0x6016833 RVA=0x16748E0");
    }
}
