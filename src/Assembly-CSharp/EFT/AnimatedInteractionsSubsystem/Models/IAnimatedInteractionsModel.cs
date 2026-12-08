// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Models;

[Token(Token = "0x20028DF")]
public interface IAnimatedInteractionsModel
{
    [Token(Token = "0x170026B9")]
    bool IsInteractionPlaying
    {
        [Token(Token = "0x60100CD")]
        get;
    }

    [Token(Token = "0x170026BA")]
    bool CanInteract
    {
        [Token(Token = "0x60100CE")]
        get;
    }

    [Token(Token = "0x170026BB")]
    bool IsScheduleDenied
    {
        [Token(Token = "0x60100CF")]
        get;
    }

    [Token(Token = "0x1400032D")]
    event Action OnInteractionForceResetEvent;

    [Token(Token = "0x1400032E")]
    event Action<byte> OnInteractionNeededPlayEvent;

    [Token(Token = "0x1400032F")]
    event Action<AnimatedInteractionCallback> OnInteractionStatusChangedEvent;

    [Token(Token = "0x60100D0")]
    void ForceReset();

    [Token(Token = "0x60100D1")]
    void SetInteraction(EInteraction interaction);

    [Token(Token = "0x60100D2")]
    void Dispose();
}
