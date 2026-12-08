// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FC2")]
[Flags]
public enum EPlayerItems
{
    [Token(Token = "0x400FB05")]
    Stash = 1,

    [Token(Token = "0x400FB06")]
    Equipment = 2,

    [Token(Token = "0x400FB07")]
    QuestItems = 4,

    [Token(Token = "0x400FB08")]
    SortingTable = 8,

    [Token(Token = "0x400FB09")]
    HideoutStashes = 0x10,

    [Token(Token = "0x400FB0A")]
    HideoutCustomizationStash = 0x20,

    [Token(Token = "0x400FB0B")]
    All = Stash | Equipment | QuestItems | SortingTable | HideoutStashes | HideoutCustomizationStash,

    [Token(Token = "0x400FB0C")]
    InRaidItems = 6,

    [Token(Token = "0x400FB0D")]
    LobbyHandoverItems = 0xD,

    [Token(Token = "0x400FB0E")]
    NonQuestItems = 0x3B,

    [Token(Token = "0x400FB0F")]
    NonQuestItemsExceptHideoutStashes = 0xB,
}
