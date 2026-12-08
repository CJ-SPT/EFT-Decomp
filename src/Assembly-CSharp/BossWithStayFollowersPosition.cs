// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002FB")]
public abstract class BossWithStayFollowersPosition<T, W> : ABossLogic, IPatrolMoveBossStayAtPlace
    where T : StrategyLayersWithCorePositions
    where W : StrategyLayersWithCorePositions
{
    [Token(Token = "0x4000F97")]
    [FieldOffset(Offset = "0x0")]
    protected Dictionary<IBotOwner, Vector3> _followersPositions;

    [Token(Token = "0x4000F98")]
    [FieldOffset(Offset = "0x0")]
    protected readonly List<T> _botsFightLogics;

    [Token(Token = "0x4000F99")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<IBotOwner, bool> HaveGoodCovers;

    [Token(Token = "0x4000F9A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool EnoughtHaveGoodCovers__BackingField;

    [Token(Token = "0x4000F9B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Vector3? PointForBoss__BackingField;

    [Token(Token = "0x17000459")]
    public bool EnoughtHaveGoodCovers
    {
        [Token(Token = "0x60012AB")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012AB token=0x60012AB RVA=unavailable"); }
        [Token(Token = "0x60012AC")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012AC token=0x60012AC RVA=unavailable"); }
    }

    [Token(Token = "0x1700045A")]
    public Vector3? PointForBoss
    {
        [Token(Token = "0x60012AD")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012AD token=0x60012AD RVA=unavailable"); }
        [Token(Token = "0x60012AE")]
        [CompilerGenerated]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012AE token=0x60012AE RVA=unavailable");
        }
    }

    [Token(Token = "0x14000027")]
    public abstract event Action OnPositionsRecalculated;

    [Token(Token = "0x60012AF")]
    protected BossWithStayFollowersPosition(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012AF token=0x60012AF RVA=unavailable");
    }

    [Token(Token = "0x60012B0")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B0 token=0x60012B0 RVA=unavailable");
    }

    [Token(Token = "0x60012B1")]
    public void SetHaveGoodCover(BotOwner id, bool noGoodCover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B1 token=0x60012B1 RVA=unavailable");
    }

    [Token(Token = "0x60012B2")]
    public Dictionary<IBotOwner, Vector3> FollowersPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B2 token=0x60012B2 RVA=unavailable");
    }

    [Token(Token = "0x60012B3")]
    public void SetFollowersPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B3 token=0x60012B3 RVA=unavailable");
    }

    [Token(Token = "0x60012B4")]
    public abstract Vector3 GetTargetToLook();

    [Token(Token = "0x60012B5")]
    protected abstract void SetLogicToFollower(T followerLogic);

    [Token(Token = "0x60012B6")]
    protected abstract void FindPositionsForFollowers(bool b);

    [Token(Token = "0x60012B7")]
    protected virtual void SubAddFollower(IBotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B7 token=0x60012B7 RVA=unavailable");
    }

    [Token(Token = "0x60012B8")]
    protected virtual void SubRemoveFollower(IBotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B8 token=0x60012B8 RVA=unavailable");
    }

    [Token(Token = "0x60012B9")]
    private void SetALlLogicToFollowers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B9 token=0x60012B9 RVA=unavailable");
    }

    [Token(Token = "0x60012BA")]
    private void OnFollowerStatusChange(IBotOwner botFollower, FollowerStatusChange arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BA token=0x60012BA RVA=unavailable");
    }

    [Token(Token = "0x60012BB")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BB token=0x60012BB RVA=unavailable");
    }
}
