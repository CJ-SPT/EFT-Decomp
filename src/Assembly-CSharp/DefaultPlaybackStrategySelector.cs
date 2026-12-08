// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000B09")]
public sealed class DefaultPlaybackStrategySelector : IPlaybackStrategySelector
{
    [Token(Token = "0x40042AB")]
    [FieldOffset(Offset = "0x10")]
    private readonly IFirePlaybackStrategy _single;

    [Token(Token = "0x40042AC")]
    [FieldOffset(Offset = "0x18")]
    private readonly IFirePlaybackStrategy _loopTail;

    [Token(Token = "0x40042AD")]
    [FieldOffset(Offset = "0x20")]
    private readonly IFirePlaybackStrategy _noop;

    [Token(Token = "0x6004E19")]
    [Address(RVA = "0x1E45CB0", Offset = "0x1E446B0", VA = "0x181E45CB0")]
    public IFirePlaybackStrategy Resolve(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E19 token=0x6004E19 RVA=0x1E45CB0");
    }

    [Token(Token = "0x6004E1A")]
    [Address(RVA = "0x1E45E00", Offset = "0x1E44800", VA = "0x181E45E00")]
    public DefaultPlaybackStrategySelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E1A token=0x6004E1A RVA=0x1E45E00");
    }

    [Token(Token = "0x6004E1B")]
    [Address(RVA = "0x1E45F90", Offset = "0x1E44990", VA = "0x181E45F90", Slot = "4")]
    private IFirePlaybackStrategy IPlaybackStrategySelector_002EResolve(in ShooterPlaybackContext playbackContext, int shotsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E1B token=0x6004E1B RVA=0x1E45F90");
    }
}
