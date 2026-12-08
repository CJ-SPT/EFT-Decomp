// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007DD")]
public class BotsForceAttackEvent : BaseBotsEvent
{
    [Token(Token = "0x4002E29")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<string> _idsInteractableToActivate;

    [Token(Token = "0x4002E2A")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<string> _idsZoneToActivate;

    [Token(Token = "0x4002E2B")]
    [FieldOffset(Offset = "0x30")]
    private HashSet<string> _idsEventsToActivate;

    [Token(Token = "0x4002E2C")]
    [FieldOffset(Offset = "0x38")]
    private TimerManager.ITimer _timer;

    [Token(Token = "0x4002E2D")]
    [FieldOffset(Offset = "0x40")]
    private GameDateTime _gameTime;

    [Token(Token = "0x4002E2E")]
    [FieldOffset(Offset = "0x48")]
    private GlobalEventDispatcher.WorldInteractiveObjectDelegate OnInteractObject;

    [Token(Token = "0x4002E2F")]
    [FieldOffset(Offset = "0x50")]
    private Action<string> OnPlayerComeToZone;

    [Token(Token = "0x4002E30")]
    [FieldOffset(Offset = "0x58")]
    private Action<string> OnEvent;

    [Token(Token = "0x4002E31")]
    [FieldOffset(Offset = "0x60")]
    private BotZonesLeaveController _botZonesLeaveController;

    [Token(Token = "0x4002E32")]
    [FieldOffset(Offset = "0x68")]
    private bool _isActivated;

    [Token(Token = "0x17000935")]
    public override List<int> LayersToActivate
    {
        [Token(Token = "0x60037A8")]
        [Address(RVA = "0x1C6B9A0", Offset = "0x1C6A3A0", VA = "0x181C6B9A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037A8 token=0x60037A8 RVA=0x1C6B9A0"); }
    }

    [Token(Token = "0x17000936")]
    public override List<int> LayersToDeActivate
    {
        [Token(Token = "0x60037A9")]
        [Address(RVA = "0x1C6BAD0", Offset = "0x1C6A4D0", VA = "0x181C6BAD0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037A9 token=0x60037A9 RVA=0x1C6BAD0"); }
    }

    [Token(Token = "0x60037A7")]
    [Address(RVA = "0x1C6B6E0", Offset = "0x1C6A0E0", VA = "0x181C6B6E0")]
    public BotsForceAttackEvent(GameDateTime gameDateTime, BotsList botsList, BotZonesLeaveController botZonesLeaveController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037A7 token=0x60037A7 RVA=0x1C6B6E0");
    }

    [Token(Token = "0x60037AA")]
    [Address(RVA = "0x1C6BB30", Offset = "0x1C6A530", VA = "0x181C6BB30", Slot = "8")]
    protected override bool Start(string cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037AA token=0x60037AA RVA=0x1C6BB30");
    }

    [Token(Token = "0x60037AB")]
    [Address(RVA = "0x1C6BB70", Offset = "0x1C6A570", VA = "0x181C6BB70", Slot = "9")]
    protected override bool CanActivate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037AB token=0x60037AB RVA=0x1C6BB70");
    }

    [Token(Token = "0x60037AC")]
    [Address(RVA = "0x1C6BBB0", Offset = "0x1C6A5B0", VA = "0x181C6BBB0", Slot = "10")]
    protected override void BotEventActive(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037AC token=0x60037AC RVA=0x1C6BBB0");
    }

    [Token(Token = "0x60037AD")]
    [Address(RVA = "0x1C6BC40", Offset = "0x1C6A640", VA = "0x181C6BC40")]
    public void ExternalStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037AD token=0x60037AD RVA=0x1C6BC40");
    }

    [Token(Token = "0x60037AE")]
    [Address(RVA = "0x1C6BC90", Offset = "0x1C6A690", VA = "0x181C6BC90", Slot = "6")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037AE token=0x60037AE RVA=0x1C6BC90");
    }

    [Token(Token = "0x60037AF")]
    [Address(RVA = "0x1C6C8C0", Offset = "0x1C6B2C0", VA = "0x181C6C8C0")]
    private void OnBotAdd(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037AF token=0x60037AF RVA=0x1C6C8C0");
    }

    [Token(Token = "0x60037B0")]
    [Address(RVA = "0x1C6C8D0", Offset = "0x1C6B2D0", VA = "0x181C6C8D0")]
    private void ConverToHashSet(HashSet<string> ids, string from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B0 token=0x60037B0 RVA=0x1C6C8D0");
    }

    [Token(Token = "0x60037B1")]
    [Address(RVA = "0x1C6C9F0", Offset = "0x1C6B3F0", VA = "0x181C6C9F0")]
    private bool TryActivateByEventId(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B1 token=0x60037B1 RVA=0x1C6C9F0");
    }

    [Token(Token = "0x60037B2")]
    [Address(RVA = "0x1C6CAB0", Offset = "0x1C6B4B0", VA = "0x181C6CAB0")]
    private bool TryActivateByZoneId(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B2 token=0x60037B2 RVA=0x1C6CAB0");
    }

    [Token(Token = "0x60037B3")]
    [Address(RVA = "0x1C6CB70", Offset = "0x1C6B570", VA = "0x181C6CB70")]
    private bool TryActivateById(string doorId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B3 token=0x60037B3 RVA=0x1C6CB70");
    }

    [Token(Token = "0x60037B4")]
    [Address(RVA = "0x1C6CC30", Offset = "0x1C6B630", VA = "0x181C6CC30")]
    public void DebugActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B4 token=0x60037B4 RVA=0x1C6CC30");
    }

    [Token(Token = "0x60037B5")]
    [Address(RVA = "0x1C6CC80", Offset = "0x1C6B680", VA = "0x181C6CC80")]
    public new void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B5 token=0x60037B5 RVA=0x1C6CC80");
    }

    [Token(Token = "0x60037B6")]
    [Address(RVA = "0x1C6CE00", Offset = "0x1C6B800", VA = "0x181C6CE00")]
    [CompilerGenerated]
    private void _003CActivate_003Eb__19_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B6 token=0x60037B6 RVA=0x1C6CE00");
    }

    [Token(Token = "0x60037B7")]
    [Address(RVA = "0x1C6CE50", Offset = "0x1C6B850", VA = "0x181C6CE50")]
    [CompilerGenerated]
    private void _003CActivate_003Eb__19_0(string id, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B7 token=0x60037B7 RVA=0x1C6CE50");
    }

    [Token(Token = "0x60037B8")]
    [Address(RVA = "0x1C6CF60", Offset = "0x1C6B960", VA = "0x181C6CF60")]
    [CompilerGenerated]
    private void _003CActivate_003Eb__19_1(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B8 token=0x60037B8 RVA=0x1C6CF60");
    }

    [Token(Token = "0x60037B9")]
    [Address(RVA = "0x1C6D070", Offset = "0x1C6BA70", VA = "0x181C6D070")]
    [CompilerGenerated]
    private void _003CActivate_003Eb__19_2(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037B9 token=0x60037B9 RVA=0x1C6D070");
    }
}
