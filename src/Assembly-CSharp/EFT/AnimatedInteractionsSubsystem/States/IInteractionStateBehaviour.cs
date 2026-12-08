// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.States;

[Token(Token = "0x2002914")]
public interface IInteractionStateBehaviour : IStateBehaviour
{
    [Token(Token = "0x170026D7")]
    EInteraction Interaction
    {
        [Token(Token = "0x6010136")]
        get;
    }

    [Token(Token = "0x170026D8")]
    BaseInteractionState EncapsulatedState
    {
        [Token(Token = "0x6010137")]
        get;
        [Token(Token = "0x6010138")]
        set;
    }
}
