// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B0C")]
public struct ObservedPlayerModel
{
    [Token(Token = "0x400EE2B")]
    [FieldOffset(Offset = "0x0")]
    public float WorldTime;

    [Token(Token = "0x400EE2C")]
    [FieldOffset(Offset = "0x4")]
    public bool IsNeedProcessMovement;

    [Token(Token = "0x400EE2D")]
    [FieldOffset(Offset = "0x8")]
    public ObservedPlayerMovementModel Movement;

    [Token(Token = "0x400EE2E")]
    [FieldOffset(Offset = "0xA4")]
    public ObservedPlayerAnimatorModel PlayerAnimatorModel;

    [Token(Token = "0x400EE2F")]
    [FieldOffset(Offset = "0xB0")]
    public int CommandsCount;

    [Token(Token = "0x400EE30")]
    [FieldOffset(Offset = "0xB8")]
    public ICommandMessage[] Commands;
}
