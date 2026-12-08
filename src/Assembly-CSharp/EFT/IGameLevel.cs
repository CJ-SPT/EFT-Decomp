// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20017DF")]
public interface IGameLevel
{
    [Token(Token = "0x1700175E")]
    GrenadeFactory GrenadeFactory
    {
        [Token(Token = "0x600996C")]
        get;
    }

    [Token(Token = "0x1400019D")]
    event Action<IKillable> OnLootItemDestroyed;

    [Token(Token = "0x6009968")]
    IBallisticsCalculator CreateBallisticCalculator(int seed);

    [Token(Token = "0x6009969")]
    void RemoveBallisticCalculator(Item weapon);

    [Token(Token = "0x600996A")]
    void RegisterGrenade(Throwable grenade);

    [Token(Token = "0x600996B")]
    void UnregisterGrenade(string id);

    [Token(Token = "0x600996D")]
    LootItem ThrowItem(Item item, IPlayer player, Vector3? fwd);

    [Token(Token = "0x600996E")]
    LootItem SetupItem(Item item, IPlayer player, Vector3 position, Quaternion rotation);

    [Token(Token = "0x600996F")]
    void PlantTripwire(Item grenade, int playerRaidId, Vector3 fromPosition, Vector3 toPosition);

    [Token(Token = "0x6009970")]
    void DestroyLoot(string id);
}
