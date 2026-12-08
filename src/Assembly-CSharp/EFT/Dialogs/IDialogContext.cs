// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033EA")]
public interface IDialogContext : ISaveStateStorage
{
    [Token(Token = "0x1700334A")]
    Profile Profile
    {
        [Token(Token = "0x6013B05")]
        get;
    }

    [Token(Token = "0x1700334B")]
    Dictionary<MongoID, Profile.TraderInfo> TradersInfo
    {
        [Token(Token = "0x6013B06")]
        get;
    }

    [Token(Token = "0x1700334C")]
    IReadOnlyDictionary<MongoID, TaskConditionCounter> TaskConditionCounters
    {
        [Token(Token = "0x6013B07")]
        get;
    }

    [Token(Token = "0x1700334D")]
    IEnumerable<QuestStatusData> QuestsData
    {
        [Token(Token = "0x6013B08")]
        get;
    }

    [Token(Token = "0x1700334E")]
    IReadOnlyDictionary<ETraderServiceType, GlobalConfiguration.ServiceData> ServicesData
    {
        [Token(Token = "0x6013B09")]
        get;
    }

    [Token(Token = "0x1700334F")]
    QuestController QuestController
    {
        [Token(Token = "0x6013B0B")]
        get;
    }

    [Token(Token = "0x17003350")]
    InventoryController InventoryController
    {
        [Token(Token = "0x6013B0C")]
        get;
    }

    [Token(Token = "0x17003351")]
    Profile.TraderInfo Trader
    {
        [Token(Token = "0x6013B0D")]
        get;
    }

    [Token(Token = "0x17003352")]
    ETraderServiceType SelectedServiceType
    {
        [Token(Token = "0x6013B0E")]
        get;
    }

    [Token(Token = "0x17003353")]
    string SelectedSubServiceId
    {
        [Token(Token = "0x6013B0F")]
        get;
    }

    [Token(Token = "0x17003354")]
    BaseTraderDialog CurrentDialog
    {
        [Token(Token = "0x6013B10")]
        get;
    }

    [Token(Token = "0x17003355")]
    int SelectedRandomGroup
    {
        [Token(Token = "0x6013B12")]
        get;
        [Token(Token = "0x6013B13")]
        set;
    }

    [Token(Token = "0x140003E2")]
    event Action<bool> OnBlockDialog;

    [Token(Token = "0x6013B0A")]
    int GetRandomValue(RandomLineCondition condition);

    [Token(Token = "0x6013B11")]
    void SelectSubService(DialogSelectSubServiceAction selectSubServiceAction);

    [Token(Token = "0x6013B14")]
    void ClearTempData();
}
