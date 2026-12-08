// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000694")]
public class AIPlaceInfoLogicAllEnemy : AIPlaceInfoLogic
{
    [Token(Token = "0x4002811")]
    [FieldOffset(Offset = "0x20")]
    public List<WildSpawnType> EnemyList;

    [Token(Token = "0x4002812")]
    [FieldOffset(Offset = "0x28")]
    private bool _enemyForAll;

    [Token(Token = "0x4002813")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<WildSpawnType> _enemyHash;

    [Token(Token = "0x4002814")]
    [FieldOffset(Offset = "0x38")]
    private AIPlaceInfo _aiPlaceInfo;

    [Token(Token = "0x4002815")]
    [FieldOffset(Offset = "0x40")]
    private BotsController _botsController;

    [Token(Token = "0x4002816")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<BotOwner> _affectableBots;

    [Token(Token = "0x6003194")]
    [Address(RVA = "0x1BD4070", Offset = "0x1BD2A70", VA = "0x181BD4070", Slot = "4")]
    public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003194 token=0x6003194 RVA=0x1BD4070");
    }

    [Token(Token = "0x6003195")]
    [Address(RVA = "0x1BD47D0", Offset = "0x1BD31D0", VA = "0x181BD47D0")]
    private void OnBotRemove(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003195 token=0x6003195 RVA=0x1BD47D0");
    }

    [Token(Token = "0x6003196")]
    [Address(RVA = "0x1BD4830", Offset = "0x1BD3230", VA = "0x181BD4830")]
    private void OnBotAdd(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003196 token=0x6003196 RVA=0x1BD4830");
    }

    [Token(Token = "0x6003197")]
    [Address(RVA = "0x1BD48F0", Offset = "0x1BD32F0", VA = "0x181BD48F0")]
    private void OnPlayerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003197 token=0x6003197 RVA=0x1BD48F0");
    }

    [Token(Token = "0x6003198")]
    [Address(RVA = "0x1BD4AE0", Offset = "0x1BD34E0", VA = "0x181BD4AE0")]
    public new void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003198 token=0x6003198 RVA=0x1BD4AE0");
    }

    [Token(Token = "0x6003199")]
    [Address(RVA = "0x1BD4CE0", Offset = "0x1BD36E0", VA = "0x181BD4CE0")]
    public AIPlaceInfoLogicAllEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003199 token=0x6003199 RVA=0x1BD4CE0");
    }
}
