// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObserver;

[Token(Token = "0x20029B3")]
public abstract class ObservedVaultingMovementState : BaseObservedPlayerState
{
    [Token(Token = "0x400E6A4")]
    private const float HEIGHT_TO_STAND = 1.6f;

    [Token(Token = "0x400E6A5")]
    [FieldOffset(Offset = "0x58")]
    protected float cachedColliderHeight;

    [Token(Token = "0x400E6A6")]
    [FieldOffset(Offset = "0x5C")]
    protected float cachedColliderRadius;

    [Token(Token = "0x400E6A7")]
    [FieldOffset(Offset = "0x60")]
    protected Vector3 cachedColliderCenter;

    [Token(Token = "0x601042E")]
    [Address(RVA = "0xF066E0", Offset = "0xF050E0", VA = "0x180F066E0")]
    public ObservedVaultingMovementState(IObservedPlayerStateContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601042E token=0x601042E RVA=0xF066E0");
    }

    [Token(Token = "0x601042F")]
    [Address(RVA = "0xF06EC0", Offset = "0xF058C0", VA = "0x180F06EC0", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601042F token=0x601042F RVA=0xF06EC0");
    }

    [Token(Token = "0x6010430")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010430 token=0x6010430 RVA=0x6C2000");
    }

    [Token(Token = "0x6010431")]
    [Address(RVA = "0xF07010", Offset = "0xF05A10", VA = "0x180F07010")]
    private void SetDefaultColliderSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010431 token=0x6010431 RVA=0xF07010");
    }

    [Token(Token = "0x6010432")]
    [Address(RVA = "0xF07280", Offset = "0xF05C80", VA = "0x180F07280")]
    private void CacheColliderParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010432 token=0x6010432 RVA=0xF07280");
    }

    [Token(Token = "0x6010433")]
    [Address(RVA = "0xF07380", Offset = "0xF05D80", VA = "0x180F07380")]
    protected void SetCachedColliderParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010433 token=0x6010433 RVA=0xF07380");
    }
}
