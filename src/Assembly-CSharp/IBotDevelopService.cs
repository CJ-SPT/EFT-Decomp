// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000242")]
public interface IBotDevelopService
{
    [Token(Token = "0x17000349")]
    Player MyPlayer
    {
        [Token(Token = "0x6000CCE")]
        get;
    }

    [Token(Token = "0x1700034A")]
    bool IsDeveloperMode
    {
        [Token(Token = "0x6000CCF")]
        get;
    }

    [Token(Token = "0x1700034B")]
    GameWorld GameWorld
    {
        [Token(Token = "0x6000CD0")]
        get;
    }

    [Token(Token = "0x1400000D")]
    event Action<int, DebugBotStructWrapper> OnPlayerDataAdded;

    [Token(Token = "0x1400000E")]
    event Action<int, DebugBotStructWrapper> OnPlayerDataRemoved;

    [Token(Token = "0x6000CD1")]
    void Initialize(int playerId = 0);

    [Token(Token = "0x6000CD2")]
    List<DebugGroupStruct> GetGroupData();

    [Token(Token = "0x6000CD3")]
    DebugBotProfilesStructContainer GetProfilesData();

    [Token(Token = "0x6000CD4")]
    void SetNetworkDataUpdateKd(float networkDataUpdateKd);
}
