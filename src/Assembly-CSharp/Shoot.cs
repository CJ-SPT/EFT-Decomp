// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001C6")]
public class Shoot : BaseNode<CoreActionResultParams>
{
    [Token(Token = "0x40008DA")]
    [FieldOffset(Offset = "0x18")]
    public float SilentUntil;

    [Token(Token = "0x40008DB")]
    [FieldOffset(Offset = "0x1C")]
    public bool WithTalk;

    [Token(Token = "0x40008DC")]
    [FieldOffset(Offset = "0x20")]
    private int _bulletCount;

    [Token(Token = "0x40008DD")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnShootDone;

    [Token(Token = "0x1400000C")]
    public event Action OnShootDone
    {
        [Token(Token = "0x6000A5F")]
        [Address(RVA = "0x1E5FBA0", Offset = "0x1E5E5A0", VA = "0x181E5FBA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A5F token=0x6000A5F RVA=0x1E5FBA0"); }
        [Token(Token = "0x6000A60")]
        [Address(RVA = "0x1E5FC90", Offset = "0x1E5E690", VA = "0x181E5FC90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A60 token=0x6000A60 RVA=0x1E5FC90"); }
    }

    [Token(Token = "0x6000A61")]
    [Address(RVA = "0x1E5FD80", Offset = "0x1E5E780", VA = "0x181E5FD80")]
    public Shoot(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A61 token=0x6000A61 RVA=0x1E5FD80");
    }

    [Token(Token = "0x6000A62")]
    [Address(RVA = "0x1E5FE10", Offset = "0x1E5E810", VA = "0x181E5FE10", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A62 token=0x6000A62 RVA=0x1E5FE10");
    }

    [Token(Token = "0x6000A63")]
    [Address(RVA = "0x1E60370", Offset = "0x1E5ED70", VA = "0x181E60370")]
    private void TrySay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A63 token=0x6000A63 RVA=0x1E60370");
    }
}
