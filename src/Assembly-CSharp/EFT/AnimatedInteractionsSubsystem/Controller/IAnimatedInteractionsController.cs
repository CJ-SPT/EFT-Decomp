// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Controller;

[Token(Token = "0x200291D")]
public interface IAnimatedInteractionsController
{
    [Token(Token = "0x170026E3")]
    bool IsInteractionInProcess
    {
        [Token(Token = "0x6010157")]
        get;
    }

    [Token(Token = "0x170026E4")]
    bool IsInteractionPlaying
    {
        [Token(Token = "0x6010158")]
        get;
    }

    [Token(Token = "0x170026E5")]
    bool IsScheduleDenied
    {
        [Token(Token = "0x6010159")]
        get;
    }

    [Token(Token = "0x170026E6")]
    bool CanInteract
    {
        [Token(Token = "0x601015A")]
        get;
    }

    [Token(Token = "0x601015B")]
    void SetInteraction(EInteraction interaction);

    [Token(Token = "0x601015C")]
    void ForceStopInteractions();

    [Token(Token = "0x601015D")]
    void Dispose();
}
