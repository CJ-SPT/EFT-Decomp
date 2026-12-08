// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200062F")]
public class BotHostilityData
{
    [Token(Token = "0x4002309")]
    [FieldOffset(Offset = "0x10")]
    private IAIData _aiData;

    [Token(Token = "0x400230A")]
    [FieldOffset(Offset = "0x18")]
    private IBotOwner _owner;

    [Token(Token = "0x400230B")]
    [FieldOffset(Offset = "0x20")]
    private WildSpawnType _role;

    [Token(Token = "0x400230C")]
    [FieldOffset(Offset = "0x24")]
    private BotDifficulty _difficulty;

    [Token(Token = "0x400230D")]
    [FieldOffset(Offset = "0x28")]
    private int _seed;

    [Token(Token = "0x400230E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IPlayer Player__BackingField;

    [Token(Token = "0x400230F")]
    [FieldOffset(Offset = "0x38")]
    public bool IsBotMarkedByFriendlyExUsecOwner;

    [Token(Token = "0x4002310")]
    [FieldOffset(Offset = "0x39")]
    public bool IsBotMarkedByFriendlyExUsecTeammate;

    [Token(Token = "0x4002311")]
    [FieldOffset(Offset = "0x3A")]
    public bool IsBotAggressorForFriendlyExUsecOwner;

    [Token(Token = "0x4002312")]
    [FieldOffset(Offset = "0x3B")]
    public bool IsBotAggressorForFriendlyExUsecTeammate;

    [Token(Token = "0x4002313")]
    [FieldOffset(Offset = "0x3C")]
    public bool IsBotMarkedByFriendlyZryachiyOwner;

    [Token(Token = "0x4002314")]
    [FieldOffset(Offset = "0x3D")]
    public bool IsBotMarkedByFriendlyZryachiyTeammate;

    [Token(Token = "0x4002315")]
    [FieldOffset(Offset = "0x3E")]
    public bool IsBotAggressorForFriendlyZryachiyOwner;

    [Token(Token = "0x4002316")]
    [FieldOffset(Offset = "0x3F")]
    public bool IsBotAggressorForFriendlyZryachiyTeammate;

    [Token(Token = "0x4002317")]
    [FieldOffset(Offset = "0x40")]
    public bool FreeForAll;

    [Token(Token = "0x4002318")]
    [FieldOffset(Offset = "0x48")]
    public HashSet<string> botZoneRevengeZones;

    [Token(Token = "0x4002319")]
    [FieldOffset(Offset = "0x50")]
    public bool KillaTagillaPairSyncedEnemy;

    [Token(Token = "0x400231A")]
    [FieldOffset(Offset = "0x51")]
    public bool TagillaFoundEnemy;

    [Token(Token = "0x400231B")]
    [FieldOffset(Offset = "0x52")]
    public bool IsBotAggressorForZryachiyOrFollowers;

    [Token(Token = "0x400231C")]
    [FieldOffset(Offset = "0x53")]
    public bool IsBotExUsecAggressor;

    [Token(Token = "0x400231D")]
    [FieldOffset(Offset = "0x54")]
    public bool IsBotExUsecFreeAggressor;

    [Token(Token = "0x400231E")]
    [FieldOffset(Offset = "0x55")]
    public bool IsBotUsecPlayerAggressorInExUsecRadius;

    [Token(Token = "0x400231F")]
    [FieldOffset(Offset = "0x56")]
    public bool RavangeZryachiyActivate;

    [Token(Token = "0x4002320")]
    [FieldOffset(Offset = "0x57")]
    public bool GifterKill;

    [Token(Token = "0x4002321")]
    [FieldOffset(Offset = "0x58")]
    public bool CalledForHelp;

    [Token(Token = "0x17000804")]
    public WildSpawnType Role
    {
        [Token(Token = "0x6002FC4")]
        [Address(RVA = "0x1BA89E0", Offset = "0x1BA73E0", VA = "0x181BA89E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC4 token=0x6002FC4 RVA=0x1BA89E0"); }
    }

    [Token(Token = "0x17000805")]
    public BotDifficulty Difficulty
    {
        [Token(Token = "0x6002FC5")]
        [Address(RVA = "0x1BA8A70", Offset = "0x1BA7470", VA = "0x181BA8A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC5 token=0x6002FC5 RVA=0x1BA8A70"); }
    }

    [Token(Token = "0x17000806")]
    public int Seed
    {
        [Token(Token = "0x6002FC6")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x06002FC6 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._seed;
        }
    }

    [Token(Token = "0x17000807")]
    public IPlayer Player
    {
        [Token(Token = "0x6002FC7")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002FC7 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
        [Token(Token = "0x6002FC8")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC8 token=0x6002FC8 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6002FC9")]
    [Address(RVA = "0x1BA8B00", Offset = "0x1BA7500", VA = "0x181BA8B00")]
    public BotHostilityData(IAIData aiData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FC9 token=0x6002FC9 RVA=0x1BA8B00");
    }

    [Token(Token = "0x6002FCA")]
    [Address(RVA = "0x1BA8D50", Offset = "0x1BA7750", VA = "0x181BA8D50")]
    public BotHostilityData(IBotOwner owner, IPlayer player, WildSpawnType role, BotDifficulty difficulty, int seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FCA token=0x6002FCA RVA=0x1BA8D50");
    }
}
