// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20007EB")]
public class VSRFController
{
    [Token(Token = "0x20007EC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4002E92")]
        [FieldOffset(Offset = "0x10")]
        public BotOwner bot;

        [Token(Token = "0x4002E93")]
        [FieldOffset(Offset = "0x18")]
        public VSRFController _003C_003E4__this;

        [Token(Token = "0x6003832")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003832 token=0x6003832 RVA=0x6C2000");
        }

        [Token(Token = "0x6003833")]
        [Address(RVA = "0x1C7E280", Offset = "0x1C7CC80", VA = "0x181C7E280")]
        internal void _003COnBotAdd_003Eg__OnMigrated_007C0(BotOwner obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003833 token=0x6003833 RVA=0x1C7E280");
        }
    }

    [Token(Token = "0x20007ED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4002E94")]
        [FieldOffset(Offset = "0x10")]
        public VSRFController _003C_003E4__this;

        [Token(Token = "0x4002E95")]
        [FieldOffset(Offset = "0x18")]
        public BotOwner bot;

        [Token(Token = "0x6003834")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003834 token=0x6003834 RVA=0x6C2000");
        }

        [Token(Token = "0x6003835")]
        [Address(RVA = "0x1C7E540", Offset = "0x1C7CF40", VA = "0x181C7E540")]
        internal void _003CSubscribeBotHit_003Eg__handler_007C0(DamageInfo damageInfo, EBodyPart bodyPart, float damageReducedByArmor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003835 token=0x6003835 RVA=0x1C7E540");
        }
    }

    [Token(Token = "0x4002E85")]
    [FieldOffset(Offset = "0x10")]
    private BotsController _botsController;

    [Token(Token = "0x4002E86")]
    [FieldOffset(Offset = "0x18")]
    private List<BossGroup> _bossesGroups;

    [Token(Token = "0x4002E87")]
    [FieldOffset(Offset = "0x20")]
    private AIPeriodAction _enemiesPeriod;

    [Token(Token = "0x4002E88")]
    private const int MAX_KILL_TO_FOREVER_ENEMY = 5;

    [Token(Token = "0x4002E89")]
    private const int HIT_TO_BECOME_ENEMY = 0;

    [Token(Token = "0x4002E8A")]
    private const float ENEMY_PERIOD = 20f;

    [Token(Token = "0x4002E8B")]
    [FieldOffset(Offset = "0x28")]
    private List<BotOwner> _vsrfBots;

    [Token(Token = "0x4002E8C")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, Dictionary<int, int>> _vsrfHitsByPlayers;

    [Token(Token = "0x4002E8D")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<int, IntContainer> _vsrfKills;

    [Token(Token = "0x4002E8E")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<BotOwner, Action<DamageInfo, EBodyPart, float>> _botHitHandlers;

    [Token(Token = "0x4002E8F")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<IPlayer, float> _endBeeingEnemy;

    [Token(Token = "0x4002E90")]
    [FieldOffset(Offset = "0x50")]
    private HashSet<IPlayer> _foreverEnemy;

    [Token(Token = "0x4002E91")]
    public const int DISTANCE_TO_CHEAT_VISIBILITY = 109;

    [Token(Token = "0x6003822")]
    [Address(RVA = "0x1C7ACD0", Offset = "0x1C796D0", VA = "0x181C7ACD0")]
    public VSRFController(BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003822 token=0x6003822 RVA=0x1C7ACD0");
    }

    [Token(Token = "0x6003823")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetEnemyInfo(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003823 token=0x6003823 RVA=0x6C2000");
    }

    [Token(Token = "0x6003824")]
    [Address(RVA = "0x1C7B280", Offset = "0x1C79C80", VA = "0x181C7B280")]
    private void CheckEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003824 token=0x6003824 RVA=0x1C7B280");
    }

    [Token(Token = "0x6003825")]
    [Address(RVA = "0x1A6F0A0", Offset = "0x1A6DAA0", VA = "0x181A6F0A0")]
    public void ManualEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003825 token=0x6003825 RVA=0x1A6F0A0");
    }

    [Token(Token = "0x6003826")]
    [Address(RVA = "0x1C7BAC0", Offset = "0x1C7A4C0", VA = "0x181C7BAC0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003826 token=0x6003826 RVA=0x1C7BAC0");
    }

    [Token(Token = "0x6003827")]
    [Address(RVA = "0x1C7BD90", Offset = "0x1C7A790", VA = "0x181C7BD90")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003827 token=0x6003827 RVA=0x1C7BD90");
    }

    [Token(Token = "0x6003828")]
    [Address(RVA = "0x1C7C070", Offset = "0x1C7AA70", VA = "0x181C7C070")]
    private void OnBotAdd(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003828 token=0x6003828 RVA=0x1C7C070");
    }

    [Token(Token = "0x6003829")]
    [Address(RVA = "0x1C7C610", Offset = "0x1C7B010", VA = "0x181C7C610")]
    private void OnBotRemove(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003829 token=0x6003829 RVA=0x1C7C610");
    }

    [Token(Token = "0x600382A")]
    [Address(RVA = "0x1C7C780", Offset = "0x1C7B180", VA = "0x181C7C780")]
    private void SubscribeBotHit(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600382A token=0x600382A RVA=0x1C7C780");
    }

    [Token(Token = "0x600382B")]
    [Address(RVA = "0x1C7C970", Offset = "0x1C7B370", VA = "0x181C7C970")]
    private void UnsubscribeBotHit(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600382B token=0x600382B RVA=0x1C7C970");
    }

    [Token(Token = "0x600382C")]
    [Address(RVA = "0x1C7CA30", Offset = "0x1C7B430", VA = "0x181C7CA30")]
    public void RegisterHit(BotOwner bot, IPlayer damageDealer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600382C token=0x600382C RVA=0x1C7CA30");
    }

    [Token(Token = "0x600382D")]
    [Address(RVA = "0x1C7CFD0", Offset = "0x1C7B9D0", VA = "0x181C7CFD0")]
    private void EndBeeingEnemy(IPlayer damageDealer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600382D token=0x600382D RVA=0x1C7CFD0");
    }

    [Token(Token = "0x600382E")]
    [Address(RVA = "0x1C7D270", Offset = "0x1C7BC70", VA = "0x181C7D270")]
    private bool IsSee(BotOwner bossOwner, IPlayer damageDealer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600382E token=0x600382E RVA=0x1C7D270");
    }

    [Token(Token = "0x600382F")]
    [Address(RVA = "0x1C7D370", Offset = "0x1C7BD70", VA = "0x181C7D370")]
    public void RegisterKill(int playerId, BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600382F token=0x600382F RVA=0x1C7D370");
    }

    [Token(Token = "0x6003830")]
    [Address(RVA = "0x1C7DF70", Offset = "0x1C7C970", VA = "0x181C7DF70")]
    private void AddEnemyAndSendInfo(BotsGroup group, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003830 token=0x6003830 RVA=0x1C7DF70");
    }

    [Token(Token = "0x6003831")]
    [Address(RVA = "0x1C7E0E0", Offset = "0x1C7CAE0", VA = "0x181C7E0E0")]
    public void SetInfoAboutEnemy(Player enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003831 token=0x6003831 RVA=0x1C7E0E0");
    }
}
