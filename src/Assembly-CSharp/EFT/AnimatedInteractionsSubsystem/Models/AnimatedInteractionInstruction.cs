// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Models;

[Token(Token = "0x20028DD")]
public struct AnimatedInteractionInstruction
{
    [Token(Token = "0x400E419")]
    [FieldOffset(Offset = "0x0")]
    public EInteraction Interaction;

    [Token(Token = "0x400E41A")]
    [FieldOffset(Offset = "0x1")]
    public bool IsOperation;

    [Token(Token = "0x400E41B")]
    [FieldOffset(Offset = "0x2")]
    public bool Forced;

    [Token(Token = "0x400E41C")]
    [FieldOffset(Offset = "0x3")]
    public bool ResetQueue;

    [Token(Token = "0x400E41D")]
    [FieldOffset(Offset = "0x4")]
    public bool PlayImmediately;

    [Token(Token = "0x400E41E")]
    [FieldOffset(Offset = "0x5")]
    public bool DenySchedule;
}
