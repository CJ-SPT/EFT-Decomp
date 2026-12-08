// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005CA")]
public class AIGreanageThrowData
{
    [Token(Token = "0x4001F87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public bool CanThrow;

    [Token(Token = "0x4001F88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    public float Ang;

    [Token(Token = "0x4001F89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public float Force;

    [Token(Token = "0x4001F8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public Vector3 Direction;

    [Token(Token = "0x4001F8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Vector3 Target;

    [Token(Token = "0x4001F8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public AIGrenadeThrowPositionPair ThrowPositions;

    [Token(Token = "0x4001F8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public bool ThrowComplete;

    [Token(Token = "0x4001F8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public GameObject HitsObject;

    [Token(Token = "0x4001F8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public ThrowWeapType? GrenadeType;

    [Token(Token = "0x4001F90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly bool _alwaysGood;

    [Token(Token = "0x4001F91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private readonly float CreatedTime;

    [Token(Token = "0x6002B4D")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0")]
    public AIGreanageThrowData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B4D token=0x6002B4D RVA=0xF0B7E0");
    }

    [Token(Token = "0x6002B4E")]
    [Address(RVA = "0x1B45BE0", Offset = "0x1B445E0", VA = "0x181B45BE0")]
    public AIGreanageThrowData(GameObject hitsObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B4E token=0x6002B4E RVA=0x1B45BE0");
    }

    [Token(Token = "0x6002B4F")]
    [Address(RVA = "0x1B45C40", Offset = "0x1B44640", VA = "0x181B45C40")]
    public AIGreanageThrowData(
        float ang,
        float force,
        Vector3 dir,
        AIGrenadeThrowPositionPair throwPositions,
        Vector3 trg,
        bool alwaysGood,
        [Optional] ThrowWeapType? grenadeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B4F token=0x6002B4F RVA=0x1B45C40");
    }

    [Token(Token = "0x6002B50")]
    [Address(RVA = "0x1B460E0", Offset = "0x1B44AE0", VA = "0x181B460E0")]
    public bool IsUpToDate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B50 token=0x6002B50 RVA=0x1B460E0");
    }
}
