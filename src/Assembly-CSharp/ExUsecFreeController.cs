// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007E1")]
public class ExUsecFreeController
{
    [Token(Token = "0x4002E45")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotsController _botsController;

    [Token(Token = "0x4002E46")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<ExUsecFreeBossLogic> _bosses;

    [Token(Token = "0x4002E47")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<BotOwner> _members;

    [Token(Token = "0x4002E48")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool CallSupportOnOutdoorDeath__BackingField;

    [Token(Token = "0x1700093E")]
    public bool CallSupportOnOutdoorDeath
    {
        [Token(Token = "0x60037DB")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060037DB nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CallSupportOnOutdoorDeath__BackingField;
        }
        [Token(Token = "0x60037DC")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060037DC nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CallSupportOnOutdoorDeath__BackingField = value;
        }
    }

    [Token(Token = "0x60037DD")]
    [Address(RVA = "0x1C70120", Offset = "0x1C6EB20", VA = "0x181C70120")]
    public ExUsecFreeController(BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037DD token=0x60037DD RVA=0x1C70120");
    }

    [Token(Token = "0x60037DE")]
    [Address(RVA = "0x1C702F0", Offset = "0x1C6ECF0", VA = "0x181C702F0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037DE token=0x60037DE RVA=0x1C702F0");
    }

    [Token(Token = "0x60037DF")]
    [Address(RVA = "0x1C70470", Offset = "0x1C6EE70", VA = "0x181C70470")]
    public void RegisterBoss(ExUsecFreeBossLogic bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037DF token=0x60037DF RVA=0x1C70470");
    }

    [Token(Token = "0x60037E0")]
    [Address(RVA = "0x1C70630", Offset = "0x1C6F030", VA = "0x181C70630")]
    public void UnregisterBoss(ExUsecFreeBossLogic bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E0 token=0x60037E0 RVA=0x1C70630");
    }

    [Token(Token = "0x60037E1")]
    [Address(RVA = "0x1C70790", Offset = "0x1C6F190", VA = "0x181C70790")]
    public void RegisterMember(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E1 token=0x60037E1 RVA=0x1C70790");
    }

    [Token(Token = "0x60037E2")]
    [Address(RVA = "0x1C70980", Offset = "0x1C6F380", VA = "0x181C70980")]
    public void UnregisterMember(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E2 token=0x60037E2 RVA=0x1C70980");
    }

    [Token(Token = "0x60037E3")]
    [Address(RVA = "0x1C70B60", Offset = "0x1C6F560", VA = "0x181C70B60")]
    private void OnBotRemove(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E3 token=0x60037E3 RVA=0x1C70B60");
    }

    [Token(Token = "0x60037E4")]
    [Address(RVA = "0x1C70E70", Offset = "0x1C6F870", VA = "0x181C70E70")]
    private void OnBeingHit(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E4 token=0x60037E4 RVA=0x1C70E70");
    }

    [Token(Token = "0x60037E5")]
    [Address(RVA = "0x1C71300", Offset = "0x1C6FD00", VA = "0x181C71300")]
    private void AskRandomGroupSupport(BotOwner deadBot, Vector3 supportPos, int envId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E5 token=0x60037E5 RVA=0x1C71300");
    }

    [Token(Token = "0x60037E6")]
    [Address(RVA = "0x1C71C70", Offset = "0x1C70670", VA = "0x181C71C70")]
    private void AskSupportAllOtherBosses(BotOwner victimBot, Vector3 supportPos, int victimEnv, ExUsecFreeBossLogic excludedBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E6 token=0x60037E6 RVA=0x1C71C70");
    }

    [Token(Token = "0x60037E7")]
    [Address(RVA = "0x1C72120", Offset = "0x1C70B20", VA = "0x181C72120")]
    private BotOwner FindAnyAliveCaller(BotOwner deadBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E7 token=0x60037E7 RVA=0x1C72120");
    }

    [Token(Token = "0x60037E8")]
    [Address(RVA = "0x1C72290", Offset = "0x1C70C90", VA = "0x181C72290")]
    private ExUsecFreeBossLogic GetBossOf(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E8 token=0x60037E8 RVA=0x1C72290");
    }

    [Token(Token = "0x60037E9")]
    [Address(RVA = "0x1C723E0", Offset = "0x1C70DE0", VA = "0x181C723E0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037E9 token=0x60037E9 RVA=0x1C723E0");
    }
}
