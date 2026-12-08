// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035F9")]
public sealed class ObservedLootItem : LootItem
{
    [Token(Token = "0x4011484")]
    [FieldOffset(Offset = "0x128")]
    private bool _isNetworkGame;

    [Token(Token = "0x17003644")]
    public override float PhysicsQuality
    {
        [Token(Token = "0x6014B63")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B63 token=0x6014B63 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x6014B5F")]
    [Address(RVA = "0x13D02E0", Offset = "0x13CECE0", VA = "0x1813D02E0")]
    public static ObservedLootItem CreateLootWithRigidbody(
        GameObject gameObject,
        Item item,
        string name,
        GameWorld gameWorld,
        bool randomRotation,
        [CanBeNull] MongoID[] validProfiles,
        out BoxCollider collider,
        bool performPickUpValidation = true,
        float makeVisibleAfterDelay = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B5F token=0x6014B5F RVA=0x13D02E0");
    }

    [Token(Token = "0x6014B60")]
    [Address(RVA = "0x13D0400", Offset = "0x13CEE00", VA = "0x1813D0400", Slot = "25")]
    protected override ObjectVisibility GetVisibilityChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B60 token=0x6014B60 RVA=0x13D0400");
    }

    [Token(Token = "0x6014B61")]
    [Address(RVA = "0x13D05E0", Offset = "0x13CEFE0", VA = "0x1813D05E0", Slot = "29")]
    protected override bool IsRigidbodyDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B61 token=0x6014B61 RVA=0x13D05E0");
    }

    [Token(Token = "0x6014B62")]
    [Address(RVA = "0x13D0750", Offset = "0x13CF150", VA = "0x1813D0750")]
    public void ApplyNetPacket(LootSyncPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B62 token=0x6014B62 RVA=0x13D0750");
    }

    [Token(Token = "0x6014B64")]
    [Address(RVA = "0x13D0C60", Offset = "0x13CF660", VA = "0x1813D0C60")]
    public ObservedLootItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B64 token=0x6014B64 RVA=0x13D0C60");
    }
}
