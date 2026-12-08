// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005C7")]
public class MiniAssaultBotsGroup
{
    [Token(Token = "0x20005C8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4001F81")]
        [FieldOffset(Offset = "0x10")]
        public MiniAssaultBotsGroup _003C_003E4__this;

        [Token(Token = "0x4001F82")]
        [FieldOffset(Offset = "0x18")]
        public IBotOwner bot;

        [Token(Token = "0x6002B48")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B48 token=0x6002B48 RVA=0x6C2000");
        }

        [Token(Token = "0x6002B49")]
        [Address(RVA = "0x1B45760", Offset = "0x1B44160", VA = "0x181B45760")]
        internal void _003CSubsribeForDeath_003Eb__0(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B49 token=0x6002B49 RVA=0x1B45760");
        }
    }

    [Token(Token = "0x4001F7E")]
    [FieldOffset(Offset = "0x10")]
    public EBotAssaultAreaStatus Status;

    [Token(Token = "0x4001F7F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<IBotOwner, EBotAssaultAreaStatus> _botForAssault;

    [Token(Token = "0x4001F80")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private AIDangerArea AreaToAssaut__BackingField;

    [Token(Token = "0x170006C0")]
    public AIDangerArea AreaToAssaut
    {
        [Token(Token = "0x6002B40")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002B40 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaToAssaut__BackingField;
        }
        [Token(Token = "0x6002B41")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B41 token=0x6002B41 RVA=0x710A20"); }
    }

    [Token(Token = "0x6002B42")]
    [Address(RVA = "0x1B44940", Offset = "0x1B43340", VA = "0x181B44940")]
    public MiniAssaultBotsGroup(AIDangerArea area, List<IBotOwner> botForAssault)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B42 token=0x6002B42 RVA=0x1B44940");
    }

    [Token(Token = "0x6002B43")]
    [Address(RVA = "0x1B450E0", Offset = "0x1B43AE0", VA = "0x181B450E0")]
    public void BotStartAssault(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B43 token=0x6002B43 RVA=0x1B450E0");
    }

    [Token(Token = "0x6002B44")]
    [Address(RVA = "0x1B45190", Offset = "0x1B43B90", VA = "0x181B45190")]
    public void BotIsReady(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B44 token=0x6002B44 RVA=0x1B45190");
    }

    [Token(Token = "0x6002B45")]
    [Address(RVA = "0x1B452D0", Offset = "0x1B43CD0", VA = "0x181B452D0")]
    private bool SetStatusAndCheckAllready(IBotOwner bot, EBotAssaultAreaStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B45 token=0x6002B45 RVA=0x1B452D0");
    }

    [Token(Token = "0x6002B46")]
    [Address(RVA = "0x1B45510", Offset = "0x1B43F10", VA = "0x181B45510")]
    private void SubsribeForDeath(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B46 token=0x6002B46 RVA=0x1B45510");
    }

    [Token(Token = "0x6002B47")]
    [Address(RVA = "0x1B456B0", Offset = "0x1B440B0", VA = "0x181B456B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B47 token=0x6002B47 RVA=0x1B456B0");
    }
}
