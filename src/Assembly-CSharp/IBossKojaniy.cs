// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002E0")]
public interface IBossKojaniy
{
    [Token(Token = "0x17000441")]
    bool EnoughtHaveGoodCovers
    {
        [Token(Token = "0x6001195")]
        get;
    }

    [Token(Token = "0x17000442")]
    Vector3 LootPosition
    {
        [Token(Token = "0x6001196")]
        get;
    }

    [Token(Token = "0x17000443")]
    bool ShallAttack
    {
        [Token(Token = "0x6001197")]
        get;
    }

    [Token(Token = "0x1400001E")]
    event Action OnThrowRequest;

    [Token(Token = "0x600118D")]
    void SupressRequestTaken();

    [Token(Token = "0x600118E")]
    bool CanStartSuppress();

    [Token(Token = "0x600118F")]
    Dictionary<IBotOwner, Vector3> FollowersPositions();

    [Token(Token = "0x6001190")]
    bool ISeeEnemy();

    [Token(Token = "0x6001191")]
    void SetHaveGoodCover(BotOwner owner, bool haveGoodCover);

    [Token(Token = "0x6001192")]
    bool TooManyEnemies();

    [Token(Token = "0x6001198")]
    Vector3 GetTargetToLook();

    [Token(Token = "0x6001199")]
    bool IsRunning();

    [Token(Token = "0x600119A")]
    void SetWannaFight();

    [Token(Token = "0x600119B")]
    bool IsNearLoot(EnemyInfo enemy);
}
