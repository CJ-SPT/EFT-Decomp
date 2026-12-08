// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem;

[Token(Token = "0x20028D9")]
public interface IAnimatedInteractions
{
    [Token(Token = "0x170026B2")]
    bool IsInteractionInProcessByController
    {
        [Token(Token = "0x60100A1")]
        get;
    }

    [Token(Token = "0x170026B3")]
    bool IsInteractionPlaying
    {
        [Token(Token = "0x60100A2")]
        get;
    }

    [Token(Token = "0x170026B4")]
    bool IsScheduleDenied
    {
        [Token(Token = "0x60100A3")]
        get;
    }

    [Token(Token = "0x170026B5")]
    bool CanInteract
    {
        [Token(Token = "0x60100A4")]
        get;
    }

    [Token(Token = "0x60100A5")]
    void SetInteraction(EInteraction interaction);

    [Token(Token = "0x60100A6")]
    void ForceStopInteractions();

    [Token(Token = "0x60100A7")]
    void Dispose();
}
