// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200045A")]
public abstract class BossTagillaAbstractLayer : BaseLogicLayer
{
    [Token(Token = "0x40016E1")]
    [FieldOffset(Offset = "0x90")]
    protected BotMeleeAssaultData _assaultData;

    [Token(Token = "0x40016E2")]
    [FieldOffset(Offset = "0x98")]
    private float _prevCloseEnemiesTimeCompute;

    [Token(Token = "0x40016E3")]
    private const float CLOSE_ENEMIES_UPDATE_PERIOD = 3f;

    [Token(Token = "0x40016E4")]
    [FieldOffset(Offset = "0x9C")]
    private int _cachedCloseEnemies;

    [Token(Token = "0x40016E5")]
    [FieldOffset(Offset = "0xA0")]
    private bool _cachedAnywayAttack;

    [Token(Token = "0x40016E6")]
    [FieldOffset(Offset = "0xA8")]
    protected readonly List<EnemyInfo> _curentInfos;

    [Token(Token = "0x6002055")]
    [Address(RVA = "0x1899060", Offset = "0x1897A60", VA = "0x181899060")]
    protected BossTagillaAbstractLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002055 token=0x6002055 RVA=0x1899060");
    }

    [Token(Token = "0x6002056")]
    [Address(RVA = "0x18991F0", Offset = "0x1897BF0", VA = "0x1818991F0")]
    protected int CloseEnemiesCount(out bool anywayAttack, bool resetCache = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002056 token=0x6002056 RVA=0x18991F0");
    }
}
