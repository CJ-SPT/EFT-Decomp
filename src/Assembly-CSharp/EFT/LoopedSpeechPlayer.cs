// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020C5")]
public class LoopedSpeechPlayer
{
    [Token(Token = "0x400BDD8")]
    [FieldOffset(Offset = "0x10")]
    private BetterSource _loopedSource;

    [Token(Token = "0x400BDD9")]
    [FieldOffset(Offset = "0x18")]
    private bool _isPlaying;

    [Token(Token = "0x400BDDA")]
    [FieldOffset(Offset = "0x20")]
    private Player _player;

    [Token(Token = "0x17001E6A")]
    public bool IsPlaying
    {
        [Token(Token = "0x600D373")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x0600D373 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isPlaying;
        }
    }

    [Token(Token = "0x600D374")]
    [Address(RVA = "0xB3F7E0", Offset = "0xB3E1E0", VA = "0x180B3F7E0")]
    public void Play(Player player, EPhraseTrigger trigger, ETagStatus tags, float volume = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D374 token=0x600D374 RVA=0xB3F7E0");
    }

    [Token(Token = "0x600D375")]
    [Address(RVA = "0xB3FEC0", Offset = "0xB3E8C0", VA = "0x180B3FEC0")]
    public void Stop(float fadeOut = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D375 token=0x600D375 RVA=0xB3FEC0");
    }

    [Token(Token = "0x600D376")]
    [Address(RVA = "0xB40110", Offset = "0xB3EB10", VA = "0x180B40110")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D376 token=0x600D376 RVA=0xB40110");
    }

    [Token(Token = "0x600D377")]
    [Address(RVA = "0xB403C0", Offset = "0xB3EDC0", VA = "0x180B403C0")]
    private void OnFadeOutComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D377 token=0x600D377 RVA=0xB403C0");
    }

    [Token(Token = "0x600D378")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoopedSpeechPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D378 token=0x600D378 RVA=0x6C2000");
    }
}
