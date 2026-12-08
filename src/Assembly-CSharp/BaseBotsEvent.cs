// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007CA")]
public abstract class BaseBotsEvent
{
    [Token(Token = "0x20007CB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4002DCC")]
        [FieldOffset(Offset = "0x10")]
        public BaseBotsEvent _003C_003E4__this;

        [Token(Token = "0x4002DCD")]
        [FieldOffset(Offset = "0x18")]
        public BotOwner bot;

        [Token(Token = "0x6003729")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003729 token=0x6003729 RVA=0x6C2000");
        }

        [Token(Token = "0x600372A")]
        [Address(RVA = "0x1C5DE00", Offset = "0x1C5C800", VA = "0x181C5DE00")]
        internal void _003CTryActivateBotEventLayers_003Eg__OnSetStrategy_007C0(BaseBrain state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600372A token=0x600372A RVA=0x1C5DE00");
        }
    }

    [Token(Token = "0x4002DC3")]
    [FieldOffset(Offset = "0x10")]
    protected bool _isStarted;

    [Token(Token = "0x4002DC4")]
    [FieldOffset(Offset = "0x18")]
    protected readonly BotsList _botsList;

    [Token(Token = "0x4002DC5")]
    public const int FORCE_ATTACK_EVENT = 501;

    [Token(Token = "0x4002DC6")]
    public const int PURSUIT_LAYER = 502;

    [Token(Token = "0x4002DC7")]
    public const int KHOROVOD_CHRISTMAS_EVENT_LAYER = 503;

    [Token(Token = "0x4002DC8")]
    public const int FOLLOW_PLAYER_LAYER = 504;

    [Token(Token = "0x4002DC9")]
    public const int HALLOWEEN_HIDE_LAYER = 506;

    [Token(Token = "0x4002DCA")]
    public const int GO_TO_GENERATOR_EVENT_LAYER = 507;

    [Token(Token = "0x4002DCB")]
    public const int GOTO_POINT_OF_INTERST = 509;

    [Token(Token = "0x17000918")]
    public abstract List<int> LayersToActivate
    {
        [Token(Token = "0x6003720")]
        get;
    }

    [Token(Token = "0x17000919")]
    public abstract List<int> LayersToDeActivate
    {
        [Token(Token = "0x6003721")]
        get;
    }

    [Token(Token = "0x6003722")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    protected BaseBotsEvent(BotsList botsList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003722 token=0x6003722 RVA=0x759C30");
    }

    [Token(Token = "0x6003723")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003723 token=0x6003723 RVA=0x6C2000");
    }

    [Token(Token = "0x6003724")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003724 token=0x6003724 RVA=0x6C2000");
    }

    [Token(Token = "0x6003725")]
    [Address(RVA = "0x1C5D8C0", Offset = "0x1C5C2C0", VA = "0x181C5D8C0", Slot = "8")]
    protected virtual bool Start(string cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003725 token=0x6003725 RVA=0x1C5D8C0");
    }

    [Token(Token = "0x6003726")]
    [Address(RVA = "0x1C5DBB0", Offset = "0x1C5C5B0", VA = "0x181C5DBB0")]
    protected void TryActivateBotEventLayers(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003726 token=0x6003726 RVA=0x1C5DBB0");
    }

    [Token(Token = "0x6003727")]
    protected abstract bool CanActivate(BotOwner bot);

    [Token(Token = "0x6003728")]
    [Address(RVA = "0x1C5DDB0", Offset = "0x1C5C7B0", VA = "0x181C5DDB0", Slot = "10")]
    protected virtual void BotEventActive(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003728 token=0x6003728 RVA=0x1C5DDB0");
    }
}
