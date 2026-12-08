// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000301")]
public interface IBossToFollow
{
    [Token(Token = "0x1700046D")]
    bool NeedProtection
    {
        [Token(Token = "0x600130E")]
        get;
    }

    [Token(Token = "0x1700046E")]
    PatrollingData PatrollingData
    {
        [Token(Token = "0x600130F")]
        get;
    }

    [Token(Token = "0x1700046F")]
    Vector3 PositionOrTargetCover
    {
        [Token(Token = "0x6001310")]
        get;
    }

    [Token(Token = "0x17000470")]
    Vector3 PositionIfInCover
    {
        [Token(Token = "0x6001311")]
        get;
    }

    [Token(Token = "0x17000471")]
    Vector3 Position
    {
        [Token(Token = "0x6001312")]
        get;
    }

    [Token(Token = "0x17000472")]
    float MoveSpeed
    {
        [Token(Token = "0x6001313")]
        get;
    }

    [Token(Token = "0x17000473")]
    bool IsAI
    {
        [Token(Token = "0x6001314")]
        get;
    }

    [Token(Token = "0x17000474")]
    List<IBotOwner> Followers
    {
        [Token(Token = "0x6001315")]
        get;
    }

    [Token(Token = "0x17000475")]
    int FollowersTargetCount
    {
        [Token(Token = "0x6001316")]
        get;
    }

    [Token(Token = "0x17000476")]
    bool IsAlive
    {
        [Token(Token = "0x6001317")]
        get;
    }

    [Token(Token = "0x6001318")]
    void RemoveFollower(BotOwner owner);

    [Token(Token = "0x6001319")]
    bool IsMe(IPlayer player);

    [Token(Token = "0x600131A")]
    IPlayer Player();

    [Token(Token = "0x600131B")]
    EnemyInfo CurEnemy();

    [Token(Token = "0x600131C")]
    IBotOwner GetFirstFollower(bool withGrenade);

    [Token(Token = "0x600131D")]
    PatrolPoint GetPatrolPosByIndex(int botFollowerIndex);

    [Token(Token = "0x600131E")]
    ABossLogic GetBossLogic();
}
