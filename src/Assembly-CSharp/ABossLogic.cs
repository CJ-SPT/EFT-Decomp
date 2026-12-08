// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20002CE")]
public abstract class ABossLogic : BotData
{
    [Token(Token = "0x4000E6F")]
    [FieldOffset(Offset = "0x18")]
    protected BotBoss _bossLogic;

    [Token(Token = "0x17000425")]
    public BotOwner Owner
    {
        [Token(Token = "0x60010B6")]
        [Address(RVA = "0xA98AB0", Offset = "0xA974B0", VA = "0x180A98AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B6 token=0x60010B6 RVA=0xA98AB0"); }
    }

    [Token(Token = "0x60010B5")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public ABossLogic(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B5 token=0x60010B5 RVA=0x6FF8D0");
    }

    [Token(Token = "0x60010B7")]
    public abstract void SetPatrolMode();

    [Token(Token = "0x60010B8")]
    public abstract void Activate();

    [Token(Token = "0x60010B9")]
    public abstract void BossLogicUpdate();

    [Token(Token = "0x60010BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BA token=0x60010BA RVA=0x6C2000");
    }

    [Token(Token = "0x60010BB")]
    public abstract void Dispose();

    [Token(Token = "0x60010BC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void CopyData(ABossLogic bossBossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010BC token=0x60010BC RVA=0x6C2000");
    }
}
