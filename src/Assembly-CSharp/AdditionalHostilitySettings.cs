// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200062B")]
public class AdditionalHostilitySettings
{
    [Serializable]
    [Token(Token = "0x200062C")]
    public class ChancedEnemy
    {
        [Token(Token = "0x40022D6")]
        [FieldOffset(Offset = "0x10")]
        public int EnemyChance;

        [Token(Token = "0x40022D7")]
        [FieldOffset(Offset = "0x14")]
        public WildSpawnType Role;

        [Token(Token = "0x6002F6F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChancedEnemy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F6F token=0x6002F6F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40022CA")]
    [FieldOffset(Offset = "0x10")]
    public WildSpawnType BotRole;

    [Token(Token = "0x40022CB")]
    [FieldOffset(Offset = "0x18")]
    public WildSpawnType[] AlwaysEnemies;

    [Token(Token = "0x40022CC")]
    [FieldOffset(Offset = "0x20")]
    public ChancedEnemy[] ChancedEnemies;

    [Token(Token = "0x40022CD")]
    [FieldOffset(Offset = "0x28")]
    public WildSpawnType[] Warn;

    [Token(Token = "0x40022CE")]
    [FieldOffset(Offset = "0x30")]
    public WildSpawnType[] Neutral;

    [Token(Token = "0x40022CF")]
    [FieldOffset(Offset = "0x38")]
    public WildSpawnType[] AlwaysFriends;

    [Token(Token = "0x40022D0")]
    [FieldOffset(Offset = "0x40")]
    public EWarnBehaviour SavagePlayerBehaviour;

    [Token(Token = "0x40022D1")]
    [FieldOffset(Offset = "0x44")]
    public int SavageEnemyChance;

    [Token(Token = "0x40022D2")]
    [FieldOffset(Offset = "0x48")]
    public EWarnBehaviour BearPlayerBehaviour;

    [Token(Token = "0x40022D3")]
    [FieldOffset(Offset = "0x4C")]
    public int BearEnemyChance;

    [Token(Token = "0x40022D4")]
    [FieldOffset(Offset = "0x50")]
    public EWarnBehaviour UsecPlayerBehaviour;

    [Token(Token = "0x40022D5")]
    [FieldOffset(Offset = "0x54")]
    public int UsecEnemyChance;

    [Token(Token = "0x6002F6E")]
    [Address(RVA = "0x1BA49C0", Offset = "0x1BA33C0", VA = "0x181BA49C0")]
    public AdditionalHostilitySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F6E token=0x6002F6E RVA=0x1BA49C0");
    }
}
