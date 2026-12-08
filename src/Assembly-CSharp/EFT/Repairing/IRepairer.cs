// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Repairing;

[Token(Token = "0x200244E")]
public interface IRepairer
{
    [Token(Token = "0x17002119")]
    string RepairerId
    {
        [Token(Token = "0x600E530")]
        get;
    }

    [Token(Token = "0x1700211A")]
    MongoID[] Targets
    {
        [Token(Token = "0x600E531")]
        get;
    }

    [Token(Token = "0x1700211B")]
    string LocalizedName
    {
        [Token(Token = "0x600E532")]
        get;
    }

    [Token(Token = "0x1700211C")]
    double Standing
    {
        [Token(Token = "0x600E535")]
        get;
    }

    [Token(Token = "0x1700211D")]
    int LoyaltyLevel
    {
        [Token(Token = "0x600E536")]
        get;
    }

    [Token(Token = "0x1700211E")]
    int MaxLoyaltyLevel
    {
        [Token(Token = "0x600E537")]
        get;
    }

    [Token(Token = "0x1700211F")]
    float CurrencyCoefficient
    {
        [Token(Token = "0x600E538")]
        get;
    }

    [Token(Token = "0x600E533")]
    double GetRepairPriceCoefficient(Item item);

    [Token(Token = "0x600E534")]
    bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance);

    [Token(Token = "0x600E539")]
    Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken);

    [Token(Token = "0x600E53A")]
    float GetRepairQuality(Item item);

    [Token(Token = "0x600E53B")]
    Task<IResult> RepairItems(RepairItem repairItems, [Optional] RepairKit draggedRepairKit);

    [Token(Token = "0x600E53C")]
    Vector2 GetDegradationValues(RepairableComponent repairable, Item item);
}
