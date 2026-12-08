// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200057A")]
public class PatrolMoveRoundBoss : PatrolMoveSimple
{
    [Token(Token = "0x4001DFE")]
    private const float BASE_RND_FOLLOWER_START_DELAY = 8.6f;

    [Token(Token = "0x4001DFF")]
    [FieldOffset(Offset = "0x30")]
    private WildSpawnType? _getOnlyType;

    [Token(Token = "0x4001E00")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<IBotOwner> backFollowers;

    [Token(Token = "0x4001E01")]
    [FieldOffset(Offset = "0x40")]
    private bool _closeToPoint;

    [Token(Token = "0x4001E02")]
    [FieldOffset(Offset = "0x44")]
    private readonly PatrolFollowerType _patrolFollowerType;

    [Token(Token = "0x4001E03")]
    [FieldOffset(Offset = "0x48")]
    private float _nextCheckTime;

    [Token(Token = "0x4001E04")]
    [FieldOffset(Offset = "0x4C")]
    private float _nextUpdateClose;

    [Token(Token = "0x60028C1")]
    [Address(RVA = "0x1B11A00", Offset = "0x1B10400", VA = "0x181B11A00")]
    public PatrolMoveRoundBoss(BotOwner owner, PatrollingData data, PatrolFollowerType patrolFollowerType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C1 token=0x60028C1 RVA=0x1B11A00");
    }

    [Token(Token = "0x60028C2")]
    [Address(RVA = "0x1B11D80", Offset = "0x1B10780", VA = "0x181B11D80", Slot = "7")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C2 token=0x60028C2 RVA=0x1B11D80");
    }

    [Token(Token = "0x60028C3")]
    [Address(RVA = "0x1B122C0", Offset = "0x1B10CC0", VA = "0x181B122C0", Slot = "8")]
    public override void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C3 token=0x60028C3 RVA=0x1B122C0");
    }

    [Token(Token = "0x60028C4")]
    [Address(RVA = "0x1B12400", Offset = "0x1B10E00", VA = "0x181B12400")]
    private void AddBot(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C4 token=0x60028C4 RVA=0x1B12400");
    }

    [Token(Token = "0x60028C5")]
    [Address(RVA = "0x1B12680", Offset = "0x1B11080", VA = "0x181B12680")]
    private void OnFollowerStatusChange(IBotOwner bot, FollowerStatusChange val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C5 token=0x60028C5 RVA=0x1B12680");
    }

    [Token(Token = "0x60028C6")]
    [Address(RVA = "0x1B12710", Offset = "0x1B11110", VA = "0x181B12710")]
    private void UpdateClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C6 token=0x60028C6 RVA=0x1B12710");
    }

    [Token(Token = "0x60028C7")]
    [Address(RVA = "0x1B12B50", Offset = "0x1B11550", VA = "0x181B12B50")]
    private bool CheckFront(List<IBotOwner> followers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C7 token=0x60028C7 RVA=0x1B12B50");
    }

    [Token(Token = "0x60028C8")]
    [Address(RVA = "0x1B12D10", Offset = "0x1B11710", VA = "0x181B12D10", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C8 token=0x60028C8 RVA=0x1B12D10");
    }
}
