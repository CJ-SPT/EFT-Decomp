// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20005B2")]
public class BotGroupCurrentEnemies
{
    [Token(Token = "0x4001F13")]
    [FieldOffset(Offset = "0x10")]
    public int ActiveEnemies;

    [Token(Token = "0x4001F14")]
    [FieldOffset(Offset = "0x18")]
    private TimerManager.ITimer _timer;

    [Token(Token = "0x4001F15")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotsGroup _group;

    [Token(Token = "0x4001F16")]
    [FieldOffset(Offset = "0x28")]
    private readonly float deltaSeen;

    [Token(Token = "0x4001F17")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<int> m_OnCurrentCheck;

    [Token(Token = "0x14000051")]
    public event Action<int> OnCurrentCheck
    {
        [Token(Token = "0x6002A61")]
        [Address(RVA = "0x1B319C0", Offset = "0x1B303C0", VA = "0x181B319C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A61 token=0x6002A61 RVA=0x1B319C0"); }
        [Token(Token = "0x6002A62")]
        [Address(RVA = "0x1B31AD0", Offset = "0x1B304D0", VA = "0x181B31AD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A62 token=0x6002A62 RVA=0x1B31AD0"); }
    }

    [Token(Token = "0x6002A63")]
    [Address(RVA = "0x1B31BE0", Offset = "0x1B305E0", VA = "0x181B31BE0")]
    public BotGroupCurrentEnemies(BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A63 token=0x6002A63 RVA=0x1B31BE0");
    }

    [Token(Token = "0x6002A64")]
    [Address(RVA = "0x1B31CB0", Offset = "0x1B306B0", VA = "0x181B31CB0")]
    public void GetVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A64 token=0x6002A64 RVA=0x1B31CB0");
    }

    [Token(Token = "0x6002A65")]
    [Address(RVA = "0x1B31CC0", Offset = "0x1B306C0", VA = "0x181B31CC0")]
    public void LoseVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A65 token=0x6002A65 RVA=0x1B31CC0");
    }

    [Token(Token = "0x6002A66")]
    [Address(RVA = "0x1B31CB0", Offset = "0x1B306B0", VA = "0x181B31CB0")]
    private void OnTimerCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A66 token=0x6002A66 RVA=0x1B31CB0");
    }

    [Token(Token = "0x6002A67")]
    [Address(RVA = "0x1B31E80", Offset = "0x1B30880", VA = "0x181B31E80")]
    private void CheckEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A67 token=0x6002A67 RVA=0x1B31E80");
    }

    [Token(Token = "0x6002A68")]
    [Address(RVA = "0x1B32160", Offset = "0x1B30B60", VA = "0x181B32160")]
    private void StopTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A68 token=0x6002A68 RVA=0x1B32160");
    }

    [Token(Token = "0x6002A69")]
    [Address(RVA = "0x1B321E0", Offset = "0x1B30BE0", VA = "0x181B321E0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A69 token=0x6002A69 RVA=0x1B321E0");
    }
}
