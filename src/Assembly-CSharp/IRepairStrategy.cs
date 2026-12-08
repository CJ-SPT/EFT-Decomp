// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Repairing;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B32")]
public interface IRepairStrategy
{
    [Token(Token = "0x17000C4A")]
    List<RepairKitsCollection> RepairKitsCollections
    {
        [Token(Token = "0x6004F73")]
        get;
    }

    [Token(Token = "0x17000C4B")]
    IEnumerable<IRepairer> Repairers
    {
        [Token(Token = "0x6004F74")]
        get;
    }

    [Token(Token = "0x17000C4C")]
    IRepairer CurrentRepairer
    {
        [Token(Token = "0x6004F75")]
        get;
        [Token(Token = "0x6004F76")]
        set;
    }

    [Token(Token = "0x6004F60")]
    bool TryGetEnhancementChance(float repairAmount, out double enhancementChance);

    [Token(Token = "0x6004F61")]
    string RepairabilityText(bool isRepairKit);

    [Token(Token = "0x6004F62")]
    int TemplateDurability();

    [Token(Token = "0x6004F63")]
    float Durability();

    [Token(Token = "0x6004F64")]
    float MaxDurability();

    [Token(Token = "0x6004F65")]
    float GetCurrentDurabilityFraction();

    [Token(Token = "0x6004F66")]
    float GetMaxDurabilityFraction();

    [Token(Token = "0x6004F67")]
    float HowMuchRepairScoresCanAccept();

    [Token(Token = "0x6004F68")]
    (bool, bool) GetBuffState();

    [Token(Token = "0x6004F69")]
    Vector2 GetDegradationValues(float repairAmount);

    [Token(Token = "0x6004F6A")]
    double GetPriceRate();

    [Token(Token = "0x6004F6B")]
    bool CanRepair(IRepairer repairer, MongoID[] excludedCategories);

    [Token(Token = "0x6004F6C")]
    float GetRepairQualityForDisplay();

    [Token(Token = "0x6004F6D")]
    float GetRepairQuality();

    [Token(Token = "0x6004F6E")]
    double GetRepairPrice(float repairValue, RepairKitsCollection repairKit);

    [Token(Token = "0x6004F6F")]
    bool IsNoCorrespondingArea();

    [Token(Token = "0x6004F70")]
    bool IsEligibleForBuff();

    [Token(Token = "0x6004F71")]
    bool BrokenItemError();

    [Token(Token = "0x6004F72")]
    int GetCurrencyPrice(float amount);

    [Token(Token = "0x6004F77")]
    void AddRepairKitToRepairers(RepairKit repairKit);

    [Token(Token = "0x6004F78")]
    Task<IResult> RepairItem(float repairAmount, RepairKit draggedRepairKit);
}
