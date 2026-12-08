// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem.PathMoverStrategy;

[Token(Token = "0x200128D")]
public interface IPathMovementStrategy
{
    [Token(Token = "0x17001259")]
    bool IsCompleted
    {
        [Token(Token = "0x6007947")]
        get;
    }

    [Token(Token = "0x1700125A")]
    EMovementStrategy MovementStrategy
    {
        [Token(Token = "0x6007948")]
        get;
    }

    [Token(Token = "0x14000148")]
    event Action MovementCompleted;

    [Token(Token = "0x600794B")]
    void Execute();

    [Token(Token = "0x600794C")]
    void SetSpeed(float duration);

    [Token(Token = "0x600794D")]
    void Stop(bool resetPosition = false);
}
