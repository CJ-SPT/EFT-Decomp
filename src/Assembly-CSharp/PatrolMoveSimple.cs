// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200057C")]
public class PatrolMoveSimple : BotData, IPatrolMove
{
    [Token(Token = "0x4001E07")]
    public const float BAD_DIST_TO_FOLLOWER = 3.2f;

    [Token(Token = "0x4001E08")]
    [FieldOffset(Offset = "0x18")]
    public AllFollowersPatrolInfo AllFollowersPatrolInfo;

    [Token(Token = "0x4001E09")]
    [FieldOffset(Offset = "0x20")]
    protected PatrollingData _data;

    [Token(Token = "0x4001E0A")]
    [FieldOffset(Offset = "0x28")]
    protected float _nextTimeCanRecalc;

    [Token(Token = "0x4001E0B")]
    [FieldOffset(Offset = "0x2C")]
    protected float _distToPoint;

    [Token(Token = "0x60028CB")]
    [Address(RVA = "0x1B12EC0", Offset = "0x1B118C0", VA = "0x181B12EC0")]
    public static bool IsCome(BotOwner bot, Vector3? curTrg, bool extraTarget, out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028CB token=0x60028CB RVA=0x1B12EC0");
    }

    [Token(Token = "0x60028CC")]
    [Address(RVA = "0x1B13070", Offset = "0x1B11A70", VA = "0x181B13070")]
    public static Vector3 FrontPos(BotOwner boss, bool isFront, int totalCount, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028CC token=0x60028CC RVA=0x1B13070");
    }

    [Token(Token = "0x60028CD")]
    [Address(RVA = "0x1B133A0", Offset = "0x1B11DA0", VA = "0x181B133A0")]
    public PatrolMoveSimple(BotOwner owner, PatrollingData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028CD token=0x60028CD RVA=0x1B133A0");
    }

    [Token(Token = "0x60028CE")]
    [Address(RVA = "0x1B135A0", Offset = "0x1B11FA0", VA = "0x181B135A0", Slot = "7")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028CE token=0x60028CE RVA=0x1B135A0");
    }

    [Token(Token = "0x60028CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028CF token=0x60028CF RVA=0x6C2000");
    }

    [Token(Token = "0x60028D0")]
    [Address(RVA = "0x1B136E0", Offset = "0x1B120E0", VA = "0x181B136E0")]
    protected bool IsCome()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D0 token=0x60028D0 RVA=0x1B136E0");
    }

    [Token(Token = "0x60028D1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028D1 token=0x60028D1 RVA=0x6C2000");
    }
}
