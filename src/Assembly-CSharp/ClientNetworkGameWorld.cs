// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B93")]
internal sealed class ClientNetworkGameWorld : ClientGameWorld
{
    [Token(Token = "0x6005242")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    public override void TriggerTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005242 token=0x6005242 RVA=0x6C2000");
    }

    [Token(Token = "0x6005243")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    public override void DeActivateTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005243 token=0x6005243 RVA=0x6C2000");
    }

    [Token(Token = "0x6005244")]
    [Address(RVA = "0x1EA48E0", Offset = "0x1EA32E0", VA = "0x181EA48E0", Slot = "56")]
    public override void RegisterPlayer(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005244 token=0x6005244 RVA=0x1EA48E0");
    }

    [Token(Token = "0x6005245")]
    [Address(RVA = "0x1EA4B90", Offset = "0x1EA3590", VA = "0x181EA4B90", Slot = "31")]
    public override Task InitLevel(
        ItemFactory itemFactory,
        ObjectsFactoryConfig config,
        [Optional] [DefaultParameterValue(true)] bool loadBundlesAndCreatePools,
        [Optional] List<ResourceKey> resources,
        [Optional] IProgress<InitLevelProgress> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005245 token=0x6005245 RVA=0x1EA4B90");
    }

    [Token(Token = "0x6005246")]
    [Address(RVA = "0x1EA4E30", Offset = "0x1EA3830", VA = "0x181EA4E30", Slot = "25")]
    protected override GrenadeFactory CreateGrenadeFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005246 token=0x6005246 RVA=0x1EA4E30");
    }

    [Token(Token = "0x6005247")]
    [Address(RVA = "0x1EA4E70", Offset = "0x1EA3870", VA = "0x181EA4E70", Slot = "34")]
    protected override LootItem CreateLootWithRigidbody(
        GameObject lootObject,
        Item item,
        string objectName,
        bool randomRotation,
        MongoID[] validProfiles,
        out BoxCollider objectCollider,
        bool syncable = true,
        bool performPickUpValidation = true,
        float makeVisibleAfterDelay = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005247 token=0x6005247 RVA=0x1EA4E70");
    }

    [Token(Token = "0x6005248")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    public override void PlantTripwire(Item item1, int playerRaidId, Vector3 fromPosition, Vector3 toPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005248 token=0x6005248 RVA=0x6C2000");
    }

    [Token(Token = "0x6005249")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "29")]
    public override bool IsLocalGame()
    {
        // Reimplemented token=0x06005249 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600524A")]
    [Address(RVA = "0x1EA41A0", Offset = "0x1EA2BA0", VA = "0x181EA41A0")]
    public ClientNetworkGameWorld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600524A token=0x600524A RVA=0x1EA41A0");
    }
}
