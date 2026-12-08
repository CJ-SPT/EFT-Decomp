// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x200055A")]
public class PatrolFollowerPlayer : BotData
{
    [Token(Token = "0x4001D65")]
    private const float POSIBLE_OFFSET = 5.2f;

    [Token(Token = "0x4001D66")]
    private const float SHALL_RUN = 10.5f;

    [Token(Token = "0x4001D67")]
    private const float TARGET_DIST = 3.5f;

    [Token(Token = "0x4001D68")]
    [FieldOffset(Offset = "0x18")]
    private float _nextGetPlayerPos;

    [Token(Token = "0x4001D69")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextInnerPos;

    [Token(Token = "0x4001D6A")]
    [FieldOffset(Offset = "0x20")]
    private readonly Player _player;

    [Token(Token = "0x4001D6B")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 lastSelectedPoint;

    [Token(Token = "0x4001D6C")]
    [FieldOffset(Offset = "0x34")]
    private bool shalGoToCover;

    [Token(Token = "0x4001D6D")]
    [FieldOffset(Offset = "0x35")]
    private bool _prevWasClose;

    [Token(Token = "0x60027F1")]
    [Address(RVA = "0x1AFDD60", Offset = "0x1AFC760", VA = "0x181AFDD60")]
    public PatrolFollowerPlayer(Player player, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027F1 token=0x60027F1 RVA=0x1AFDD60");
    }

    [Token(Token = "0x60027F2")]
    [Address(RVA = "0x1AFDE80", Offset = "0x1AFC880", VA = "0x181AFDE80")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027F2 token=0x60027F2 RVA=0x1AFDE80");
    }

    [Token(Token = "0x60027F3")]
    [Address(RVA = "0x1AFE4B0", Offset = "0x1AFCEB0", VA = "0x181AFE4B0")]
    private void TryGoToPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027F3 token=0x60027F3 RVA=0x1AFE4B0");
    }

    [Token(Token = "0x60027F4")]
    [Address(RVA = "0x1AFE720", Offset = "0x1AFD120", VA = "0x181AFE720")]
    private NavMeshPathStatus GoTo(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027F4 token=0x60027F4 RVA=0x1AFE720");
    }
}
