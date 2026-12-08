// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace AI;

[Token(Token = "0x20012D4")]
public class EmptyBotDevelopService : IBotDevelopService
{
    [Token(Token = "0x4007218")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<int, DebugBotStructWrapper> m_OnPlayerDataAdded;

    [Token(Token = "0x4007219")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<int, DebugBotStructWrapper> m_OnPlayerDataRemoved;

    [Token(Token = "0x400721A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Player MyPlayer__BackingField;

    [Token(Token = "0x400721B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly bool IsDeveloperMode__BackingField;

    [Token(Token = "0x400721C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly GameWorld GameWorld__BackingField;

    [Token(Token = "0x17001274")]
    public Player MyPlayer
    {
        [Token(Token = "0x6007A86")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007A86 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MyPlayer__BackingField;
        }
    }

    [Token(Token = "0x17001275")]
    public bool IsDeveloperMode
    {
        [Token(Token = "0x6007A87")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007A87 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDeveloperMode__BackingField;
        }
    }

    [Token(Token = "0x17001276")]
    public GameWorld GameWorld
    {
        [Token(Token = "0x6007A88")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007A88 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameWorld__BackingField;
        }
    }

    [Token(Token = "0x14000153")]
    public event Action<int, DebugBotStructWrapper> OnPlayerDataAdded
    {
        [Token(Token = "0x6007A82")]
        [Address(RVA = "0x226AE40", Offset = "0x2269840", VA = "0x18226AE40", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A82 token=0x6007A82 RVA=0x226AE40"); }
        [Token(Token = "0x6007A83")]
        [Address(RVA = "0x226AF50", Offset = "0x2269950", VA = "0x18226AF50", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A83 token=0x6007A83 RVA=0x226AF50"); }
    }

    [Token(Token = "0x14000154")]
    public event Action<int, DebugBotStructWrapper> OnPlayerDataRemoved
    {
        [Token(Token = "0x6007A84")]
        [Address(RVA = "0x226B060", Offset = "0x2269A60", VA = "0x18226B060", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A84 token=0x6007A84 RVA=0x226B060"); }
        [Token(Token = "0x6007A85")]
        [Address(RVA = "0x226B170", Offset = "0x2269B70", VA = "0x18226B170", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A85 token=0x6007A85 RVA=0x226B170"); }
    }

    [Token(Token = "0x6007A89")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void Initialize(int playerId = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A89 token=0x6007A89 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A8A")]
    [Address(RVA = "0x226B280", Offset = "0x2269C80", VA = "0x18226B280")]
    public DebugBotStruct GetBotDebugData(IPlayer person, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A8A token=0x6007A8A RVA=0x226B280");
    }

    [Token(Token = "0x6007A8B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void FillGroupData(List<DebugGroupStruct> resultCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A8B token=0x6007A8B RVA=0x6C2000");
    }

    [Token(Token = "0x6007A8C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void FillProfilesData(DebugBotProfilesStructContainer resultCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A8C token=0x6007A8C RVA=0x6C2000");
    }

    [Token(Token = "0x6007A8D")]
    [Address(RVA = "0x226B2A0", Offset = "0x2269CA0", VA = "0x18226B2A0")]
    public DebugBotSpawnStruct GetSpawnsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A8D token=0x6007A8D RVA=0x226B2A0");
    }

    [Token(Token = "0x6007A8E")]
    [Address(RVA = "0x226B2C0", Offset = "0x2269CC0", VA = "0x18226B2C0")]
    public DebugZoneInfoStruct GetZoneData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A8E token=0x6007A8E RVA=0x226B2C0");
    }

    [Token(Token = "0x6007A8F")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "12")]
    public List<DebugGroupStruct> GetGroupData()
    {
        // Reimplemented token=0x06007A8F nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6007A90")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    public DebugBotProfilesStructContainer GetProfilesData()
    {
        // Reimplemented token=0x06007A90 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6007A91")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SpawnBotDebugServer(
        EPlayerSide side,
        bool canBeSnipe,
        [Optional] [MetadataOffset(Offset = "0x10734E")] WildSpawnType profile,
        BotDifficulty botDifficulty = BotDifficulty.normal,
        bool forcedSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A91 token=0x6007A91 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A92")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SpawnBotDebugClient(
        EPlayerSide side,
        bool canBeSnipe,
        DebugBotProfileChooser profile = DebugBotProfileChooser.Random,
        bool forcedSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A92 token=0x6007A92 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A93")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SpawnBotDebugServerLocalFiles(
        EPlayerSide side,
        bool canBeSnipe,
        int count,
        DebugBotProfileChooser profile = DebugBotProfileChooser.Random,
        bool forcedSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A93 token=0x6007A93 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A94")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DebugSpawnBot(WildSpawnType profile, BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A94 token=0x6007A94 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A95")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void TeleportClosestBot(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A95 token=0x6007A95 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A96")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void TeleportSelectedBot(int botId, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A96 token=0x6007A96 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A97")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DeserializeDebugBotStruct(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A97 token=0x6007A97 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A98")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DeserializeDataZones(byte[] spawns)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A98 token=0x6007A98 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A99")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DeserializeDataGroups(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A99 token=0x6007A99 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A9A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void StartGettingInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A9A token=0x6007A9A RVA=0x6C2000");
    }

    [Token(Token = "0x6007A9B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void StopGettingInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A9B token=0x6007A9B RVA=0x6C2000");
    }

    [Token(Token = "0x6007A9C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void KillBot(int botId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A9C token=0x6007A9C RVA=0x6C2000");
    }

    [Token(Token = "0x6007A9D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void KillAllBots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A9D token=0x6007A9D RVA=0x6C2000");
    }

    [Token(Token = "0x6007A9E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetDebugBrain(int botId, DebugBotDesition selectedDebugBrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A9E token=0x6007A9E RVA=0x6C2000");
    }

    [Token(Token = "0x6007A9F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetDebugBrainAllBots(DebugBotDesition selectedDebugBrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A9F token=0x6007A9F RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DeserializeCanFireAllBots(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA0 token=0x6007AA0 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetDataProfiles(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA1 token=0x6007AA1 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetCanFireAllBots(bool canFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA2 token=0x6007AA2 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA3")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    public bool GetCanFireAllBots()
    {
        // Reimplemented token=0x06007AA3 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6007AA4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetIgnoreKarmaAllBots(bool needIgnore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA4 token=0x6007AA4 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetFreeForAll(bool isFree)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA5 token=0x6007AA5 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void AddEffectToBot(int botId, EDebugBotEffect selectedEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA6 token=0x6007AA6 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void AddEffectToAllBots(EDebugBotEffect selectedEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA7 token=0x6007AA7 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetDisableGrenadesForAll(bool needDisable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA8 token=0x6007AA8 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AA9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void AddDebugLogMarker(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AA9 token=0x6007AA9 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AAA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetFogMaxDebuffDistanceK(int botId, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AAA token=0x6007AAA RVA=0x6C2000");
    }

    [Token(Token = "0x6007AAB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetRainMaxDebuffDistanceK(int botId, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AAB token=0x6007AAB RVA=0x6C2000");
    }

    [Token(Token = "0x6007AAC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public void SetNetworkDataUpdateKd(float networkDataUpdateKd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AAC token=0x6007AAC RVA=0x6C2000");
    }

    [Token(Token = "0x6007AAD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EmptyBotDevelopService()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AAD token=0x6007AAD RVA=0x6C2000");
    }
}
