// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.EnvironmentEffect;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020C3")]
public sealed class FrostbiteEffectAudioPlayer : IEffectAudioPlayer, IDisposable
{
    [Token(Token = "0x400BDD2")]
    [FieldOffset(Offset = "0x10")]
    private readonly TagBank _soundBank;

    [Token(Token = "0x400BDD3")]
    [FieldOffset(Offset = "0x18")]
    private readonly Player _player;

    [Token(Token = "0x400BDD4")]
    [FieldOffset(Offset = "0x20")]
    private readonly EnvironmentManager _environmentManager;

    [Token(Token = "0x400BDD5")]
    [FieldOffset(Offset = "0x28")]
    private int _ticksPerPlay;

    [Token(Token = "0x400BDD6")]
    [FieldOffset(Offset = "0x2C")]
    private int _playCounter;

    [Token(Token = "0x400BDD7")]
    [FieldOffset(Offset = "0x30")]
    private Action _unsubOnDispose;

    [Token(Token = "0x600D369")]
    [Address(RVA = "0xB3F540", Offset = "0xB3DF40", VA = "0x180B3F540")]
    public FrostbiteEffectAudioPlayer(Player player, TagBank soundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D369 token=0x600D369 RVA=0xB3F540");
    }

    [Token(Token = "0x600D36A")]
    [Address(RVA = "0xB3F600", Offset = "0xB3E000", VA = "0x180B3F600", Slot = "4")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D36A token=0x600D36A RVA=0xB3F600");
    }

    [Token(Token = "0x600D36B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D36B token=0x600D36B RVA=0x6C2000");
    }

    [Token(Token = "0x600D36C")]
    [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0", Slot = "6")]
    public void SetTickPerPlay(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D36C token=0x600D36C RVA=0x75EBA0");
    }

    [Token(Token = "0x600D36D")]
    [Address(RVA = "0xB3F7D0", Offset = "0xB3E1D0", VA = "0x180B3F7D0", Slot = "7")]
    public void ResetCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D36D token=0x600D36D RVA=0xB3F7D0");
    }

    [Token(Token = "0x600D36E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D36E token=0x600D36E RVA=0x6C2000");
    }
}
