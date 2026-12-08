// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.GameTriggers;
using Il2CppDummyDll;

namespace EFT.Tutorial;

[Token(Token = "0x2002357")]
public sealed class KillBotsTutorialHintController : BaseTriggerZoneTutorialHintController
{
    [Token(Token = "0x400CAC0")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<int, Player> _botsInArea;

    [Token(Token = "0x400CAC1")]
    [FieldOffset(Offset = "0x40")]
    private readonly int _botTriggerId;

    [Token(Token = "0x400CAC2")]
    [FieldOffset(Offset = "0x44")]
    private int _botsKilled;

    [Token(Token = "0x400CAC3")]
    [FieldOffset(Offset = "0x48")]
    private bool _playerInTriggerZone;

    [Token(Token = "0x600E170")]
    [Address(RVA = "0xC7DCA0", Offset = "0xC7C6A0", VA = "0x180C7DCA0")]
    public KillBotsTutorialHintController(
        TutorialHintData hint,
        Player player,
        Action<TutorialHintData> showHint,
        Action<TutorialHintData> closeHint,
        string botTriggerZoneKey
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E170 token=0x600E170 RVA=0xC7DCA0");
    }

    [Token(Token = "0x600E171")]
    [Address(RVA = "0xC7DDF0", Offset = "0xC7C7F0", VA = "0x180C7DDF0", Slot = "6")]
    protected override void TriggerZoneEventHandler(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E171 token=0x600E171 RVA=0xC7DDF0");
    }

    [Token(Token = "0x600E172")]
    [Address(RVA = "0xC7DF20", Offset = "0xC7C920", VA = "0x180C7DF20")]
    private void PlayerEnterTriggerZone(int triggerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E172 token=0x600E172 RVA=0xC7DF20");
    }

    [Token(Token = "0x600E173")]
    [Address(RVA = "0xC7DFB0", Offset = "0xC7C9B0", VA = "0x180C7DFB0")]
    private void PlayerExitTriggerZone(int triggerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E173 token=0x600E173 RVA=0xC7DFB0");
    }

    [Token(Token = "0x600E174")]
    [Address(RVA = "0xC7E000", Offset = "0xC7CA00", VA = "0x180C7E000")]
    private void BotEnterTrigger(int botRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E174 token=0x600E174 RVA=0xC7E000");
    }

    [Token(Token = "0x600E175")]
    [Address(RVA = "0xC7E1C0", Offset = "0xC7CBC0", VA = "0x180C7E1C0")]
    private void BotOnOnPlayerDead(Player bot, IPlayer lastaggressor, DamageInfo damageinfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E175 token=0x600E175 RVA=0xC7E1C0");
    }

    [Token(Token = "0x600E176")]
    [Address(RVA = "0xC7E2A0", Offset = "0xC7CCA0", VA = "0x180C7E2A0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E176 token=0x600E176 RVA=0xC7E2A0");
    }
}
