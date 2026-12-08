// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FB7")]
public interface IInventoryProfileInfo
{
    [Token(Token = "0x17002EE6")]
    Inventory InventoryInfo
    {
        [Token(Token = "0x601239D")]
        get;
    }

    [Token(Token = "0x17002EE7")]
    string ProfileId
    {
        [Token(Token = "0x601239E")]
        get;
    }

    [Token(Token = "0x17002EE8")]
    EPlayerSide Side
    {
        [Token(Token = "0x601239F")]
        get;
    }

    [Token(Token = "0x17002EE9")]
    string Nickname
    {
        [Token(Token = "0x60123A0")]
        get;
    }

    [Token(Token = "0x17002EEA")]
    IInventoryProfileSkillInfo SkillsInfo
    {
        [Token(Token = "0x60123A1")]
        get;
    }

    [Token(Token = "0x17002EEB")]
    int Experience
    {
        [Token(Token = "0x60123A2")]
        get;
        [Token(Token = "0x60123A3")]
        set;
    }

    [Token(Token = "0x17002EEC")]
    int MagDrillsMastering
    {
        [Token(Token = "0x60123A4")]
        get;
    }

    [Token(Token = "0x17002EED")]
    Dictionary<MongoID, Profile.TraderInfo> TradersInfo
    {
        [Token(Token = "0x60123A5")]
        get;
    }

    [Token(Token = "0x17002EEE")]
    IReadOnlyDictionary<MongoID, bool> CompletableItems
    {
        [Token(Token = "0x60123B2")]
        get;
    }

    [Token(Token = "0x140003A3")]
    event Action<MongoID, bool> OnCompletableItemValueChanged;

    [Token(Token = "0x60123A6")]
    bool ForgetInEncyclopedia(MongoID itemId);

    [Token(Token = "0x60123A7")]
    void LearnInEncyclopedia(MongoID itemId);

    [Token(Token = "0x60123A8")]
    bool IsCheckedChambers(MongoID weaponId);

    [Token(Token = "0x60123A9")]
    void CheckChamber(MongoID weaponId);

    [Token(Token = "0x60123AA")]
    void UnCheckChamber(MongoID weaponId);

    [Token(Token = "0x60123AB")]
    bool IsCheckedMagazines(MongoID magazineId);

    [Token(Token = "0x60123AC")]
    void CheckMagazines(MongoID magazineId, int value);

    [Token(Token = "0x60123AD")]
    void UnCheckMagazines(MongoID magazineId);

    [Token(Token = "0x60123AE")]
    int CheckMagazinesValue(MongoID magazineId);

    [Token(Token = "0x60123AF")]
    void AddToCarriedQuestItems(string itemTemplateId);

    [Token(Token = "0x60123B0")]
    bool Examined(Item item);

    [Token(Token = "0x60123B1")]
    bool Examined(MongoID templateId);

    [Token(Token = "0x60123B3")]
    IResult SetCompletableItemValue(MongoID completableItem, bool completed, bool force = false);
}
