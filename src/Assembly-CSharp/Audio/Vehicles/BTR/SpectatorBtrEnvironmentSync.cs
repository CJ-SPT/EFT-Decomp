// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.GlobalEvents;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;

namespace Audio.Vehicles.BTR;

[Token(Token = "0x20010FE")]
public class SpectatorBtrEnvironmentSync
{
    [Token(Token = "0x400686C")]
    private const int INVALID_PLAYER_ID = -1;

    [Token(Token = "0x400686D")]
    [FieldOffset(Offset = "0x10")]
    private readonly BtrSoundController _soundController;

    [Token(Token = "0x400686E")]
    [FieldOffset(Offset = "0x18")]
    private EnvironmentType _spectateListenerEnvironment;

    [Token(Token = "0x400686F")]
    [FieldOffset(Offset = "0x1C")]
    private int _spectateTargetPlayerId;

    [Token(Token = "0x4006870")]
    [FieldOffset(Offset = "0x20")]
    private Action _unsubscribe;

    [Token(Token = "0x6006FED")]
    [Address(RVA = "0x21BC1B0", Offset = "0x21BABB0", VA = "0x1821BC1B0")]
    public SpectatorBtrEnvironmentSync(BtrSoundController soundController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FED token=0x6006FED RVA=0x21BC1B0");
    }

    [Token(Token = "0x6006FEE")]
    [Address(RVA = "0x21BC210", Offset = "0x21BAC10", VA = "0x1821BC210")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FEE token=0x6006FEE RVA=0x21BC210");
    }

    [Token(Token = "0x6006FEF")]
    [Address(RVA = "0x1EA32F0", Offset = "0x1EA1CF0", VA = "0x181EA32F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FEF token=0x6006FEF RVA=0x1EA32F0");
    }

    [Token(Token = "0x6006FF0")]
    [Address(RVA = "0x21BC390", Offset = "0x21BAD90", VA = "0x1821BC390")]
    public void NotifyTargetBtrTransition(ObservedPlayerView player, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF0 token=0x6006FF0 RVA=0x21BC390");
    }

    [Token(Token = "0x6006FF1")]
    [Address(RVA = "0x21BC4B0", Offset = "0x21BAEB0", VA = "0x1821BC4B0")]
    public void EndObservedPassengerTransition(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF1 token=0x6006FF1 RVA=0x21BC4B0");
    }

    [Token(Token = "0x6006FF2")]
    [Address(RVA = "0x21BC5D0", Offset = "0x21BAFD0", VA = "0x1821BC5D0")]
    private bool IsCurrentSpectateTarget(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF2 token=0x6006FF2 RVA=0x21BC5D0");
    }

    [Token(Token = "0x6006FF3")]
    [Address(RVA = "0x21BC5E0", Offset = "0x21BAFE0", VA = "0x1821BC5E0")]
    private static EnvironmentType DeriveEnvironmentFromBtrState(EPlayerBtrState btrState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF3 token=0x6006FF3 RVA=0x21BC5E0");
    }

    [Token(Token = "0x6006FF4")]
    [Address(RVA = "0x21BC600", Offset = "0x21BB000", VA = "0x1821BC600")]
    private void ApplyListenerEnvironment(EnvironmentType environment, bool fast, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF4 token=0x6006FF4 RVA=0x21BC600");
    }

    [Token(Token = "0x6006FF5")]
    [Address(RVA = "0x21BC790", Offset = "0x21BB190", VA = "0x1821BC790")]
    private void OnSpectateTargetChanged(LocalSpectatorTargetChangedEvent targetEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF5 token=0x6006FF5 RVA=0x21BC790");
    }

    [Token(Token = "0x6006FF6")]
    [Address(RVA = "0x21BC9F0", Offset = "0x21BB3F0", VA = "0x1821BC9F0")]
    private static bool IsInsideBtr(EPlayerBtrState btrState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF6 token=0x6006FF6 RVA=0x21BC9F0");
    }

    [Token(Token = "0x6006FF7")]
    [Address(RVA = "0x21BCA00", Offset = "0x21BB400", VA = "0x1821BCA00")]
    private static float GetBetterAudioTransitionTime(EnvironmentType environment, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FF7 token=0x6006FF7 RVA=0x21BCA00");
    }
}
