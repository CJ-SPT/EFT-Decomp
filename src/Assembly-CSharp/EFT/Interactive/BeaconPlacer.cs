// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035D9")]
public class BeaconPlacer : MonoBehaviour
{
    [Token(Token = "0x40113E6")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool Available__BackingField;

    [Token(Token = "0x40113E7")]
    [FieldOffset(Offset = "0x28")]
    private BoxCollider _collider;

    [Token(Token = "0x40113E8")]
    [FieldOffset(Offset = "0x30")]
    private DateTime _lastUpdate;

    [Token(Token = "0x40113E9")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<PlaceItemTrigger> _placeItemTriggers;

    [Token(Token = "0x40113EA")]
    private const float CallDelay = 0.2f;

    [Token(Token = "0x1700362B")]
    public bool Available
    {
        [Token(Token = "0x6014AC2")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014AC2 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Available__BackingField;
        }
        [Token(Token = "0x6014AC3")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014AC3 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Available__BackingField = value;
        }
    }

    [Token(Token = "0x1700362C")]
    private BoxCollider Collider
    {
        [Token(Token = "0x6014AC4")]
        [Address(RVA = "0x13C0B40", Offset = "0x13BF540", VA = "0x1813C0B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AC4 token=0x6014AC4 RVA=0x13C0B40"); }
    }

    [Token(Token = "0x6014AC5")]
    [Address(RVA = "0x13C0C90", Offset = "0x13BF690", VA = "0x1813C0C90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AC5 token=0x6014AC5 RVA=0x13C0C90");
    }

    [Token(Token = "0x6014AC6")]
    [Address(RVA = "0x13C0DC0", Offset = "0x13BF7C0", VA = "0x1813C0DC0")]
    private void CalculatePlaceItemTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AC6 token=0x6014AC6 RVA=0x13C0DC0");
    }

    [Token(Token = "0x6014AC7")]
    [Address(RVA = "0x13C16F0", Offset = "0x13C00F0", VA = "0x1813C16F0")]
    public BeaconPlacer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AC7 token=0x6014AC7 RVA=0x13C16F0");
    }
}
