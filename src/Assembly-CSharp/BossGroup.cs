// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005B0")]
public class BossGroup
{
    [Token(Token = "0x4001F10")]
    [FieldOffset(Offset = "0x10")]
    private BotOwner _boss;

    [Token(Token = "0x4001F11")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<ABossLogic> m_OnBossChange;

    [Token(Token = "0x4001F12")]
    [FieldOffset(Offset = "0x20")]
    private List<BotOwner> _members;

    [Token(Token = "0x17000693")]
    public BotOwner Boss
    {
        [Token(Token = "0x6002A58")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06002A58 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._boss;
        }
    }

    [Token(Token = "0x14000050")]
    public event Action<ABossLogic> OnBossChange
    {
        [Token(Token = "0x6002A59")]
        [Address(RVA = "0x1B30DE0", Offset = "0x1B2F7E0", VA = "0x181B30DE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A59 token=0x6002A59 RVA=0x1B30DE0"); }
        [Token(Token = "0x6002A5A")]
        [Address(RVA = "0x1B30EF0", Offset = "0x1B2F8F0", VA = "0x181B30EF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A5A token=0x6002A5A RVA=0x1B30EF0"); }
    }

    [Token(Token = "0x6002A5B")]
    [Address(RVA = "0x1B31000", Offset = "0x1B2FA00", VA = "0x181B31000")]
    public BossGroup(BotOwner boss, List<BotOwner> members)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A5B token=0x6002A5B RVA=0x1B31000");
    }

    [Token(Token = "0x6002A5C")]
    [Address(RVA = "0x1B31160", Offset = "0x1B2FB60", VA = "0x181B31160")]
    public void RemoveBoss(IBotOwner boss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A5C token=0x6002A5C RVA=0x1B31160");
    }

    [Token(Token = "0x6002A5D")]
    [Address(RVA = "0x1B314C0", Offset = "0x1B2FEC0", VA = "0x181B314C0")]
    private void OnBossDead(IBotOwner boss, List<IBotOwner> followers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A5D token=0x6002A5D RVA=0x1B314C0");
    }

    [Token(Token = "0x6002A5E")]
    [Address(RVA = "0x1B314D0", Offset = "0x1B2FED0", VA = "0x181B314D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A5E token=0x6002A5E RVA=0x1B314D0");
    }

    [Token(Token = "0x6002A5F")]
    [Address(RVA = "0x1B31620", Offset = "0x1B30020", VA = "0x181B31620")]
    public BotOwner GetAliveBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A5F token=0x6002A5F RVA=0x1B31620");
    }
}
